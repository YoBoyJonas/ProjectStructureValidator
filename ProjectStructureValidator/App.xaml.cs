using System.Windows;

namespace ProjectStructureValidator;

public partial class App : Application
{
    public const string TemplateFileFilter = "JSON (*.json)|*.json";

    public static void ShowError(string message, Exception exception) =>
        MessageBox.Show($"{message}\n\n{exception.Message}", "Klaida", MessageBoxButton.OK, MessageBoxImage.Error);
}
