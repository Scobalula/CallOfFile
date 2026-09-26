// -----------------------------------------------
// Call of File - By Philip Maher
// Refer to LICENSE.md for license information.
// -----------------------------------------------
namespace CallOfFile.CLI;

/// <summary>
/// The format to convert files to.
/// </summary>
public enum TargetFormat
{
    /// <summary>
    /// Convert *_EXPORT files to *_BIN.
    /// </summary>
    Bin,

    /// <summary>
    /// Convert *_BIN files to *_EXPORT.
    /// </summary>
    Export,
}
