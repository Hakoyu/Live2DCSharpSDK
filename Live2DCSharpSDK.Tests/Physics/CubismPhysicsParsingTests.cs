using System.Numerics;
using Live2DCSharpSDK.Framework.Physics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Live2DCSharpSDK.Tests.Physics;

/// <summary>
/// Physics JSON 的最小配置解析测试.
/// </summary>
[TestClass]
public sealed class CubismPhysicsParsingTests
{
    /// <summary>
    /// 空物理设置可加载并重置外力, 不需要 Core.
    /// </summary>
    [TestMethod]
    public void EmptyPhysicsSettingsResetWithoutCore()
    {
        string path = WriteTemporaryJson(
            """
            {
              "Version": 3,
              "Meta": {
                "PhysicsSettingCount": 0,
                "TotalInputCount": 0,
                "TotalOutputCount": 0,
                "VertexCount": 0,
                "Fps": 60,
                "EffectiveForces": {
                  "Gravity": { "X": 1, "Y": -2 },
                  "Wind": { "X": 3, "Y": 4 }
                }
              },
              "PhysicsSettings": []
            }
            """
        );

        try
        {
            var physics = new CubismPhysics(path)
            {
                Gravity = new Vector2(8.0f, 9.0f),
                Wind = new Vector2(10.0f, 11.0f),
            };

            physics.Reset();

            Assert.AreEqual(new Vector2(0.0f, -1.0f), physics.Gravity);
            Assert.AreEqual(Vector2.Zero, physics.Wind);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [TestMethod]
    public void RotateTranslationPreservesOriginalXForYComponent()
    {
        var translation = new Vector2(1.0f, 0.0f);

        Vector2 rotated90 = CubismPhysics.RotateTranslation(translation, MathF.PI / 2.0f);
        Assert.AreEqual(0.0f, rotated90.X, 1e-5f);
        Assert.AreEqual(1.0f, rotated90.Y, 1e-5f);

        var diagonal = new Vector2(3.0f, 4.0f);
        float angle = 0.7f;
        Vector2 rotated = CubismPhysics.RotateTranslation(diagonal, angle);
        float expectedX = 3.0f * MathF.Cos(angle) - 4.0f * MathF.Sin(angle);
        float expectedY = 3.0f * MathF.Sin(angle) + 4.0f * MathF.Cos(angle);
        Assert.AreEqual(expectedX, rotated.X, 1e-5f);
        Assert.AreEqual(expectedY, rotated.Y, 1e-5f);
        Assert.AreEqual(diagonal.Length(), rotated.Length(), 1e-5f);
    }

    private static string WriteTemporaryJson(string json)
    {
        string path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.physics3.json");
        File.WriteAllText(path, json);
        return path;
    }
}
