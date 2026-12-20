using System.Numerics;
using PubgVisuals.Core.Services;
using PubgVisuals.Infrastructure.Drivers;

namespace PubgVisuals.Core.Modules;

public sealed class AimAssistModule : IOverlayModule
{
    private readonly WorldSnapshotService _world;
    private readonly InputDriver _input;

    public string Name => "aim";

    public AimAssistModule(WorldSnapshotService world, InputDriver input)
    {
        _world = world;
        _input = input;
    }

    public void Render(IRenderContext ctx)
    {
        var local = _world.Local;
        var target = _world.Entities
            .Where(e => e.TeamId != local.TeamId && e.Health > 0)
            .OrderBy(e => AngleDelta(local.ViewAngles, e.HeadPosition - local.Position))
            .FirstOrDefault();

        if (target == default) return;

        var delta = target.HeadPosition - local.Position;
        var desired = new Vector3(
            (float)(Math.Atan2(delta.Y, delta.X) * 180.0 / Math.PI),
            (float)(-Math.Asin(delta.Z / delta.Length()) * 180.0 / Math.PI),
            0);

        var step = (desired - local.ViewAngles) / 4.5f;
        _input.MoveMouse(step.X, step.Y);
    }

    private static float AngleDelta(Vector3 a, Vector3 b) =>
        Vector3.Distance(Vector3.Normalize(a), Vector3.Normalize(b));
}