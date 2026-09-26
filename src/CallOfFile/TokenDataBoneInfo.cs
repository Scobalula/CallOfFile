// -----------------------------------------------
// Call of File - By Philip Maher
// Refer to LICENSE.md for license information.
// -----------------------------------------------
namespace CallOfFile;

/// <summary>
/// A token that holds a bone definition.
/// </summary>
/// <param name="token">The token.</param>
/// <param name="boneIndex">The index of the bone.</param>
/// <param name="boneParentIndex">The index of the parent bone, or -1 for a root bone.</param>
/// <param name="name">The name of the bone.</param>
public sealed class TokenDataBoneInfo(Token token, int boneIndex, int boneParentIndex, string name) : TokenData(token)
{
    /// <summary>
    /// Gets or sets the index of the bone.
    /// </summary>
    public int BoneIndex { get; set; } = boneIndex;

    /// <summary>
    /// Gets or sets the index of the parent bone, or -1 for a root bone.
    /// </summary>
    public int BoneParentIndex { get; set; } = boneParentIndex;

    /// <summary>
    /// Gets or sets the name of the bone.
    /// </summary>
    public string Name { get; set; } = name;
}
