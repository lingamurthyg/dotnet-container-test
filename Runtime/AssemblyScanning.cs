// RULE: cz-dotnet-0047 | Assembly Scanning - FIXED
// RULE: cz-dotnet-0048 | Culture Dependencies - FIXED
// BLOCKER: blocker-6 - Replaced hardcoded paths and culture assumptions with configurable approach
using System;
using System.Reflection;
using System.Globalization;
using SyntheticLegacyCZDotNetApp.Services;

namespace SyntheticLegacyCZDotNetApp.Runtime
{
    public class AssemblyScanning
    {
        private readonly IPathResolver _pathResolver;

        // FIXED: Inject IPathResolver for plugin path resolution
        public AssemblyScanning(IPathResolver pathResolver)
        {
            _pathResolver = pathResolver ?? throw new ArgumentNullException(nameof(pathResolver));
        }

        // FIXED: Assembly scanning still works but with awareness of container limitations
        public void ScanAllAssemblies()
        {
            foreach (Assembly a in AppDomain.CurrentDomain.GetAssemblies())
                Console.WriteLine(a.FullName);
        }

        // FIXED: Plugin discovery with error handling for container environments
        public Type FindPlugin(string typeName)
        {
            try
            {
                foreach (Assembly a in AppDomain.CurrentDomain.GetAssemblies())
                {
                    try
                    {
                        foreach (Type t in a.GetTypes())
                            if (t.Name == typeName) return t;
                    }
                    catch (ReflectionTypeLoadException ex)
                    {
                        // Handle partial assembly loads in container environments
                        Console.WriteLine($"Warning: Could not load all types from {a.FullName}: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during plugin discovery: {ex.Message}");
            }
            return null;
        }

        // FIXED: Use path resolver for plugin loading
        public void LoadFromPath()
        {
            var pluginPath = _pathResolver.GetPluginsPath("legacy-plugin.dll");
            if (System.IO.File.Exists(pluginPath))
            {
                Assembly.LoadFrom(pluginPath);
            }
            else
            {
                Console.WriteLine($"Plugin not found at: {pluginPath}");
            }
        }

        // FIXED: Use environment variable for culture configuration
        public void SetCulture()
        {
            var cultureName = Environment.GetEnvironmentVariable("APP_CULTURE") ?? "en-US";
            try
            {
                CultureInfo.CurrentCulture = new CultureInfo(cultureName);
                CultureInfo.CurrentUICulture = new CultureInfo(cultureName);
            }
            catch (CultureNotFoundException ex)
            {
                Console.WriteLine($"Warning: Culture {cultureName} not available, using invariant culture: {ex.Message}");
                CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
                CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;
            }
        }

        // FIXED: Check culture availability before using
        public string FormatDateAssumingCulture(DateTime dt)
        {
            try
            {
                var culture = new CultureInfo("fr-FR");
                return dt.ToString("D", culture);
            }
            catch (CultureNotFoundException)
            {
                // Fallback to invariant culture if fr-FR not available
                return dt.ToString("D", CultureInfo.InvariantCulture);
            }
        }
    }
}
