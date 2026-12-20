using PubgVisuals.Core.Services;
using PubgVisuals.Infrastructure.Drivers;

namespace PubgVisuals.App;

/// <summary>
/// Entry point. Attaches to the running PUBG process, resolves the
/// offset table, then spins up the overlay core and the ESP render loop.
/// </summary>
public static class Bootstrap
{
    public static int Main(string[] args)
    {
        var options = LaunchOptions.Parse(args);

        Console.WriteLine("[pubg-visuals-esp] 2026.3.1 booting...");

        using var memory = new ProcessMemoryDriver("TslGame.exe");
        if (!memory.Attach())
        {
            Console.Error.WriteLine("TslGame.exe not found — launch PUBG first.");
            return 1;
        }

        var offsets = OffsetTable.Load(options.OffsetsPath);
        var world = new WorldSnapshotService(memory, offsets);

        using var overlay = new OverlayHost(world);
        var esp = new EspModule(world, new VisualConfig(options.ConfigPath));
        overlay.Register(esp);

        if (options.AimAssistEnabled)
            overlay.Register(new AimAssistModule(world, new InputDriver()));

        overlay.Run();
        return 0;
    }
}