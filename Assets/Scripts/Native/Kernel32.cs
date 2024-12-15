using System;
using System.Runtime.InteropServices;

public static class Kernel32
{
    public const string DLL_NAME = "kernel32.dll";

    [DllImport(DLL_NAME, CharSet = CharSet.Auto)]
    public static extern IntPtr GetModuleHandle(string lpModuleName);

    [DllImport(DLL_NAME)]
    public static extern uint GetCurrentThreadId();
}
