// -----------------------------------------------
// Call of File - By Philip Maher
// Refer to LICENSE.md for license information.
// -----------------------------------------------
namespace CallOfFile;

/// <summary>
/// A token that holds an unsigned integer.
/// </summary>
/// <param name="token">The token.</param>
/// <param name="value">The value.</param>
public sealed class TokenDataUInt(Token token, uint value) : TokenData(token)
{
    /// <summary>
    /// Gets or sets the value.
    /// </summary>
    public uint Value { get; set; } = value;
}
