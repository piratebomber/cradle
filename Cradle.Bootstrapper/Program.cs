using System;
using System.Diagnostics;
using System.IO;

namespace Cradle.Bootstrapper;

internal static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        try
        {
            // Try to locate cradle_host.exe
            var cwd = Directory.GetCurrentDirectory();
            var hostPath = Path.Combine(cwd, "build", "bin", "cradle_host.exe");
            if (!File.Exists(hostPath))
            {
                hostPath = FindFileUpwards(cwd, "cradle_host.exe") ?? hostPath;
            }
            if (File.Exists(hostPath))
            {
                Process.Start(new ProcessStartInfo(hostPath) { WorkingDirectory = Path.GetDirectoryName(hostPath)! });
            }
            else
            {
                Console.Error.WriteLine("cradle_host.exe not found. Build the C++ project first.");
            }

            // Open Minecraft via URI protocol if available
            try
            {
                Process.Start(new ProcessStartInfo("minecraft://") { UseShellExecute = true });
            }
            catch { /* ignore if not available */ }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Bootstrapper error: {ex.Message}");
        }
    }

    private static string? FindFileUpwards(string startDir, string fileName)
    {
        var dir = new DirectoryInfo(startDir);
        while (dir != null)
        {
            var found = Path.Combine(dir.FullName, fileName);
            if (File.Exists(found)) return found;
            foreach (var f in Directory.EnumerateFiles(dir.FullName, fileName, SearchOption.AllDirectories))
            {
                return f;
            }
            dir = dir.Parent;
        }
        return null;
    }
}
