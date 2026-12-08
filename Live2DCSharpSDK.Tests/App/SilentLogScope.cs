using Live2DCSharpSDK.Framework;

namespace Live2DCSharpSDK.Tests.App;

/// <summary>
/// 在作用域内把框架日志级别固定为 <see cref="LogLevel.Off"/>, 离开作用域时恢复.
/// </summary>
/// <remarks>
/// A 档用例禁止探测或加载 Core. 关闭框架日志可避免默认上下文配置变化时产生额外的
/// 日志副作用, 同时保证纯托管测试不依赖日志回调状态.
/// </remarks>
internal sealed class SilentLogScope : IDisposable
{
    /// <summary>
    /// 进入作用域前的日志级别.
    /// </summary>
    private readonly LogLevel _previousLevel;

    /// <summary>
    /// 关闭日志并记录原级别.
    /// </summary>
    public SilentLogScope()
    {
        _previousLevel = CubismLog.LogLevel;
        CubismLog.LogLevel = LogLevel.Off;
    }

    /// <summary>
    /// 恢复进入作用域前的日志级别.
    /// </summary>
    public void Dispose()
    {
        CubismLog.LogLevel = _previousLevel;
    }
}
