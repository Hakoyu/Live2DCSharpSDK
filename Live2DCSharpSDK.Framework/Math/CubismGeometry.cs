using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;

namespace Live2DCSharpSDK.Framework.Math;

/// <summary>
/// 顶点几何计算辅助类.
/// </summary>
public static class CubismGeometry
{
    /// <summary>
    /// 计算交错 XY 顶点序列的轴对齐包围盒.
    /// </summary>
    /// <param name="vertices">交错排列的 X/Y 坐标</param>
    /// <returns>最小点与最大点; 空序列或奇数长度返回 false 状态</returns>
    public static (bool IsValid, Vector2 Min, Vector2 Max) CalculateBounds(
        ReadOnlySpan<float> vertices
    )
    {
        if (vertices.IsEmpty || (vertices.Length & 1) != 0)
        {
            return (false, Vector2.Zero, Vector2.Zero);
        }

        Vector128<float> minVector = Vector128.Create(float.MaxValue);
        Vector128<float> maxVector = Vector128.Create(float.MinValue);
        int offset = 0;

        ref float source = ref MemoryMarshal.GetReference(vertices);
        while (offset + 4 <= vertices.Length)
        {
            Vector128<float> current = Vector128.LoadUnsafe(ref Unsafe.Add(ref source, offset));
            minVector = Vector128.Min(minVector, current);
            maxVector = Vector128.Max(maxVector, current);
            offset += 4;
        }

        float minX = System.Math.Min(minVector.GetElement(0), minVector.GetElement(2));
        float minY = System.Math.Min(minVector.GetElement(1), minVector.GetElement(3));
        float maxX = System.Math.Max(maxVector.GetElement(0), maxVector.GetElement(2));
        float maxY = System.Math.Max(maxVector.GetElement(1), maxVector.GetElement(3));

        while (offset < vertices.Length)
        {
            minX = System.Math.Min(minX, vertices[offset]);
            maxX = System.Math.Max(maxX, vertices[offset]);
            minY = System.Math.Min(minY, vertices[offset + 1]);
            maxY = System.Math.Max(maxY, vertices[offset + 1]);
            offset += 2;
        }

        return (true, new Vector2(minX, minY), new Vector2(maxX, maxY));
    }
}
