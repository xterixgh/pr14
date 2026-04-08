using System.Text;
using NUnit.Framework.Internal;
using pr14.Core;
using Xunit;

namespace pr14.Tests;

[CollectionDefinition("AppBaseDirectory", DisableParallelization = true)]
public class AppBaseDirectoryCollectionDefinition { }

[Collection("AppBaseDirectory")]
public class DataFileIntegrationTests : IDisposable
{
    private readonly string _testDirectory;

    public DataFileIntegrationTests()
    {
        _testDirectory = Path.Combine(Path.GetTempPath(), "pr14-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_testDirectory);
    }

    [Fact]
    public void TestFileExport_CreatesContentFile_WithExpectedData()
    {
        var exporter = new DataExporter();
        var filePath = Path.Combine(_testDirectory, "content.txt");
        const string expected = "Export from integration test";

        exporter.Export(filePath, expected);

        Assert.True(File.Exists(filePath));
        var fileContent = File.ReadAllText(filePath, Encoding.UTF8);
        Assert.Equal(expected, fileContent);
    }

    [Fact]
    public void TestFileImport_ReadsDataFromExistingFile()
    {
        var importer = new DataImporter();
        var filePath = Path.Combine(_testDirectory, "content.txt");
        const string expected = "Import data for app";
        File.WriteAllText(filePath, expected, Encoding.UTF8);

        importer.Import(filePath, out var actual);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void ExportThenImport_RoundTrip_PreservesData()
    {
        var exporter = new DataExporter();
        var importer = new DataImporter();
        var filePath = Path.Combine(_testDirectory, "content.txt");
        const string expected = "Round-trip integration check";

        exporter.Export(filePath, expected);
        importer.Import(filePath, out var imported);

        Assert.Equal(expected, imported);
    }

    [Fact]
    public void TestFileImport_WhenFileMissing_ThrowsFileNotFoundException()
    {
        var importer = new DataImporter();
        var filePath = Path.Combine(_testDirectory, "missing-content.txt");

        Assert.False(File.Exists(filePath));

        string line = string.Empty;
        Assert.Throws<FileNotFoundException>(() => importer.Import(filePath, out line));
    }
        //[Fact]
        //public void TestExportDataToFile()
        //{
        //    string data = "Hi";
        //    string filePath = @"C:\Users\xteri\source\repos\pr14\pr14.App\bin\Debug\net8.0-windows\content.txt";

        //    var dataExport = new DataExport();


        //    dataExport.ExportDataToFile(data, filePath);

        //    Assert.True(File.Exists(filePath));
        //    Assert.Equal(data, File.ReadAllText(filePath));

        //}
    

    public void Dispose()
    {
        if (Directory.Exists(_testDirectory))
        {
            Directory.Delete(_testDirectory, recursive: true);
        }
    }
}
