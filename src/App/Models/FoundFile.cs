namespace DownloadsOrganizer.App.Models;

public class FoundFile
{
    public string FullPath { get; init; } = string.Empty;
    public string FileName { get; init; } = string.Empty;
    public string Extension { get; init; } = string.Empty;
    public long SizeBytes { get; init; }
    public string SizeKb => $"{Math.Max(1, SizeBytes / 1024)} KB";
}