using System.IO;
using System.Windows;
using Microsoft.Win32;

namespace ProjectStructureValidator;

public partial class TemplateEditorWindow : Window
{
    private readonly TemplateNode _root;

    public TemplateEditorWindow(FolderTemplate template, string templatePath)
    {
        InitializeComponent();

        TemplatePath = templatePath;
        _root = TemplateNode.FromTemplate(template);
        _root.IsSelected = true;
        Tree.ItemsSource = new[] { _root };
    }

    /// <summary>The file the template was opened from or saved to. Empty for a new template.</summary>
    public string TemplatePath { get; private set; }

    private TemplateNode Selected => Tree.SelectedItem as TemplateNode ?? _root;

    private void AddFolder_Click(object sender, RoutedEventArgs e) => AddItem("Naujas aplankas", isFolder: true);

    private void AddFile_Click(object sender, RoutedEventArgs e) => AddItem("Naujas failas", isFolder: false);

    private void AddItem(string name, bool isFolder)
    {
        // With a file selected, the new item goes next to it.
        var folder = Selected.IsFolder ? Selected : Selected.Parent!;
        var item = folder.Add(new TemplateNode { Name = name, IsFolder = isFolder });

        folder.IsExpanded = true;
        item.IsSelected = true;

        // Let the tree catch up, so the name box shows the new item before we select its text.
        Tree.UpdateLayout();
        NameBox.Focus();
        NameBox.SelectAll();
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        var item = Selected;
        item.Parent!.IsSelected = true;
        item.Delete();
    }

    private void Tree_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e) =>
        DeleteButton.IsEnabled = Selected != _root;

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SaveFileDialog { Filter = App.TemplateFileFilter, FileName = "sablonas.json" };
        if (TemplatePath != "")
        {
            var fullPath = Path.GetFullPath(TemplatePath);
            dialog.InitialDirectory = Path.GetDirectoryName(fullPath);
            dialog.FileName = Path.GetFileName(fullPath);
        }

        if (dialog.ShowDialog(this) != true)
            return;

        try
        {
            _root.ToTemplate().Save(dialog.FileName);
        }
        catch (Exception exception)
        {
            App.ShowError("Nepavyko išsaugoti šablono.", exception);
            return;
        }

        TemplatePath = dialog.FileName;
        DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) => Close();
}
