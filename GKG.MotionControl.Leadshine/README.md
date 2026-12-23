# GKG.ElectronicControl.Leadshine（雷赛 PCI-3C00 运控卡驱动）

> 一期 P1 骨架（2026-12-02）。方案详见：
> `F:\DSH\WorkSpace\光模块整线\整理输出\设计文档\雷赛DMC3000运控卡驱动方案.md`

## 1. 现状

| 项 | 状态 |
|---|---|
| 插件工程/入口/`[MotionControlDef]` | ✅ 已建，声明 `CategoryBase` |
| 卡片配置面板 | ✅ 仅卡片级：卡号、轴数、本地 IO、CAN 节点、AD |
| 标准运动参数 | ✅ 来自平台"电气管理 → 轴配置"（`MotionControlFactoryParameters`） |
| 厂商扩展参数 | ✅ 来自"电气管理 → 轴配置 → 轴驱动高级参数"（`AxisInformation.AxisDriverCfgInfo`） |
| `ILtdmcApi` + `LtdmcApi`（P/Invoke LTDMC.dll） | ✅ 约 45 个函数 |
| `MockLtdmcApi`（无卡单测） | ✅ |
| 初始化/关闭/版本 | ✅ |
| 轴状态位解析 / 位置读取（指令/目标/编码器） | ✅ |
| 本地 `D_` IO / CAN `C_` IO / AD 读取 | ✅ |
| 单轴：绝对/相对/连续/停止/回零/使能/报警复位/等待停止 | ✅ |
| 2 轴直线插补 | ✅ |
| 回零模式 | ✅ 支持轴驱动高级参数里直填雷赛 mode 0~12（含 12 二次限位回零） |
| 轴运行状态查询（替代 IsBusy） | ✅ 平台 `MotionControlAxisStatus.Running` + `dmc_check_done` |
| 设置编码器位置（替代 Set_EncoderPosition） | ✅ `SetAxisPosCommandParam.PositionType` → `dmc_set_encoder_unit` |
| 旧 IO/AD 地址转换 | ✅ `LeadshineLegacyAddress`（`D_00008`→`RO008`、`C_00206`→`C002I06`、`C_00300`→`A00`） |
| 旧 ini 一次性导入 | ✅ `LeadshineParameterImporter.ImportBundle/ImportCardConfig`（工具类，不参与运行期） |
| 3 轴插补 / 圆弧 / 软限位读写 / DA 输出 | ⏳ 后续阶段 |
| A 类命令（位置比较/锁存/连续插补） | ❌ 本期不做 |

## 2.1 配置分工（已去重）

| 配置位置 | 负责内容 |
|---|---|
| 电气管理 → 轴配置（标准页） | 轴名称、脉冲比/每转脉冲、编码器类型、脉冲输入/输出模式、回零模式/方向/加减速/初速/最小/最大速度/后撤距离、软限位上下限、轴状态逻辑 |
| 电气管理 → 轴配置 → **轴驱动高级参数** | `S 曲线时间`、`伺服使能输出点`、`EL/EMG 使能+极性+停止方式`、`ALM/INP 有效`、`原点高有效`、`软限位使能`、`回零模式覆盖(0~12)`、`回零速度模式` |
| 驱动卡片配置面板 | 卡号、轴数、本地输入/输出点数、CAN 节点数、AD 通道数/所在节点 |

> 驱动运行期**不读取** `Motion3C00_Card0*.ini`。平台初始化时：`SetFactoryParameters(标准参数)` → 每轴 `SetAxisCfgInfo(扩展参数)` → `IniMotionCard(卡片配置)`。

## 2. 目录

```
GKG.ElectronicControl.Leadshine.csproj   net9.0 / x64，输出 F:\Griffins7.1\Bin\Share\MotionControl
LeadshineMotionControlMain.cs            插件入口 [Plugin] + [MotionControlDef]
MotionControlLeadshine.cs                驱动主体
LeadshineMotionCardConfig.cs             卡片配置模型（卡片级）
LeadshineAxisConfig.cs                   旧卡片轴配置模型（兼容/导入用）
LeadshineAxisAdvancedConfig.cs           轴驱动高级参数模型（S曲线/EL/EMG/使能点等）
LeadshineAxisExtra.cs                    旧 ini 扩展参数（导入用）
LeadshineChannelMap.cs                   通道编址（D_ / C_ / A）
LeadshineLegacyAddress.cs                旧地址格式转换（D_/C_/AD）
LeadshineHomingMap.cs                    回零模式映射（平台枚举 → dmc mode）
LeadshineParameterImporter.cs            Motion3C00 ini 一次性导入工具
LeadshineMotionControlIds.cs             卡 GUID / 名称（合并时同步到核心库）
LeadshineMotionControlDesignTime.cs      卡片设计时 + 卡片配置窗口
LeadshineMotionCardConfigWindow.axaml    卡片配置窗口（卡片级）
LeadshineAxisAdvancedDesignTime.cs       轴驱动高级参数设计时（IMotionAxis）
LeadshineAxisAdvancedWindow.axaml        轴驱动高级参数窗口
Native/ILtdmcApi.cs                      原生接口
Native/LtdmcApi.cs                       P/Invoke 实现
Native/MockLtdmcApi.cs                   仿真实现
Native/LtdmcConsts.cs                    状态位/停止模式/脉冲模式常量
```

## 3. 部署

1. 编译产物：`F:\Griffins7.1\Bin\Share\MotionControl\GKG.ElectronicControl.Leadshine.dll`
2. 把 x64 的 `LTDMC.dll` 放到**主程序目录**（或通过 `NativeLibrary.SetDllImportResolver` 指定路径）
3. 安装雷赛板卡驱动（服务）
4. 在平台里新增运控卡，选择 “Leadshine”，配置轴数 12、本地 16/16、CAN 节点 3、AD 2

## 4. 待办（P2~P5）

- [x] 配置去重：平台轴配置 = 标准参数；轴驱动高级参数 = 厂商扩展；卡片面板 = 卡片级
- [x] `AxisInformation.AxisDriverCfgInfo` + 轴驱动高级参数页面接通
- [x] 平台初始化按轴下发 `SetAxisCfgInfo`
- [x] `HomeMode → dmc_set_homemode mode`（0~12 直传；12 = 二次限位回零）
- [x] 硬限位/急停、S 曲线、旧 IO/AD 地址转换
- [x] `IsBusy` 替代：`MotionControlAxisStatus.Running`
- [x] `Set_EncoderPosition` 替代：`SetAxisPosCommandParam.PositionType`
- [ ] 实机验证各轴回零方向/限位接线（重点：12 走限位、2 走原点）
- [ ] 伺服使能输出点按电气图填入"轴驱动高级参数"
- [ ] `HomeReset`：评估结论为**不需要命令**（旧实现仅 `bHomeOk=false`，无人读取）
- [ ] 软限位读写命令、DA 输出
- [ ] 3 轴插补、圆弧
- [ ] 10 轴 + 全 IO 联调验收
