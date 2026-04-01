// RULE: cz-dotnet-0007 | P/Invoke Windows APIs
using System; using System.Runtime.InteropServices;
namespace SyntheticLegacyCZDotNetApp.Platform
{
    public class PInvokeWindowsAPIs
    {
        [DllImport("kernel32.dll", SetLastError = true)] private static extern IntPtr GetCurrentProcess(); // VIOLATION cz-dotnet-0007: DllImport("kernel32.dll") — kernel32.dll absent on Linux containers, throws DllNotFoundException
        [DllImport("user32.dll", SetLastError = true)] private static extern int MessageBox(IntPtr h, string t, string c, uint type); // VIOLATION cz-dotnet-0007: DllImport("user32.dll") — Windows GUI library unavailable in Linux containers
        [DllImport("advapi32.dll", SetLastError = true)] private static extern bool LookupAccountName(string sys, string name, byte[] sid, ref int cbSid, System.Text.StringBuilder domain, ref int cbDomain, out int use); // VIOLATION cz-dotnet-0007: DllImport("advapi32.dll") — Windows security library not present in Linux containers
        [DllImport("ntdll.dll")] private static extern int NtQuerySystemInformation(int cls, IntPtr buf, int len, out int ret); // VIOLATION cz-dotnet-0007: DllImport("ntdll.dll") — Windows NT native library absent in Linux containers, DllNotFoundException at runtime
        public IntPtr GetProcess() { return GetCurrentProcess(); } // VIOLATION cz-dotnet-0007: P/Invoke call to kernel32 — fails at runtime in Linux container with DllNotFoundException
        public void ShowDialog(string msg) { MessageBox(IntPtr.Zero, msg, "Alert", 0); } // VIOLATION cz-dotnet-0007: P/Invoke call to user32.MessageBox — Linux container has no GUI subsystem
    }
}
