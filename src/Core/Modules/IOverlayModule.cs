using System.Numerics;

namespace PubgVisuals.Core.Modules;

public interface IOverlayModule
{
    string Name { get; }
    void Render(IRenderContext ctx);
}

public interface IRenderContext
{
    Vector2 ScreenCenter { get; }
    ScreenPoint WorldToScreen(Vector3 world);
    void DrawBox(ScreenPoint top, ScreenPoint bottom, string color);
    void DrawHealthBar(ScreenPoint anchor, float health, string color);
    void DrawText(Vector2 pos, string text, string color);
    void DrawLine(Vector2 a, Vector2 b, string color);
}

public readonly record struct ScreenPoint(float X, float Y, bool OnScreen)
{
    public static Vector2 operator +(ScreenPoint p, Vector2 v) => new(p.X + v.X, p.Y + v.Y);
    public static Vector2 operator -(ScreenPoint p, Vector2 v) => new(p.X - v.X, p.Y - v.Y);
}