namespace Live2DCSharpSDK.Vulkan;

/// <summary>
/// 交换链图像获取后的当前帧处理状态.
/// </summary>
public enum SwapchainAcquireStatus
{
    /// <summary>
    /// 正常渲染.
    /// </summary>
    Render,

    /// <summary>
    /// 当前图像仍可绘制, 但呈现后需要重建交换链.
    /// </summary>
    RenderAndRecreate,

    /// <summary>
    /// 当前帧没有可绘制图像, 需要先重建交换链.
    /// </summary>
    SkipAndRecreate,

    /// <summary>
    /// 当前帧没有可绘制图像.
    /// </summary>
    Skip,
}
