using Live2DCSharpSDK.Framework.Model;
using Live2DCSharpSDK.Framework.Motion;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Live2DCSharpSDK.Tests.Motion;

/// <summary>
/// CubismMotionQueueManager 的动作切换行为测试.
/// </summary>
[TestClass]
public sealed class CubismMotionQueueManagerTests
{
    /// <summary>
    /// 启动新动作时, 队列中的全部旧动作都应进入淡出.
    /// </summary>
    [TestMethod]
    public void StartMotionFadesOutEveryExistingEntry()
    {
        var manager = new CubismMotionQueueManager();
        var first = manager.StartMotion(new TestMotion { FadeOutSeconds = 0.25f });
        var second = manager.StartMotion(new TestMotion { FadeOutSeconds = 0.5f });

        manager.StartMotion(new TestMotion { FadeOutSeconds = 1.0f });

        Assert.IsTrue(first.IsTriggeredFadeOut);
        Assert.AreEqual(0.25f, first.FadeOutSeconds);
        Assert.IsTrue(second.IsTriggeredFadeOut);
        Assert.AreEqual(0.5f, second.FadeOutSeconds);
    }

    private sealed class TestMotion : ACubismMotion
    {
        public override void DoUpdateParameters(
            CubismModel model,
            float userTimeSeconds,
            float weight,
            CubismMotionQueueEntry motionQueueEntry
        ) { }
    }
}
