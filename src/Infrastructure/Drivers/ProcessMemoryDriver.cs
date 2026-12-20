using System.Diagnostics;
using System.Runtime.InteropServices;

namespace PubgVisuals.Infrastructure.Drivers;

/// <summary>
/// Read-only process memory driver. Uses OpenProcess + ReadProcessMemory
/// against TslGame.exe. No handle injection, no kernel driver required.
/// </summary>
public sealed class ProcessMemoryDriver : IDisposable
{
    private readonly string _processName;
    private IntPtr _handle;
    private Process? _proc;

    public long Base { get; private set; }

    public ProcessMemoryDriver(string processName) => _processName = processName;

    public bool Attach()
    {
        _proc = Process.GetProcessesByName(Path.GetFileNameWithoutExtension(_processName))
            .FirstOrDefault();
        if (_proc is null) return false;

        _handle = OpenProcess(PROCESS_VM_READ | PROCESS_QUERY_INFORMATION, false, _proc.Id);
        if (_handle == IntPtr.Zero) return false;

        Base = (long)(_proc.MainModule?.BaseAddress ?? 0);
        return Base != 0;
    }

    public T Read<T>(long address) where T : unmanaged
    {
        Span<byte> buf = stackalloc byte[Unsafe.SizeOf<T>()];
        ReadProcessMemory(_handle, (IntPtr)address, buf, buf.Length, out _);
        return MemoryMarshal.Read<T>(buf);
    }

    public string ReadString(long address, int maxLen)
    {
        var buf = new byte[maxLen];
        ReadProcessMemory(_handle, (IntPtr)address, buf, maxLen, out _);
        var idx = Array.IndexOf(buf, (byte)0);
        if (idx < 0) idx = maxLen;
        return System.Text.Encoding.UTF8.GetString(buf, 0, idx);
    }

    public IEnumerable<long> EnumerateActors(long listBase, int count)
    {
        for (int i = 0; i < count; i++)
            yield return Read<long>(listBase + i * 8);
    }

    public void Dispose()
    {
        if (_handle != IntPtr.Zero) CloseHandle(_handle);
        _proc?.Dispose();
    }

    private const int PROCESS_VM_READ = 0x0010;
    private const int PROCESS_QUERY_INFORMATION = 0x0400;

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr OpenProcess(int access, bool inherit, int pid);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool ReadProcessMemory(IntPtr hProcess, IntPtr baseAddr,
        [Out] byte[] buffer, int size, out IntPtr read);

    [DllImport("kernel32.dll")]
    private static extern bool CloseHandle(IntPtr h);
}