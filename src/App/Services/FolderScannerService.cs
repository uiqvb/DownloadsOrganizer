using System.IO;
using DownloadsOrganizer.App.Models;

namespace DownloadsOrganizer.App.Services;

public class FolderScannerService
{
    public List<FoundFile> Scan(string folderPath)
    {
        var results = new List<FoundFile>();

        if (string.IsNullOrWhiteSpace(folderPath) || !Directory.Exists(folderPath))
            return results;

        foreach (var filePath in Directory.EnumerateFiles(folderPath))
        {
            try
            {
                var info = new FileInfo(filePath);
                var extension = info.Extension.ToLowerInvariant();
                var fileName = info.Name;

                // strip duplicate extensions (e.g. file.pdf.pdf → file.pdf)
                if (fileName.EndsWith(extension + extension, StringComparison.OrdinalIgnoreCase))
                    fileName = fileName[..^extension.Length];

                // strip extension from display name (e.g. invoice.pdf → invoice)
                if (fileName.EndsWith(extension, StringComparison.OrdinalIgnoreCase))
                    fileName = fileName[..^extension.Length];

                results.Add(new FoundFile
                {
                    FullPath = filePath,
                    FileName = fileName,
                    Extension = extension,
                    SizeBytes = info.Length
                });
            }
            catch
            {
                // skip files we cannot read
            }
        }

        return results;
    }
}
