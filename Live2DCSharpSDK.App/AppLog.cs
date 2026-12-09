using Microsoft.Extensions.Logging;

namespace Live2DCSharpSDK.App;

/// <summary>
/// App 层高频日志的编译期源生成定义, 关闭对应日志级别时零字符串拼接与零装箱分配.
/// </summary>
internal static partial class AppLog
{
    [LoggerMessage(Level = LogLevel.Debug, Message = "[Live2D App]load model setting: {FileName}")]
    public static partial void LoadModelSetting(ILogger logger, string fileName);

    [LoggerMessage(Level = LogLevel.Debug, Message = "[Live2D App]create model: {Path}")]
    public static partial void CreateModel(ILogger logger, string path);

    [LoggerMessage(Level = LogLevel.Debug, Message = "[Live2D App]start motion: [{Group}_{No}]")]
    public static partial void StartMotion(ILogger logger, string group, int no);

    [LoggerMessage(Level = LogLevel.Debug, Message = "[Live2D App]expression: [{ExpressionId}]")]
    public static partial void SetExpression(ILogger logger, string expressionId);

    [LoggerMessage(
        Level = LogLevel.Debug,
        Message = "[Live2D App]{EventValue} is fired on LAppModel!!"
    )]
    public static partial void MotionEventFired(ILogger logger, string eventValue);

    [LoggerMessage(Level = LogLevel.Warning, Message = "[Live2D App]Can't load motion [{Name}].")]
    public static partial void CannotLoadMotion(ILogger logger, string name);

    [LoggerMessage(
        Level = LogLevel.Debug,
        Message = "[Live2D App]tap point: x:{X:0.00} y:{Y:0.00}"
    )]
    public static partial void TapPoint(ILogger logger, float x, float y);

    [LoggerMessage(Level = LogLevel.Information, Message = "[Live2D App]Motion Finished: {Motion}")]
    public static partial void MotionFinished(ILogger logger, object motion);

    [LoggerMessage(Level = LogLevel.Information, Message = "[Live2D App]Motion Began: {Motion}")]
    public static partial void MotionBegan(ILogger logger, object motion);

    [LoggerMessage(Level = LogLevel.Debug, Message = "[Live2D App]model load: {Name}")]
    public static partial void ModelLoad(ILogger logger, string name);

    [LoggerMessage(
        Level = LogLevel.Debug,
        Message = "[Live2D App]touchesEnded x:{X:#.##} y:{Y:#.##}"
    )]
    public static partial void TouchesEnded(ILogger logger, float x, float y);
}
