using System;
using System.Diagnostics;
using System.IO;

namespace Cradle.Packs;

public class PackInstaller
{
    public void ImportByShellOpen(string path)
    {
        // Open .mcpack/.mcaddon with default handler (Minecraft) for import.
        var psi = new ProcessStartInfo(path) { UseShellExecute = true };
        Process.Start(psi);
    }

    public void OpenComMojangFolder()
    {
        var dir = GuessComMojangPath();
        if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir))
        {
            Process.Start(new ProcessStartInfo(dir) { UseShellExecute = true });
        }
    }

    // Best-effort guess; user can override in UI
    public string GuessComMojangPath()
    {
        // Common Windows Bedrock UWP location (subject to change per install)
        var local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var baseDir = Path.Combine(local, "Packages");
        if (Directory.Exists(baseDir))
        {
            foreach (var d in Directory.GetDirectories(baseDir, "*Minecraft*", SearchOption.TopDirectoryOnly))
            {
                var com = Path.Combine(d, "LocalState", "games", "com.mojang");
                if (Directory.Exists(com)) return com;
            }
        }
        return string.Empty;
    }
}
