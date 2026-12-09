using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Live2DCSharpSDK.Framework.Core;

namespace Live2DCSharpSDK.Framework;

/// <summary>
/// Core 进程级日志回调与当前托管上下文之间的固定桥接器.
/// </summary>
internal static class CubismCoreLogBridge
{
    /// <summary>
    /// 注册到 Core 的 NativeAOT 兼容非托管函数指针 (零运行时封送, 零 GC 固定成本).
    /// </summary>
    internal static unsafe delegate* unmanaged[Cdecl]<sbyte*, void> NativeHandler => &RouteNative;

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static unsafe void RouteNative(sbyte* message)
    {
        string text = Marshal.PtrToStringUTF8((nint)message) ?? string.Empty;
        Route(text);
    }

    /// <summary>
    /// 按当前执行上下文路由 Core 日志.
    /// </summary>
    /// <param name="message">Core 输出的消息</param>
    internal static void Route(string message)
    {
        CubismContext.CurrentLogger.LogInformation("{CoreMessage}", message);
    }
}
