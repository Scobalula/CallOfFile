// -----------------------------------------------
// Call of File - By Philip Maher
// Refer to LICENSE.md for license information.
// -----------------------------------------------
namespace CallOfFile;

/// <summary>
/// A token that holds an integer and three strings.
/// </summary>
/// <param name="token">The token.</param>
/// <param name="integerValue">The integer value.</param>
/// <param name="stringValue1">The first string value.</param>
/// <param name="stringValue2">The second string value.</param>
/// <param name="stringValue3">The third string value.</param>
public sealed class TokenDataUIntStringX3(Token token, uint integerValue, string stringValue1, string stringValue2, string stringValue3) : TokenData(token)
{
    /// <summary>
    /// Gets or sets the integer value.
    /// </summary>
    public uint IntegerValue { get; set; } = integerValue;

    /// <summary>
    /// Gets or sets the first string value.
    /// </summary>
    public string StringValue1 { get; set; } = stringValue1;

    /// <summary>
    /// Gets or sets the second string value.
    /// </summary>
    public string StringValue2 { get; set; } = stringValue2;

    /// <summary>
    /// Gets or sets the third string value.
    /// </summary>
    public string StringValue3 { get; set; } = stringValue3;
}
