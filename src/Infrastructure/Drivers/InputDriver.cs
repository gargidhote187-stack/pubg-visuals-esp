using System.Runtime.InteropServices;

namespace PubgVisuals.Infrastructure.Drivers;

/// <summary>
/// Synthesizes relative mouse movement via SendInput. Used by the aim module.
/// </summary>
public sealed class InputDriver
{
    public void MoveMouse(float dx, float dy)
    {
        var input = new INPUT
        {
            type = 0,
            u = new InputUnion
            {
                mi = new MOUSEINPUT
                {
                    dx = (int)Math.Clamp(dx, -60, 60),
                    dy = (int)Math.Clamp(dy, -60, 60),
                    dwFlags = MOUSEEVENTF_MOVE,
                }
            }
        };
        SendInput(1, new[] { input }, Marshal.SizeOf<INPUT>());
    }

    private const uint MOUSEEVENTF_MOVE = 0x0001;

    [StructLayout(LayoutKind.Sequential)]
    private struct INPUT { public uint type; public InputUnion u; }

    [StructLayout(LayoutKind.Explicit)]
    private struct InputUnion
    {
        [FieldOffset(0)] public MOUSEINPUT mi;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MOUSEINPUT
    {
        public int dx, dy;
        public uint mouseData, dwFlags, time;
        public IntPtr dwExtraInfo;
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern uint SendInput(uint n, INPUT[] inputs, int size);
}