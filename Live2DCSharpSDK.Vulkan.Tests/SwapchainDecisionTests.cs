using Live2DCSharpSDK.Vulkan;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Silk.NET.Vulkan;

namespace Live2DCSharpSDK.Vulkan.Tests;

/// <summary>
/// 不创建 Vulkan 设备即可验证的交换链状态决策测试.
/// </summary>
[TestClass]
public sealed class SwapchainDecisionTests
{
    /// <summary>
    /// 成功获取图像时允许绘制.
    /// </summary>
    [TestMethod]
    public void SuccessfulAcquireAllowsRendering()
    {
        Assert.AreEqual(
            SwapchainAcquireStatus.Render,
            VulkanManager.GetAcquireStatus(Result.Success)
        );
    }

    /// <summary>
    /// 次优图像仍可绘制, 呈现后再重建.
    /// </summary>
    [TestMethod]
    public void SuboptimalAcquireRendersThenRecreates()
    {
        Assert.AreEqual(
            SwapchainAcquireStatus.RenderAndRecreate,
            VulkanManager.GetAcquireStatus(Result.SuboptimalKhr)
        );
    }

    /// <summary>
    /// 过期交换链不能继续使用旧图像索引.
    /// </summary>
    [TestMethod]
    public void OutOfDateAcquireSkipsThenRecreates()
    {
        Assert.AreEqual(
            SwapchainAcquireStatus.SkipAndRecreate,
            VulkanManager.GetAcquireStatus(Result.ErrorOutOfDateKhr)
        );
    }

    /// <summary>
    /// 瞬时或表面故障不能继续绘制旧图像.
    /// </summary>
    [TestMethod]
    [DataRow(Result.Timeout)]
    [DataRow(Result.ErrorSurfaceLostKhr)]
    [DataRow(Result.ErrorInitializationFailed)]
    public void FailedAcquireSkipsFrame(Result result)
    {
        Assert.AreEqual(SwapchainAcquireStatus.Skip, VulkanManager.GetAcquireStatus(result));
    }

    /// <summary>
    /// 设备支持首选格式时必须优先选择首选值.
    /// </summary>
    [TestMethod]
    public void ChoosesPreferredSurfaceFormat()
    {
        var formats = new[]
        {
            new SurfaceFormatKHR(Format.R8G8B8A8Unorm, ColorSpaceKHR.SpaceSrgbNonlinearKhr),
            new SurfaceFormatKHR(Format.B8G8R8A8Unorm, ColorSpaceKHR.SpaceSrgbNonlinearKhr),
        };

        SurfaceFormatKHR selected = SwapchainManager.ChooseSwapSurfaceFormat(
            formats,
            Format.B8G8R8A8Unorm,
            ColorSpaceKHR.SpaceSrgbNonlinearKhr
        );

        Assert.AreEqual(Format.B8G8R8A8Unorm, selected.Format);
        Assert.AreEqual(ColorSpaceKHR.SpaceSrgbNonlinearKhr, selected.ColorSpace);
    }

    /// <summary>
    /// 首选格式不可用时返回设备的第一种格式.
    /// </summary>
    [TestMethod]
    public void FallsBackToFirstAvailableSurfaceFormat()
    {
        var formats = new[]
        {
            new SurfaceFormatKHR(Format.R8G8B8A8Srgb, ColorSpaceKHR.SpaceSrgbNonlinearKhr),
            new SurfaceFormatKHR(Format.R16G16B16A16Sfloat, ColorSpaceKHR.SpaceSrgbNonlinearKhr),
        };

        SurfaceFormatKHR selected = SwapchainManager.ChooseSwapSurfaceFormat(
            formats,
            Format.B8G8R8A8Unorm,
            ColorSpaceKHR.SpaceSrgbNonlinearKhr
        );

        Assert.AreEqual(formats[0].Format, selected.Format);
        Assert.AreEqual(formats[0].ColorSpace, selected.ColorSpace);
    }
}
