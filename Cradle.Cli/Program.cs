using System;
using System.IO;
using System.Linq;
using Cradle.Packs;

namespace Cradle.Cli;

internal static class Program
{
    static int Main(string[] args)
    {
        if (args.Length == 0 || args[0] is "-h" or "--help") return Help();
        var cmd = args[0];
        var rest = args.Skip(1).ToArray();
        try
        {
            return cmd switch
            {
                "init" => CmdInit(rest),
                "build" => CmdBuild(rest),
                "pack" => CmdPack(rest),
                "import" => CmdImport(rest),
                "validate" => CmdValidate(rest),
                "version" => CmdVersion(rest),
                _ => Help()
            };
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            return 1;
        }
    }

    static int Help()
    {
        Console.WriteLine("cradle CLI\nCommands: init, build, pack, import, validate, version");
        return 0;
    }

    static int CmdInit(string[] args)
    {
        var name = args.FirstOrDefault() ?? "CradlePack";
        var outDir = Directory.GetCurrentDirectory();
        var builder = new PackBuilder();
        var opt = new PackBuilder.BuildOptions(name, "1.0.0", Environment.UserName, outDir, true, true, true);
        builder.CreateProjectScaffold(opt);
        Console.WriteLine($"Initialized project at {Path.Combine(outDir, name)}");
        return 0;
    }

    static int CmdBuild(string[] args)
    {
        var root = args.FirstOrDefault() ?? Directory.GetCurrentDirectory();
        var tsconfig = Path.Combine(root, "tsconfig.json");
        if (File.Exists(tsconfig)) PackBuilder.TryTranspileTypeScript(root);
        Console.WriteLine("Build complete.");
        return 0;
    }

    static int CmdPack(string[] args)
    {
        if (args.Length < 2) { Console.WriteLine("Usage: cradle pack <projectRoot> <mcpack|mcaddon|mcworld>"); return 1; }
        var root = args[0]; var kind = args[1];
        var outDir = Path.Combine(root, "out");
        Directory.CreateDirectory(outDir);
        var pb = new PackBuilder();
        string path = kind switch
        {
            "mcpack" => pb.BuildMcPack(Path.Combine(root, "BP"), outDir, Path.GetFileName(root) + "-BP"),
            "mcaddon" => pb.BuildMcAddon(root, outDir, Path.GetFileName(root)),
            "mcworld" => WorldTemplateBuilder.BuildMcWorld(root, outDir, Path.GetFileName(root)),
            _ => throw new ArgumentException("unknown kind")
        };
        Console.WriteLine(path);
        return 0;
    }

    static int CmdImport(string[] args)
    {
        if (args.Length < 1) { Console.WriteLine("Usage: cradle import <path.mcpack|.mcaddon|.mcworld>"); return 1; }
        var pi = new PackInstaller();
        pi.ImportByShellOpen(args[0]);
        return 0;
    }

    static int CmdValidate(string[] args)
    {
        var root = args.FirstOrDefault() ?? Directory.GetCurrentDirectory();
        var res = PackValidator.ValidateProject(root);
        if (!res.Ok)
        {
            Console.Error.WriteLine(string.Join(Environment.NewLine, res.Errors));
            if (res.Warnings.Count > 0) Console.Error.WriteLine(string.Join(Environment.NewLine, res.Warnings));
            return 1;
        }
        if (res.Warnings.Count > 0) Console.WriteLine(string.Join(Environment.NewLine, res.Warnings));
        Console.WriteLine("OK");
        return 0;
    }

    static int CmdVersion(string[] args)
    {
        var env = Environment.GetEnvironmentVariable("MINECRAFT_BEDROCK_VERSION");
        if (!string.IsNullOrEmpty(env)) { Console.WriteLine(env); return 0; }
        if (args.Length > 0 && File.Exists(args[0]))
        {
            var text = File.ReadAllText(args[0]);
            var m = System.Text.RegularExpressions.Regex.Match(text, @"\d+\.\d+\.\d+");
            if (m.Success) { Console.WriteLine(m.Value); return 0; }
        }
        Console.WriteLine("unknown");
        return 0;
    }
}
