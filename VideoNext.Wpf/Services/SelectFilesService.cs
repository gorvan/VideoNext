using Microsoft.Win32;
using System.IO;

namespace VideoNext.Wpf.Services;

public sealed class SelectFilesService
{ 
    public (List<string> files, int selectedIndex) SelectFiles()
    {
        var dialog = new OpenFileDialog
        {
            Title = "Open video file",
            Filter = "Video files|*.mp4;*.mkv;*.avi;*.mov;*.wmv;*.webm|All files|*.*"
        };

        if (dialog.ShowDialog() != true)
        {
            return (new List<string>(), -1);
        }

        string selectedFilePath = dialog.FileName;

        if (string.IsNullOrWhiteSpace(selectedFilePath))
        {
            return (new List<string>(), -1);
        }

        string directoryPath = System.IO.Path.GetDirectoryName(selectedFilePath);

        if (string.IsNullOrWhiteSpace(directoryPath))
        {
            return (new List<string>(), -1);
        }

        try
        {
            string[] videoExtensions = [".mp4", ".mkv", ".avi", ".mov", ".wmv", ".webm"];
            List<string> videoFiles = Directory.GetFiles(directoryPath)
                .Where(f => videoExtensions.Contains(System.IO.Path.GetExtension(f).ToLowerInvariant()))
                .ToList();
            
            int selectedIndex = videoFiles.IndexOf(selectedFilePath);

            return (videoFiles, selectedIndex);
        }
        catch (IOException)
        {
            return (new List<string>(), -1);
        }
    }
}
