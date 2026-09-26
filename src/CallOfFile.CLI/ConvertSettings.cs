// -----------------------------------------------
// Call of File - By Philip Maher
// Refer to LICENSE.md for license information.
// -----------------------------------------------
using System.ComponentModel;
using Spectre.Console.Cli;

namespace CallOfFile.CLI;

/// <summary>
/// The settings for <see cref="ConvertCommand"/>.
/// </summary>
public sealed class ConvertSettings : CommandSettings
{
    /// <summary>
    /// Gets the files and folders to convert. Folders are searched recursively.
    /// </summary>
    [CommandArgument(0, "<paths>")]
    [Description("Files or folders to convert. Folders are searched recursively.")]
    public string[] Paths { get; init; } = [];

    /// <summary>
    /// Gets the format to convert to, or <see langword="null"/> to convert every file to its counterpart.
    /// </summary>
    [CommandOption("-t|--to <FORMAT>")]
    [Description("Only convert to this format: bin or export.")]
    public TargetFormat? To { get; init; }
}
