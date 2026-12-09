# Live2DCSharpSDK

[Cubism 5 SDK for Native 5-r.5](https://github.com/Live2D/CubismNativeSamples) 的 C# / .NET 移植。
以官方原生 SDK(`CubismSdkForNative-5-r.5`,Core `06.00.0001`)为基准,在 .NET 上重写框架层,
并提供 OpenGL / Vulkan 两套渲染后端与四个桌面宿主。

## 解决方案结构

| 项目 | 说明 |
| --- | --- |
| `Live2DCSharpSDK.Framework` | 核心框架层: Core P/Invoke、模型、动作、物理、特效、数学、渲染抽象 |
| `Live2DCSharpSDK.App` | 应用层: 模型加载、纹理管理、视图矩阵、触摸输入、资源定位 |
| `Live2DCSharpSDK.OpenGL` | OpenGL / OpenGL ES2 后端: 着色器延迟编译、裁剪遮罩、离屏渲染 |
| `Live2DCSharpSDK.OpenGL.Avalonia` | 宿主: Avalonia 12(`OpenGlControlBase`) |
| `Live2DCSharpSDK.OpenGL.OpenTK` | 宿主: OpenTK 独立窗口 |
| `Live2DCSharpSDK.OpenGL.WPF` | 宿主: WPF(`GLWpfControl`),`net10.0-windows` |
| `Live2DCSharpSDK.Vulkan` | Vulkan 1.3 后端: 动态渲染、488 个预编译 SPIR-V、494 条管线 |
| `Live2DCSharpSDK.Vulkan.Silk` | 宿主: Silk.NET 独立窗口 |

> Vulkan 渲染器仍使用少量进程级静态帧状态. 同一进程同时只能运行一个 Vulkan 宿主;
> 创建第二个宿主会抛出 `InvalidOperationException`. 多实例隔离尚未实现.

## 构建

- 需要 .NET 10 SDK(库与多数宿主为 `net10.0`,WPF 宿主为 `net10.0-windows`)。
- 构建整个解决方案: `dotnet build Live2DCSharpSDK.slnx`
- 运行任一宿主即可出图,例如 `dotnet run --project Live2DCSharpSDK.OpenGL.Avalonia`。

## 原生库

`Live2DCubismCore.dll`(Core `06.00.0001`)位于
`Live2DCSharpSDK.Framework/runtimes/win-x64/native/`,由 `Framework.csproj` 链接并复制到各宿主输出目录根。
当前只随仓库提供 win-x64 二进制,其它平台需自行放置对应原生库。

## 模型定位

`Live2DCSharpSDK.App/ModelResourceLocator.cs` 按下列顺序解析模型,全部基于相对路径:

1. 环境变量 `LIVE2D_MODEL_DIR`;`LIVE2D_MODEL_NAME` 指定模型名(默认 `Haru`);
2. 从 `AppContext.BaseDirectory` 向上最多 5 层查找 SDK 包内的 `CubismSdkForNative-5-r.5/Samples/Resources`;
3. 可执行文件同级的 `Resources` 目录。

都找不到时输出 Warning 并以空场景启动,不抛异常。

## 日志

Framework 使用 `Microsoft.Extensions.Logging` 抽象, 不绑定具体 provider. 创建
`CubismContext` 时通过 `CubismOption.Logger` 注入 `ILogger`; `LogTrace` / `LogDebug` /
`LogInformation` / `LogWarning` / `LogError` 的过滤与输出由宿主 `ILoggerFactory` 决定.
仓库中的 OpenTK / Silk / Avalonia 宿主配置控制台 provider, WPF 配置 Debug provider,
并在设置 `LIVE2D_LOG_FILE` 时同时写入文件.

## 验收模型

冒烟与验收使用的模型: `Haru`、`Mao`、`Ren`(取自官方 [Live2D Cubism SDK](https://www.live2d.com/zh-CHS/sdk/download/native/) `Samples/Resources`)。

## 自动验证

```bash
# A 档与 Vulkan 纯逻辑测试
tools/run-tests.sh a

# B 档: 指向 Cubism 5 SDK Samples/Resources
LIVE2D_TEST_MODELS="<sdk>/Samples/Resources" tools/run-tests.sh core

# 真实窗口冒烟, 必须提供模型目录
LIVE2D_MODEL_DIR="<model-directory>" L2D_SMOKE_FRAMES=30 \
  tools/run-render-smoke.sh opengl

# 打包并从本地 nupkg 消费
tools/verify-pack-consumer.sh
```

GPU 验证依赖桌面会话、图形驱动和 Vulkan Validation Layer. 环境不具备这些条件时,
应记录为"未运行", 不得把它计为通过. Vulkan smoke 会报告 Validation Layer 错误数.

## 许可与反馈

许可见 [LICENSE](LICENSE)。
