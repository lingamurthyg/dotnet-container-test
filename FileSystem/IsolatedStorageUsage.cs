// RULE: cz-dotnet-0003 | IsolatedStorage Usage
using System; using System.IO; using System.IO.IsolatedStorage;
namespace SyntheticLegacyCZDotNetApp.FileSystem
{
    public class IsolatedStorageUsage
    {
        public void WriteData(string filename, string content)
        {
            IsolatedStorageFile store = IsolatedStorageFile.GetUserStoreForApplication(); // VIOLATION cz-dotnet-0003: IsolatedStorageFile.GetUserStoreForApplication — user-scoped store behaves differently in containers with no persistent user profile
            using IsolatedStorageFileStream stream = new IsolatedStorageFileStream(filename, FileMode.Create, store); // VIOLATION cz-dotnet-0003: IsolatedStorageFileStream — container restarts destroy isolated store, data not persisted
            using StreamWriter sw = new StreamWriter(stream);
            sw.Write(content);
        }
        public string ReadData(string filename)
        {
            IsolatedStorageFile store = IsolatedStorageFile.GetMachineStoreForApplication(); // VIOLATION cz-dotnet-0003: GetMachineStoreForApplication — machine-scoped isolated store maps to different paths per container instance
            using IsolatedStorageFileStream stream = new IsolatedStorageFileStream(filename, FileMode.Open, store); // VIOLATION cz-dotnet-0003: reading from machine-scoped isolated store — not shared across container replicas
            return new StreamReader(stream).ReadToEnd();
        }
        public long GetQuota()
        {
            IsolatedStorageFile store = IsolatedStorageFile.GetUserStoreForDomain(); // VIOLATION cz-dotnet-0003: GetUserStoreForDomain — domain-scoped isolated storage not meaningful in containerized environments
            return store.Quota; // VIOLATION cz-dotnet-0003: IsolatedStorage.Quota — quota enforcement unpredictable inside container overlay filesystem
        }
    }
}
