using Live2DCSharpSDK.Framework;
using Live2DCSharpSDK.Framework.Math;
using Live2DCSharpSDK.Framework.Model;
using Live2DCSharpSDK.Framework.Rendering;
using Live2DCSharpSDK.Framework.Type;

namespace Live2DCSharpSDK.OpenGL;

/// <summary>
/// 生成与销毁 OpenGLES2 用 Shader 程序的类
/// (官方 OpenGL/CubismShader_OpenGLES2.hpp:54-340 / .cpp:48-1121).
///
/// GLSL 不像官方 R5 那样外置为文件, 而是作为 C# 字符串常量内置
/// (不引入 csmLoadFileFunction 机制).
/// [与官方的差异] 官方 R5 在 Initialize 时无条件生成 494 个 GL program
/// (首帧耗时 3~10 秒), 本地改为首次使用时逐个生成的延迟生成
/// (Lazy 与双检锁), 这一点与官方行为不同.
/// </summary>
internal class CubismShader_OpenGLES2(OpenGLApi gl)
{
    public const string CSM_FRAGMENT_SHADER_FP_PRECISION_HIGH = "highp";
    public const string CSM_FRAGMENT_SHADER_FP_PRECISION_MID = "mediump";
    public const string CSM_FRAGMENT_SHADER_FP_PRECISION_LOW = "lowp";

    public const string CSM_FRAGMENT_SHADER_FP_PRECISION = CSM_FRAGMENT_SHADER_FP_PRECISION_HIGH;

    private const string GLES2 = "#version 100\n";
    private const string GLES2C =
        GLES2 + "precision " + CSM_FRAGMENT_SHADER_FP_PRECISION + " float;";
    private const string Normal = "#version 120\n";
    private const string Tegra =
        "#version 100\n"
        + "#extension GL_NV_shader_framebuffer_fetch : enable\n"
        + "precision "
        + CSM_FRAGMENT_SHADER_FP_PRECISION
        + " float;";

    // ===== SetupMask =====
    public const string VertShaderSrcSetupMask_ES2 = GLES2 + VertShaderSrcSetupMask_Base;
    public const string VertShaderSrcSetupMask_Normal = Normal + VertShaderSrcSetupMask_Base;
    private const string VertShaderSrcSetupMask_Base =
        @"attribute vec4 a_position;
attribute vec2 a_texCoord;
varying vec2 v_texCoord;
varying vec4 v_myPos;
uniform mat4 u_clipMatrix;
void main()
{
gl_Position = u_clipMatrix * a_position;
v_myPos = u_clipMatrix * a_position;
v_texCoord = a_texCoord;
v_texCoord.y = 1.0 - v_texCoord.y;
}";

    public const string FragShaderSrcSetupMask_ES2 = GLES2C + FragShaderSrcSetupMask_Base;
    public const string FragShaderSrcSetupMask_Normal = Normal + FragShaderSrcSetupMask_Base;
    private const string FragShaderSrcSetupMask_Base =
        @"varying vec2 v_texCoord;
varying vec4 v_myPos;
uniform sampler2D s_texture0;
uniform vec4 u_channelFlag;
uniform vec4 u_baseColor;
void main()
{
float isInside =
    step(u_baseColor.x, v_myPos.x/v_myPos.w)
* step(u_baseColor.y, v_myPos.y/v_myPos.w)
* step(v_myPos.x/v_myPos.w, u_baseColor.z)
* step(v_myPos.y/v_myPos.w, u_baseColor.w);
gl_FragColor = u_channelFlag * texture2D(s_texture0 , v_texCoord).a * isInside;
}";

    public const string FragShaderSrcSetupMaskTegra = Tegra + FragShaderSrcSetupMask_Base;

    // ===== 顶点 Shader =====
    public const string VertShaderSrc_ES2 = GLES2 + VertShaderSrc_Base;
    public const string VertShaderSrc_Normal = Normal + VertShaderSrc_Base;
    private const string VertShaderSrc_Base =
        @"attribute vec4 a_position;
attribute vec2 a_texCoord;
varying vec2 v_texCoord;
uniform mat4 u_matrix;
void main()
{
gl_Position = u_matrix * a_position;
v_texCoord = a_texCoord;
v_texCoord.y = 1.0 - v_texCoord.y;
}";

    public const string VertShaderSrcMasked_ES2 = GLES2 + VertShaderSrcMasked_Base;
    public const string VertShaderSrcMasked_Normal = Normal + VertShaderSrcMasked_Base;
    private const string VertShaderSrcMasked_Base =
        @"attribute vec4 a_position;
attribute vec2 a_texCoord;
varying vec2 v_texCoord;
varying vec4 v_clipPos;
uniform mat4 u_matrix;
uniform mat4 u_clipMatrix;
void main()
{
gl_Position = u_matrix * a_position;
v_clipPos = u_clipMatrix * a_position;
v_texCoord = a_texCoord;
v_texCoord.y = 1.0 - v_texCoord.y;
}";

    // ===== 片元 Shader (普通/相加/相乘) =====
    public const string FragShaderSrc_ES2 = GLES2C + FragShaderSrc_Base;
    public const string FragShaderSrc_Normal = Normal + FragShaderSrc_Base;
    private const string FragShaderSrc_Base =
        @"varying vec2 v_texCoord;
uniform sampler2D s_texture0;
uniform vec4 u_baseColor;
uniform vec4 u_multiplyColor;
uniform vec4 u_screenColor;
void main()
{
vec4 texColor = texture2D(s_texture0 , v_texCoord);
texColor.rgb = texColor.rgb * u_multiplyColor.rgb;
texColor.rgb = texColor.rgb + u_screenColor.rgb - (texColor.rgb * u_screenColor.rgb);
vec4 color = texColor * u_baseColor;
gl_FragColor = vec4(color.rgb * color.a,  color.a);
}";

    public const string FragShaderSrcTegra = Tegra + FragShaderSrc_Base;

    public const string FragShaderSrcPremultipliedAlpha_ES2 =
        GLES2C + FragShaderSrcPremultipliedAlpha_Base;
    public const string FragShaderSrcPremultipliedAlpha_Normal =
        Normal + FragShaderSrcPremultipliedAlpha_Base;
    public const string FragShaderSrcPremultipliedAlpha_Base =
        @"varying vec2 v_texCoord;
uniform sampler2D s_texture0;
uniform vec4 u_baseColor;
uniform vec4 u_multiplyColor;
uniform vec4 u_screenColor;
void main()
{
vec4 texColor = texture2D(s_texture0 , v_texCoord);
texColor.rgb = texColor.rgb * u_multiplyColor.rgb;
texColor.rgb = (texColor.rgb + u_screenColor.rgb * texColor.a) - (texColor.rgb * u_screenColor.rgb);
gl_FragColor = texColor * u_baseColor;
}";

    public const string FragShaderSrcPremultipliedAlphaTegra =
        Tegra + FragShaderSrcPremultipliedAlpha_Base;

    public const string FragShaderSrcMask_ES2 = GLES2C + FragShaderSrcMask_Base;
    public const string FragShaderSrcMask_Normal = Normal + FragShaderSrcMask_Base;
    private const string FragShaderSrcMask_Base =
        @"varying vec2 v_texCoord;
varying vec4 v_clipPos;
uniform sampler2D s_texture0;
uniform sampler2D s_texture1;
uniform vec4 u_channelFlag;
uniform vec4 u_baseColor;
uniform vec4 u_multiplyColor;
uniform vec4 u_screenColor;
void main()
{
vec4 texColor = texture2D(s_texture0 , v_texCoord);
texColor.rgb = texColor.rgb * u_multiplyColor.rgb;
texColor.rgb = texColor.rgb + u_screenColor.rgb - (texColor.rgb * u_screenColor.rgb);
vec4 col_formask = texColor * u_baseColor;
col_formask.rgb = col_formask.rgb  * col_formask.a ;
vec4 clipMask = (1.0 - texture2D(s_texture1, v_clipPos.xy / v_clipPos.w)) * u_channelFlag;
float maskVal = clipMask.r + clipMask.g + clipMask.b + clipMask.a;
col_formask = col_formask * maskVal;
gl_FragColor = col_formask;
}";

    public const string FragShaderSrcMaskTegra = Tegra + FragShaderSrcMask_Base;

    public const string FragShaderSrcMaskInverted_ES2 = GLES2C + FragShaderSrcMaskInverted_Base;
    public const string FragShaderSrcMaskInverted_Normal = Normal + FragShaderSrcMaskInverted_Base;
    private const string FragShaderSrcMaskInverted_Base =
        @"varying vec2 v_texCoord;
varying vec4 v_clipPos;
uniform sampler2D s_texture0;
uniform sampler2D s_texture1;
uniform vec4 u_channelFlag;
uniform vec4 u_baseColor;
uniform vec4 u_multiplyColor;
uniform vec4 u_screenColor;
void main()
{
vec4 texColor = texture2D(s_texture0 , v_texCoord);
texColor.rgb = texColor.rgb * u_multiplyColor.rgb;
texColor.rgb = texColor.rgb + u_screenColor.rgb - (texColor.rgb * u_screenColor.rgb);
vec4 col_formask = texColor * u_baseColor;
col_formask.rgb = col_formask.rgb  * col_formask.a ;
vec4 clipMask = (1.0 - texture2D(s_texture1, v_clipPos.xy / v_clipPos.w)) * u_channelFlag;
float maskVal = clipMask.r + clipMask.g + clipMask.b + clipMask.a;
col_formask = col_formask * (1.0 - maskVal);
gl_FragColor = col_formask;
}";

    public const string FragShaderSrcMaskInvertedTegra = Tegra + FragShaderSrcMaskInverted_Base;

