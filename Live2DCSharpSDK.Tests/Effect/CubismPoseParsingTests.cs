using Live2DCSharpSDK.Framework;
using Live2DCSharpSDK.Framework.Effect;
using Live2DCSharpSDK.Framework.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Live2DCSharpSDK.Tests.Effect;

/// <summary>
/// Pose JSON 解析与惰性模型更新测试.
/// </summary>
[TestClass]
public sealed class CubismPoseParsingTests
{
    /// <summary>
    /// 包含链接部件的 Pose 可解析, 对惰性模型和负增量时间应安全返回.
    /// </summary>
    [TestMethod]
    public void UpdateWithInertModelAndNegativeDeltaDoesNotAccessCore()
    {
        string path = WriteTemporaryJson(
            """
            {
              "FadeInTime": 0.25,
              "Groups": [
                [
                  { "Id": "PartA", "Link": [ "PartLinkA" ] },
                  { "Id": "PartB" }
                ]
              ]
            }
            """
        );

        try
        {
            var pose = new CubismPose(path, CubismContext.Default);
            using var model = new CubismModel(CubismContext.Default, nint.Zero);

            pose.UpdateParameters(model, -1.0f);

            Assert.AreSame(
                CubismContext.Default.IdManager.GetId("PartA"),
                CubismContext.Default.IdManager.GetId("PartA")
            );
        }
        finally
        {
            File.Delete(path);
        }
    }

    /// <summary>
    /// 验证多分组 Pose 在非首分组无活跃参数时回退到分组首个部件 (beginIndex),
    /// 而不是错误回退到全局索引 0 导致该组全部部件被渐隐.
    /// </summary>
    [TestMethod]
    public void DoFadeFallsBackToGroupFirstPartWhenNonFirstGroupHasNoActiveParameter()
    {
        string path = WriteTemporaryJson(
            """
            {
              "FadeInTime": 0.5,
              "Groups": [
                [
                  { "Id": "Group0Part0" },
                  { "Id": "Group0Part1" }
                ],
                [
                  { "Id": "Group1Part0" },
                  { "Id": "Group1Part1" }
                ]
              ]
            }
            """
        );

        try
        {
            var pose = new CubismPose(path, CubismContext.Default);
            float[] parameterValues = [1.0f, 0.0f, 0.0f, 0.0f];
            float[] partOpacities = [1.0f, 0.0f, 0.25f, 0.8f];

            pose.DoFade(
                0.5f,
                beginIndex: 2,
                partGroupCount: 2,
                i => parameterValues[i],
                i => partOpacities[i],
                (i, opacity) => partOpacities[i] = opacity
            );

            // 第二组首部件 (索引 2) 应恢复为 1.0f, 次部件 (索引 3) 应被渐隐为 0.0f
            Assert.AreEqual(1.0f, partOpacities[2], 1e-5f);
            Assert.AreEqual(0.0f, partOpacities[3], 1e-5f);
            // 第一组不受影响
            Assert.AreEqual(1.0f, partOpacities[0], 1e-5f);
            Assert.AreEqual(0.0f, partOpacities[1], 1e-5f);
        }
        finally
        {
            File.Delete(path);
        }
    }

    private static string WriteTemporaryJson(string json)
    {
        string path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.pose3.json");
        File.WriteAllText(path, json);
        return path;
    }
}
