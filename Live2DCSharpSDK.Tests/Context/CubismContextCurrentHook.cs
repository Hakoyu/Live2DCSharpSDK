using System.Runtime.CompilerServices;
using Live2DCSharpSDK.Framework;

namespace Live2DCSharpSDK.Tests.Context;

/// <summary>
/// 不启动 Core 的 CubismContext.Current 测试钩子.
/// 产品代码只在 StartUp 里设置 Current, 而 A 档不能调用 StartUp (会注册进程级 Core 回调);
/// 这里直接读写 CubismContext 内部保存 Current 的 AsyncLocal, 从而在纯托管环境里验证日志隔离.
/// 调用方必须用 try/finally 把旧值写回.
/// </summary>
internal static class CubismContextCurrentHook
{
    /// <summary>
    /// 读取当前执行上下文里的 CubismContext.Current.
    /// </summary>
    /// <returns>当前上下文, 未设置时为 null</returns>
    public static CubismContext? GetCurrent()
    {
        return GetStorage().Value;
    }

    /// <summary>
    /// 设置当前执行上下文里的 CubismContext.Current.
    /// AsyncLocal 的值只影响当前执行上下文, 不会影响其它线程.
    /// </summary>
    /// <param name="context">要设置的上下文, null 表示没有当前上下文</param>
    public static void SetCurrent(CubismContext? context)
    {
        GetStorage().Value = context;
    }

    [UnsafeAccessor(UnsafeAccessorKind.StaticField, Name = "_current")]
    private static extern ref AsyncLocal<CubismContext?> CurrentStorage(CubismContext @this);

    private static AsyncLocal<CubismContext?> GetStorage() => CurrentStorage(null!);
}
