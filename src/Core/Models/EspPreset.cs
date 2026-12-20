namespace PubgVisuals.Core.Models;

public sealed class EspPreset
{
    public string Name { get; set; } = "default";
    public bool DrawBoxes { get; set; } = true;
    public bool DrawSkeleton { get; set; } = true;
    public bool DrawDistance { get; set; } = true;
    public bool DrawHealthBar { get; set; } = true;
    public bool DrawNames { get; set; } = false;
    public bool DrawSnapLines { get; set; } = false;
    public float MaxDistanceMeters { get; set; } = 450f;
    public string VisibleColor { get; set; } = "#FF3B3B";
    public string OccludedColor { get; set; } = "#FFD24A";
}