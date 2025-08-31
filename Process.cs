using System;
using System.Runtime.InteropServices;
using System.Diagnostics;


static class SystemMemory
{
    public const uint PROCESS_VM_READ = 0x0010;
    public const uint PROCESS_VM_WRITE = 0x0020;
    public const uint PROCESS_VM_OPERATION = 0x0008;
    public const uint PROCESS_ALL_ACCESS = 0x1F0FFF;

    [DllImport("kernel32.dll", SetLastError = true)]
    public static extern IntPtr OpenProcess(uint processAccess, bool bInheritHandle, int processId);

    [DllImport("kernel32.dll", SetLastError = true)]
    public static extern bool ReadProcessMemory(
        IntPtr hProcess,
        IntPtr lpBaseAddress,
        [Out] byte[] lpBuffer,
        int dwSize,
        out int lpNumberOfBytesRead);

    [DllImport("kernel32.dll", SetLastError = true)]
    public static extern bool WriteProcessMemory(
        IntPtr hProcess,
        IntPtr lpBaseAddress,
        byte[] lpBuffer,
        int nSize,
        out int lpNumberOfBytesWritten);

    [DllImport("kernel32.dll", SetLastError = true)]
    public static extern bool CloseHandle(IntPtr hObject);
}


class Process
{
    public IntPtr _handle { get; private set; }
    public bool _status { get; private set; }

    public Process(string exeName, string permissionLevel)
    {
        int pid = PidFromExeName(exeName);
        switch (permissionLevel.ToLower())
        {
            case "read":
                _handle = SystemMemory.OpenProcess(SystemMemory.PROCESS_VM_READ, false, pid);
                break;
            case "write":
                _handle = SystemMemory.OpenProcess(SystemMemory.PROCESS_VM_WRITE, false, pid);
                break;
            case "all":
                Console.WriteLine("ALL SELECTED");
                try
                {
                    _handle = SystemMemory.OpenProcess(SystemMemory.PROCESS_ALL_ACCESS, false, pid);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex);
                }
                break;
        }

        Console.WriteLine("Success Getting Handle to: ");
        Console.WriteLine($"Process ID: {pid}");
        Console.WriteLine($"Process name: {exeName}");
        Console.WriteLine($"Handle name: {_handle}");
        
    }

    private int PidFromExeName(string exeName)
    {
        var processes = System.Diagnostics.Process.GetProcessesByName(System.IO.Path.GetFileNameWithoutExtension(exeName));
        if (processes.Length == 0)
            return -1;

        return processes[0].Id;
    }

    public void Close()
    {
        if (_handle != IntPtr.Zero)
        {
            SystemMemory.CloseHandle(_handle);
            _handle = IntPtr.Zero;
            _status = false;
        }
    }

    public T ReadMemory<T>(IntPtr addr)
    {
        int size = Marshal.SizeOf<T>();
        byte[] buffer = new byte[size];
        bool res = SystemMemory.ReadProcessMemory(_handle, addr, buffer, size, out int bytesRead);
        if (!res || bytesRead != size)
            throw new Exception("Failed to read memory.");

        GCHandle handle = GCHandle.Alloc(buffer, GCHandleType.Pinned);
        T value = Marshal.PtrToStructure<T>(handle.AddrOfPinnedObject());
        handle.Free();
        return value;
    }

    public int WriteMemory<T>(IntPtr address, T value)
    {
        int size = Marshal.SizeOf<T>();
        byte[] buffer = new byte[size];

        GCHandle handle = GCHandle.Alloc(buffer, GCHandleType.Pinned);
        Marshal.StructureToPtr(value, handle.AddrOfPinnedObject(), false);
        handle.Free();

        if (!SystemMemory.WriteProcessMemory(_handle, address, buffer, buffer.Length, out int bytesWritten) || bytesWritten != buffer.Length)
            throw new Exception("Failed to write memory.");

        return bytesWritten;
    }
}
