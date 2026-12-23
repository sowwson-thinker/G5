using GKG;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace GKG.ElectronicControl.Leadshine
{
    /// <summary>参数导入结果（出厂参数 + 回零速度模式 + 每轴扩展参数）。</summary>
    public sealed class LeadshineImportResult
    {
        public MotionControlFactoryParameters Factory { get; init; } = new();
        public int[] HomeVelocityModes { get; init; } = Array.Empty<int>();
        public LeadshineAxisExtra[] AxisExtras { get; init; } = Array.Empty<LeadshineAxisExtra>();
    }

    /// <summary>
    /// 从旧工程参数文件（Motion3C00_Card0.ini / Motion3C00_Card0_ST1112.ini）导入平台出厂参数与扩展参数。
    /// <para>单位换算：ini 中速度/位置均为脉冲量；除以 pulsePerMm（脉冲/毫米）得到 mm、mm/s。
    /// 现场 Motor 控件 SpeedRatio=100，即 100 pulse/mm。</para>
    /// </summary>
    public static class LeadshineParameterImporter
    {
        /// <summary>导入 ini。pulsePerMm 取旧 Motor 控件的 SpeedRatio（现场为 100）。</summary>
        public static MotionControlFactoryParameters Import(string iniPath, double pulsePerMm = 100.0)
            => ImportBundle(iniPath, pulsePerMm).Factory;

        /// <summary>导入 ini，并输出每轴回零速度模式（0 低速 / 1 高速）。</summary>
        public static MotionControlFactoryParameters Import(string iniPath, double pulsePerMm, out int[] homeVelocityModes)
        {
            LeadshineImportResult result = ImportBundle(iniPath, pulsePerMm);
            homeVelocityModes = result.HomeVelocityModes;
            return result.Factory;
        }

        /// <summary>完整导入：出厂参数 + 回零速度模式 + 每轴扩展参数（EL/EMG/Alm/Inp/SCurve）。</summary>
        public static LeadshineImportResult ImportBundle(string iniPath, double pulsePerMm = 100.0)
        {
            if (!File.Exists(iniPath)) throw new FileNotFoundException("参数文件不存在", iniPath);
            if (!(pulsePerMm > 0)) throw new ArgumentOutOfRangeException(nameof(pulsePerMm), "脉冲当量必须大于 0");

            Dictionary<int, Dictionary<string, string>> sections = ParseIni(iniPath);
            var list = new List<MotionControlFactoryParameter>();
            var extras = new List<LeadshineAxisExtra>();

            var axisNos = new List<int>(sections.Keys);
            axisNos.Sort();

            int maxAxis = axisNos.Count == 0 ? 0 : axisNos[axisNos.Count - 1];
            int[] homeVelocityModes = new int[maxAxis + 1];
            for (int i = 0; i < homeVelocityModes.Length; i++) homeVelocityModes[i] = -1;

            foreach (int axis in axisNos)
            {
                Dictionary<string, string> kv = sections[axis];
                var parameter = new MotionControlFactoryParameter
                {
                    AxisNo = axis,
                    PulseRatioParameters = new MotionControlPulseRatioParameters
                    {
                        // PulseRatio 单位 pulse/µm：pulsePerMm[pulse/mm] / 1000
                        PulseRatio = pulsePerMm / 1000.0
                    },
                    PulseOutputMode = GetInt(kv, "PulseMode", 0),
                    PulseInputMode = MapEncoderCountMode(GetInt(kv, "EncoderCountMode", 3)),
                    EncoderType = GetInt(kv, "EncoderCountMode", 0) == 0 ? EncoderType.None : EncoderType.External
                };

                MotionControlAxisHomingParameters homing = parameter.AxisHomingParameters;
                homing.HomingMode = (MotionControlAxisHomingMode)GetInt(kv, "HomeMode", 0);
                homing.HomingDirection = GetInt(kv, "HomeDir", 0);
                homing.HomingInitialSpeed = GetDouble(kv, "StartSpeed", 0) / pulsePerMm;
                homing.HomingMinimumSpeed = homing.HomingInitialSpeed;
                homing.HomingMaximumSpeed = GetDouble(kv, "Speed", 0) / pulsePerMm;
                homing.HomingAccelerationTime = GetDouble(kv, "TAcc", 0.1);

                if (axis >= 0 && axis < homeVelocityModes.Length)
                {
                    homeVelocityModes[axis] = GetInt(kv, "HomeVelMode", 0);
                }

                parameter.AxisSoftLimit.NegativeLimit = GetDouble(kv, "SlNlimitValue", 0) / pulsePerMm;
                parameter.AxisSoftLimit.PositiveLimit = GetDouble(kv, "SlPlimitValue", 0) / pulsePerMm;

                // 状态逻辑：ini 中 ElHighValid/AlmHighValid/HomeHighValid/InpHighValid 为高电平有效标志
                parameter.AxisStateLogicParameters.StateReverse = GetInt(kv, "ElHighValid", 0) == 0;

                list.Add(parameter);

                extras.Add(new LeadshineAxisExtra
                {
                    AxisNo = axis,
                    PulseOutputMode = GetInt(kv, "PulseMode", 0),
                    EncoderCountMode = GetInt(kv, "EncoderCountMode", 3),
                    HomeHighValid = GetInt(kv, "HomeHighValid", 0),
                    SlValid = GetInt(kv, "SlValid", 0),
                    ElValid = GetInt(kv, "ElValid", 0),
                    ElHighValid = GetInt(kv, "ElHighValid", 0),
                    ElStopMode = GetInt(kv, "ElStopMode", 0),
                    EmgValid = GetInt(kv, "EMGValid", 0),
                    EmgHighValid = GetInt(kv, "EMGHighValid", 0),
                    AlmValid = GetInt(kv, "AlmValid", 0),
                    InpValid = GetInt(kv, "InpValid", 0),
                    SCurveTime = GetDouble(kv, "SCurve", 0)
                });
            }

            return new LeadshineImportResult
            {
                Factory = new MotionControlFactoryParameters
                {
                    ConfigPath = iniPath,
                    Parameters = list.ToArray()
                },
                HomeVelocityModes = homeVelocityModes,
                AxisExtras = extras.ToArray()
            };
        }

        /// <summary>
        /// 把旧 ini 一次性填充成"轴驱动高级参数"列表（用于迁移时给每轴生成 AxisDriverCfgInfo）。
        /// </summary>
        public static LeadshineAxisAdvancedConfig[] ImportAdvancedConfigs(string iniPath, double pulsePerMm = 100.0)
        {
            LeadshineImportResult bundle = ImportBundle(iniPath, pulsePerMm);
            var result = new List<LeadshineAxisAdvancedConfig>();

            foreach (LeadshineAxisExtra extra in bundle.AxisExtras)
            {
                MotionControlFactoryParameter? parameter =
                    bundle.Factory.Parameters?.FirstOrDefault(p => p.AxisNo == extra.AxisNo);
                var advanced = new LeadshineAxisAdvancedConfig
                {
                    AxisNo = extra.AxisNo,
                    HomingModeOverride = parameter != null ? (int)parameter.AxisHomingParameters.HomingMode : -1,
                    HomingVelocityMode = extra.AxisNo < bundle.HomeVelocityModes.Length ? bundle.HomeVelocityModes[extra.AxisNo] : 0,
                    HomeHighValid = extra.HomeHighValid != 0,
                    SoftLimitEnabled = extra.SlValid != 0,
                    SCurveTime = extra.SCurveTime,
                    ElValid = extra.ElValid != 0,
                    ElHighValid = extra.ElHighValid != 0,
                    ElStopMode = extra.ElStopMode,
                    EmgValid = extra.EmgValid != 0,
                    EmgHighValid = extra.EmgHighValid != 0,
                    AlmValid = extra.AlmValid != 0,
                    InpValid = extra.InpValid != 0
                };
                result.Add(advanced);
            }

            return result.ToArray();
        }

        /// <summary>
        /// 把旧 ini 一次性填充成"卡片配置"（供配置面板初始化/导入使用），之后运行期不再依赖 ini。
        /// </summary>
        public static LeadshineMotionCardConfig ImportCardConfig(string iniPath, double pulsePerMm = 100.0,
            LeadshineMotionCardConfig? template = null)
        {
            LeadshineImportResult bundle = ImportBundle(iniPath, pulsePerMm);
            LeadshineMotionCardConfig config = template ?? new LeadshineMotionCardConfig();
            config.Normalize();

            foreach (LeadshineAxisExtra extra in bundle.AxisExtras)
            {
                if (extra.AxisNo < 0 || extra.AxisNo >= config.AxisCount) continue;
                LeadshineAxisConfig axis = config.GetAxis(extra.AxisNo);
                MotionControlFactoryParameter? parameter =
                    bundle.Factory.Parameters?.FirstOrDefault(p => p.AxisNo == extra.AxisNo);

                axis.PulsePerMm = pulsePerMm;
                axis.PulseOutputMode = extra.PulseOutputMode;
                axis.EncoderCountMode = extra.EncoderCountMode;

                if (parameter != null)
                {
                    axis.HomingMode = (int)parameter.AxisHomingParameters.HomingMode;
                    axis.HomingDirection = parameter.AxisHomingParameters.HomingDirection;
                    axis.HomingInitialSpeed = parameter.AxisHomingParameters.HomingInitialSpeed;
                    axis.HomingMaxSpeed = parameter.AxisHomingParameters.HomingMaximumSpeed;
                    axis.HomingAccelerationTime = parameter.AxisHomingParameters.HomingAccelerationTime;
                    axis.SoftLimitNegative = parameter.AxisSoftLimit.NegativeLimit;
                    axis.SoftLimitPositive = parameter.AxisSoftLimit.PositiveLimit;
                }
                axis.HomingVelocityMode = extra.AxisNo < bundle.HomeVelocityModes.Length
                    ? bundle.HomeVelocityModes[extra.AxisNo] : 0;
                axis.HomeHighValid = extra.HomeHighValid != 0;
                axis.SoftLimitEnabled = extra.SlValid != 0;
                axis.ElValid = extra.ElValid != 0;
                axis.ElHighValid = extra.ElHighValid != 0;
                axis.ElStopMode = extra.ElStopMode;
                axis.EmgValid = extra.EmgValid != 0;
                axis.EmgHighValid = extra.EmgHighValid != 0;
                axis.AlmValid = extra.AlmValid != 0;
                axis.InpValid = extra.InpValid != 0;
                axis.SCurveTime = extra.SCurveTime;
            }

            return config;
        }

        private static MotionControlPulseInputMode MapEncoderCountMode(int mode)
        {
            // 0/2/3/4 为 AB 相倍频；1 为脉冲+方向（现场 EncoderCountMode=3）
            // 说明：雷赛 EncoderCountMode 编码与平台枚举不完全一致，默认 PulseDirection，实机再校准
            return mode switch
            {
                0 => MotionControlPulseInputMode.QuadraAB,
                1 => MotionControlPulseInputMode.PulseDirection,
                2 => MotionControlPulseInputMode.DoubleAB,
                3 => MotionControlPulseInputMode.QuadraAB,
                4 => MotionControlPulseInputMode.SingleAB,
                _ => MotionControlPulseInputMode.PulseDirection
            };
        }

        private static Dictionary<int, Dictionary<string, string>> ParseIni(string path)
        {
            var result = new Dictionary<int, Dictionary<string, string>>();
            Dictionary<string, string>? current = null;

            foreach (string rawLine in File.ReadAllLines(path))
            {
                string line = rawLine.Trim();
                if (line.Length == 0 || line.StartsWith("//") || line.StartsWith(";")) continue;

                if (line.StartsWith("[") && line.EndsWith("]"))
                {
                    string section = line.Substring(1, line.Length - 2).Trim();
                    if (section.StartsWith("ParaAxis", StringComparison.OrdinalIgnoreCase)
                        && int.TryParse(section.Substring("ParaAxis".Length), out int axis))
                    {
                        current = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                        result[axis] = current;
                    }
                    else
                    {
                        current = null;
                    }
                    continue;
                }

                if (current == null) continue;
                int eq = line.IndexOf('=');
                if (eq <= 0) continue;
                string key = line.Substring(0, eq).Trim();
                string value = line.Substring(eq + 1).Trim();
                current[key] = value;
            }

            return result;
        }

        private static int GetInt(Dictionary<string, string> kv, string key, int defaultValue)
            => kv.TryGetValue(key, out string? v) && int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out int i) ? i : defaultValue;

        private static double GetDouble(Dictionary<string, string> kv, string key, double defaultValue)
            => kv.TryGetValue(key, out string? v) && double.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out double d) ? d : defaultValue;
    }
}
