using System.Numerics;

namespace PubgVisuals.Core.Models;

public readonly record struct EntitySnapshot(
    int ActorId,
    string Name,
    Vector3 WorldPosition,
    Vector3 HeadPosition,
    float Health,
    float Distance,
    bool IsVisible,
    bool IsKnocked,
    int TeamId);

public readonly record struct LocalPlayer(
    Vector3 Position,
    Vector3 ViewAngles,
    float Fov,
    int TeamId,
    float Health);