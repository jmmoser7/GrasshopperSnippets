using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace GrasshopperSnipets.GH_Components
{
    internal class ProjectToolsTagManifest
    {
        public const string FileName = "ProjectToolsTags.csv";

        private const string ScriptColumnName = "script";
        private const string TagsColumnName = "tags";
        private const string AvailableTagsRowName = "__available_tags__";

        private readonly Dictionary<string, List<string>> _scriptTags;

        private ProjectToolsTagManifest(string filePath)
        {
            FilePath = filePath;
            Tags = new List<string>();
            _scriptTags = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
        }

        public string FilePath { get; private set; }
        public List<string> Tags { get; private set; }

        public static ProjectToolsTagManifest Load(string templatePath)
        {
            ProjectToolsTagManifest manifest = new ProjectToolsTagManifest(GetManifestPath(templatePath));
            if (string.IsNullOrEmpty(templatePath) || !File.Exists(manifest.FilePath))
            {
                return manifest;
            }

            string[] lines = File.ReadAllLines(manifest.FilePath);
            if (lines.Length == 0)
            {
                return manifest;
            }

            List<string> headers = ParseCsvLine(lines[0]);
            int scriptColumn = GetColumnIndex(headers, ScriptColumnName, "filename", "file");
            int tagsColumn = GetColumnIndex(headers, TagsColumnName, "tag");
            if (scriptColumn < 0 || tagsColumn < 0)
            {
                return manifest;
            }

            for (int rowIndex = 1; rowIndex < lines.Length; rowIndex++)
            {
                List<string> values = ParseCsvLine(lines[rowIndex]);
                string scriptName = GetValue(values, scriptColumn);
                if (string.IsNullOrWhiteSpace(scriptName))
                {
                    continue;
                }

                List<string> tags = SplitTags(GetValue(values, tagsColumn));
                foreach (string tag in tags)
                {
                    manifest.AddTag(tag);
                }

                if (string.Equals(scriptName, AvailableTagsRowName, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                manifest._scriptTags[Path.GetFileName(scriptName.Trim())] = tags;
            }

            return manifest;
        }

        public static string GetManifestPath(string templatePath)
        {
            return Path.Combine(templatePath ?? string.Empty, FileName);
        }

        public List<string> GetTags(string scriptName)
        {
            List<string> tags;
            if (!_scriptTags.TryGetValue(Path.GetFileName(scriptName), out tags))
            {
                return new List<string>();
            }

            return new List<string>(tags);
        }

        public List<ProjectToolsTagChip> GetAllChips()
        {
            return Tags
                .OrderBy(tag => tag, StringComparer.OrdinalIgnoreCase)
                .Select(tag => new ProjectToolsTagChip(tag))
                .ToList();
        }

        public void AddTag(string tag)
        {
            string cleanTag = CleanToken(tag);
            if (!string.IsNullOrEmpty(cleanTag) && !HasTag(cleanTag))
            {
                Tags.Add(cleanTag);
                Tags.Sort(StringComparer.OrdinalIgnoreCase);
            }
        }

        public void AddTagToScript(string scriptName, string tag)
        {
            string cleanTag = CleanToken(tag);
            if (string.IsNullOrEmpty(scriptName) || string.IsNullOrEmpty(cleanTag))
            {
                return;
            }

            AddTag(cleanTag);
            List<string> tags = GetOrCreateScriptTags(Path.GetFileName(scriptName));

            if (!tags.Any(value => string.Equals(value, cleanTag, StringComparison.OrdinalIgnoreCase)))
            {
                tags.Add(cleanTag);
                tags.Sort(StringComparer.OrdinalIgnoreCase);
            }
        }

        public void RemoveTagFromScript(string scriptName, string tag)
        {
            List<string> tags;
            if (!_scriptTags.TryGetValue(Path.GetFileName(scriptName), out tags))
            {
                return;
            }

            tags.RemoveAll(value => string.Equals(value, tag, StringComparison.OrdinalIgnoreCase));
        }

        public bool HasTag(string tag)
        {
            return Tags.Any(existingTag => string.Equals(existingTag, tag, StringComparison.OrdinalIgnoreCase));
        }

        public bool ScriptHasTag(string scriptName, string tag)
        {
            List<string> tags;
            return _scriptTags.TryGetValue(Path.GetFileName(scriptName), out tags) &&
                tags.Any(value => string.Equals(value, tag, StringComparison.OrdinalIgnoreCase));
        }

        public void Save()
        {
            string directory = Path.GetDirectoryName(FilePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            List<string> lines = new List<string>();
            lines.Add(WriteCsvLine(new[] { ScriptColumnName, TagsColumnName }));
            lines.Add(WriteCsvLine(new[] { AvailableTagsRowName, string.Join(";", Tags) }));

            foreach (string scriptName in _scriptTags.Keys.OrderBy(name => name, StringComparer.OrdinalIgnoreCase))
            {
                lines.Add(WriteCsvLine(new[] { scriptName, string.Join(";", _scriptTags[scriptName]) }));
            }

            File.WriteAllLines(FilePath, lines);
        }

        private List<string> GetOrCreateScriptTags(string scriptName)
        {
            List<string> tags;
            if (!_scriptTags.TryGetValue(scriptName, out tags))
            {
                tags = new List<string>();
                _scriptTags[scriptName] = tags;
            }

            return tags;
        }

        private static int GetColumnIndex(List<string> headers, params string[] acceptedNames)
        {
            for (int i = 0; i < headers.Count; i++)
            {
                string normalizedHeader = NormalizeHeader(headers[i]);
                if (acceptedNames.Any(name => string.Equals(name, normalizedHeader, StringComparison.OrdinalIgnoreCase)))
                {
                    return i;
                }
            }

            return -1;
        }

        private static string GetValue(List<string> values, int index)
        {
            return index >= 0 && index < values.Count ? values[index] : string.Empty;
        }

        private static string NormalizeHeader(string header)
        {
            return new string((header ?? string.Empty).Where(char.IsLetterOrDigit).ToArray()).ToLowerInvariant();
        }

        private static string CleanToken(string value)
        {
            return (value ?? string.Empty).Trim();
        }

        private static List<string> SplitTags(string value)
        {
            return (value ?? string.Empty)
                .Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(CleanToken)
                .Where(cleanValue => !string.IsNullOrEmpty(cleanValue))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(cleanValue => cleanValue, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        private static List<string> ParseCsvLine(string line)
        {
            List<string> values = new List<string>();
            bool inQuotes = false;
            string value = string.Empty;

            for (int i = 0; i < (line ?? string.Empty).Length; i++)
            {
                char character = line[i];
                if (character == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        value += '"';
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (character == ',' && !inQuotes)
                {
                    values.Add(value.Trim());
                    value = string.Empty;
                }
                else
                {
                    value += character;
                }
            }

            values.Add(value.Trim());
            return values;
        }

        private static string WriteCsvLine(IEnumerable<string> values)
        {
            return string.Join(",", values.Select(EscapeCsvValue));
        }

        private static string EscapeCsvValue(string value)
        {
            string safeValue = value ?? string.Empty;
            if (safeValue.IndexOfAny(new[] { ',', '"', '\r', '\n' }) < 0)
            {
                return safeValue;
            }

            return "\"" + safeValue.Replace("\"", "\"\"") + "\"";
        }
    }

    internal class ProjectToolsTagChip
    {
        public ProjectToolsTagChip(string name)
        {
            Name = name;
        }

        public string Name { get; private set; }

        public override string ToString()
        {
            return Name;
        }
    }
}
