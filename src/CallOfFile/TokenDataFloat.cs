// -----------------------------------------------
// Call of File - By Philip Maher
// Refer to LICENSE.md for license information.
// -----------------------------------------------
namespace CallOfFile;

/// <summary>
/// A token that holds a single precision float.
/// </summary>
/// <param name="token">The token.</param>
/// <param name="value">The value.</param>
public sealed class TokenDataFloat(Token token, float value) : TokenData(token)
{
    /// <summary>
    /// Gets or sets the value.
    /// </summary>
    public float Value { get; set; } = value;
}
