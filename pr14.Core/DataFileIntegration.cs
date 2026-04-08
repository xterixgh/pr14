using System.Text;

namespace pr14.Core;

public sealed class DataExporter
{
    public void Export(string filePath, string content)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        content ??= string.Empty;

        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        File.WriteAllText(filePath, content, Encoding.UTF8);
    }
}

public sealed class DataImporter
{
    public void Import(string filePath, out string line)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        line = File.ReadAllText(filePath, Encoding.UTF8);
    }
}
public class DataExport()
{
    public void ExportDataToFile(string data, string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        data ??= string.Empty;

        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        File.WriteAllText(filePath, data, Encoding.UTF8);
    }
}
