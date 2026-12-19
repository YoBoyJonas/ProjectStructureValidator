using System.IO;
using System.IO.Enumeration;

namespace ProjectStructureValidator;

/// <summary>One difference between the template and the folder on disk.</summary>
public record Mismatch(string Problem, string Path);

public static class StructureValidator
{
    public static List<Mismatch> Validate(FolderTemplate template, string folderPath)
    {
        var mismatches = new List<Mismatch>();
        CheckFolder(template, new DirectoryInfo(folderPath), "", mismatches);
        return mismatches;
    }

    private static void CheckFolder(FolderTemplate template, DirectoryInfo folder, string relativePath,
        List<Mismatch> mismatches)
    {
        var folders = folder.GetDirectories();
        var files = folder.GetFiles();

        void Report(string problem, string name) =>
            mismatches.Add(new Mismatch(problem, Path.Combine(relativePath, name)));

        // Listed in the template, but not on disk.
        foreach (var expected in template.Folders)
        {
            if (!folders.Any(actual => Matches(expected.Name, actual.Name)))
                Report("Trūksta aplanko", expected.Name);
        }

        foreach (var expected in template.Files)
        {
            if (!files.Any(actual => Matches(expected, actual.Name)))
                Report("Trūksta failo", expected);
        }

        // On disk: report what is not listed, and look inside the folders that are.
        foreach (var actual in folders)
        {
            var matching = template.Folders.Where(expected => Matches(expected.Name, actual.Name)).ToList();

            if (matching.Count == 0 && !template.AllowExtraItems)
                Report("Perteklinis aplankas", actual.Name);

            foreach (var expected in matching)
                CheckFolder(expected, actual, Path.Combine(relativePath, actual.Name), mismatches);
        }

        if (template.AllowExtraItems)
            return;

        foreach (var actual in files)
        {
            if (!template.Files.Any(expected => Matches(expected, actual.Name)))
                Report("Perteklinis failas", actual.Name);
        }
    }

    /// <summary>The pattern may contain the wildcards * and ?. Letter case is ignored.</summary>
    private static bool Matches(string pattern, string name) =>
        FileSystemName.MatchesSimpleExpression(pattern, name, ignoreCase: true);
}
