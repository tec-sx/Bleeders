using System.Collections.Concurrent;

using FlickerVoid.Tools.Builder;
using FlickerVoid.Tools.Builder.Animation;
using FlickerVoid.Tools.Builder.Models;

namespace Bleeders.Gameplay.Tests.Content;

/// <summary>
/// Files of the game's content built as the game builds them (models and clips), with the engine's skeletons, so tests play the
/// game's characters; each set of files is built once for the whole run, as a model takes seconds, into a folder deleted as the run
/// ends, and copied into each test's content folder.
/// </summary>
internal static class BuiltContent
{
    private static readonly ConcurrentDictionary<string, Lazy<string>> Built = new(StringComparer.Ordinal);

    /// <summary>Copies the files, built, into <paramref name="folder"/>, with the engine's content beside them.</summary>
    public static void CopyTo(string folder, params string[] files)
    {
        string key = string.Join('|', files);
        Lazy<string> lazy = Built.GetOrAdd(key, _ => new Lazy<string>(() => Build(files)));
        string built = lazy.Value;
        foreach (string file in Directory.GetFiles(built, "*", SearchOption.AllDirectories))
        {
            string relative = Path.GetRelativePath(built, file);
            string to = Path.Combine(folder, relative);
            string? parent = Path.GetDirectoryName(to);
            Directory.CreateDirectory(parent!);
            File.Copy(file, to, overwrite: true);
        }
    }

    private static string Build(string[] files)
    {
        string folderName = Guid.NewGuid().ToString("N");
        string tempPath = Path.GetTempPath();
        string built = Path.Combine(tempPath, folderName);
        string source = built + ".source";
        string gameContent = FindContent();
        foreach (string file in files)
        {
            string from = Path.Combine(gameContent, file);
            string to = Path.Combine(source, file);
            string? parent = Path.GetDirectoryName(to);
            Directory.CreateDirectory(parent!);
            File.Copy(from, to);
        }

        string engine = Path.Combine(AppContext.BaseDirectory, "Content", "Engine");
        foreach (string file in Directory.GetFiles(engine, "*", SearchOption.AllDirectories))
        {
            string relative = Path.GetRelativePath(AppContext.BaseDirectory, file);
            string contentPath = Path.GetRelativePath("Content", relative);
            string to = Path.Combine(source, contentPath);
            string? parent = Path.GetDirectoryName(to);
            Directory.CreateDirectory(parent!);
            File.Copy(file, to);
        }

        AssetBuilder builder = new([new ModelImporter(), new ClipImporter()]);
        BuildReport report = builder.Build(source, built);
        Directory.Delete(source, recursive: true);
        AppDomain.CurrentDomain.ProcessExit += (_, _) => Directory.Delete(built, recursive: true);
        if (report.Failed.Count > 0)
        {
            throw new InvalidOperationException($"{report.Failed[0].Path} didn't build: {report.Failed[0].Message}");
        }

        return built;
    }

    private static string FindContent()
    {
        DirectoryInfo? folder = new(AppContext.BaseDirectory);
        while (folder is not null)
        {
            string content = Path.Combine(folder.FullName, "Content");
            string scene = Path.Combine(content, "Scenes", "Main.fvscene");
            if (File.Exists(scene))
            {
                return content;
            }

            folder = folder.Parent;
        }

        throw new InvalidOperationException("The game's content folder wasn't found above the tests.");
    }
}
