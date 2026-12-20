using PubgVisuals.Core.Models;
using Xunit;

public class EspPresetTests
{
    [Fact]
    public void Default_Preset_Is_Box_Only()
    {
        var p = new EspPreset();
        Assert.True(p.DrawBoxes);
        Assert.False(p.DrawNames);
        Assert.False(p.DrawSnapLines);
        Assert.Equal(450f, p.MaxDistanceMeters);
    }

    [Fact]
    public void Visible_Differs_From_Occluded()
    {
        var p = new EspPreset();
        Assert.NotEqual(p.VisibleColor, p.OccludedColor);
    }
}