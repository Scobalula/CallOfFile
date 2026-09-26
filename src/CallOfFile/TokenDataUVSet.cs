// -----------------------------------------------
// Call of File - By Philip Maher
// Refer to LICENSE.md for license information.
// -----------------------------------------------
using System.Numerics;

namespace CallOfFile;

/// <summary>
/// A token that holds a set of UVs, one per UV layer.
/// </summary>
/// <param name="token">The token.</param>
/// <param name="uvs">The UVs.</param>
public sealed class TokenDataUVSet(Token token, Vector2[] uvs) : TokenData(token)
{
    /// <summary>
    /// Gets or sets the UVs, one per UV layer.
    /// </summary>
    public Vector2[] UVs { get; set; } = uvs;
}
