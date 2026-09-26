// -----------------------------------------------
// Call of File - By Philip Maher
// Refer to LICENSE.md for license information.
// -----------------------------------------------
namespace CallOfFile;

/// <summary>
/// A token that holds an integer and a string.
/// </summary>
/// <param name="token">The token.</param>
/// <param name="integerValue">The integer value.</param>
/// <param name="stringValue">The string value.</param>
public sealed class TokenDataUIntString(Token token, uint integerValue, string stringValue) : TokenData(token)
{
    /// <summary>
    /// Gets or sets the integer value.
    /// </summary>
    public uint IntegerValue { get; set; } = integerValue;

    /// <summary>
    /// Gets or sets the string value.
    /// </summary>
    public string StringValue { get; set; } = stringValue;
}
