using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ProjectStructureValidator;

/// <summary>One row in the template editor's tree: a folder or a file.</summary>
public class TemplateNode : INotifyPropertyChanged
{
    private string _name = "";
    private bool _isSelected;
    private bool _isExpanded = true;

    public event PropertyChangedEventHandler? PropertyChanged;

    public bool IsFolder { get; init; }
    public bool AllowExtraItems { get; set; }
    public TemplateNode? Parent { get; private set; }
    public ObservableCollection<TemplateNode> Children { get; } = [];
    public string Icon => IsFolder ? "📁" : "📄";

    public string Name { get => _name; set => Set(ref _name, value); }
    public bool IsSelected { get => _isSelected; set => Set(ref _isSelected, value); }
    public bool IsExpanded { get => _isExpanded; set => Set(ref _isExpanded, value); }

    public TemplateNode Add(TemplateNode child)
    {
        child.Parent = this;

        // Folders are listed before files, the same order they have when the template is reopened.
        var position = child.IsFolder ? Children.Count(existing => existing.IsFolder) : Children.Count;
        Children.Insert(position, child);
        return child;
    }

    public void Delete() => Parent?.Children.Remove(this);

    public static TemplateNode FromTemplate(FolderTemplate folder)
    {
        var node = new TemplateNode
        {
            Name = folder.Name,
            IsFolder = true,
            AllowExtraItems = folder.AllowExtraItems
        };

        foreach (var subfolder in folder.Folders)
            node.Add(FromTemplate(subfolder));

        foreach (var file in folder.Files)
            node.Add(new TemplateNode { Name = file });

        return node;
    }

    public FolderTemplate ToTemplate() => new()
    {
        Name = Name,
        AllowExtraItems = AllowExtraItems,
        Folders = Children.Where(child => child.IsFolder).Select(child => child.ToTemplate()).ToList(),
        Files = Children.Where(child => !child.IsFolder).Select(child => child.Name).ToList()
    };

    private void Set<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
