using Live2DCSharpSDK.Framework.Math;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Live2DCSharpSDK.Tests.Math;

/// <summary>
/// 顶点包围盒 SIMD 辅助函数的回归测试.
/// </summary>
[TestClass]
public sealed class CubismGeometryTests
{
    /// <summary>
    /// 同时覆盖 Vector128 主循环与标量尾部顶点.
    /// </summary>
    [TestMethod]
    public void CalculateBoundsHandlesVectorTailAndAllExtents()
    {
        float[] vertices = [2.0f, 3.0f, -1.0f, 8.0f, 4.0f, -6.0f, 10.0f, 5.0f];

        var bounds = CubismGeometry.CalculateBounds(vertices);

        Assert.IsTrue(bounds.IsValid);
        Assert.AreEqual(-1.0f, bounds.Min.X, 0.0f);
        Assert.AreEqual(-6.0f, bounds.Min.Y, 0.0f);
        Assert.AreEqual(10.0f, bounds.Max.X, 0.0f);
        Assert.AreEqual(8.0f, bounds.Max.Y, 0.0f);
    }

    /// <summary>
    /// 空序列与不成对坐标不得产生有效包围盒.
    /// </summary>
    [TestMethod]
    public void CalculateBoundsRejectsEmptyAndUnpairedVertices()
    {
        Assert.IsFalse(CubismGeometry.CalculateBounds([]).IsValid);
        Assert.IsFalse(CubismGeometry.CalculateBounds([1.0f]).IsValid);
        Assert.IsFalse(CubismGeometry.CalculateBounds([1.0f, 2.0f, 3.0f]).IsValid);
    }
}
