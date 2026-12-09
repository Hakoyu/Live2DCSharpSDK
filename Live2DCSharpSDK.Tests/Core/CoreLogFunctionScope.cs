using System.Runtime.InteropServices;
using Live2DCSharpSDK.Framework.Core;

namespace Live2DCSharpSDK.Tests.Core;

/// <summary>
/// 保存并恢复 Core 的进程级日志回调 (csmGetLogFunction / csmSetLogFunction).
///
/// <see cref="CubismContext.StartUp"/> 会向 Core 注册固定的上下文路由桥接器.
/// 用例结束前恢复原回调, 避免影响同一进程里随后运行的其它测试. 原本没有注册回调时
/// 回退到静默函数, 让 Core 始终持有安全的托管委托.
/// </summary>
internal sealed class CoreLogFunctionScope : IDisposable
{
    /// <summary>
    /// 作用域结束后要恢复的日志函数.
    /// </summary>
    private readonly unsafe delegate* unmanaged[Cdecl]<sbyte*, void> _restoreFunction;

    /// <summary>
    /// 记录当前的 Core 日志回调.
    /// </summary>
    public unsafe CoreLogFunctionScope()
    {
        _restoreFunction = CubismCore.GetLogFunctionPointer();
    }

    /// <summary>
    /// 恢复进入作用域前的 Core 日志回调.
    /// </summary>
    public unsafe void Dispose()
    {
        CubismCore.SetLogFunctionPointer(_restoreFunction);
    }
}
