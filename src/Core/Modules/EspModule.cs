using System.Numerics;
using PubgVisuals.Core.Models;
using PubgVisuals.Core.Services;

namespace PubgVisuals.Core.Modules;

public sealed class EspModule : IOverlayModule
{
    private readonly WorldSnapshotService _world;
    private readonly VisualConfig _config;

    public EspModule(WorldSnapshotService world, VisualConfig config)
    {
        _world = world;
        _config = config;
    }

    public string Name => "esp";

    public void Render(IRenderContext ctx)
    {
        var preset = _config.Esp;
        foreach (var e in _world.Entities)
        {
            if (e.Distance > preset.MaxDistanceMeters) continue;
            if (e.TeamId == _world.Local.TeamId) continue;

            var head = ctx.WorldToScreen(e.HeadPosition);
            var feet = ctx.WorldToScreen(e.WorldPosition);
            if (!head.OnScreen && !feet.OnScreen) continue;

            var color = e.IsVisible ? preset.VisibleColor : preset.OccludedColor;

            if (preset.DrawBoxes)
                ctx.DrawBox(head, feet, color);
            if (preset.DrawHealthBar)
                ctx.DrawHealthBar(feet, e.Health, color);
            if (preset.DrawDistance)
                ctx.DrawText(feet + new Vector2(0, 14), $"{e.Distance:F0}m", color);
            if (preset.DrawNames && !string.IsNullOrEmpty(e.Name))
                ctx.DrawText(head - new Vector2(0, 16), e.Name, color);
            if (preset.DrawSnapLines)
                ctx.DrawLine(ctx.ScreenCenter, head, color);
        }
    }
}