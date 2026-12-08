using Live2DCSharpSDK.App;
using Live2DCSharpSDK.Framework;
using Live2DCSharpSDK.Framework.Model;
using Live2DCSharpSDK.Framework.Rendering;
using Live2DCSharpSDK.Tests.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Live2DCSharpSDK.Tests.App;

/// <summary>
/// 模型完整初始化前失败时的资源回滚测试.
/// </summary>
[TestClass]
[TestCategory("RequiresCore")]
public sealed class LAppModelFailureCoreTests
{
    /// <summary>
    /// 渲染器创建失败时, 已加载的 Moc/Model 必须回滚.
    /// </summary>
    [TestMethod]
    public void RendererCreationFailureReleasesLoadedModel()
    {
        ModelFixtureEntry fixture = ModelFixtures.Require(ModelFixtures.HaruRelativePath);
        string modelDirectory = Path.GetDirectoryName(fixture.FullPath)
            ?? throw new InvalidOperationException("The model fixture directory is unavailable.");
        string modelSettingPath = Path.Combine(modelDirectory, "Haru.model3.json");
        Assert.IsTrue(File.Exists(modelSettingPath));

        var allocator = new TrackingAllocator();
        using CubismContext context = CoreTestEnvironment.CreateContext(allocator);
        context.StartUp();
        var lapp = new FailingRendererDelegate();

        InvalidOperationException exception = Assert.ThrowsExactly<InvalidOperationException>(() =>
            new LAppModel(lapp, context, modelDirectory, modelSettingPath)
        );

        Assert.AreEqual("Injected renderer creation failure.", exception.Message);
        Assert.AreEqual(0, allocator.LiveBlockCount);
        Assert.AreEqual(0, allocator.DoubleFreeCount);
    }

    private sealed class FailingRendererDelegate : LAppDelegate
    {
        public override void OnUpdatePre() { }

        public override void GetWindowSize(out int width, out int height)
        {
            width = 0;
            height = 0;
        }

        public override CubismRenderer CreateRenderer(CubismModel model)
        {
            throw new InvalidOperationException("Injected renderer creation failure.");
        }

        public override TextureInfo CreateTexture(
            LAppModel model,
            int index,
            int width,
            int height,
            nint data
        )
        {
            throw new InvalidOperationException("Texture creation is not expected.");
        }

        public override bool RunPre() => false;

        public override void RunPost() { }
    }
}
