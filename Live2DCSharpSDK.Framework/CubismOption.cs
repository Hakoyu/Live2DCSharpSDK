using Microsoft.Extensions.Logging;

namespace Live2DCSharpSDK.Framework;

/// <summary>
/// 定义 Cubism 框架配置选项的类
/// </summary>
public class CubismOption
{
    /// <summary>
    /// 当前上下文使用的日志记录器.
    /// </summary>
    public required ILogger Logger;
}
