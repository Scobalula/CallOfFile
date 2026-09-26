// -----------------------------------------------
// Call of File - By Philip Maher
// Refer to LICENSE.md for license information.
// -----------------------------------------------
namespace CallOfFile;

/// <summary>
/// A token that holds a comment.
/// </summary>
/// <param name="token">The token.</param>
/// <param name="comment">The comment.</param>
public sealed class TokenDataComment(Token token, string comment) : TokenData(token)
{
    /// <summary>
    /// Gets or sets the comment.
    /// </summary>
    public string Comment { get; set; } = comment;
}
