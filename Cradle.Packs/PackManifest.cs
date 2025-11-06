using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Cradle.Packs;

public class PackManifest
{
    [JsonPropertyName("format_version")] public string FormatVersion { get; set; } = "2";
    public HeaderInfo Header { get; set; } = new();
    public List<ModuleInfo> Modules { get; set; } = new();
    public List<ScriptModuleDependency>? Dependencies { get; set; }
    public Dictionary<string, object>? Capabilities { get; set; }

    public static PackManifest CreateBehaviorPack(string name, string description, string version, Guid? uuid = null)
    {
        var id = uuid ?? Guid.NewGuid();
        return new PackManifest
        {
            Header = new HeaderInfo
            {
                Name = name,
                Description = description,
                Uuid = id,
                Version = ParseVersion(version),
                MinEngineVersion = new int[] { 1, 20, 0 }
            },
            Modules = new List<ModuleInfo>
            {
                new ModuleInfo
                {
                    Type = "script",
                    Uuid = Guid.NewGuid(),
                    Version = ParseVersion(version),
                    Entry = "scripts/main.js",
                    Language = "javascript"
                }
            },
            Dependencies = new List<ScriptModuleDependency>
            {
                new ScriptModuleDependency { ModuleName = "@minecraft/server", Version = "1.10.0" }
            }
        };
    }

    public static PackManifest CreateResourcePack(string name, string description, string version, Guid? uuid = null)
    {
        var id = uuid ?? Guid.NewGuid();
        return new PackManifest
        {
            Header = new HeaderInfo
            {
                Name = name,
                Description = description,
                Uuid = id,
                Version = ParseVersion(version),
                MinEngineVersion = new int[] { 1, 20, 0 }
            },
            Modules = new List<ModuleInfo>
            {
                new ModuleInfo { Type = "resources", Uuid = Guid.NewGuid(), Version = ParseVersion(version) }
            }
        };
    }

    public static int[] ParseVersion(string v)
    {
        var parts = v.Split('.', StringSplitOptions.RemoveEmptyEntries);
        var res = new int[] { 1, 0, 0 };
        for (int i = 0; i < Math.Min(3, parts.Length); i++)
        {
            if (int.TryParse(parts[i], out var n)) res[i] = n;
        }
        return res;
    }
}

public class HeaderInfo
{
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    [JsonPropertyName("description")] public string Description { get; set; } = "";
    [JsonPropertyName("uuid")] public Guid Uuid { get; set; }
    [JsonPropertyName("version")] public int[] Version { get; set; } = new[] {1,0,0};
    [JsonPropertyName("min_engine_version")] public int[]? MinEngineVersion { get; set; }
}

public class ModuleInfo
{
    [JsonPropertyName("type")] public string Type { get; set; } = ""; // script, data, resources
    [JsonPropertyName("uuid")] public Guid Uuid { get; set; }
    [JsonPropertyName("version")] public int[] Version { get; set; } = new[] {1,0,0};
    [JsonPropertyName("entry")] public string? Entry { get; set; }
    [JsonPropertyName("language")] public string? Language { get; set; }
}

public class ScriptModuleDependency
{
    [JsonPropertyName("module_name")] public string ModuleName { get; set; } = "";
    [JsonPropertyName("version")] public string Version { get; set; } = "1.0.0";
}
