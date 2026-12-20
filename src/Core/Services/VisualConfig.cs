using System.Text.Json;
using PubgVisuals.Core.Models;

namespace PubgVisuals.Core.Services;

public sealed class VisualConfig
{
    public EspPreset Esp { get; private set; } = new();
    public bool AimEnabled { get; private set; } = false;
    public float AimSmoothing { get; private set; } = 4.5f;
    public float AimFov { get; private set; } = 55f;

    private readonly string _path;

    public VisualConfig(string path)
    {
        _path = path;
        Reload();
    }

    public void Reload()
    {
        if (!File.Exists(_path)) return;
        var json = File.ReadAllText(_path);
        var doc = JsonDocument.Parse(json).RootElement;
        if (doc.TryGetProperty("esp", out var esp))
            Esp = JsonSerializer.Deserialize<EspPreset>(esp.GetRawText()) ?? new EspPreset();
        if (doc.TryGetProperty("aim", out var aim))
        {
            AimEnabled = aim.GetProperty("enabled").GetBoolean();
            AimSmoothing = aim.GetProperty("smoothing").GetSingle();
            AimFov = aim.GetProperty("fov").GetSingle();
        }
    }
}