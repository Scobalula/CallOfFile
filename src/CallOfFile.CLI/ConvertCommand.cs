// -----------------------------------------------
// Call of File - By Scobalula
// Refer to LICENSE.md for license information.
// -----------------------------------------------
using System.Collections.Concurrent;
using System.CommandLine;
using System.Diagnostics;
using Spectre.Console;

namespace CallOfFile.CLI;

/// <summary>
/// Converts between *_EXPORT and *_BIN files.
/// </summary>
public sealed class ConvertCommand : RootCommand
{
    private static readonly Dictionary<string, string> Counterparts = new(StringComparer.OrdinalIgnoreCase)
    {
        [".xmodel_export"] = ".xmodel_bin",
        [".xmodel_bin"] = ".xmodel_export",
        [".xanim_export"] = ".xanim_bin",
        [".xanim_bin"] = ".xanim_export",
    };

    private readonly Argument<string[]> _paths = new("paths") { Description = "Files or folders to convert.", Arity = ArgumentArity.OneOrMore };

    private readonly Option<TargetFormat?> _to = new("--to", "-t") { Description = "Format to convert to.", HelpName = "bin|export" };

    /// <summary>
    /// Initializes a new instance of the <see cref="ConvertCommand"/> class.
    /// </summary>
    public ConvertCommand() : base("Converts between *_EXPORT and *_BIN files.")
    {
        Add(_paths);
        Add(_to);
        SetAction(Execute);
    }

    private int Execute(ParseResult result)
    {
        var format = result.GetValue(_to);
        var inputs = result.GetRequiredValue(_paths).SelectMany(Expand).Where(file => format is null || Path.GetExtension(file).EndsWith("_bin", StringComparison.OrdinalIgnoreCase) == (format == TargetFormat.Export)).ToHashSet(StringComparer.OrdinalIgnoreCase);

        if (inputs.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]No files to convert.[/]");
            return 1;
        }

        if (inputs.Any(input => inputs.Contains(GetOutputPath(input) ?? string.Empty)))
        {
            AnsiConsole.MarkupLine("[yellow]Some files were given in both formats, use --to bin or --to export to pick a direction.[/]");
            return 1;
        }

        var failures = new ConcurrentBag<(string File, string Error)>();
        var stopwatch = Stopwatch.StartNew();

        AnsiConsole.Progress().AutoClear(true).Columns(new TaskDescriptionColumn(), new ProgressBarColumn(), new PercentageColumn(), new ElapsedTimeColumn(), new SpinnerColumn()).Start(progress =>
        {
            var task = progress.AddTask($"Converting {inputs.Count} files", maxValue: inputs.Count);

            Parallel.ForEach(inputs, new ParallelOptions { MaxDegreeOfParallelism = 4 }, input =>
            {
                try
                {
                    Convert(input);
                }
                catch (Exception exception)
                {
                    failures.Add((input, exception.Message));
                }

                task.Increment(1);
            });
        });

        AnsiConsole.MarkupLineInterpolated($"[green]Converted {inputs.Count - failures.Count}[/] of {inputs.Count} files in {stopwatch.Elapsed.TotalSeconds:0.00}s");

        if (failures.IsEmpty)
            return 0;

        var table = new Table().Border(TableBorder.Rounded).AddColumn("File").AddColumn("Error");

        foreach (var (file, error) in failures.OrderBy(failure => failure.File))
            table.AddRow(new Text(Path.GetRelativePath(Environment.CurrentDirectory, file)), new Text(error, new Style(Color.Red)));

        AnsiConsole.Write(table);
        return 1;
    }

    private static IEnumerable<string> Expand(string path)
    {
        var fullPath = Path.GetFullPath(path);

        if (!Directory.Exists(fullPath))
            return [fullPath];

        return Directory.EnumerateFiles(fullPath, "*", SearchOption.AllDirectories).Where(file => Counterparts.ContainsKey(Path.GetExtension(file)));
    }

    private static string? GetOutputPath(string input) => Counterparts.TryGetValue(Path.GetExtension(input), out var extension) ? Path.ChangeExtension(input, extension) : null;

    private static void Convert(string input)
    {
        var output = GetOutputPath(input) ?? throw new NotSupportedException("Unsupported file type.");

        var temporary = Path.Combine(Path.GetDirectoryName(output)!, Path.GetRandomFileName() + Path.GetExtension(output));

        using var reader = TokenReader.Create(input);

        try
        {
            using (var writer = TokenWriter.Create(temporary))
                reader.CopyTo(writer);

            File.Move(temporary, output, true);
        }
        catch
        {
            File.Delete(temporary);
            throw;
        }
    }
}
