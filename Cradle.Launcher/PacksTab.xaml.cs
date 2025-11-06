using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using Cradle.Packs;

namespace Cradle.Launcher;

public partial class PacksTab : UserControl
{
    private readonly PackBuilder _builder = new();
    private readonly PackInstaller _installer = new();

    public PacksTab()
    {
        InitializeComponent();
        OutputDirBox.Text = Path.Combine(Directory.GetCurrentDirectory(), "pack_output");
        Directory.CreateDirectory(OutputDirBox.Text);
    }

    private void OnCreateProject(object sender, RoutedEventArgs e)
    {
        var opt = new PackBuilder.BuildOptions(
            ProjectNameBox.Text, VersionBox.Text, AuthorBox.Text,
            OutputDirBox.Text,
            IncludeTestsCheck.IsChecked == true,
            includeTextureFolder: true,
            CreateCradleModJson: ModJsonCheck.IsChecked == true);
        var root = _builder.CreateProjectScaffold(opt);
        MessageBox.Show($"Project created at: {root}");
    }

    private void OnExportMcPack(object sender, RoutedEventArgs e)
    {
        var folder = PickFolder("Select BP or RP folder to export as .mcpack");
        if (string.IsNullOrEmpty(folder)) return;
        var name = System.IO.Path.GetFileName(folder);
        var path = _builder.BuildMcPack(folder, OutputDirBox.Text, name);
        MessageBox.Show($"Exported: {path}\nClick OK to import in Minecraft.");
        _installer.ImportByShellOpen(path);
    }

    private void OnExportMcAddon(object sender, RoutedEventArgs e)
    {
        var project = PickFolder("Select project root that contains BP and RP");
        if (string.IsNullOrEmpty(project)) return;
        var name = System.IO.Path.GetFileName(project);
        var path = _builder.BuildMcAddon(project, OutputDirBox.Text, name);
        MessageBox.Show($"Exported: {path}\\nClick OK to import in Minecraft.\\nNote: for singleplayer only.");
        _installer.ImportByShellOpen(path);
    }

    private void OnExportMcWorld(object sender, RoutedEventArgs e)
    {
        var project = PickFolder("Select project root that contains BP and RP");
        if (string.IsNullOrEmpty(project)) return;
        var name = System.IO.Path.GetFileName(project);
        var path = WorldTemplateBuilder.BuildMcWorld(project, OutputDirBox.Text, name + " World");
        MessageBox.Show($"Exported: {path}\\nClick OK to import in Minecraft (singleplayer world).\\nNote: for singleplayer only.");
        _installer.ImportByShellOpen(path);
    }

    private void OnImportPack(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog { Filter = "Minecraft Add-on/Pack|*.mcaddon;*.mcpack" };
        if (dlg.ShowDialog() == true)
        {
            _installer.ImportByShellOpen(dlg.FileName);
            // Save to import history
            try
            {
                var history = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Cradle", "import_history.txt");
                Directory.CreateDirectory(Path.GetDirectoryName(history)!);
                File.AppendAllLines(history, new[] { DateTime.Now.ToString("s") + " " + dlg.FileName });
            }
            catch { }
        }
    }

    private void OnOpenPacksFolder(object sender, RoutedEventArgs e)
    {
        _installer.OpenComMojangFolder();
    }

    private static string PickFolder(string title)
    {
        var dlg = new System.Windows.Forms.FolderBrowserDialog { Description = title };
        var res = dlg.ShowDialog();
        return res == System.Windows.Forms.DialogResult.OK ? dlg.SelectedPath : string.Empty;
    }
}
