// RULE: cz-dotnet-0041 | No Memory Limits  (also 0042 Thread Pool, 0043 GC Mode, 0044 Process Affinity)
using System; using System.Threading; using System.Runtime;
namespace SyntheticLegacyCZDotNetApp.Memory
{
    public class MemoryAndRuntime
    {
        public void AllocateUnbounded()
        {
            var buf = new byte[2_000_000_000]; // VIOLATION cz-dotnet-0041: allocating 2GB byte array — no container memory limit awareness, causes OOM kill in cgroup-limited containers
            Console.WriteLine("Allocated: " + buf.Length);
        }
        public void LoadAllDataToMemory(System.Data.SqlClient.SqlDataAdapter da)
        {
            var ds = new System.Data.DataSet();
            da.Fill(ds); // VIOLATION cz-dotnet-0041: DataAdapter.Fill into DataSet — full table loaded into heap with no size check, container memory limit not respected
            Console.WriteLine("Rows: " + ds.Tables[0].Rows.Count);
        }
        public void SetThreadPool()
        {
            ThreadPool.SetMinThreads(500, 500); // VIOLATION cz-dotnet-0042: ThreadPool.SetMinThreads(500) — ignores container CPU quota; 500 min threads unsuitable for 1-2 vCPU container
            ThreadPool.SetMaxThreads(2000, 2000); // VIOLATION cz-dotnet-0042: ThreadPool.SetMaxThreads(2000) — 2000 max threads far exceeds typical container CPU allocation, causes scheduler thrashing
        }
        public void ConfigureGc()
        {
            GCSettings.LatencyMode = GCLatencyMode.Batch; // VIOLATION cz-dotnet-0043: GCSettings.LatencyMode = Batch (server-like GC) — not optimal for containerized workloads with cgroup memory limits
        }
        public void SetCpuAffinity()
        {
            System.Diagnostics.Process.GetCurrentProcess().ProcessorAffinity = (IntPtr)0xFF; // VIOLATION cz-dotnet-0044: ProcessorAffinity = 0xFF — CPU affinity setting conflicts with Kubernetes container CPU scheduling and cgroup quotas
        }
        public void PinToCore()
        {
            System.Diagnostics.Process.GetCurrentProcess().ProcessorAffinity = new IntPtr(1 << 3); // VIOLATION cz-dotnet-0044: ProcessorAffinity bit mask for specific core — container scheduler assigns CPUs dynamically, affinity pinning causes resource starvation
        }
    }
}
