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

    private static string WriteTemporaryJson(string json)
    {
        string path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.pose3.json");
        File.WriteAllText(path, json);
        return path;
    }
}
