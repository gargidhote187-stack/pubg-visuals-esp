using System.Numerics;
using PubgVisuals.Core.Models;
using PubgVisuals.Infrastructure.Drivers;

namespace PubgVisuals.Core.Services;

/// <summary>
/// Polls the PUBG actor list every ~8ms and produces an immutable snapshot
/// of every player / bot within range. ESP and aimbot modules consume this.
/// </summary>
public sealed class WorldSnapshotService
{
    private readonly ProcessMemoryDriver _mem;
    private readonly OffsetTable _offsets;

    public LocalPlayer Local { get; private set; }
    public IReadOnlyList<EntitySnapshot> Entities { get; private set; } = Array.Empty<EntitySnapshot>();

    public WorldSnapshotService(ProcessMemoryDriver mem, OffsetTable offsets)
    {
        _mem = mem;
        _offsets = offsets;
    }

    public void Poll()
    {
        var local = ReadLocalPlayer();
        Local = local;

        var list = new List<EntitySnapshot>(96);
        foreach (var addr in _mem.EnumerateActors(_offsets.ActorList, _offsets.ActorCount))
        {
            if (addr == 0) continue;
            var pos = _mem.Read<Vector3>(addr + _offsets.WorldPosition);
            var hp = _mem.Read<float>(addr + _offsets.Health);
            if (hp <= 0) continue;

            var head = pos + new Vector3(0, 0, 68f);
            var dist = Vector3.Distance(local.Position, pos);
            if (dist > 600f) continue;

            list.Add(new EntitySnapshot(
                ActorId: _mem.Read<int>(addr + _offsets.ActorId),
                Name: _mem.ReadString(addr + _offsets.PlayerName, 32),
                WorldPosition: pos,
                HeadPosition: head,
                Health: hp,
                Distance: dist,
                IsVisible: _mem.Read<byte>(addr + _offsets.IsVisible) != 0,
                IsKnocked: _mem.Read<byte>(addr + _offsets.Downed) != 0,
                TeamId: _mem.Read<int>(addr + _offsets.TeamId)));
        }

        Entities = list;
    }

    private LocalPlayer ReadLocalPlayer()
    {
        var baseAddr = _mem.Base + _offsets.LocalPlayer;
        return new LocalPlayer(
            Position: _mem.Read<Vector3>(baseAddr + _offsets.WorldPosition),
            ViewAngles: _mem.Read<Vector3>(baseAddr + _offsets.ViewAngles),
            Fov: _mem.Read<float>(baseAddr + _offsets.Fov),
            TeamId: _mem.Read<int>(baseAddr + _offsets.TeamId),
            Health: _mem.Read<float>(baseAddr + _offsets.Health));
    }
}