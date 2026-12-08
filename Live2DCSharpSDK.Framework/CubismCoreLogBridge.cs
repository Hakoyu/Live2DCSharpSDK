using Live2DCSharpSDK.Framework.Core;

namespace Live2DCSharpSDK.Framework;

/// <summary>
/// Core 进程级日志回调与当前托管上下文之间的固定桥接器.
/// </summary>
internal static class CubismCoreLogBridge
{
    /// <summary>
    /// 注册到 Core 的稳定委托, 生命周期与进程相同.
    /// </summary>
    internal static readonly LogFunction Handler = Route;

    /// <summary>
    /// 按当前执行上下文路由 Core 日志.
    /// </summary>
    /// <param name="message">Core 输出的消息</param>
    internal static void Route(string message)
    {
        CubismContext context = CubismContext.Current ?? CubismContext.Default;
        context.LogOutput?.Invoke(message);
    }
}