    public const string FragShaderSrcMaskPremultipliedAlpha_ES2 =
        GLES2C + FragShaderSrcMaskPremultipliedAlpha_Base;
    public const string FragShaderSrcMaskPremultipliedAlpha_Normal =
        Normal + FragShaderSrcMaskPremultipliedAlpha_Base;
    public const string FragShaderSrcMaskPremultipliedAlpha_Base =
        @"varying vec2 v_texCoord;
varying vec4 v_clipPos;
uniform sampler2D s_texture0;
uniform sampler2D s_texture1;
uniform vec4 u_channelFlag;
uniform vec4 u_baseColor;
uniform vec4 u_multiplyColor;
uniform vec4 u_screenColor;
void main()
{
vec4 texColor = texture2D(s_texture0 , v_texCoord);
texColor.rgb = texColor.rgb * u_multiplyColor.rgb;
texColor.rgb = (texColor.rgb + u_screenColor.rgb * texColor.a) - (texColor.rgb * u_screenColor.rgb);
vec4 col_formask = texColor * u_baseColor;
vec4 clipMask = (1.0 - texture2D(s_texture1, v_clipPos.xy / v_clipPos.w)) * u_channelFlag;
float maskVal = clipMask.r + clipMask.g + clipMask.b + clipMask.a;
col_formask = col_formask * maskVal;
gl_FragColor = col_formask;
}";

    public const string FragShaderSrcMaskPremultipliedAlphaTegra =
        Tegra + FragShaderSrcMaskPremultipliedAlpha_Base;

    public const string FragShaderSrcMaskInvertedPremultipliedAlpha_ES2 =
        GLES2C + FragShaderSrcMaskInvertedPremultipliedAlpha_Base;
    public const string FragShaderSrcMaskInvertedPremultipliedAlpha_Normal =
        Normal + FragShaderSrcMaskInvertedPremultipliedAlpha_Base;
    public const string FragShaderSrcMaskInvertedPremultipliedAlpha_Base =
        @"varying vec2 v_texCoord;
varying vec4 v_clipPos;
uniform sampler2D s_texture0;
uniform sampler2D s_texture1;
uniform vec4 u_channelFlag;
uniform vec4 u_baseColor;
uniform vec4 u_multiplyColor;
uniform vec4 u_screenColor;
void main()
{
vec4 texColor = texture2D(s_texture0 , v_texCoord);
texColor.rgb = texColor.rgb * u_multiplyColor.rgb;
texColor.rgb = (texColor.rgb + u_screenColor.rgb * texColor.a) - (texColor.rgb * u_screenColor.rgb);
vec4 col_formask = texColor * u_baseColor;
vec4 clipMask = (1.0 - texture2D(s_texture1, v_clipPos.xy / v_clipPos.w)) * u_channelFlag;
float maskVal = clipMask.r + clipMask.g + clipMask.b + clipMask.a;
col_formask = col_formask * (1.0 - maskVal);
gl_FragColor = col_formask;
}";

    public const string FragShaderSrcMaskInvertedPremultipliedAlphaTegra =
        Tegra + FragShaderSrcMaskInvertedPremultipliedAlpha_Base;

    // ===== R5 追加: Copy =====
    private const string VertShaderSrcCopy_Base =
        @"attribute vec4 a_position;
attribute vec2 a_texCoord;
varying vec2 v_texCoord;
void main()
{
v_texCoord = a_texCoord;
gl_Position = a_position;
}";

    private const string FragShaderSrcCopy_Base =
        @"varying vec2 v_texCoord;
uniform sampler2D s_texture0;
uniform vec4 u_baseColor;
void main()
{
gl_FragColor = texture2D(s_texture0, v_texCoord) * u_baseColor;
}";

    // ===== R5 追加: blend 模式用顶点着色器 =====
    private const string VertShaderSrcBlend_Base =
        @"attribute vec4 a_position;
attribute vec2 a_texCoord;
varying vec2 v_texCoord;
varying vec2 v_blendCoord;
uniform mat4 u_matrix;
void main()
{
gl_Position = u_matrix * a_position;
v_texCoord = a_texCoord;
v_texCoord.y = 1.0 - v_texCoord.y;
vec2 ndcPos = gl_Position.xy / gl_Position.w;
v_blendCoord = ndcPos * 0.5 + 0.5;
}";

    private const string VertShaderSrcMaskedBlend_Base =
        @"attribute vec4 a_position;
attribute vec2 a_texCoord;
varying vec2 v_texCoord;
varying vec2 v_blendCoord;
varying vec4 v_clipPos;
uniform mat4 u_matrix;
uniform mat4 u_clipMatrix;
void main()
{
gl_Position = u_matrix * a_position;
v_clipPos = u_clipMatrix * a_position;
v_texCoord = a_texCoord;
v_texCoord.y = 1.0 - v_texCoord.y;
vec2 ndcPos = gl_Position.xy / gl_Position.w;
v_blendCoord = ndcPos * 0.5 + 0.5;
}";

    // ===== R5 追加: blend 模式用片元着色器 =====
    private const string FragShaderSrcBlend_Base =
        @"varying vec2 v_texCoord;
varying vec2 v_blendCoord;
uniform sampler2D s_texture0;
uniform sampler2D s_blendTexture;
uniform vec4 u_baseColor;
uniform vec4 u_multiplyColor;
uniform vec4 u_screenColor;

vec4 ConvertPremultipliedToStraight(vec4 source);
vec3 ColorBlend(vec3 colorSource, vec3 colorDestination);
vec4 AlphaBlend(vec3 color, vec4 colorSource, vec4 colorDestination);

void main()
{
vec4 texColor = texture2D(s_texture0, v_texCoord);
texColor.rgb = texColor.rgb * u_multiplyColor.rgb;
texColor.rgb = texColor.rgb + u_screenColor.rgb - (texColor.rgb * u_screenColor.rgb);
vec4 colorSource = texColor * u_baseColor;
vec4 colorDestination = ConvertPremultipliedToStraight(texture2D(s_blendTexture, v_blendCoord));
gl_FragColor = AlphaBlend(ColorBlend(colorSource.rgb, colorDestination.rgb), colorSource, colorDestination);
}";

    private const string FragShaderSrcMaskBlend_Base =
        @"varying vec2 v_texCoord;
varying vec2 v_blendCoord;
varying vec4 v_clipPos;
uniform sampler2D s_texture0;
uniform sampler2D s_texture1;
uniform sampler2D s_blendTexture;
uniform vec4 u_channelFlag;
uniform vec4 u_baseColor;
uniform vec4 u_multiplyColor;
uniform vec4 u_screenColor;

vec4 ConvertPremultipliedToStraight(vec4 source);
vec3 ColorBlend(vec3 colorSource, vec3 colorDestination);
vec4 AlphaBlend(vec3 color, vec4 colorSource, vec4 colorDestination);

void main()
{
vec4 texColor = texture2D(s_texture0, v_texCoord);
texColor.rgb = texColor.rgb * u_multiplyColor.rgb;
texColor.rgb = texColor.rgb + u_screenColor.rgb - (texColor.rgb * u_screenColor.rgb);
vec4 col_formask = texColor * u_baseColor;
vec4 clipMask = (1.0 - texture2D(s_texture1, v_clipPos.xy / v_clipPos.w)) * u_channelFlag;
float maskVal = clipMask.r + clipMask.g + clipMask.b + clipMask.a;
vec4 colorSource = vec4(col_formask.rgb, col_formask.a * maskVal);
vec4 colorDestination = ConvertPremultipliedToStraight(texture2D(s_blendTexture, v_blendCoord));
gl_FragColor = AlphaBlend(ColorBlend(colorSource.rgb, colorDestination.rgb), colorSource, colorDestination);
}";

    private const string FragShaderSrcMaskInvertedBlend_Base =
        @"varying vec2 v_texCoord;
varying vec2 v_blendCoord;
varying vec4 v_clipPos;
uniform sampler2D s_texture0;
uniform sampler2D s_texture1;
uniform sampler2D s_blendTexture;
uniform vec4 u_channelFlag;
uniform vec4 u_baseColor;
uniform vec4 u_multiplyColor;
uniform vec4 u_screenColor;

vec4 ConvertPremultipliedToStraight(vec4 source);
vec3 ColorBlend(vec3 colorSource, vec3 colorDestination);
vec4 AlphaBlend(vec3 color, vec4 colorSource, vec4 colorDestination);

void main()
{
vec4 texColor = texture2D(s_texture0, v_texCoord);
texColor.rgb = texColor.rgb * u_multiplyColor.rgb;
texColor.rgb = texColor.rgb + u_screenColor.rgb - (texColor.rgb * u_screenColor.rgb);
vec4 col_formask = texColor * u_baseColor;
vec4 clipMask = (1.0 - texture2D(s_texture1, v_clipPos.xy / v_clipPos.w)) * u_channelFlag;
float maskVal = clipMask.r + clipMask.g + clipMask.b + clipMask.a;
vec4 colorSource = vec4(col_formask.rgb, col_formask.a * (1.0 - maskVal));
vec4 colorDestination = ConvertPremultipliedToStraight(texture2D(s_blendTexture, v_blendCoord));
gl_FragColor = AlphaBlend(ColorBlend(colorSource.rgb, colorDestination.rgb), colorSource, colorDestination);
}";

    private const string FragShaderSrcPremultipliedAlphaBlend_Base =
        @"varying vec2 v_texCoord;
varying vec2 v_blendCoord;
uniform sampler2D s_texture0;
uniform sampler2D s_blendTexture;
uniform vec4 u_baseColor;
uniform vec4 u_multiplyColor;
uniform vec4 u_screenColor;

vec4 ConvertPremultipliedToStraight(vec4 source);
vec3 ColorBlend(vec3 colorSource, vec3 colorDestination);
vec4 AlphaBlend(vec3 color, vec4 colorSource, vec4 colorDestination);

void main()
{
vec4 texColor = texture2D(s_texture0, v_texCoord);
texColor.rgb = texColor.rgb * u_multiplyColor.rgb;
texColor.rgb = (texColor.rgb + u_screenColor.rgb * texColor.a) - (texColor.rgb * u_screenColor.rgb);
vec4 colorSource = ConvertPremultipliedToStraight(texColor * u_baseColor);
vec4 colorDestination = ConvertPremultipliedToStraight(texture2D(s_blendTexture, v_blendCoord));
gl_FragColor = AlphaBlend(ColorBlend(colorSource.rgb, colorDestination.rgb), colorSource, colorDestination);
}";

