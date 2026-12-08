using Live2DCSharpSDK.Framework;
using Live2DCSharpSDK.Framework.Motion;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Live2DCSharpSDK.Tests.Motion;

/// <summary>
/// 表情 JSON 解析与混合模式默认值测试.
/// </summary>
[TestClass]
public sealed class CubismExpressionMotionTests
{
    /// <summary>
    /// 负淡入淡出时间应回退为默认值, 无效混合模式应回退为加算.
    /// </summary>
    [TestMethod]
    public void ParsesParametersAndNormalizesDefaults()
    {
        string path = WriteTemporaryJson(
            """
            {
              "FadeInTime": -1,
              "FadeOutTime": -2,
              "Parameters": [
                { "Id": "ParamAngleX", "Value": 0.5 },
                { "Id": "ParamAngleY", "Value": 0.25, "Blend": "Multiply" },
                { "Id": "ParamAngleZ", "Value": 0.75, "Blend": "Overwrite" },
                { "Id": "ParamBodyAngleX", "Value": 1, "Blend": "Unknown" }
              ]
            }
            """
        );

        try
        {
            var motion = new CubismExpressionMotion(path, CubismContext.Default);

            Assert.AreEqual(CubismExpressionMotion.DefaultFadeTime, motion.FadeInSeconds);
            Assert.AreEqual(CubismExpressionMotion.DefaultFadeTime, motion.FadeOutSeconds);
            Assert.AreEqual(4, motion.Parameters.Count);
            Assert.AreEqual(ExpressionBlendType.Add, motion.Parameters[0].BlendType);
            Assert.AreEqual(ExpressionBlendType.Multiply, motion.Parameters[1].BlendType);
            Assert.AreEqual(ExpressionBlendType.Overwrite, motion.Parameters[2].BlendType);
            Assert.AreEqual(ExpressionBlendType.Add, motion.Parameters[3].BlendType);
        }
        finally
        {
            File.Delete(path);
        }
    }

    private static string WriteTemporaryJson(string json)
    {
        string path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.exp3.json");
        File.WriteAllText(path, json);
        return path;
    }
}
