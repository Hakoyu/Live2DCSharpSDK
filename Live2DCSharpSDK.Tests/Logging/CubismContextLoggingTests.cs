using Live2DCSharpSDK.Framework;
using Live2DCSharpSDK.Framework.Core;
using Live2DCSharpSDK.Tests.Context;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Live2DCSharpSDK.Tests.Logging;

/// <summary>
/// <see cref="CubismContext"/> 的日志路由行为.
/// </summary>
[TestClass]
public sealed class CubismContextLoggingTests
{
    /// <summary>
    /// 有当前上下文时读取与写入记录器都只影响该上下文.
    /// </summary>
    [TestMethod]
    public void Logger_WithCurrent_IsolatedBetweenContexts()
    {
        CubismContext? previous = CubismContextCurrentHook.GetCurrent();
        TestLogger firstLogger = new();
        TestLogger secondLogger = new();
        CubismContext firstContext = CreateContext(firstLogger);
        CubismContext secondContext = CreateContext(secondLogger);
        try
        {
            CubismContextCurrentHook.SetCurrent(firstContext);
            Assert.AreSame(firstLogger, CubismContext.CurrentLogger);

            CubismContextCurrentHook.SetCurrent(secondContext);
            Assert.AreSame(secondLogger, CubismContext.CurrentLogger);

            TestLogger replacementLogger = new();
            firstContext.Logger = replacementLogger;
            Assert.AreSame(replacementLogger, firstContext.Logger);
            Assert.AreSame(secondLogger, secondContext.Logger);
        }
        finally
        {
            CubismContextCurrentHook.SetCurrent(previous);
            firstContext.Dispose();
            secondContext.Dispose();
        }
    }

    /// <summary>
    /// 日志过滤与输出只作用于当前上下文, 另一个上下文收不到消息.
    /// </summary>
    [TestMethod]
    public void LogOutput_WithCurrent_DoesNotCrossTalk()
    {
        CubismContext? previous = CubismContextCurrentHook.GetCurrent();
        TestLogger firstLogger = new(LogLevel.Warning);
        TestLogger secondLogger = new(LogLevel.Debug);
        CubismContext firstContext = CreateContext(firstLogger);
        CubismContext secondContext = CreateContext(secondLogger);
        try
        {
            CubismContextCurrentHook.SetCurrent(firstContext);

            CubismContext.CurrentLogger.LogInformation("filtered-{Value}", 1);
            CubismContext.CurrentLogger.LogWarning("warn-{Value}", 1);

            CollectionAssert.AreEqual(new[] { "warn-1" }, firstLogger.Messages);
            Assert.AreEqual(0, secondLogger.Messages.Count);

            CubismContextCurrentHook.SetCurrent(secondContext);

            CubismContext.CurrentLogger.LogInformation("info-{Value}", 2);
            CubismContext.CurrentLogger.LogDebug("debug-{Value}", 3);
            CubismContext.CurrentLogger.LogTrace("trace-{Value}", 4);

            CollectionAssert.AreEqual(new[] { "info-2", "debug-3" }, secondLogger.Messages);
            CollectionAssert.AreEqual(new[] { "warn-1" }, firstLogger.Messages);
        }
        finally
        {
            CubismContextCurrentHook.SetCurrent(previous);
            firstContext.Dispose();
            secondContext.Dispose();
        }
    }

    /// <summary>
    /// 没有当前上下文时日志使用默认上下文记录器.
    /// </summary>
    [TestMethod]
    public void NoCurrent_LoggerFallsBackToDefault()
    {
        CubismContext? previous = CubismContextCurrentHook.GetCurrent();
        ILogger previousLogger = CubismContext.Default.Logger;
        TestLogger logger = new();
        try
        {
            CubismContextCurrentHook.SetCurrent(null);
            CubismContext.Default.Logger = logger;

            Assert.AreSame(logger, CubismContext.CurrentLogger);

            CubismContext.CurrentLogger.LogInformation("default-{Value}", 7);

            CollectionAssert.AreEqual(new[] { "default-7" }, logger.Messages);
        }
        finally
        {
            CubismContext.Default.Logger = previousLogger;
            CubismContextCurrentHook.SetCurrent(previous);
        }
    }

    /// <summary>
    /// Core 的固定桥接器必须把消息发送给当前上下文.
    /// </summary>
    [TestMethod]
    public void CoreBridge_RoutesToCurrentContext()
    {
        CubismContext? previous = CubismContextCurrentHook.GetCurrent();
        TestLogger firstLogger = new();
        TestLogger secondLogger = new();
        CubismContext firstContext = CreateContext(firstLogger);
        CubismContext secondContext = CreateContext(secondLogger);
        try
        {
            CubismContextCurrentHook.SetCurrent(firstContext);
            CubismCoreLogBridge.Route("first-core-message");

            CubismContextCurrentHook.SetCurrent(secondContext);
            CubismCoreLogBridge.Route("second-core-message");

            CollectionAssert.AreEqual(new[] { "first-core-message" }, firstLogger.Messages);
            CollectionAssert.AreEqual(new[] { "second-core-message" }, secondLogger.Messages);
        }
        finally
        {
            CubismContextCurrentHook.SetCurrent(previous);
            firstContext.Dispose();
            secondContext.Dispose();
        }
    }

    /// <summary>
    /// 没有当前上下文时 Core 日志必须回落到默认记录器.
    /// </summary>
    [TestMethod]
    public void CoreBridge_WithoutCurrentUsesDefaultContext()
    {
        CubismContext? previous = CubismContextCurrentHook.GetCurrent();
        ILogger previousLogger = CubismContext.Default.Logger;
        TestLogger logger = new();
        try
        {
            CubismContextCurrentHook.SetCurrent(null);
            CubismContext.Default.Logger = logger;

            CubismCoreLogBridge.Route("fallback-core-message");

            CollectionAssert.AreEqual(new[] { "fallback-core-message" }, logger.Messages);
        }
        finally
        {
            CubismContext.Default.Logger = previousLogger;
            CubismContextCurrentHook.SetCurrent(previous);
        }
    }

    private static CubismContext CreateContext(ILogger logger)
    {
        CubismOption option = new() { Logger = logger };

        return CubismContext.Create(new TestAllocator(), option);
    }
}
