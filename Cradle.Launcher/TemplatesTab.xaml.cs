using System.IO;
using System.Windows;
using System.Windows.Controls;
using Cradle.Packs;

namespace Cradle.Launcher;

public partial class TemplatesTab : UserControl
{
    private readonly PackBuilder _builder = new();

    public TemplatesTab()
    {
        InitializeComponent();
    }

    private void OnGenerate(object sender, RoutedEventArgs e)
    {
        var name = TemplateNameBox.Text;
        if (string.IsNullOrWhiteSpace(name)) { MessageBox.Show("Enter a name."); return; }
        var outDir = Path.Combine(Directory.GetCurrentDirectory(), "templates_output");
        Directory.CreateDirectory(outDir);

        var selected = (TemplateKindBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? string.Empty;
        var lang = (LanguageBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "JavaScript";
        var apiVer = ServerApiVersionBox.Text?.Trim();
        var opt = new PackBuilder.BuildOptions(name, "1.0.0", "Cradle User", outDir, IncludeTemplateTests: true, IncludeTextureFolder: true, CreateCradleModJson: selected.Contains("mod.json"))
        {
            Language = lang,
            ScriptApiVersion = string.IsNullOrWhiteSpace(apiVer) ? "1.10.0" : apiVer
        };
        var root = _builder.CreateProjectScaffold(opt);

        if (selected.Contains(".mcaddon"))
        {
            var path = _builder.BuildMcAddon(root, outDir, name);
            MessageBox.Show($"Generated and packaged: {path}. You can import this into Minecraft.");
        }
        else if (selected.Contains("Behavior"))
        {
            var path = _builder.BuildMcPack(Path.Combine(root, "BP"), outDir, name + "-BP");
            MessageBox.Show($"Generated BP: {path}");
        }
        else if (selected.Contains("Resource"))
        {
            var path = _builder.BuildMcPack(Path.Combine(root, "RP"), outDir, name + "-RP");
            MessageBox.Show($"Generated RP: {path}");
        }
        else
        {
            MessageBox.Show($"Template generated at: {root}");
        }
    }

    private void OnRunTests(object sender, System.Windows.RoutedEventArgs e)
    {
        var folderDlg = new System.Windows.Forms.FolderBrowserDialog { Description = "Select project root (with package.json)" };
        if (folderDlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
        {
            var root = folderDlg.SelectedPath;
            var pkg = System.IO.Path.Combine(root, "package.json");
            if (!System.IO.File.Exists(pkg)) { MessageBox.Show("package.json not found in selected folder."); return; }
            try
            {
                var psi = new System.Diagnostics.ProcessStartInfo("npm", "test")
                {
                    WorkingDirectory = root,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };
                var p = System.Diagnostics.Process.Start(psi)!;
                p.WaitForExit(60_000);
                var output = p.StandardOutput.ReadToEnd() + "\n" + p.StandardError.ReadToEnd();
                MessageBox.Show(output.Length > 2000 ? output[^2000..] : output, "npm test output");
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Failed to run tests: {ex.Message}");
            }
        }
    }

    private void OnInstallTsToolchain(object sender, System.Windows.RoutedEventArgs e)
    {
        var folderDlg = new System.Windows.Forms.FolderBrowserDialog { Description = "Select project root for TS install" };
        if (folderDlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
        {
            var root = folderDlg.SelectedPath;
            try
            {
                var ok = PackBuilder.InstallTypeScriptToolchain(root);
                MessageBox.Show(ok ? "TypeScript toolchain installed." : "Failed to install TypeScript toolchain. Ensure npm is available.");
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }
    }
}
