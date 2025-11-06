using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using System.Windows.Media.Imaging;

namespace Cradle.Launcher;

public partial class TextureEditorTab : UserControl
{
    private BitmapImage? _current;

    public TextureEditorTab()
    {
        InitializeComponent();
    }

    private void OnOpen(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog { Filter = "PNG Image|*.png" };
        if (dlg.ShowDialog() == true)
        {
            var img = new BitmapImage();
            using (var fs = File.OpenRead(dlg.FileName))
            {
                img.BeginInit();
                img.CacheOption = BitmapCacheOption.OnLoad;
                img.StreamSource = fs;
                img.EndInit();
            }
            _current = img;
            PreviewImage.Source = img;
        }
    }

    private void OnSave(object sender, RoutedEventArgs e)
    {
        if (_current == null) { MessageBox.Show("Open an image first."); return; }
        var dlg = new SaveFileDialog { Filter = "PNG Image|*.png", InitialDirectory = Directory.Exists(TargetFolderBox.Text) ? TargetFolderBox.Text : null };
        if (dlg.ShowDialog() == true)
        {
            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(_current));
            using var fs = File.Open(dlg.FileName, FileMode.Create);
            encoder.Save(fs);
            MessageBox.Show($"Saved: {dlg.FileName}");
        }
    }

    private void OnBrowseTarget(object sender, RoutedEventArgs e)
    {
        var dlg = new System.Windows.Forms.FolderBrowserDialog { Description = "Select RP/textures target folder" };
        if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
        {
            TargetFolderBox.Text = dlg.SelectedPath;
        }
    }
}
