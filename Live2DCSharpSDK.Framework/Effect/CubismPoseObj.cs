namespace Live2DCSharpSDK.Framework.Effect;

internal sealed record CubismPoseObj
{
    public float? FadeInTime { get; set; }
    public List<List<CubismPosePartObj>>? Groups { get; set; }
}

internal sealed record CubismPosePartObj
{
    public string Id { get; set; } = string.Empty;
    public List<string>? Link { get; set; }
}
