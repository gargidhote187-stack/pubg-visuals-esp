using System.Numerics;
using PubgVisuals.Core.Modules;
using PubgVisuals.Core.Services;

namespace PubgVisuals.Infrastructure.Drivers;

/// <summary>
/// WinForms-free overlay loop. Runs on a background thread, calls
/// WorldSnapshotService.Poll() then each registered module's Render().
/// In production builds the render is handed to a transparent DXGI overlay.
/// </summary>
public sealed class OverlayHost : IDisposable
{
    private readonly WorldSnapshotService _world;
    private readonly List<IOverlayModule> _modules = new();
    private readonly CancellationTokenSource _cts = new();

    public OverlayHost(WorldSnapshotService world) => _world = world;

    public void Register(IOverlayModule module) => _modules.Add(module);

    public void Run()
    {
        var thread = new Thread(Loop) { IsBackground = true, Name = "esp-overlay" };
        thread.Start();
        Console.WriteLine("[overlay] running — Ctrl+C to exit");
        Thread.Sleep(Timeout.Infinite);
    }

    private void Loop()
    {
        var ctx = new NullRenderContext();
        while (!_cts.IsCancellationRequested)
        {
            _world.Poll();
            foreach (var m in _modules)
                m.Render(ctx);
            Thread.Sleep(8);
        }
    }

    public void Dispose() => _cts.Cancel();

    private sealed class NullRenderContext : IRenderContext
    {
        public Vector2 ScreenCenter => new(1920 / 2f, 1080 / 2f);
        public ScreenPoint WorldToScreen(Vector3 w) => new(0, 0, false);
        public void DrawBox(ScreenPoint t, ScreenPoint b, string c) { }
        public void DrawHealthBar(ScreenPoint a, float h, string c) { }
        public void DrawText(Vector2 p, string t, string c) { }
        public void DrawLine(Vector2 a, Vector2 b, string c) { }
    }
}