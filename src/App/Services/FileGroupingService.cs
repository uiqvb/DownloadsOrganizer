using DownloadsOrganizer.App.Models;

namespace DownloadsOrganizer.App.Services;

public class FileGroupingService
{
    private static readonly Dictionary<string, string> ExtensionMap = new()
    {
        [".pdf"]  = "Documents", [".docx"] = "Documents", [".doc"] = "Documents", [".txt"] = "Documents",
        [".jpg"]  = "Images",    [".jpeg"] = "Images",    [".png"] = "Images",    [".webp"] = "Images", [".gif"] = "Images",
        [".mp4"]  = "Videos",    [".mov"]  = "Videos",    [".mkv"] = "Videos",    [".avi"] = "Videos",
        [".zip"]  = "Archives",  [".rar"]  = "Archives",  [".7z"]  = "Archives",
        [".exe"]  = "Installers",[".msi"]  = "Installers",
    };

    public string GetFolder(FoundFile file, IList<GroupingRule> rules)
    {
        var normalizedName = file.FileName.Replace(" ", "").ToLowerInvariant();

        foreach (var rule in rules)
        {
            var normalizedKeyword = rule.Keyword.Replace(" ", "").ToLowerInvariant();
            if (!string.IsNullOrEmpty(normalizedKeyword) && normalizedName.Contains(normalizedKeyword))
                return rule.FolderName;
        }

        return ExtensionMap.TryGetValue(file.Extension, out var folder) ? folder : "Other";
    }
}