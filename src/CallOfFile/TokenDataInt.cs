// -----------------------------------------------
// Call of File - By Philip Maher
// Refer to LICENSE.md for license information.
// -----------------------------------------------
namespace CallOfFile;

/// <summary>
/// A token that holds a signed integer.
/// </summary>
/// <param name="token">The token.</param>
/// <param name="value">The value.</param>
public sealed class TokenDataInt(Token token, int value) : TokenData(token)
{
    /// <summary>
    /// Gets or sets the value.
    /// </summary>
    public int Value { get; set; } = value;
}
