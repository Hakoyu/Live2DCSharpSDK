using Microsoft.Extensions.Logging;

namespace Live2DCSharpSDK.Framework;

/// <summary>
/// Framework 层高频日志的编译期源生成定义, 关闭对应日志级别时零字符串拼接与零装箱分配.
/// </summary>
internal static partial class FrameworkLog
{
    [LoggerMessage(Level = LogLevel.Debug, Message = "[Live2D SDK]load motion: {Name}")]
    public static partial void LoadMotion(ILogger logger, string name);

    [LoggerMessage(
        Level = LogLevel.Information,
        Message = "[Live2D SDK]Cubism Core version: {Major:#0}.{Minor:0}.{Patch:0000} ({VersionNumber})"
    )]
    public static partial void CubismCoreVersion(
        ILogger logger,
        uint major,
        uint minor,
        uint patch,
        uint versionNumber
    );

    [LoggerMessage(
        Level = LogLevel.Information,
        Message = "[Live2D SDK]CubismContext.StartUp() is already done."
    )]
    public static partial void ContextAlreadyStarted(ILogger logger);

    [LoggerMessage(
        Level = LogLevel.Warning,
        Message = "[Live2D SDK]CubismContext.StartUp() failed, need allocator instance."
    )]
    public static partial void ContextMissingAllocator(ILogger logger);

    [LoggerMessage(
        Level = LogLevel.Information,
        Message = "[Live2D SDK]CubismContext.StartUp() is complete."
    )]
    public static partial void ContextStarted(ILogger logger);
}