    private const string FragShaderSrcMaskPremultipliedAlphaBlend_Base =
        @"varying vec2 v_texCoord;
varying vec2 v_blendCoord;
varying vec4 v_clipPos;
uniform sampler2D s_texture0;
uniform sampler2D s_texture1;
uniform sampler2D s_blendTexture;
uniform vec4 u_channelFlag;
uniform vec4 u_baseColor;
uniform vec4 u_multiplyColor;
uniform vec4 u_screenColor;

vec4 ConvertPremultipliedToStraight(vec4 source);
vec3 ColorBlend(vec3 colorSource, vec3 colorDestination);
vec4 AlphaBlend(vec3 color, vec4 colorSource, vec4 colorDestination);

void main()
{
vec4 texColor = texture2D(s_texture0, v_texCoord);
texColor.rgb = texColor.rgb * u_multiplyColor.rgb;
texColor.rgb = (texColor.rgb + u_screenColor.rgb * texColor.a) - (texColor.rgb * u_screenColor.rgb);
vec4 col_formask = ConvertPremultipliedToStraight(texColor * u_baseColor);
vec4 clipMask = (1.0 - texture2D(s_texture1, v_clipPos.xy / v_clipPos.w)) * u_channelFlag;
float maskVal = clipMask.r + clipMask.g + clipMask.b + clipMask.a;
vec4 colorSource = vec4(col_formask.rgb, col_formask.a * maskVal);
vec4 colorDestination = ConvertPremultipliedToStraight(texture2D(s_blendTexture, v_blendCoord));
gl_FragColor = AlphaBlend(ColorBlend(colorSource.rgb, colorDestination.rgb), colorSource, colorDestination);
}";

    private const string FragShaderSrcMaskInvertedPremultipliedAlphaBlend_Base =
        @"varying vec2 v_texCoord;
varying vec2 v_blendCoord;
varying vec4 v_clipPos;
uniform sampler2D s_texture0;
uniform sampler2D s_texture1;
uniform sampler2D s_blendTexture;
uniform vec4 u_channelFlag;
uniform vec4 u_baseColor;
uniform vec4 u_multiplyColor;
uniform vec4 u_screenColor;

vec4 ConvertPremultipliedToStraight(vec4 source);
vec3 ColorBlend(vec3 colorSource, vec3 colorDestination);
vec4 AlphaBlend(vec3 color, vec4 colorSource, vec4 colorDestination);

void main()
{
vec4 texColor = texture2D(s_texture0, v_texCoord);
texColor.rgb = texColor.rgb * u_multiplyColor.rgb;
texColor.rgb = (texColor.rgb + u_screenColor.rgb * texColor.a) - (texColor.rgb * u_screenColor.rgb);
vec4 col_formask = ConvertPremultipliedToStraight(texColor * u_baseColor);
vec4 clipMask = (1.0 - texture2D(s_texture1, v_clipPos.xy / v_clipPos.w)) * u_channelFlag;
float maskVal = clipMask.r + clipMask.g + clipMask.b + clipMask.a;
vec4 colorSource = vec4(col_formask.rgb, col_formask.a * (1.0 - maskVal));
vec4 colorDestination = ConvertPremultipliedToStraight(texture2D(s_blendTexture, v_blendCoord));
gl_FragColor = AlphaBlend(ColorBlend(colorSource.rgb, colorDestination.rgb), colorSource, colorDestination);
}";

    // ===== R5 追加: 颜色混合 / Alpha 混合的公共片段 =====
    // 官方 .cpp:961-1004 会将 "#define CSM_COLOR_BLEND_MODE n" + ColorBlendShaderPath 的内容,
    // 以及 "#define CSM_ALPHA_BLEND_MODE n" + AlphaBlendShaderPath 的内容连接到片元源码末尾.
    // 本地也采用相同的拼接方式.
    private const string FragShaderSrcColorBlendSnippet =
        @"vec4 ConvertPremultipliedToStraight(vec4 source)
{
    if (abs(source.a) < 0.00001)
    {
        source.rgb = vec3(0.0, 0.0, 0.0);
    }
    else
    {
        source.rgb /= source.a;
    }

    return source;
}

#if !defined CSM_COLOR_BLEND_MODE
#error not define symbol: CSM_COLOR_BLEND_MODE.

#elif CSM_COLOR_BLEND_MODE == 0 // NORMAL
vec3 ColorBlend(vec3 colorSource, vec3 colorDestination)
{
    return colorSource;
}

#elif CSM_COLOR_BLEND_MODE == 1 // ADD
vec3 ColorBlend(vec3 colorSource, vec3 colorDestination)
{
    return min(colorSource + colorDestination, 1.0);
}

#elif CSM_COLOR_BLEND_MODE == 2 // ADD(GLOW)
vec3 ColorBlend(vec3 colorSource, vec3 colorDestination)
{
    return colorSource + colorDestination;
}

#elif CSM_COLOR_BLEND_MODE == 3 // DARKEN
vec3 ColorBlend(vec3 colorSource, vec3 colorDestination)
{
    return min(colorSource, colorDestination);
}

#elif CSM_COLOR_BLEND_MODE == 4 // MULTIPLY
vec3 ColorBlend(vec3 colorSource, vec3 colorDestination)
{
    return colorSource * colorDestination;
}

#elif CSM_COLOR_BLEND_MODE == 5 // COLOR BURN
float ColorBurn(float colorSource, float colorDestination)
{
    if (abs(colorDestination - 1.0) < 0.000001)
    {
        return 1.0;
    }
    else if (abs(colorSource) < 0.000001)
    {
        return 0.0;
    }

    return 1.0 - min(1.0, (1.0 - colorDestination) / colorSource);
}

vec3 ColorBlend(vec3 colorSource, vec3 colorDestination)
{
    return vec3(
        ColorBurn(colorSource.r, colorDestination.r),
        ColorBurn(colorSource.g, colorDestination.g),
        ColorBurn(colorSource.b, colorDestination.b)
    );
}

#elif CSM_COLOR_BLEND_MODE == 6 // LINEAR BURN
vec3 ColorBlend(vec3 colorSource, vec3 colorDestination)
{
    return max(vec3(0.0), colorSource + colorDestination - 1.0);
}

#elif CSM_COLOR_BLEND_MODE == 7 // LIGHTEN
vec3 ColorBlend(vec3 colorSource, vec3 colorDestination)
{
    return max(colorSource, colorDestination);
}

#elif CSM_COLOR_BLEND_MODE == 8 // SCREEN
vec3 ColorBlend(vec3 colorSource, vec3 colorDestination)
{
    return colorSource + colorDestination - colorSource * colorDestination;
}

#elif CSM_COLOR_BLEND_MODE == 9 // COLOR DODGE
float ColorDodge(float colorSource, float colorDestination)
{
    if (colorDestination <= 0.0)
    {
        return 0.0;
    }
    else if (colorSource == 1.0)
    {
        return 1.0;
    }

    return min(1.0, colorDestination / (1.0 - colorSource));
}

vec3 ColorBlend(vec3 colorSource, vec3 colorDestination)
{
    return vec3(
        ColorDodge(colorSource.r, colorDestination.r),
        ColorDodge(colorSource.g, colorDestination.g),
        ColorDodge(colorSource.b, colorDestination.b)
    );
}

#elif CSM_COLOR_BLEND_MODE == 10 // OVERLAY
float Overlay(float colorSource, float colorDestination)
{
    float mul = 2.0 * colorSource * colorDestination;
    float scr = 1.0 - 2.0 * (1.0 - colorSource) * (1.0 - colorDestination) ;
    return colorDestination < 0.5 ? mul : scr ;
}

vec3 ColorBlend(vec3 colorSource, vec3 colorDestination)
{
    return vec3(
        Overlay(colorSource.r, colorDestination.r),
        Overlay(colorSource.g, colorDestination.g),
        Overlay(colorSource.b, colorDestination.b)
    );
}

#elif CSM_COLOR_BLEND_MODE == 11 // SOFT LIGHT
float SoftLight(float colorSource, float colorDestination)
{
    float val1 = colorDestination - (1.0 - 2.0 * colorSource) * colorDestination * (1.0 - colorDestination);
    float val2 = colorDestination + (2.0 * colorSource - 1.0) * colorDestination * ((16.0 * colorDestination - 12.0) * colorDestination + 3.0);
    float val3 = colorDestination + (2.0 * colorSource - 1.0) * (sqrt(colorDestination) - colorDestination);

    if (colorSource <= 0.5)
    {
        return val1;
    }
    else if (colorDestination <= 0.25)
    {
        return val2;
    }

    return val3;
}

vec3 ColorBlend(vec3 colorSource, vec3 colorDestination)
{
    return vec3(
        SoftLight(colorSource.r, colorDestination.r),
        SoftLight(colorSource.g, colorDestination.g),
        SoftLight(colorSource.b, colorDestination.b)
    );
}

#elif CSM_COLOR_BLEND_MODE == 12 // HARD LIGHT
float HardLight(float colorSource, float colorDestination)
{
    float mul = 2.0 * colorSource * colorDestination;
    float scr = 1.0 - 2.0 * (1.0 - colorSource) * (1.0 - colorDestination);

    if (colorSource < 0.5)
    {
        return mul;
    }

    return scr;
}

vec3 ColorBlend(vec3 colorSource, vec3 colorDestination)
{
    return vec3(
        HardLight(colorSource.r, colorDestination.r),
        HardLight(colorSource.g, colorDestination.g),
        HardLight(colorSource.b, colorDestination.b)
    );
}

#elif CSM_COLOR_BLEND_MODE == 13 // LINEAR LIGHT
float LinearLight(float colorSource, float colorDestination)
{
    float burn = max(0.0, 2.0 * colorSource + colorDestination - 1.0);
    float dodge = min(1.0, 2.0 * (colorSource - 0.5) + colorDestination);

    if (colorSource < 0.5)
    {
        return burn;
    }

    return dodge;
}

vec3 ColorBlend(vec3 colorSource, vec3 colorDestination)
{
    return vec3(
        LinearLight(colorSource.r, colorDestination.r),
        LinearLight(colorSource.g, colorDestination.g),
        LinearLight(colorSource.b, colorDestination.b)
    );
}

#elif CSM_COLOR_BLEND_MODE == 14 || CSM_COLOR_BLEND_MODE == 15
const float rCoeff = 0.30;
const float gCoeff = 0.59;
const float bCoeff = 0.11;

float GetMax(vec3 rgbC)
{
    return max(rgbC.r, max(rgbC.g, rgbC.b));
}

float GetMin(vec3 rgbC)
{
    return min(rgbC.r, min(rgbC.g, rgbC.b));
}

float GetRange(vec3 rgbC)
{
    return max(rgbC.r, max(rgbC.g, rgbC.b)) - min(rgbC.r, min(rgbC.g, rgbC.b));
}

float Saturation(vec3 rgbC)
{
    return GetRange(rgbC);
}

float Luma(vec3 rgbC)
{
    return rCoeff * rgbC.r + gCoeff * rgbC.g + bCoeff * rgbC.b;
}

vec3 ClipColor(vec3 rgbC)
{
    float   luma = Luma(rgbC);
    float   maxv = GetMax(rgbC);
    float   minv = GetMin(rgbC);
    vec3    outputColor = rgbC;

    outputColor = minv < 0.0 ? luma + (outputColor - luma) * luma / (luma - minv) : outputColor;
    outputColor = maxv > 1.0 ? luma + (outputColor - luma) * (1.0 - luma) / (maxv - luma) : outputColor;

    return outputColor;
}

vec3 SetLuma(vec3 rgbC, float luma)
{
    return ClipColor(rgbC + (luma - Luma(rgbC)));
}

vec3 SetSaturation(vec3 rgbC, float saturation)
{
    float maxv = GetMax(rgbC);
    float minv = GetMin(rgbC);
    float medv = rgbC.r + rgbC.g + rgbC.b - maxv - minv;
    float outputMax, outputMed, outputMin;

    outputMax = minv < maxv ? saturation : 0.0;
    outputMed = minv < maxv ? (medv - minv) * saturation / (maxv - minv) : 0.0;
    outputMin = 0.0;

    if(rgbC.r == maxv)
    {
        return rgbC.b < rgbC.g ? vec3(outputMax, outputMed, outputMin) : vec3(outputMax, outputMin, outputMed);
    }
    else if(rgbC.g == maxv)
    {
        return rgbC.r < rgbC.b ? vec3(outputMin, outputMax, outputMed) : vec3(outputMed, outputMax, outputMin);
    }
    else // if(rgbC.b == maxv)
    {
        return rgbC.g < rgbC.r ? vec3(outputMed, outputMin, outputMax) : vec3(outputMin, outputMed, outputMax);
    }
}

#if CSM_COLOR_BLEND_MODE == 14 // HUE
vec3 ColorBlend(vec3 colorSource, vec3 colorDestination)
{
    return SetLuma(SetSaturation(colorSource, Saturation(colorDestination)), Luma(colorDestination));
}

#elif CSM_COLOR_BLEND_MODE == 15 // COLOR
vec3 ColorBlend(vec3 colorSource, vec3 colorDestination)
{
    return SetLuma(colorSource, Luma(colorDestination)) ;
}

#endif

#else
#error not supported blend function.

#endif";

