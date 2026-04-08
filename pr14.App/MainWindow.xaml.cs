using System.Windows;
using System.IO;
using pr14.Core;

namespace pr14.App;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        var filePath = Path.Combine(AppContext.BaseDirectory, "content.txt");
        var importer = new DataImporter();

        if (!File.Exists(filePath))
        {
            ImportedTextBlock.Text =
                $"Файл content.txt пока не найден";
            return;
        }

        importer.Import(filePath, out var line);
        ImportedTextBlock.Text = line;
    }
}