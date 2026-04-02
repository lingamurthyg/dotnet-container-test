// RULE: cz-dotnet-0045 | User Profile Dependencies - FIXED
// BLOCKER: blocker-26 - Replaced user profile paths with application-owned directories
using System;
using System.IO;
using SyntheticLegacyCZDotNetApp.Services;

namespace SyntheticLegacyCZDotNetApp.Runtime
{
    public class UserProfileDependencies
    {
        private readonly IPathResolver _pathResolver;

        // FIXED: Inject IPathResolver for application-owned directories
        public UserProfileDependencies(IPathResolver pathResolver)
        {
            _pathResolver = pathResolver ?? throw new ArgumentNullException(nameof(pathResolver));
        }

        // FIXED: Use application documents path instead of user documents
        public string GetUserDocuments()
        {
            return _pathResolver.GetUserDocumentsPath();
        }

        // FIXED: Use application temp path instead of user local app data
        public string GetUserTemp()
        {
            return _pathResolver.GetTempPath();
        }

        // FIXED: Write to application-owned directory
        public void WriteToUserProfile(string file, string data)
        {
            var path = _pathResolver.GetApplicationDataPath(file);
            File.WriteAllText(path, data);
        }

        // FIXED: Use application data path for roaming data
        public string GetRoamingData()
        {
            return _pathResolver.GetApplicationDataPath();
        }
    }
}
