namespace ProjectStructureValidator.Tests;

/// <summary>Each test builds a real folder in the temp directory and checks it against a template.</summary>
public sealed class StructureValidatorTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("validator-").FullName;

    public void Dispose() => Directory.Delete(_root, recursive: true);

    private void CreateFile(string relativePath)
    {
        var path = Path.Combine(_root, relativePath);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, "");
    }

    private static FolderTemplate Folder(string name, params string[] files) =>
        new() { Name = name, Files = [.. files] };

    [Fact]
    public void MatchingStructure_HasNoMismatches()
    {
        CreateFile("README.md");
        CreateFile(@"src\App.cs");

        var template = Folder("root", "readme.MD"); // letter case is ignored
        template.Folders.Add(Folder("src", "App.cs"));

        Assert.Empty(StructureValidator.Validate(template, _root));
    }

    [Fact]
    public void MissingItems_AreReportedWithTheirPath()
    {
        Directory.CreateDirectory(Path.Combine(_root, "src"));

        var src = Folder("src", "App.cs");
        src.Folders.Add(Folder("Models"));
        var template = Folder("root");
        template.Folders.Add(src);

        Assert.Equal(
            [
                new Mismatch("Trūksta aplanko", @"src\Models"),
                new Mismatch("Trūksta failo", @"src\App.cs")
            ],
            StructureValidator.Validate(template, _root));
    }

    [Fact]
    public void UnexpectedItems_AreReported_AndUnexpectedFolderOnlyOnce()
    {
        CreateFile("notes.txt");
        CreateFile(@"temp\a.txt");
        CreateFile(@"temp\b.txt");

        Assert.Equal(
            [
                new Mismatch("Perteklinis aplankas", "temp"),
                new Mismatch("Perteklinis failas", "notes.txt")
            ],
            StructureValidator.Validate(Folder("root"), _root));
    }

    [Fact]
    public void AllowExtraItems_AppliesToThatFolderOnly()
    {
        CreateFile("notes.txt");
        CreateFile(@"src\extra.cs");

        var template = Folder("root");
        template.AllowExtraItems = true;
        template.Folders.Add(Folder("src"));

        Assert.Equal(
            [new Mismatch("Perteklinis failas", @"src\extra.cs")],
            StructureValidator.Validate(template, _root));
    }

    [Fact]
    public void Wildcards_MatchNames()
    {
        CreateFile("App.csproj");
        CreateFile(@"Test1\a.cs");

        var template = Folder("root", "*.csproj", "*.sln");
        template.Folders.Add(Folder("Test?", "*.cs"));

        Assert.Equal(
            [new Mismatch("Trūksta failo", "*.sln")],
            StructureValidator.Validate(template, _root));
    }

    [Fact]
    public void SavedTemplate_LoadsBackUnchanged()
    {
        var path = Path.Combine(_root, "template.json");
        var template = Folder("Šablonas", "ąčęėįšųūž.txt");
        template.Folders.Add(new FolderTemplate { Name = "bin", AllowExtraItems = true });

        template.Save(path);
        var loaded = FolderTemplate.Load(path);

        Assert.Contains("ąčęėįšųūž.txt", File.ReadAllText(path));
        Assert.Equal("Šablonas", loaded.Name);
        Assert.Equal(["ąčęėįšųūž.txt"], loaded.Files);
        Assert.True(Assert.Single(loaded.Folders).AllowExtraItems);
    }

    [Theory]
    [InlineData("""{ "name": "a", "file": [] }""")] // misspelled key
    [InlineData("""{ "name": "a", "files": [ "src/App.cs" ] }""")]
    [InlineData("""{ "name": "a", "files": [ null ] }""")]
    [InlineData("""{ "name": "a", "folders": [ null ] }""")]
    [InlineData("""{ "name": "" }""")]
    [InlineData("null")]
    public void InvalidTemplate_IsRejected(string json)
    {
        var path = Path.Combine(_root, "template.json");
        File.WriteAllText(path, json);

        Assert.ThrowsAny<Exception>(() => FolderTemplate.Load(path));
    }
}
