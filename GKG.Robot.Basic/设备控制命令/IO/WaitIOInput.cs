using GKG.ElectronicControl;
using Griffins;
using Griffins.ImeIOT;
using Griffins.ImeIOT.Generic;
using Griffins.ImeIOT.Generic.DevControlCmd;
using Griffins.ImeIOT.Generic.ElectronicControl;
using System;
using System.Collections.Generic;
using System.Threading;

namespace GKG.Robot
{
    /// <summary>
    /// IO 输入等待指令实现：等某个输入点位到达指定电平（带超时）。
    /// 等待逻辑收在指令里，调用方不用自己写轮询循环（对应轴指令内部的 WaitAxisStop）。
    /// </summary>
    internal class WaitIOInput : IOControlCmdBase, IDevControlCmd
    {
        public WaitIOInput(Dictionary<Guid, IStateReadWrite> ioInstances) : base(ioInstances)
        {
        }

        string IDevControlCmd.CmdID => DevControlCmdIDs.WaitIOInput;

        MotionControlCategoryID[] IDevControlCmd.NeedMotionControlCategoryIDs => new MotionControlCategoryID[]
        {
            new MotionControlCategoryID(MotionControlCardCategoryContracts.CategoryBase),
            new MotionControlCategoryID(MotionControlCardCategoryContracts.CategoryA),
        };

        bool IDevControlCmd.NeedCheckCollision => false;

        DevControlCmd_Response_Base IDevControlCmd.ExecCmd(DevControlCmd_Param_Base param)
        {
            WaitIOInput_Param waitIOInput_Param = RequireParam<WaitIOInput_Param>(param, DevControlCmdIDs.WaitIOInput);

            IStateReadWrite io = GetIO(waitIOInput_Param.IOGuid);
            int timeoutMs = waitIOInput_Param.TimeoutMs > 0 ? waitIOInput_Param.TimeoutMs : 3000;
            int pollIntervalMs = waitIOInput_Param.PollIntervalMs > 0 ? waitIOInput_Param.PollIntervalMs : 10;

            long deadline = Environment.TickCount64 + timeoutMs;
            bool lastLevel = false;

            while (true)
            {
                lastLevel = io.Read();
                if (lastLevel == waitIOInput_Param.Level)
                {
                    return new WaitIOInput_Response(true, lastLevel);
                }

                // 超时或程序退出时返回"未等到"
                if (Environment.TickCount64 >= deadline || GriffinsApplication.Terminated)
                {
                    return new WaitIOInput_Response(false, lastLevel);
                }

                Thread.Sleep(pollIntervalMs);
            }
        }

        List<List<LogicAxisesConstantValues>> IDevControlCmd.GetInterferenceDetectMotionTrajectory(DevControlCmd_Param_Base param)
        {
            return null!;
        }
    }
}
