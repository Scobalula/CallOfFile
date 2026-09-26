// -----------------------------------------------
// Call of File - By Philip Maher
// Refer to LICENSE.md for license information.
// -----------------------------------------------
namespace CallOfFile;

/// <summary>
/// A token that holds a bone index and weight.
/// </summary>
/// <param name="token">The token.</param>
/// <param name="boneIndex">The index of the bone.</param>
/// <param name="boneWeight">The weight assigned to the bone.</param>
public sealed class TokenDataBoneWeight(Token token, int boneIndex, float boneWeight) : TokenData(token)
{
    /// <summary>
    /// Gets or sets the index of the bone.
    /// </summary>
    public int BoneIndex { get; set; } = boneIndex;

    /// <summary>
    /// Gets or sets the weight assigned to the bone.
    /// </summary>
    public float BoneWeight { get; set; } = boneWeight;
}
