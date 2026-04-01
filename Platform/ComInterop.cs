// RULE: cz-dotnet-0014 | COM Interop
using System; using System.Runtime.InteropServices;
namespace SyntheticLegacyCZDotNetApp.Platform
{
    [ComImport, Guid("00000000-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] // VIOLATION cz-dotnet-0014: [ComImport] attribute — COM components do not exist on Linux containers, throws COMException at runtime
    public interface ILegacyComponent { void Init(string config); string Process(string input); }

    public class ComInterop
    {
        public object CreateExcelApp()
        {
            Type t = Type.GetTypeFromProgID("Excel.Application"); // VIOLATION cz-dotnet-0014: Type.GetTypeFromProgID — COM ProgID lookup requires Windows COM registry, returns null on Linux containers
            return Activator.CreateInstance(t); // VIOLATION cz-dotnet-0014: Activator.CreateInstance from COM ProgID type — throws NullReferenceException on Linux because ProgID returns null
        }
        public void ReleaseComObject(object obj) { Marshal.ReleaseComObject(obj); } // VIOLATION cz-dotnet-0014: Marshal.ReleaseComObject — COM object lifecycle management unavailable on Linux containers
        public object CreateFromClsid()
        {
            Type t = Type.GetTypeFromCLSID(new Guid("12345678-1234-1234-1234-123456789ABC")); // VIOLATION cz-dotnet-0014: Type.GetTypeFromCLSID — CLSID lookup requires Windows COM registry, not present in Linux containers
            return Activator.CreateInstance(t); // VIOLATION cz-dotnet-0014: creating COM instance from CLSID — fails with COMException in Linux containers
        }
        public int GetHResult(Exception ex) { return Marshal.GetHRForException(ex); } // VIOLATION cz-dotnet-0014: Marshal.GetHRForException — COM HRESULT error model not applicable in Linux containers
    }
}
