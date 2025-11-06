using System;
using System.Collections.Generic;
using System.IO;

namespace Cradle.Packs;

public static class PackValidator
{
    public sealed record Result(bool Ok, List<string> Errors, List<string> Warnings)
    {
        public static Result Success() => new(true, new(), new());
    }

    public static Result ValidateProject(string projectRoot)
    {
        var errors = new List<string>();
        var warnings = new List<string>();
        var bp = Path.Combine(projectRoot, "BP");
        var rp = Path.Combine(projectRoot, "RP");
        if (!Directory.Exists(bp)) errors.Add("Missing BP/");
        if (!Directory.Exists(rp)) warnings.Add("Missing RP/ (optional)");
        if (Directory.Exists(bp)) ValidateManifest(Path.Combine(bp, "manifest.json"), errors, warnings, expectScriptModule: true);
        if (Directory.Exists(rp)) ValidateManifest(Path.Combine(rp, "manifest.json"), errors, warnings, expectScriptModule: false);
        return new(errors.Count == 0, errors, warnings);
    }

    private static void ValidateManifest(string manifestPath, List<string> errors, List<string> warnings, bool expectScriptModule)
    {
        if (!File.Exists(manifestPath)) { errors.Add($"Missing {manifestPath}"); return; }
        var text = File.ReadAllText(manifestPath);
        if (!text.Contains("\"uuid\"")) errors.Add($"{manifestPath}: missing header.uuid");
        if (!text.Contains("\"version\"")) warnings.Add($"{manifestPath}: missing version");
        if (expectScriptModule && !text.Contains("\"script\"")) warnings.Add($"{manifestPath}: expected a script module");
        if (expectScriptModule && !text.Contains("@minecraft/server")) warnings.Add($"{manifestPath}: missing @minecraft/server dependency");
    }
}