    private const string FragShaderSrcAlphaBlendSnippet =
        @"#if !defined CSM_ALPHA_BLEND_MODE
#error not define symbol: CSM_ALPHA_BLEND_MODE.

#else
vec4 OverlapRgba(vec3 color, vec3 colorSource, vec3 colorDestination, vec3 parameter)
{
    vec3 rgb = color * parameter.x + colorSource * parameter.y + colorDestination * parameter.z;
    float alpha = parameter.x + parameter.y + parameter.z;
    return vec4(rgb, alpha);
}

#if CSM_ALPHA_BLEND_MODE == 0 // OVER
vec4 AlphaBlend(vec3 color, vec4 colorSource, vec4 colorDestination)
{
    vec3 parameter = vec3(colorSource.a * colorDestination.a, colorSource.a * (1.0 - colorDestination.a), colorDestination.a * (1.0 - colorSource.a));
    return OverlapRgba(color, colorSource.rgb, colorDestination.rgb, parameter);
}

#elif CSM_ALPHA_BLEND_MODE == 1 // ATOP
vec4 AlphaBlend(vec3 color, vec4 colorSource, vec4 colorDestination)
{
    vec3 parameter = vec3(colorSource.a * colorDestination.a, 0, colorDestination.a * (1.0 - colorSource.a));
    return OverlapRgba(color, colorSource.rgb, colorDestination.rgb, parameter);
}

#elif CSM_ALPHA_BLEND_MODE == 2 // OUT
vec4 AlphaBlend(vec3 color, vec4 colorSource, vec4 colorDestination)
{
    vec3 parameter = vec3(0.0, 0.0, colorDestination.a * (1.0 - colorSource.a));
    return OverlapRgba(color, colorSource.rgb, colorDestination.rgb, parameter);
}

#elif CSM_ALPHA_BLEND_MODE == 3 // CONJOINT OVER
vec4 AlphaBlend(vec3 color, vec4 colorSource, vec4 colorDestination)
{
    vec3 parameter = vec3(min(colorSource.a, colorDestination.a), max(colorSource.a - colorDestination.a, 0.0), max(colorDestination.a - colorSource.a, 0.0));
    return OverlapRgba(color, colorSource.rgb, colorDestination.rgb, parameter);
}

#elif CSM_ALPHA_BLEND_MODE == 4 // DISJOINT OVER
vec4 AlphaBlend(vec3 color, vec4 colorSource, vec4 colorDestination)
{
    vec3 parameter = vec3(max(colorSource.a + colorDestination.a - 1.0, 0.0), min(colorSource.a, 1.0 - colorDestination.a), min(colorDestination.a, 1.0 - colorSource.a));
    return OverlapRgba(color, colorSource.rgb, colorDestination.rgb, parameter);
}

#else
#error not supported blend function

#endif
#endif";

    /// <summary>
    /// 遮罩种类(官方 CubismShader_OpenGLES2.hpp:128-136).
    /// 该 enum 的值直接作为 Shader 变种的 offset (0..5).
    /// </summary>
    private enum MaskType
    {
        /// <summary>
        /// 无 Mask
        /// </summary>
        None,

        /// <summary>
        /// Clipping
        /// </summary>
        Masked,

        /// <summary>
        /// Clipping, 反相
        /// </summary>
        MaskedInverted,

        /// <summary>
        /// 预乘 Alpha 对应
        /// </summary>
        PremultipliedAlpha,

        /// <summary>
        /// Clipping, 预乘 Alpha 对应
        /// </summary>
        MaskedPremultipliedAlpha,

        /// <summary>
        /// Clipping, 反相, 预乘 Alpha 对应
        /// </summary>
        MaskedInvertedPremultipliedAlpha,
    }

    /// <summary>
    /// 官方的 ColorBlendMode (官方 .hpp:138-158). None=-1, 0..15, Count=16.
    /// * 与 Core 的 csmColorBlendType_* 编号不同 (没有 AddCompatible/MultiplyCompatible).
    /// </summary>
    private enum ColorBlendMode
    {
        None = -1,
        Normal = 0,
        Add,
        AddGlow,
        Darken,
        Multiply,
        ColorBurn,
        LinearBurn,
        Lighten,
        Screen,
        ColorDodge,
        Overlay,
        SoftLight,
        HardLight,
        LinearLight,
        Hue,
        Color,
        Count,
    }

    /// <summary>
    /// 官方的 AlphaBlendMode (官方 .hpp:160-169). None=-1, 0..4, Count=5.
    /// </summary>
    private enum AlphaBlendMode
    {
        None = -1,
        Over,
        Atop,
        Out,
        ConjointOver,
        DisjointOver,
        Count,
    }

    /// <summary>
    /// Tegra 对应. 以扩展方式绘制
    /// </summary>
    internal bool _extMode;

    /// <summary>
    /// 扩展方式的 PA 设置用变量
    /// </summary>
    internal bool _extPAMode;

    /// <summary>
    /// 保存已加载 Shader 程序的变量
    /// </summary>
    private readonly List<CubismShaderSet> _shaderSets = [];

    /// <summary>
    /// 单位矩阵 (坐标变换用. 初始化后只读, 避免每次离屏绘制都分配).
    /// </summary>
    private static readonly CubismMatrix44 _identityMatrix = CreateIdentityMatrix();

    /// <summary>
    /// 各着色器的已生成标志(用于延迟生成).
    /// </summary>
    private readonly bool[] _compiled = new bool[ShaderNames.ShaderCount];

    /// <summary>
    /// 着色器生成的锁(双检锁).
    /// </summary>
    private readonly object _generationLock = new();

    /// <summary>
    /// 创建单位矩阵 (供 _identityMatrix 初始化使用).
    /// </summary>
    /// <returns>已加载单位矩阵的实例</returns>
    private static CubismMatrix44 CreateIdentityMatrix()
    {
        CubismMatrix44 matrix = new();
        matrix.LoadIdentity();
        return matrix;
    }

    /// <summary>
    /// 确保 Shader 集合数组 (官方 GenerateShaders 的数组确保部分).
    /// [与官方的差异] 实际的 GL program 生成延迟到 GetShaderSet() 首次引用时.
    /// 官方 R5 在 Initialize 时无条件下生成全部 494 个 (CubismShader_OpenGLES2.cpp:324-542).
    /// </summary>
    internal void EnsureGenerated()
    {
        if (_shaderSets.Count == ShaderNames.ShaderCount)
        {
            return;
        }

        lock (_generationLock)
        {
            if (_shaderSets.Count == ShaderNames.ShaderCount)
            {
                return;
            }

            for (int i = _shaderSets.Count; i < ShaderNames.ShaderCount; i++)
            {
                _shaderSets.Add(new CubismShaderSet());
            }
        }
    }

