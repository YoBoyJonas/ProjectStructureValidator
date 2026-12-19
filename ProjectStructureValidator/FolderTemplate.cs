using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace ProjectStructureValidator;

/// <summary>The expected contents of one folder, as stored in the template JSON file.</summary>
public class FolderTemplate
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerOptions.Strict)
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping, // keeps Lithuanian letters readable
        WriteIndented = true
    };

    public required string Name { get; set; }

    /// <summary>When true, files and folders that are not listed here are ignored.</summary>
    public bool AllowExtraItems { get; set; }

    public List<FolderTemplate> Folders { get; set; } = [];

    public List<string> Files { get; set; } = [];

    public static FolderTemplate Load(string path)
    {
        var template = JsonSerializer.Deserialize<FolderTemplate>(File.ReadAllText(path), JsonOptions)
                       ?? throw new InvalidDataException("Šablonas tuščias.");
        template.CheckNames();
        return template;
    }

    public void Save(string path)
    {
        CheckNames();
        File.WriteAllText(path, JsonSerializer.Serialize(this, JsonOptions));
    }

    private void CheckNames()
    {
        foreach (var name in Files.Append(Name))
        {
            if (string.IsNullOrWhiteSpace(name) || name.Contains('\\') || name.Contains('/'))
                throw InvalidName(name);
        }

        foreach (var folder in Folders)
            (folder ?? throw InvalidName(null)).CheckNames();
    }

    private static InvalidDataException InvalidName(string? name) =>
        new($"Netinkamas pavadinimas „{name}“: jis negali būti tuščias, jame negali būti \\ arba /.");
}
