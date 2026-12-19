using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace ProjectStructureValidator;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void BrowseTemplate_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog { Filter = App.TemplateFileFilter };
        if (dialog.ShowDialog(this) == true)
            TemplatePathBox.Text = dialog.FileName;
    }

    private void BrowseFolder_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog();
        if (dialog.ShowDialog(this) == true)
            FolderPathBox.Text = dialog.FolderName;
    }

    private void EditTemplate_Click(object sender, RoutedEventArgs e)
    {
        // With no template chosen, the editor starts a new one.
        var template = TemplatePathBox.Text == ""
            ? new FolderTemplate { Name = "Naujas šablonas" }
            : LoadTemplate();
        if (template is null)
            return;

        var editor = new TemplateEditorWindow(template, TemplatePathBox.Text) { Owner = this };
        if (editor.ShowDialog() == true)
        {
            TemplatePathBox.Text = editor.TemplatePath;
            ClearResults();
        }
    }

    private void Check_Click(object sender, RoutedEventArgs e)
    {
        ClearResults();

        if (TemplatePathBox.Text == "" || FolderPathBox.Text == "")
        {
            SummaryText.Text = "Pasirinkite šabloną ir aplanką.";
            return;
        }

        var template = LoadTemplate();
        if (template is null)
            return;

        try
        {
            var mismatches = StructureValidator.Validate(template, FolderPathBox.Text);
            ResultList.ItemsSource = mismatches;
            SummaryText.Text = mismatches.Count == 0
                ? "Struktūra atitinka šabloną."
                : $"Rasta neatitikimų: {mismatches.Count}";
        }
        catch (Exception exception)
        {
            App.ShowError("Nepavyko patikrinti aplanko.", exception);
        }
    }

    private FolderTemplate? LoadTemplate()
    {
        try
        {
            return FolderTemplate.Load(TemplatePathBox.Text);
        }
        catch (Exception exception)
        {
            App.ShowError("Nepavyko atidaryti šablono.", exception);
            return null;
        }
    }

    // Old results would be misleading after the template or folder changes.
    private void Path_TextChanged(object sender, TextChangedEventArgs e) => ClearResults();

    private void ClearResults()
    {
        // TextChanged can fire while the window is still being built.
        if (ResultList is null)
            return;

        ResultList.ItemsSource = null;
        SummaryText.Text = "";
    }
}
