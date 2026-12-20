using PubgVisuals.Core.Services;
using Xunit;

public class OffsetTableTests
{
    [Fact]
    public void Load_Throws_When_File_Missing()
    {
        Assert.Throws<FileNotFoundException>(() => OffsetTable.Load("does-not-exist.json"));
    }

    [Fact]
    public void Load_Parses_Canonical_Offsets()
    {
        var path = Path.GetTempFileName();
        File.WriteAllText(path, """
        {
          "localPlayer": 62440384,
          "actorList": 63021544,
          "actorCount": 96,
          "worldPosition": 416,
          "headPosition": 484,
          "health": 2696,
          "viewAngles": 584,
          "fov": 676,
          "teamId": 2836,
          "actorId": 156,
          "playerName": 2856,
          "isVisible": 3904,
          "downed": 3928,
          "entityList": 63021552
        }
        """);

        var t = OffsetTable.Load(path);
        Assert.Equal(96, t.ActorCount);
        Assert.Equal(2696, t.Health);
        Assert.Equal(62440384, t.LocalPlayer);
    }
}