using Microsoft.Win32;
using System.IO;
using Path = System.IO.Path;

namespace VideoNext.Wpf.Services;

public sealed class SelectFilesService
{
    private static readonly string[] VideoExtensions = [".mp4", ".mkv", ".avi", ".mov", ".wmv", ".webm"];

    public (List<string> files, int selectedIndex) SelectFiles()
    {
        var dialog = new OpenFileDialog
        {
            Title = "Open video file",
            Filter = $"Video files|*{string.Join(";*.", VideoExtensions)}|All files|*.*"
        };

        if (dialog.ShowDialog() != true)
        {
            return ([], -1);
        }

        string selectedFilePath = dialog.FileName;

        if (string.IsNullOrWhiteSpace(selectedFilePath))
        {
            return ([], -1);
        }

        string? directoryPath = Path.GetDirectoryName(selectedFilePath);

        if (string.IsNullOrWhiteSpace(directoryPath))
        {
            return ([], -1);
        }

        try
        {
            List<string> videoFiles = Directory.GetFiles(directoryPath)
                .Where(f => VideoExtensions.Contains(Path.GetExtension(f), StringComparer.OrdinalIgnoreCase))
                .ToList();

            int selectedIndex = videoFiles.IndexOf(selectedFilePath);

            return (videoFiles, selectedIndex);
        }
        catch (IOException)
        {
            return ([], -1);
        }
    }
}