    /// <summary>
    /// 获取指定的着色器, 首次引用时才编译(双检锁).
    /// </summary>
    /// <param name="index">ShaderNames 的下标</param>
    internal CubismShaderSet GetShaderSet(int index)
    {
        EnsureGenerated();

        if (_compiled[index])
        {
            return _shaderSets[index];
        }

        lock (_generationLock)
        {
            if (!_compiled[index])
            {
                CompileShaderSet(index);
            }
        }

        return _shaderSets[index];
    }

    /// <summary>
    /// 编译一个 Shader 集合.
    /// 由下标反算 "Shader 种类, 掩码变种, 混合组合" (与官方的生成循环等价).
    /// </summary>
    private void CompileShaderSet(int index)
    {
        string vertShaderSrc;
        string fragShaderSrc;
        MaskType maskType = MaskType.None;
        bool isBlendMode = false;

        if (index == ShaderNames.Copy)
        {
            vertShaderSrc = (gl.IsES2 ? GLES2 : Normal) + VertShaderSrcCopy_Base;
            fragShaderSrc = (gl.IsES2 ? GLES2C : Normal) + FragShaderSrcCopy_Base;
        }
        else if (index == ShaderNames.SetupMask)
        {
            vertShaderSrc = gl.IsES2 ? VertShaderSrcSetupMask_ES2 : VertShaderSrcSetupMask_Normal;
            fragShaderSrc = gl.IsES2
                ? (_extMode ? FragShaderSrcSetupMaskTegra : FragShaderSrcSetupMask_ES2)
                : FragShaderSrcSetupMask_Normal;
        }
        else
        {
            int group = (index - 2) / ShaderNames.VariantCount;
            int variant = (index - 2) % ShaderNames.VariantCount;
            maskType = (MaskType)variant;

            // 相加, 相乘与普通使用相同的 Shader (官方 .cpp:400-414)
            if (group is 1 or 2)
            {
                int normalIndex = ShaderNames.Normal + variant;
                GetShaderSet(normalIndex);
                CopyShaderSet(_shaderSets[index], _shaderSets[normalIndex]);
                _compiled[index] = true;
                return;
            }

            if (group <= 6)
            {
                // 5.2 以前的 Shader (Normal 以及 Normal 的 Over 以外)
                isBlendMode = group >= 3;
                if (!isBlendMode)
                {
                    vertShaderSrc = VariantVertexSource(variant);
                    fragShaderSrc = VariantFragmentSource(variant);
                }
                else
                {
                    vertShaderSrc = (gl.IsES2 ? GLES2 : Normal) + VariantBlendVertexBase(variant);
                    fragShaderSrc = ComposeBlendFragment(
                        VariantBlendFragmentBase(variant),
                        (int)ColorBlendMode.Normal,
                        group - 2
                    );
                }
            }
            else
            {
                // 5.3 以后的混合组合
                isBlendMode = true;
                int colorBlendMode = (group - 7) / ShaderNames.AlphaBlendModeCount + 1;
                int alphaBlendMode = (group - 7) % ShaderNames.AlphaBlendModeCount;
                vertShaderSrc = (gl.IsES2 ? GLES2 : Normal) + VariantBlendVertexBase(variant);
                fragShaderSrc = ComposeBlendFragment(
                    VariantBlendFragmentBase(variant),
                    colorBlendMode,
                    alphaBlendMode
                );
            }
        }

        int shaderProgram = LoadShaderProgram(vertShaderSrc, fragShaderSrc);
        _shaderSets[index].ShaderProgram = shaderProgram;
        if (shaderProgram != 0)
        {
            if (index == ShaderNames.Copy)
            {
                SetShaderSetForCopy(_shaderSets[index]);
            }
            else if (index == ShaderNames.SetupMask)
            {
                SetShaderSetForSetupMask(_shaderSets[index]);
            }
            else
            {
                SetShaderSet(_shaderSets[index], maskType, isBlendMode);
            }
        }

        // 即使失败也不重试 (官方也只生成一次)
        _compiled[index] = true;
    }

    /// <summary>
    /// 复制 Shader 集合 (相加, 相乘共用普通 Shader 时使用).
    /// </summary>
    private static void CopyShaderSet(CubismShaderSet dst, CubismShaderSet src)
    {
        dst.ShaderProgram = src.ShaderProgram;
        dst.AttributePositionLocation = src.AttributePositionLocation;
        dst.AttributeTexCoordLocation = src.AttributeTexCoordLocation;
        dst.UniformMatrixLocation = src.UniformMatrixLocation;
        dst.UniformClipMatrixLocation = src.UniformClipMatrixLocation;
        dst.SamplerTexture0Location = src.SamplerTexture0Location;
        dst.SamplerTexture1Location = src.SamplerTexture1Location;
        dst.SamplerBlendTextureLocation = src.SamplerBlendTextureLocation;
        dst.UniformBaseColorLocation = src.UniformBaseColorLocation;
        dst.UniformMultiplyColorLocation = src.UniformMultiplyColorLocation;
        dst.UniformScreenColorLocation = src.UniformScreenColorLocation;
        dst.UnifromChannelFlagLocation = src.UnifromChannelFlagLocation;
    }

    /// <summary>
    /// 由变种编号选择顶点 Shader 源码 (仅由是否有 Mask 决定).
    /// </summary>
    private string VariantVertexSource(int variant)
    {
        bool masked = variant is 1 or 2 or 4 or 5;
        if (gl.IsES2)
        {
            return masked ? VertShaderSrcMasked_ES2 : VertShaderSrc_ES2;
        }

        return masked ? VertShaderSrcMasked_Normal : VertShaderSrc_Normal;
    }

    /// <summary>
    /// 由变种编号选择片元 Shader 源码 (Mask/预乘 Alpha).
    /// </summary>
    private string VariantFragmentSource(int variant)
    {
        if (gl.IsES2)
        {
            if (_extMode)
            {
                return variant switch
                {
                    1 => FragShaderSrcMaskTegra,
                    2 => FragShaderSrcMaskInvertedTegra,
                    3 => FragShaderSrcPremultipliedAlphaTegra,
                    4 => FragShaderSrcMaskPremultipliedAlphaTegra,
                    5 => FragShaderSrcMaskInvertedPremultipliedAlphaTegra,
                    _ => FragShaderSrcTegra,
                };
            }

            return variant switch
            {
                1 => FragShaderSrcMask_ES2,
                2 => FragShaderSrcMaskInverted_ES2,
                3 => FragShaderSrcPremultipliedAlpha_ES2,
                4 => FragShaderSrcMaskPremultipliedAlpha_ES2,
                5 => FragShaderSrcMaskInvertedPremultipliedAlpha_ES2,
                _ => FragShaderSrc_ES2,
            };
        }

        return variant switch
        {
            1 => FragShaderSrcMask_Normal,
            2 => FragShaderSrcMaskInverted_Normal,
            3 => FragShaderSrcPremultipliedAlpha_Normal,
            4 => FragShaderSrcMaskPremultipliedAlpha_Normal,
            5 => FragShaderSrcMaskInvertedPremultipliedAlpha_Normal,
            _ => FragShaderSrc_Normal,
        };
    }

    /// <summary>
    /// 由变种编号选择混合用顶点 Shader 主体 (是否有 Mask).
    /// </summary>
    private static string VariantBlendVertexBase(int variant)
    {
        return variant is 1 or 2 or 4 or 5
            ? VertShaderSrcMaskedBlend_Base
            : VertShaderSrcBlend_Base;
    }

    /// <summary>
    /// 由变种编号选择混合用片元 Shader 主体 (Mask/预乘 Alpha).
    /// </summary>
    private static string VariantBlendFragmentBase(int variant)
    {
        return variant switch
        {
            1 => FragShaderSrcMaskBlend_Base,
            2 => FragShaderSrcMaskInvertedBlend_Base,
            3 => FragShaderSrcPremultipliedAlphaBlend_Base,
            4 => FragShaderSrcMaskPremultipliedAlphaBlend_Base,
            5 => FragShaderSrcMaskInvertedPremultipliedAlphaBlend_Base,
            _ => FragShaderSrcBlend_Base,
        };
    }

    /// <summary>
    /// 组装混合用片元 Shader.
    /// 与官方 .cpp:961-1004 相同, 执行 "#define 2 行 + ColorBlend/AlphaBlend 片段拼接".
    /// </summary>
    private string ComposeBlendFragment(string baseBody, int colorBlendMode, int alphaBlendMode)
    {
        string source = (gl.IsES2 ? GLES2C : Normal) + baseBody;
        source += "\n#define CSM_COLOR_BLEND_MODE " + colorBlendMode + "\n";
        source += FragShaderSrcColorBlendSnippet;
        source += "\n#define CSM_ALPHA_BLEND_MODE " + alphaBlendMode + "\n";
        source += FragShaderSrcAlphaBlendSnippet;
        return source;
    }

    /// <summary>
    /// 设置 Copy Shader 的 location (官方 .cpp:466-469).
    /// </summary>
    private void SetShaderSetForCopy(CubismShaderSet shaderSet)
    {
        shaderSet.AttributePositionLocation = gl.GetAttribLocation(
            shaderSet.ShaderProgram,
            "a_position"
        );
        shaderSet.AttributeTexCoordLocation = gl.GetAttribLocation(
            shaderSet.ShaderProgram,
            "a_texCoord"
        );
        shaderSet.SamplerTexture0Location = gl.GetUniformLocation(
            shaderSet.ShaderProgram,
            "s_texture0"
        );
        shaderSet.UniformBaseColorLocation = gl.GetUniformLocation(
            shaderSet.ShaderProgram,
            "u_baseColor"
        );
    }

