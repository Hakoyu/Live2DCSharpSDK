namespace Live2DCSharpSDK.Framework.Motion;

internal sealed record CubismExpressionObj
{
    public float? FadeInTime { get; set; }
    public float? FadeOutTime { get; set; }
    public List<CubismExpressionParameterObj>? Parameters { get; set; }
}

internal sealed record CubismExpressionParameterObj
{
    public string Id { get; set; } = string.Empty;
    public float Value { get; set; }
    public string? Blend { get; set; }
}
