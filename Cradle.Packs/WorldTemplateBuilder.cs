using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;

namespace Cradle.Packs;

public static class WorldTemplateBuilder
{
    // Generates a minimal .mcworld containing references to the provided BP/RP manifests.
    // bpManifestPath/rpManifestPath are paths to manifest.json files to read uuids from.
    public static string BuildMcWorld(string projectRoot, string outputDir, string worldName)
    {
        Directory.CreateDirectory(outputDir);
        var outPath = Path.Combine(outputDir, Slug(worldName) + ".mcworld");
        if (File.Exists(outPath)) File.Delete(outPath);

        var bpManifest = Path.Combine(projectRoot, "BP", "manifest.json");
        var rpManifest = Path.Combine(projectRoot, "RP", "manifest.json");

        // Extract UUIDs by regex (simple parse)
        string? bpUuid = TryFindUuid(bpManifest);
        string? rpUuid = TryFindUuid(rpManifest);

        using var fs = File.Open(outPath, FileMode.Create, FileAccess.ReadWrite, FileShare.Read);
        using var zip = new ZipArchive(fs, ZipArchiveMode.Create);

        // levelname.txt
        var nameEntry = zip.CreateEntry("levelname.txt");
        using (var w = new StreamWriter(nameEntry.Open(), Encoding.UTF8)) w.Write(worldName);

        // Attach packs
        if (bpUuid != null)
        {
            var e = zip.CreateEntry("world_behavior_packs.json");
            using var w = new StreamWriter(e.Open(), Encoding.UTF8);
            w.Write("[ { \"pack_id\": \"" + bpUuid + "\", \"version\": [1,0,0] } ]");
        }
        if (rpUuid != null)
        {
            var e = zip.CreateEntry("world_resource_packs.json");
            using var w = new StreamWriter(e.Open(), Encoding.UTF8);
            w.Write("[ { \"pack_id\": \"" + rpUuid + "\", \"version\": [1,0,0] } ]");
        }

        // Placeholder DB files to please importer (empty)
        zip.CreateEntry("db/LOG");

        return outPath;
    }

    private static string? TryFindUuid(string manifestPath)
    {
        if (!File.Exists(manifestPath)) return null;
        var text = File.ReadAllText(manifestPath);
        var idx = text.IndexOf("\"uuid\"", StringComparison.OrdinalIgnoreCase);
        if (idx < 0) return null;
        var q1 = text.IndexOf('"', idx + 6);
        if (q1 < 0) return null;
        var q2 = text.IndexOf('"', q1 + 1);
        if (q2 < 0) return null;
        var q3 = text.IndexOf('"', q2 + 1);
        if (q3 < 0) return null;
        var q4 = text.IndexOf('"', q3 + 1);
        if (q4 < 0) return null;
        return text.Substring(q3 + 1, q4 - (q3 + 1));
    }

    private static string Slug(string s)
    {
        var sb = new StringBuilder();
        foreach (var ch in s)
        {
            if (char.IsLetterOrDigit(ch)) sb.Append(char.ToLowerInvariant(ch));
            else if (ch == ' ' || ch == '-' || ch == '_') sb.Append('-');
        }
        return sb.ToString().Trim('-');
    }
}
