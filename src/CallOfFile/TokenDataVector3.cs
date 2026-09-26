// -----------------------------------------------
// Call of File - By Philip Maher
// Refer to LICENSE.md for license information.
// -----------------------------------------------
using System.Numerics;

namespace CallOfFile;

/// <summary>
/// A token that holds a <see cref="Vector3"/>.
/// </summary>
/// <param name="token">The token.</param>
/// <param name="value">The value.</param>
public sealed class TokenDataVector3(Token token, Vector3 value) : TokenData(token)
{
    /// <summary>
    /// Gets or sets the value.
    /// </summary>
    public Vector3 Value { get; set; } = value;
}
