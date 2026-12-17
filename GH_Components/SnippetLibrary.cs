using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Grasshopper;

namespace GrasshopperSnipets.GH_Components
{
    internal static class SnippetLibrary
    {
        private const string RootSetting = "GrasshopperSnipets_Rhino9_SnippetsFolder";

        public static string Root
        {
            get
            {
                string custom = Instances.Settings.GetValue(RootSetting, string.Empty);
                if (Path.IsPathFullyQualified(custom))
                    return custom;

                // The CLR's Assembly.Location is empty when Grasshopper loads a GHA from memory.
                string location = Instances.ComponentServer.FindAssembly(GrasshopperSnipetsInfo.LibraryId)?.Location;
                if (string.IsNullOrEmpty(location))
                    location = typeof(SnippetLibrary).Assembly.Location;

                string folder = Path.GetDirectoryName(location);
                return Path.Combine(string.IsNullOrEmpty(folder) ? Folders.DefaultAssemblyFolder : folder, "Snippets");
            }
        }

        public static void SetRoot(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                Instances.Settings.DeleteValue(RootSetting);
            else
                Instances.Settings.SetValue(RootSetting, Path.GetFullPath(path));

            Instances.Settings.WritePersistentSettings();
        }

        public static IEnumerable<string> EnumerateFiles(string folder)
        {
            var options = new EnumerationOptions
            {
                RecurseSubdirectories = true,
                IgnoreInaccessible = true,
                AttributesToSkip = FileAttributes.Hidden | FileAttributes.System | FileAttributes.ReparsePoint
            };
            return Directory.EnumerateFiles(folder, "*", options)
                .Where(path => ".gh".Equals(Path.GetExtension(path), StringComparison.OrdinalIgnoreCase)
                    || ".ghx".Equals(Path.GetExtension(path), StringComparison.OrdinalIgnoreCase))
                .OrderBy(path => path, StringComparer.OrdinalIgnoreCase);
        }
    }
}
