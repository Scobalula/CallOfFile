// -----------------------------------------------
// Call of File - By Philip Maher
// Refer to LICENSE.md for license information.
// -----------------------------------------------
namespace CallOfFile;

/// <summary>
/// A token that holds the object and material indices of a triangle.
/// </summary>
/// <param name="token">The token.</param>
/// <param name="objectIndex">The index of the object the triangle belongs to.</param>
/// <param name="materialIndex">The index of the material assigned to the triangle.</param>
public sealed class TokenDataTri(Token token, int objectIndex, int materialIndex) : TokenData(token)
{
    /// <summary>
    /// Gets or sets the index of the object the triangle belongs to.
    /// </summary>
    public int ObjectIndex { get; set; } = objectIndex;

    /// <summary>
    /// Gets or sets the index of the material assigned to the triangle.
    /// </summary>
    public int MaterialIndex { get; set; } = materialIndex;
}
