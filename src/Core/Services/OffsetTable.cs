using System.Text.Json;

namespace PubgVisuals.Core.Services;

/// <summary>
/// Offset table, loaded from offsets.local.json. New PUBG patch => new offsets.
/// </summary>
public sealed class OffsetTable
{
    public long LocalPlayer { get; init; }
    public long ActorList { get; init; }
    public int ActorCount { get; init; }
    public long WorldPosition { get; init; }
    public long HeadPosition { get; init; }
    public long Health { get; init; }
    public long ViewAngles { get; init; }
    public long Fov { get; init; }
    public long TeamId { get; init; }
    public long ActorId { get; init; }
    public long PlayerName { get; init; }
    public long IsVisible { get; init; }
    public long Downed { get; init; }
    public long EntityList { get; init; }

    public static OffsetTable Load(string path)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException("Offset table missing. Dump with scripts/dump-offsets.ps1", path);
        return JsonSerializer.Deserialize<OffsetTable>(File.ReadAllText(path))
               ?? throw new InvalidDataException("Bad offset table.");
    }
}