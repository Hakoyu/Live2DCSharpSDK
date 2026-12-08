using System.IO;
using System.Windows;
using System.Windows.Threading;
using Live2DCSharpSDK.App;
using Live2DCSharpSDK.Framework;
using Live2DCSharpSDK.OpenGL;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Wpf;

namespace Live2DCSharpSDK.WPF;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    GLWpfControl GLControl;
    private LAppDelegate lapp;

    /// <summary>
    /// 本次运行使用的 Cubism 上下文. 窗口构造时创建, 关闭时由本窗口在完成全部清理后释放.
    /// </summary>
    private CubismContext? _context;
    private readonly ILoggerFactory _loggerFactory;
    private readonly ILogger<MainWindow> _logger;

    /// <summary>
    /// 是否已经输出过窗口/framebuffer 尺寸诊断(只输出一次).
    /// </summary>
    private bool _loggedSize;

    public MainWindow()
    {
        InitializeComponent();
        GLControl = new();
        _loggerFactory = LoggerFactory.Create(builder =>
        {
            builder.SetMinimumLevel(LAppDefine.CubismLoggingLevel).AddDebug();
            if (LogFilePath is not null)
            {
                builder.AddProvider(new FileLoggerProvider(LogFilePath));
            }
        });
        _logger = _loggerFactory.CreateLogger<MainWindow>();

        GLControl.SizeChanged += GLControl_Resized;
        GLControl.Render += GLControl_Render;
        Closed += MainWindow_Closed;
        BorderOpenTK.Child = GLControl;
        //CompositionTarget.Rendering += CompositionTarget_Rendering;

        var cubismAllocator = new LAppAllocator();
        var cubismOption = new CubismOption() { Logger = _logger };
        // 上下文在模型加载前创建并 StartUp, 生命周期由本窗口持有, 关闭清理的最后一步才释放.
        _context = CubismContext.Create(cubismAllocator, cubismOption);
        _context.StartUp();

        var settings = new GLWpfControlSettings
        {
            MajorVersion = 3,
            MinorVersion = 3,
            // 按设备像素渲染: 高 DPI 下 framebuffer 尺寸 = 控件逻辑尺寸 x 缩放率,
            // 与 Avalonia 宿主的 RenderScaling 口径一致, 避免整幅画面被 WPF 放大而发虚.
            UseDeviceDpi = true,
        };
        GLControl.Start(settings);
        lapp = new LAppDelegateOpenGL(new OpenTKWPFApi(GLControl))
        {
            BGColor = new(0, 1, 0, 1),
            // delegate 只使用上下文, 不释放它; 释放由本窗口在关闭清理的最后一步完成.
            Context = _context,
        };
        // 模型路径不硬编码, 由 App 层的 ModelResourceLocator 解析
        // (上游 sample 直接写死 "F:\\live2d\\Resources", 本仓库改为参数化).
        // 找不到时也不抛出异常, 继续以空场景启动.
        if (ModelResourceLocator.TryResolve(null, out string modelDir, out string modelName))
        {
            try
            {
                lapp.Live2dManager.LoadModel(modelDir, modelName);
                Log($"[Live2D App]model loaded: {Path.Combine(modelDir, modelName)}");
            }
            catch (Exception e)
            {
                Log($"[Live2D App]model load failed: {e}");
            }
        }
        else
        {
            Log($"[Live2D App]未找到模型, 以空场景启动: {modelName}");
        }
    }

    /// <summary>
    /// 可选的日志文件路径(环境变量 LIVE2D_LOG_FILE). 设置后每条日志同时追加到该文件.
    /// </summary>
    private static readonly string? LogFilePath = Environment.GetEnvironmentVariable(
        "LIVE2D_LOG_FILE"
    );

    /// <summary>
    /// 输出宿主诊断日志.
    /// </summary>
    /// <param name="message">要输出的字符串</param>
    private void Log(string message)
    {
        _logger.LogInformation("{Message}", message);
    }

    private void GLControl_Render(TimeSpan obj)
    {
        UpdateViewport();

        if (_loggedSize is false && GLControl.FrameBufferWidth > 0)
        {
            _loggedSize = true;
            Log(
                $"[Live2D App]window: logical={GLControl.ActualWidth}x{GLControl.ActualHeight}, framebuffer={GLControl.FrameBufferWidth}x{GLControl.FrameBufferHeight}"
            );
        }

        GL.ClearColor(Color4.Blue);
        GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
        lapp.Run((float)obj.TotalSeconds);
    }

    private void GLControl_Resized(object sender, SizeChangedEventArgs e)
    {
        if (lapp is null)
            return;
        lapp.Resize();
        UpdateViewport();
    }

    /// <summary>
    /// 把 viewport 设为 GLWpfControl 的 framebuffer 实际像素尺寸.
    /// 高 DPI 下它等于控件逻辑尺寸乘以缩放率, 与 LAppDelegate 的窗口尺寸保持同一口径.
    /// </summary>
    private void UpdateViewport()
    {
        int width = GLControl.FrameBufferWidth;
        int height = GLControl.FrameBufferHeight;
        if (width > 0 && height > 0)
        {
            GL.Viewport(0, 0, width, height);
        }
    }

    /// <summary>
    /// 窗口结束时的清理(相当于官方 Samples/OpenGL/.../LAppLive2DManager.cpp:77 的释放路径).
    /// GLWpfControl 没有 deinit 事件, 因此在 Closed 中显式把 context 置为 current 后再释放.
    /// </summary>
    private void MainWindow_Closed(object? sender, EventArgs e)
    {
        try
        {
            var context = GLControl.Context;
            context?.MakeCurrent();

            // 先摘掉事件, 避免释放过程中还有渲染/尺寸回调进来.
            GLWpfControl control = GLControl;
            control.Render -= GLControl_Render;
            control.SizeChanged -= GLControl_Resized;

            // 1) App 侧: 模型(renderer / texture / moc) -> 进程共享 offscreen manager.
            lapp?.Dispose();
            Log($"[Live2D App]models after dispose: {lapp?.Live2dManager?.GetModelNum() ?? 0}");

            CubismOffscreenManager_OpenGLES2.ReleaseInstance();
            Log("[Live2D App]CubismOffscreenManager_OpenGLES2.ReleaseInstance()");

            // 2) 控件侧: 把控件移出可视树, 触发 Unloaded -> GLWpfControlRenderer.ReleaseFramebufferResources(),
            //    它自己的 framebuffer / D3D 互操作 surface 才会被释放(lapp.Dispose + ReleaseInstance 不负责这些).
            //    Unloaded 是异步派发的, 这里驱动 UI 队列等它完成, 此时 GL context 仍为 current.
            BorderOpenTK.Child = null;
            for (int i = 0; i < 100 && GLControl.FrameBufferWidth > 0; i++)
            {
                Dispatcher.Invoke(() => { }, DispatcherPriority.Background);
                Thread.Sleep(5);
            }

            Log(
                $"[Live2D App]GLWpfControl framebuffer released: {GLControl.FrameBufferWidth == 0}"
            );

            context?.MakeNoneCurrent();

            // 3) 最后释放上下文(所有权属于创建它的窗口):
            //    先释放会让框架日志回退到默认记录器, 后续 GL 清理与退出日志会被过滤.
            _context?.Dispose();
            _context = null;
            Log("[Live2D App]CubismContext disposed.");

            // 注: 不调用 GLControl.Dispose(). GLWpfControlRenderer.Dispose 会继续调用
            // DxGlContext.Dispose -> Wgl.DXCloseDeviceNV, 历史上实测引发 AccessViolation(0xC0000005);
            // 上面的 Unloaded 路径只做 ReleaseFramebufferResources, 不碰 D3D 互操作设备,
            // 因此 GL 资源已释放, D3D 侧交给 WPF/OS 的销毁路径.
        }
        catch (Exception ex)
        {
            // 结束路径中即使 context 已失效也不妨碍进程退出.
            Log($"[Live2D App]release on close failed: {ex.GetType().Name}: {ex.Message}");
        }

        _loggerFactory.Dispose();
    }
}
