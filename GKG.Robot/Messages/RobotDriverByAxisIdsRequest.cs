using GKG.Robot;
using Griffins;
using Griffins.ImeIOT;
using Griffins.ImeIOT.Generic.DevControlCmd;
using Griffins.PF;
using System;
using System.Collections.Generic;

namespace GKG
{
    /// <summary>
    /// 根据轴ID、IO点位ID列表请求构建 RobotDriver。
    /// </summary>
    public class RobotDriverByAxisIdsRequest : MutualInfoBase
    {
        /// <summary>
        /// 互斥消息种类ID。
        /// </summary>
        public static readonly GriffinsInfoKindID InfoKindID = new GriffinsInfoKindID("{8E9C6B73-6DF6-4E5C-AF90-8A0B7EEA5191}");

        public RobotDriverByAxisIdsRequest()
        {
        }

        public RobotDriverByAxisIdsRequest(List<Guid> axisIds, string devControlCmdExecutorCategoryID, SubMMAlias subMMAlias, List<ITrajectoryCollisionChecker> trajectoryCollisionCheckers)
            : this(axisIds, null, devControlCmdExecutorCategoryID, subMMAlias, trajectoryCollisionCheckers)
        {
        }

        public RobotDriverByAxisIdsRequest(List<Guid> axisIds, List<Guid> ioGuids, string devControlCmdExecutorCategoryID, SubMMAlias subMMAlias, List<ITrajectoryCollisionChecker> trajectoryCollisionCheckers)
        {
            AxisIds = axisIds ?? new List<Guid>();
            IOGuids = ioGuids ?? new List<Guid>();
            DevControlCmdExecutorCategoryID = devControlCmdExecutorCategoryID;
            SubMMAlias = subMMAlias;
            TrajectoryCollisionCheckers = trajectoryCollisionCheckers;
        }

        /// <summary>
        /// 轴ID列表（对应 AxisInformation.AxisGuid）。
        /// </summary>
        public List<Guid> AxisIds { get; set; } = new List<Guid>();

        /// <summary>
        /// IO点位ID列表（对应 IOStateInformation.IOGuid）。
        /// 驱动创建时由电器管理器一并创建并绑定，IO 控制指令直接使用驱动上的实例。
        /// </summary>
        public List<Guid> IOGuids { get; set; } = new List<Guid>();

        /// <summary>
        /// 机械手类型ID
        /// </summary>
        public string DevControlCmdExecutorCategoryID { get; set; } = DevControlCmdExecutorCategoryIDs.CategoryBase;
        /// <summary>
        /// 子机械模组别名
        /// </summary>
        public SubMMAlias SubMMAlias { get; set; }
        /// <summary>
        /// 防呆对象
        /// </summary>
        public List<ITrajectoryCollisionChecker> TrajectoryCollisionCheckers { get; set; }
    }
}
