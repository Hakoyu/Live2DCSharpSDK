using Live2DCSharpSDK.Framework.Model;
using Live2DCSharpSDK.Framework.Rendering;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Live2DCSharpSDK.Tests.Rendering;

/// <summary>
/// CubismClippingManager 生命周期回归测试.
/// </summary>
[TestClass]
public sealed class CubismClippingManagerTests
{
    private sealed class TrackingRenderTarget : CubismRenderTarget
    {
        public int DestroyCount { get; private set; }
        private bool _valid = true;

        public override bool IsValid() => _valid;

        public override uint GetBufferWidth() => 256;

        public override uint GetBufferHeight() => 256;

        public override void DestroyRenderTarget()
        {
            DestroyCount++;
            _valid = false;
        }
    }

    private sealed class TestClippingManager : CubismClippingManager
    {
        public override RenderType RenderType => RenderType.OpenGL;

        public void SetCurrentMaskBuffer(CubismRenderTarget renderTarget)
        {
            CurrentMaskBuffer = renderTarget;
        }

        public bool HasCurrentMaskBuffer => CurrentMaskBuffer is not null;

        public override unsafe CubismClippingContext CreateClippingContext(
            CubismClippingManager manager,
            CubismModel model,
            int* clippingDrawableIndices,
            int clipCount
        )
        {
            throw new NotSupportedException();
        }
    }

    /// <summary>
    /// 销毁 ClippingManager 时不应销毁由 Renderer 持有的 CurrentMaskBuffer,
    /// 只应解除引用, 避免重建尺寸相同时丢失遮罩纹理.
    /// </summary>
    [TestMethod]
    public void DisposeDoesNotDestroyRendererOwnedMaskBuffer()
    {
        var maskBuffer = new TrackingRenderTarget();
        var manager = new TestClippingManager();
        manager.SetCurrentMaskBuffer(maskBuffer);

        manager.Dispose();

        Assert.AreEqual(0, maskBuffer.DestroyCount);
        Assert.IsTrue(maskBuffer.IsValid());
        Assert.IsFalse(manager.HasCurrentMaskBuffer);
    }
}
