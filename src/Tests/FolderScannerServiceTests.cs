using DownloadsOrganizer.App.Services;

namespace DownloadsOrganizer.Tests;

public class FolderScannerServiceTests
{
    private readonly FolderScannerService _scanner = new();

    [Fact]
    public void Scan_FolderWithFiles_ReturnsCorrectCount()
    {
        var folder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder, "a.pdf"), "");
        File.WriteAllText(Path.Combine(folder, "b.jpg"), "");
        File.WriteAllText(Path.Combine(folder, "c.txt"), "");

        var result = _scanner.Scan(folder);

        Assert.Equal(3, result.Count);

        Directory.Delete(folder, true);
    }

    [Fact]
    public void Scan_EmptyFolder_ReturnsEmptyList()
    {
        var folder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(folder);

        var result = _scanner.Scan(folder);

        Assert.Empty(result);

        Directory.Delete(folder);
    }

    [Fact]
    public void Scan_NonExistentFolder_ReturnsEmptyList()
    {
        var result = _scanner.Scan(@"C:\this\does\not\exist");
        Assert.Empty(result);
    }

    [Fact]
    public void Scan_ReturnsCorrectFileNames()
    {
        var folder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder, "invoice.pdf"), "");

        var result = _scanner.Scan(folder);

        Assert.Equal("invoice", result[0].FileName);
        Assert.Equal(".pdf", result[0].Extension);

        Directory.Delete(folder, true);
    }
}