    /// <summary>
    /// 设置 SetupMask Shader 的 location (官方 .cpp:471-477).
    /// SetupMask 在 SetShaderSet 的 6 个变种中不处理 (必定取得 u_clipMatrix / u_channelFlag).
    /// </summary>
    private void SetShaderSetForSetupMask(CubismShaderSet shaderSet)
    {
        shaderSet.AttributePositionLocation = gl.GetAttribLocation(
            shaderSet.ShaderProgram,
            "a_position"
        );
        shaderSet.AttributeTexCoordLocation = gl.GetAttribLocation(
            shaderSet.ShaderProgram,
            "a_texCoord"
        );
        shaderSet.SamplerTexture0Location = gl.GetUniformLocation(
            shaderSet.ShaderProgram,
            "s_texture0"
        );
        shaderSet.UniformClipMatrixLocation = gl.GetUniformLocation(
            shaderSet.ShaderProgram,
            "u_clipMatrix"
        );
        shaderSet.UnifromChannelFlagLocation = gl.GetUniformLocation(
            shaderSet.ShaderProgram,
            "u_channelFlag"
        );
        shaderSet.UniformBaseColorLocation = gl.GetUniformLocation(
            shaderSet.ShaderProgram,
            "u_baseColor"
        );
    }

    /// <summary>
    /// 为 CubismShaderSet 设置 location (官方 SetShaderSet .cpp:142-185).
    /// 统一由 MaskType 在一处集中处理(消除内联 if 链的错配).
    /// </summary>
    private void SetShaderSet(CubismShaderSet shaderSets, MaskType maskType, bool isBlendMode)
    {
        shaderSets.AttributePositionLocation = gl.GetAttribLocation(
            shaderSets.ShaderProgram,
            "a_position"
        );
        shaderSets.AttributeTexCoordLocation = gl.GetAttribLocation(
            shaderSets.ShaderProgram,
            "a_texCoord"
        );
        shaderSets.SamplerTexture0Location = gl.GetUniformLocation(
            shaderSets.ShaderProgram,
            "s_texture0"
        );
        if (isBlendMode)
        {
            shaderSets.SamplerBlendTextureLocation = gl.GetUniformLocation(
                shaderSets.ShaderProgram,
                "s_blendTexture"
            );
        }
        shaderSets.UniformMatrixLocation = gl.GetUniformLocation(
            shaderSets.ShaderProgram,
            "u_matrix"
        );
        shaderSets.UniformBaseColorLocation = gl.GetUniformLocation(
            shaderSets.ShaderProgram,
            "u_baseColor"
        );
        shaderSets.UniformMultiplyColorLocation = gl.GetUniformLocation(
            shaderSets.ShaderProgram,
            "u_multiplyColor"
        );
        shaderSets.UniformScreenColorLocation = gl.GetUniformLocation(
            shaderSets.ShaderProgram,
            "u_screenColor"
        );

        switch (maskType)
        {
            case MaskType.None:
                break;
            case MaskType.Masked: // Clipping
            case MaskType.MaskedInverted: // Clipping, 反相
            case MaskType.MaskedPremultipliedAlpha: // Clipping, 预乘 Alpha
            case MaskType.MaskedInvertedPremultipliedAlpha: // Clipping, 反相, 预乘 Alpha
                shaderSets.SamplerTexture1Location = gl.GetUniformLocation(
                    shaderSets.ShaderProgram,
                    "s_texture1"
                );
                shaderSets.UniformClipMatrixLocation = gl.GetUniformLocation(
                    shaderSets.ShaderProgram,
                    "u_clipMatrix"
                );
                shaderSets.UnifromChannelFlagLocation = gl.GetUniformLocation(
                    shaderSets.ShaderProgram,
                    "u_channelFlag"
                );
                break;
            case MaskType.PremultipliedAlpha: // 预乘 Alpha
            default:
                break;
        }
    }

    /// <summary>
    /// 执行绘制用 Shader 程序的一系列设置
    /// (官方 SetupShaderProgramForDrawable .cpp:544-664).
    /// </summary>
    internal void SetupShaderProgramForDrawable(
        CubismRenderer_OpenGLES2 renderer,
        CubismModel model,
        int index
    )
    {
        // _shaderSets 用的 offset 计算
        bool masked = renderer.ClippingContextBufferForDrawable != null; // 该绘制对象是否为 Mask 对象
        bool invertedMask = model.GetDrawableInvertedMask(index);
        bool isPremultipliedAlpha = renderer.IsPremultipliedAlpha;
        int offset = (masked ? (invertedMask ? 2 : 1) : 0) + (isPremultipliedAlpha ? 3 : 0);

        int shaderNameBegin = ShaderNames.GetShaderNamesBegin(
            model.GetDrawableBlendModeType(index)
        );
        CubismShaderSet shaderSet = GetShaderSet(shaderNameBegin + offset);
        bool isBlendMode = shaderNameBegin >= ShaderNames.NormalAtop;

        int SRC_COLOR;
        int DST_COLOR;
        int SRC_ALPHA;
        int DST_ALPHA;
        int blendTexture = 0;

        if (isBlendMode)
        {
            // 5.3 以后
            SRC_COLOR = gl.GL_ONE;
            DST_COLOR = gl.GL_ZERO;
            SRC_ALPHA = gl.GL_ONE;
            DST_ALPHA = gl.GL_ZERO;

            // 获取之前的 Offscreen 纹理
            var currentOffscreen = renderer.GetCurrentOffscreen();
            blendTexture =
                currentOffscreen != null
                    ? renderer
                        .CopyRenderTarget(currentOffscreen.GetRenderTarget()!)
                        ?.GetColorBuffer()
                        ?? 0
                    : renderer.CopyOffscreenRenderTarget()?.GetColorBuffer() ?? 0;
        }
        else
        {
            switch (shaderNameBegin)
            {
                case ShaderNames.Add:
                    // 5.2 以前
                    SRC_COLOR = gl.GL_ONE;
                    DST_COLOR = gl.GL_ONE;
                    SRC_ALPHA = gl.GL_ZERO;
                    DST_ALPHA = gl.GL_ONE;
                    break;
                case ShaderNames.Mult:
                    // 5.2 以前
                    SRC_COLOR = gl.GL_DST_COLOR;
                    DST_COLOR = gl.GL_ONE_MINUS_SRC_ALPHA;
                    SRC_ALPHA = gl.GL_ZERO;
                    DST_ALPHA = gl.GL_ONE;
                    break;
                case ShaderNames.Normal:
                default:
                    // 5.2 以前
                    SRC_COLOR = gl.GL_ONE;
                    DST_COLOR = gl.GL_ONE_MINUS_SRC_ALPHA;
                    SRC_ALPHA = gl.GL_ONE;
                    DST_ALPHA = gl.GL_ONE_MINUS_SRC_ALPHA;
                    break;
            }
        }

        gl.UseProgram(shaderSet.ShaderProgram);

        // 纹理设置
        SetupTexture(renderer, model, index, shaderSet);

        // 顶点属性设置
        SetVertexAttributes(shaderSet);

        if (masked)
        {
            gl.ActiveTexture(gl.GL_TEXTURE1);

            // 写入 frameBuffer 的纹理
            var draw = renderer.ClippingContextBufferForDrawable!;
            int tex = renderer.GetDrawableMaskBuffer(draw.BufferIndex).ColorBuffer;

            gl.BindTexture(gl.GL_TEXTURE_2D, tex);
            gl.Uniform1i(shaderSet.SamplerTexture1Location, 1);

            // 设置用于将 View 坐标转换为 ClippingContext 坐标的矩阵
            gl.UniformMatrix4fv(
                shaderSet.UniformClipMatrixLocation,
                1,
                false,
                draw.MatrixForDraw.Tr
            );

            // 设置使用的颜色通道
            SetColorChannelUniformVariables(shaderSet, draw);
        }

        // blend 设置(blend 纹理使用纹理单元 2).
        if (isBlendMode)
        {
            gl.ActiveTexture(gl.GL_TEXTURE2);
            gl.BindTexture(gl.GL_TEXTURE_2D, blendTexture);
            gl.Uniform1i(shaderSet.SamplerBlendTextureLocation, 2);
        }

        // 坐标变换
        gl.UniformMatrix4fv(shaderSet.UniformMatrixLocation, 1, false, renderer.GetMvpMatrix().Tr);

        // Uniform 变量设置
        CubismTextureColor baseColor = new();
        if (model.IsBlendModeEnabled())
        {
            // 混合模式下模型颜色最后处理, 因此此处只处理不透明度
            float drawableOpacity = model.GetDrawableOpacity(index);
            baseColor.A = drawableOpacity;
            if (isPremultipliedAlpha)
            {
                baseColor.R = drawableOpacity;
                baseColor.G = drawableOpacity;
                baseColor.B = drawableOpacity;
            }
        }
        else
        {
            // 不使用混合模式时按 Drawable 单位处理模型颜色
            baseColor = renderer.GetModelColorWithOpacity(model.GetDrawableOpacity(index));
        }

        var overrideMultiplyAndScreenColor = model.GetOverrideMultiplyAndScreenColor();
        CubismTextureColor multiplyColor = overrideMultiplyAndScreenColor.GetDrawableMultiplyColor(
            index
        );
        CubismTextureColor screenColor = overrideMultiplyAndScreenColor.GetDrawableScreenColor(
            index
        );
        SetColorUniformVariables(shaderSet, baseColor, multiplyColor, screenColor);

        gl.BlendFuncSeparate(SRC_COLOR, DST_COLOR, SRC_ALPHA, DST_ALPHA);
    }

