using Live2DCSharpSDK.Framework;
using Live2DCSharpSDK.Tests.Context;
using Live2DCSharpSDK.Tests.Logging;

namespace Live2DCSharpSDK.Tests.App;

/// <summary>
/// 在作用域内捕获框架日志, 离开作用域时恢复日志级别与输出函数.
/// 进入作用域时把 CubismContext.Current 置空, 让日志落到 CubismContext.Default,
/// 避免被其它用例残留的当前上下文接收.
/// </summary>
internal sealed class LogCaptureScope : IDisposable
{
    /// <summary>
    /// 进入作用域前的当前上下文.
    /// </summary>
    private readonly CubismContext? _previousCurrent;

    /// <summary>
    /// 进入作用域前的日志级别.
    /// </summary>
    private readonly ILogger _previousLogger;

    /// <summary>
    /// 开始捕获日志.
    /// </summary>
    /// <param name="level">捕获级别下限, 低于该级别的日志被过滤</param>
    public LogCaptureScope(LogLevel level = LogLevel.Warning)
    {
        _previousCurrent = CubismContextCurrentHook.GetCurrent();
        CubismContextCurrentHook.SetCurrent(null);
        _previousLogger = CubismContext.Default.Logger;
        _logger = new TestLogger(level);
        CubismContext.Default.Logger = _logger;
    }

    private readonly TestLogger _logger;

    /// <summary>
    /// 捕获到的格式化日志消息.
    /// </summary>
    public List<string> Messages => _logger.Messages;

    /// <summary>
    /// 恢复日志级别, 输出函数与当前上下文.
    /// </summary>
    public void Dispose()
    {
        CubismContext.Default.Logger = _previousLogger;
        CubismContextCurrentHook.SetCurrent(_previousCurrent);
    }
}
