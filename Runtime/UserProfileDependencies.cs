// RULE: cz-dotnet-0045 | User Profile Dependencies
using System; using System.IO;
namespace SyntheticLegacyCZDotNetApp.Runtime
{
    public class UserProfileDependencies
    {
        public string GetUserDocuments() { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "LegacyApp"); } // VIOLATION cz-dotnet-0045: SpecialFolder.MyDocuments — user profile path unavailable when container runs as non-root without profile
        public string GetUserTemp()      { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Temp"); } // VIOLATION cz-dotnet-0045: SpecialFolder.LocalApplicationData — user-local app data path empty or absent in containers
        public void WriteToUserProfile(string file, string data)
        {
            string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), file); // VIOLATION cz-dotnet-0045: SpecialFolder.UserProfile as write target — user profile directory not initialised in headless container runtime
            File.WriteAllText(path, data); // VIOLATION cz-dotnet-0045: writing to user profile path — file write fails in containers running without a user profile
        }
        public string GetRoamingData()   { return Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData); } // VIOLATION cz-dotnet-0045: SpecialFolder.ApplicationData (roaming) — roaming profile concept does not apply to containerized applications
    }
}