    /// <summary>
    /// 执行 Mask 用 Shader 程序的一系列设置
    /// (官方 SetupShaderProgramForMask .cpp:666-694).
    /// 与官方 R5 相同, 遮罩绘制时不设置相乘色和屏幕色.
    /// </summary>
    internal void SetupShaderProgramForMask(
        CubismRenderer_OpenGLES2 renderer,
        CubismModel model,
        int index
    )
    {
        int SRC_COLOR = gl.GL_ZERO;
        int DST_COLOR = gl.GL_ONE_MINUS_SRC_COLOR;
        int SRC_ALPHA = gl.GL_ZERO;
        int DST_ALPHA = gl.GL_ONE_MINUS_SRC_ALPHA;

        CubismShaderSet shaderSet = GetShaderSet(ShaderNames.SetupMask);
        gl.UseProgram(shaderSet.ShaderProgram);

        var draw = renderer.ClippingContextBufferForMask!;

        // 纹理设置
        SetupTexture(renderer, model, index, shaderSet);

        // 顶点属性设置
        SetVertexAttributes(shaderSet);

        // 设置使用的颜色通道
        SetColorChannelUniformVariables(shaderSet, draw);

        gl.UniformMatrix4fv(shaderSet.UniformClipMatrixLocation, 1, false, draw.MatrixForMask.Tr);

        // 设置 uniform 变量(仅 baseColor, 不设置乘算色和屏幕色).
        RectF rect = draw.LayoutBounds;
        gl.Uniform4f(
            shaderSet.UniformBaseColorLocation,
            rect.X * 2.0f - 1.0f,
            rect.Y * 2.0f - 1.0f,
            rect.GetRight() * 2.0f - 1.0f,
            rect.GetBottom() * 2.0f - 1.0f
        );

        gl.BlendFuncSeparate(SRC_COLOR, DST_COLOR, SRC_ALPHA, DST_ALPHA);
    }

    /// <summary>
    /// 执行来自 Offscreen 的 Shader 程序的一系列设置
    /// (官方 SetupShaderProgramForOffscreenRenderTarget .cpp:696-705).
    /// </summary>
    internal void SetupShaderProgramForOffscreenRenderTarget(CubismRenderer_OpenGLES2 renderer)
    {
        var source = renderer.CopyOffscreenRenderTarget();
        int texture = source?.GetColorBuffer() ?? 0;

        // 此时纹理应该已是 PMA, 因此进行计算
        CubismTextureColor baseColor = renderer.ModelColor;
        baseColor.R *= baseColor.A;
        baseColor.G *= baseColor.A;
        baseColor.B *= baseColor.A;
        CopyTexture(
            renderer,
            texture,
            gl.GL_ONE,
            gl.GL_ONE_MINUS_SRC_ALPHA,
            gl.GL_ONE,
            gl.GL_ONE_MINUS_SRC_ALPHA,
            baseColor
        );
    }

    /// <summary>
    /// 执行 Offscreen 绘制用 Shader 程序的一系列设置
    /// (官方 SetupShaderProgramForOffscreen .cpp:731-844).
    /// </summary>
    internal void SetupShaderProgramForOffscreen(
        CubismRenderer_OpenGLES2 renderer,
        CubismModel model,
        CubismOffscreenRenderTarget_OpenGLES2 offscreen
    )
    {
        int SRC_COLOR;
        int DST_COLOR;
        int SRC_ALPHA;
        int DST_ALPHA;

        int offscreenIndex = offscreen.GetOffscreenIndex();
        // _shaderSets 用的 offset 计算
        bool masked = renderer.ClippingContextBufferForOffscreen != null; // 该绘制对象是否为 Mask 对象
        bool invertedMask = model.GetOffscreenInvertedMask(offscreenIndex);
        // Offscreen 使用预乘 Alpha
        const int usePremultipliedAlphaOffset = 3;
        int offset = (masked ? (invertedMask ? 2 : 1) : 0) + usePremultipliedAlphaOffset;

        int shaderNameBegin = ShaderNames.GetShaderNamesBegin(
            model.GetOffscreenBlendModeType(offscreenIndex)
        );
        CubismShaderSet shaderSet = GetShaderSet(shaderNameBegin + offset);
        bool isBlendMode = shaderNameBegin >= ShaderNames.NormalAtop;
        int blendTexture = 0;

        if (isBlendMode)
        {
            // 5.3 以后
            SRC_COLOR = gl.GL_ONE;
            DST_COLOR = gl.GL_ZERO;
            SRC_ALPHA = gl.GL_ONE;
            DST_ALPHA = gl.GL_ZERO;

            // 获取之前的 Offscreen 纹理
            var oldOffscreen = offscreen.GetOldOffscreen();
            blendTexture =
                oldOffscreen != null
                    ? renderer.CopyRenderTarget(oldOffscreen.GetRenderTarget()!)?.GetColorBuffer()
                        ?? 0
                    : renderer.CopyOffscreenRenderTarget()?.GetColorBuffer() ?? 0;
        }
        else
        {
            switch (shaderNameBegin)
            {
                case ShaderNames.Add:
                    SRC_COLOR = gl.GL_ONE;
                    DST_COLOR = gl.GL_ONE;
                    SRC_ALPHA = gl.GL_ZERO;
                    DST_ALPHA = gl.GL_ONE;
                    break;
                case ShaderNames.Mult:
                    SRC_COLOR = gl.GL_DST_COLOR;
                    DST_COLOR = gl.GL_ONE_MINUS_SRC_ALPHA;
                    SRC_ALPHA = gl.GL_ZERO;
                    DST_ALPHA = gl.GL_ONE;
                    break;
                case ShaderNames.Normal:
                default:
                    SRC_COLOR = gl.GL_ONE;
                    DST_COLOR = gl.GL_ONE_MINUS_SRC_ALPHA;
                    SRC_ALPHA = gl.GL_ONE;
                    DST_ALPHA = gl.GL_ONE_MINUS_SRC_ALPHA;
                    break;
            }
        }

        gl.UseProgram(shaderSet.ShaderProgram);

        // Offscreen 的纹理设置
        gl.ActiveTexture(gl.GL_TEXTURE0);
        int tex = offscreen.GetRenderTarget()?.GetColorBuffer() ?? 0;
        gl.BindTexture(gl.GL_TEXTURE_2D, tex);
        gl.Uniform1i(shaderSet.SamplerTexture0Location, 0);

        // 顶点属性设置 (Offscreen 需上下翻转)
        renderer.SetRenderTargetVertexAttributes(shaderSet, true);

        if (masked)
        {
            gl.ActiveTexture(gl.GL_TEXTURE1);

            var ctx = renderer.ClippingContextBufferForOffscreen!;
            int maskTex = renderer.GetOffscreenMaskBuffer(ctx.BufferIndex).ColorBuffer;
            gl.BindTexture(gl.GL_TEXTURE_2D, maskTex);
            gl.Uniform1i(shaderSet.SamplerTexture1Location, 1);

            gl.UniformMatrix4fv(
                shaderSet.UniformClipMatrixLocation,
                1,
                false,
                ctx.MatrixForDraw.Tr
            );

            SetColorChannelUniformVariables(shaderSet, ctx);
        }

        if (isBlendMode)
        {
            gl.ActiveTexture(gl.GL_TEXTURE2);
            gl.BindTexture(gl.GL_TEXTURE_2D, blendTexture);
            gl.Uniform1i(shaderSet.SamplerBlendTextureLocation, 2);
        }

        // 坐标变换 (单位矩阵, 只读取复用的静态实例)
        gl.UniformMatrix4fv(shaderSet.UniformMatrixLocation, 1, false, _identityMatrix.Tr);

        // Uniform 变量设置
        float offscreenOpacity = model.GetOffscreenOpacity(offscreenIndex);
        // 已是 PMA, 且只想修改不透明度, 因此全部用 Opacity 初始化
        CubismTextureColor baseColor = new(
            offscreenOpacity,
            offscreenOpacity,
            offscreenOpacity,
            offscreenOpacity
        );
        var overrideMultiplyAndScreenColor = model.GetOverrideMultiplyAndScreenColor();
        CubismTextureColor multiplyColor = overrideMultiplyAndScreenColor.GetOffscreenMultiplyColor(
            offscreenIndex
        );
        CubismTextureColor screenColor = overrideMultiplyAndScreenColor.GetOffscreenScreenColor(
            offscreenIndex
        );
        SetColorUniformVariables(shaderSet, baseColor, multiplyColor, screenColor);

        gl.BlendFuncSeparate(SRC_COLOR, DST_COLOR, SRC_ALPHA, DST_ALPHA);
    }

    /// <summary>
    /// 使用 Shader 复制绘制对象 (官方 CopyTexture .cpp:707-729).
    /// </summary>
    internal void CopyTexture(
        CubismRenderer_OpenGLES2 renderer,
        int texture,
        int srcColor,
        int dstColor,
        int srcAlpha,
        int dstAlpha,
        CubismTextureColor baseColor
    )
    {
        CubismShaderSet shaderSet = GetShaderSet(ShaderNames.Copy);
        gl.UseProgram(shaderSet.ShaderProgram);

        // 设置 Offscreen 的内容
        gl.ActiveTexture(gl.GL_TEXTURE0);
        gl.BindTexture(gl.GL_TEXTURE_2D, texture);
        gl.Uniform1i(shaderSet.SamplerTexture0Location, 0);

        // 顶点属性 (画面整体的四边形)
        renderer.SetRenderTargetVertexAttributes(shaderSet, false);

        // 基色设置
        gl.Uniform4f(
            shaderSet.UniformBaseColorLocation,
            baseColor.R,
            baseColor.G,
            baseColor.B,
            baseColor.A
        );

        gl.BlendFuncSeparate(srcColor, dstColor, srcAlpha, dstAlpha);
    }

    /// <summary>
    /// 释放 Shader 程序 (避免共享程序的重复释放)
    /// </summary>
    internal void ReleaseShaderProgram()
    {
        HashSet<int> released = [];

        for (int i = 0; i < _shaderSets.Count; i++)
        {
            int program = _shaderSets[i].ShaderProgram;
            if (program == 0)
            {
                continue;
            }

            if (released.Add(program))
            {
                gl.DeleteProgram(program);
            }

            _shaderSets[i].ShaderProgram = 0;
        }

        Array.Clear(_compiled);
    }

