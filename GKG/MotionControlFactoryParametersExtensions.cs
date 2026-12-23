namespace GKG
{
    /// <summary>
    /// 运控卡出厂参数扩展方法
    /// <para>出厂参数数组<see cref="MotionControlFactoryParameters.Parameters"/>中的轴号不保证等于数组下标，请使用以下方法按轴号查找。</para>
    /// </summary>
    public static class MotionControlFactoryParametersExtensions
    {
        /// <summary>
        /// 判断出厂参数列表是否包含指定的轴号
        /// </summary>
        /// <param name="parameters">运控卡出厂参数</param>
        /// <param name="axisNo">轴号</param>
        /// <returns>包含该轴号返回true，否则返回false（参数或列表为空同样返回false）</returns>
        public static bool ContainsAxisNo(this MotionControlFactoryParameters? parameters, int axisNo)
        {
            return parameters?.Parameters?.Any(parameter => parameter.AxisNo == axisNo) == true;
        }

        /// <summary>
        /// 按轴号查找出厂参数
        /// </summary>
        /// <param name="parameters">运控卡出厂参数</param>
        /// <param name="axisNo">轴号</param>
        /// <returns>匹配的出厂参数，不存在返回null</returns>
        public static MotionControlFactoryParameter? FindByAxisNo(this MotionControlFactoryParameters? parameters, int axisNo)
        {
            return parameters?.Parameters?.FirstOrDefault(parameter => parameter.AxisNo == axisNo);
        }

        /// <summary>
        /// 按轴号建立索引，便于循环中重复查找
        /// </summary>
        /// <param name="parameters">运控卡出厂参数</param>
        /// <returns>轴号与出厂参数的字典；轴号重复时保留第一条</returns>
        public static Dictionary<int, MotionControlFactoryParameter> ToAxisNoMap(this MotionControlFactoryParameters? parameters)
        {
            if (parameters?.Parameters == null)
            {
                return new Dictionary<int, MotionControlFactoryParameter>();
            }

            return parameters.Parameters
                .GroupBy(parameter => parameter.AxisNo)
                .ToDictionary(group => group.Key, group => group.First());
        }
    }
}