    /// <summary>
    /// 加载 Shader 程序并返回地址.
    /// </summary>
    /// <param name="vertShaderSrc">顶点 Shader 的源码</param>
    /// <param name="fragShaderSrc">片元 Shader 的源码</param>
    /// <returns>Shader 程序的地址</returns>
    internal unsafe int LoadShaderProgram(string vertShaderSrc, string fragShaderSrc)
    {
        int shaderProgram = gl.CreateProgram();
        int vertShader = 0;
        int fragShader = 0;
        bool vertAttached = false;
        bool fragAttached = false;

        try
        {
            CompileShaderSource(out vertShader, gl.GL_VERTEX_SHADER, vertShaderSrc);
            CompileShaderSource(out fragShader, gl.GL_FRAGMENT_SHADER, fragShaderSrc);

            gl.AttachShader(shaderProgram, vertShader);
            vertAttached = true;

            gl.AttachShader(shaderProgram, fragShader);
            fragAttached = true;

            LinkProgram(shaderProgram);

            return shaderProgram;
        }
        catch
        {
            if (shaderProgram != 0)
            {
                if (vertAttached && vertShader != 0)
                {
                    gl.DetachShader(shaderProgram, vertShader);
                    vertAttached = false;
                }

                if (fragAttached && fragShader != 0)
                {
                    gl.DetachShader(shaderProgram, fragShader);
                    fragAttached = false;
                }

                gl.DeleteProgram(shaderProgram);
            }

            throw;
        }
        finally
        {
            if (vertShader != 0)
            {
                if (vertAttached && shaderProgram != 0)
                {
                    gl.DetachShader(shaderProgram, vertShader);
                }

                gl.DeleteShader(vertShader);
            }

            if (fragShader != 0)
            {
                if (fragAttached && shaderProgram != 0)
                {
                    gl.DetachShader(shaderProgram, fragShader);
                }

                gl.DeleteShader(fragShader);
            }
        }
    }

    /// <summary>
    /// 获取 Shader 的 info-log (GL_INFO_LOG_LENGTH 为 0 时返回空字符串).
    /// info-log 是驱动输出的消息, 并不代表编译是否成功,
    /// 编译成功时也可能包含警告(例如 ANGLE 的 "unexpected end of file found in directive").
    /// </summary>
    private unsafe string ReadShaderInfoLog(int shader)
    {
        int logLength;
        gl.GetShaderiv(shader, gl.GL_INFO_LOG_LENGTH, &logLength);
        if (logLength <= 0)
        {
            return string.Empty;
        }

        gl.GetShaderInfoLog(shader, out string log);
        return log ?? string.Empty;
    }

    /// <summary>
    /// 获取程序 (program) 的 info-log (GL_INFO_LOG_LENGTH 为 0 时返回空字符串).
    /// </summary>
    private unsafe string ReadProgramInfoLog(int shaderProgram)
    {
        int logLength;
        gl.GetProgramiv(shaderProgram, gl.GL_INFO_LOG_LENGTH, &logLength);
        if (logLength <= 0)
        {
            return string.Empty;
        }

        gl.GetProgramInfoLog(shaderProgram, out string log);
        return log ?? string.Empty;
    }

    /// <summary>
    /// 编译 Shader.
    /// 成功与否只按 GL_COMPILE_STATUS 判定.
    /// glGetShaderiv(GL_COMPILE_STATUS) 返回 "最近一次编译成功则为 GL_TRUE",
    /// 而 GL_INFO_LOG_LENGTH 只返回 "信息日志的字符数", 并不表示成败 (Khronos glGetShaderiv 规格).
    /// 因此在编译成功时即使 info-log 非空也降级为警告输出, 而不抛出异常.
    /// </summary>
    internal unsafe bool CompileShaderSource(out int outShader, int shaderType, string shaderSource)
    {
        int status;

        outShader = gl.CreateShader(shaderType);
        gl.ShaderSource(outShader, shaderSource);
        gl.CompileShader(outShader);

        gl.GetShaderiv(outShader, gl.GL_COMPILE_STATUS, &status);
        string log = ReadShaderInfoLog(outShader);
        string typeName = shaderType == gl.GL_VERTEX_SHADER ? "vertex" : "fragment";

        if (status == gl.GL_FALSE)
        {
            gl.DeleteShader(outShader);
            outShader = 0;
            CubismContext.CurrentLogger.LogError(
                "[Live2D OpenGL]{0} shader compile error: {1}",
                typeName,
                log
            );
            throw new InvalidOperationException(
                $"[Live2D OpenGL]{typeName} shader compile error: {log}"
            );
        }

        if (!string.IsNullOrWhiteSpace(log))
        {
            CubismContext.CurrentLogger.LogWarning(
                "[Live2D OpenGL]{0} shader compile warning (GL_COMPILE_STATUS=OK): {1}",
                typeName,
                log
            );
        }

        return true;
    }

    /// <summary>
    /// 链接 Shader 程序.
    /// 成功与否只按 GL_LINK_STATUS 判定(glGetProgramiv 规格).
    /// 即使 GL_INFO_LOG 非空, 只要链接成功就降级为警告.
    /// </summary>
    internal unsafe bool LinkProgram(int shaderProgram)
    {
        int status;
        gl.LinkProgram(shaderProgram);

        gl.GetProgramiv(shaderProgram, gl.GL_LINK_STATUS, &status);
        string log = ReadProgramInfoLog(shaderProgram);

        if (status == gl.GL_FALSE)
        {
            CubismContext.CurrentLogger.LogError("[Live2D OpenGL]Program link error: {0}", log);
            throw new InvalidOperationException($"[Live2D OpenGL]Program link error: {log}");
        }

        if (!string.IsNullOrWhiteSpace(log))
        {
            CubismContext.CurrentLogger.LogWarning(
                "[Live2D OpenGL]Program link warning (GL_LINK_STATUS=OK): {0}",
                log
            );
        }

        return true;
    }

    /// <summary>
    /// 校验 Shader 程序.
    /// 成功与否只按 GL_VALIDATE_STATUS 判定(与链接相同的误判修正).
    /// </summary>
    internal unsafe bool ValidateProgram(int shaderProgram)
    {
        int status;

        gl.ValidateProgram(shaderProgram);

        gl.GetProgramiv(shaderProgram, gl.GL_VALIDATE_STATUS, &status);
        string log = ReadProgramInfoLog(shaderProgram);

        if (status == gl.GL_FALSE)
        {
            CubismContext.CurrentLogger.LogError("[Live2D OpenGL]Validate program error: {0}", log);
            throw new Exception(string.Format("[Live2D OpenGL]Validate program error: {0}", log));
        }

        if (!string.IsNullOrWhiteSpace(log))
        {
            CubismContext.CurrentLogger.LogWarning(
                "[Live2D OpenGL]Validate program warning (GL_VALIDATE_STATUS=OK): {0}",
                log
            );
        }

        return true;
    }

    /// <summary>
    /// Tegra 处理器对应. 按扩展方式绘制启用/禁用的开关
    /// </summary>
    internal void SetExtShaderMode(bool extMode, bool extPAMode)
    {
        _extMode = extMode;
        _extPAMode = extPAMode;
    }

    /// <summary>
    /// 设置所需的顶点属性
    /// </summary>
    internal void SetVertexAttributes(CubismShaderSet shaderSet)
    {
        // 顶点位置属性的设置
        gl.EnableVertexAttribArray(shaderSet.AttributePositionLocation);
        gl.VertexAttribPointer(
            shaderSet.AttributePositionLocation,
            2,
            gl.GL_FLOAT,
            false,
            4 * sizeof(float),
            0
        );

        // 纹理坐标属性的设置
        gl.EnableVertexAttribArray(shaderSet.AttributeTexCoordLocation);
        gl.VertexAttribPointer(
            shaderSet.AttributeTexCoordLocation,
            2,
            gl.GL_FLOAT,
            false,
            4 * sizeof(float),
            2 * sizeof(float)
        );
    }

    /// <summary>
    /// 进行纹理的设置
    /// </summary>
    internal void SetupTexture(
        CubismRenderer_OpenGLES2 renderer,
        CubismModel model,
        int index,
        CubismShaderSet shaderSet
    )
    {
        int textureIndex = model.GetDrawableTextureIndex(index);
        int textureId = renderer.GetBindedTextureId(textureIndex);
        gl.ActiveTexture(gl.GL_TEXTURE0);
        gl.BindTexture(gl.GL_TEXTURE_2D, textureId);
        gl.Uniform1i(shaderSet.SamplerTexture0Location, 0);
    }

    /// <summary>
    /// 进行颜色相关 Uniform 变量的设置
    /// </summary>
    internal void SetColorUniformVariables(
        CubismShaderSet shaderSet,
        CubismTextureColor baseColor,
        CubismTextureColor multiplyColor,
        CubismTextureColor screenColor
    )
    {
        gl.Uniform4f(
            shaderSet.UniformBaseColorLocation,
            baseColor.R,
            baseColor.G,
            baseColor.B,
            baseColor.A
        );
        gl.Uniform4f(
            shaderSet.UniformMultiplyColorLocation,
            multiplyColor.R,
            multiplyColor.G,
            multiplyColor.B,
            multiplyColor.A
        );
        gl.Uniform4f(
            shaderSet.UniformScreenColorLocation,
            screenColor.R,
            screenColor.G,
            screenColor.B,
            screenColor.A
        );
    }

    /// <summary>
    /// 进行颜色通道相关 Uniform 变量的设置
    /// </summary>
    internal void SetColorChannelUniformVariables(
        CubismShaderSet shaderSet,
        CubismClippingContext contextBuffer
    )
    {
        int channelIndex = contextBuffer.LayoutChannelIndex;
        CubismTextureColor colorChannel = contextBuffer.Manager.GetChannelFlagAsColor(channelIndex);
        gl.Uniform4f(
            shaderSet.UnifromChannelFlagLocation,
            colorChannel.R,
            colorChannel.G,
            colorChannel.B,
            colorChannel.A
        );
    }
}
