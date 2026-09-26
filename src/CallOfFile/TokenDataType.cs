// -----------------------------------------------
// Call of File - By Philip Maher
// Refer to LICENSE.md for license information.
// -----------------------------------------------
namespace CallOfFile;

/// <summary>
/// Defines the supported token data types. The numeric value seeds the binary token hash, so it must not change.
/// </summary>
public enum TokenDataType
{
    /// <summary>
    /// A comment token.
    /// </summary>
    Comment = 0,

    /// <summary>
    /// A token that defines a section of the file.
    /// </summary>
    Section = 1,

    /// <summary>
    /// A token that holds a signed 16-bit integer.
    /// </summary>
    Short = 2,

    /// <summary>
    /// A token that holds an unsigned 16-bit integer.
    /// </summary>
    UShort = 3,

    /// <summary>
    /// A token that holds a signed 32-bit integer.
    /// </summary>
    Int = 4,

    /// <summary>
    /// A token that holds an unsigned 32-bit integer.
    /// </summary>
    UInt = 5,

    /// <summary>
    /// A token that holds a 4D vector stored as 8-bit normalized components.
    /// </summary>
    Vector48Bit = 6,

    /// <summary>
    /// A token that holds a 3D vector stored as 16-bit normalized components.
    /// </summary>
    Vector316Bit = 7,

    /// <summary>
    /// A token that holds a single precision float.
    /// </summary>
    Float = 8,

    /// <summary>
    /// A token that holds a 2D vector.
    /// </summary>
    Vector2 = 9,

    /// <summary>
    /// A token that holds a 3D vector.
    /// </summary>
    Vector3 = 10,

    /// <summary>
    /// A token that holds a 4D vector.
    /// </summary>
    Vector4 = 11,

    /// <summary>
    /// A token that holds a bone index and weight.
    /// </summary>
    BoneWeight = 12,

    /// <summary>
    /// A token that holds a set of UVs.
    /// </summary>
    UVSet = 13,

    /// <summary>
    /// A token that holds an unsigned 16-bit integer and a string.
    /// </summary>
    UShortString = 14,

    /// <summary>
    /// A token that holds an unsigned 16-bit integer and three strings.
    /// </summary>
    UShortStringX3 = 15,

    /// <summary>
    /// A token that holds a 32-bit integer and a string.
    /// </summary>
    IntString = 16,

    /// <summary>
    /// A token that holds a bone definition.
    /// </summary>
    BoneInfo = 17,

    /// <summary>
    /// A token that holds 8-bit triangle object and material indices.
    /// </summary>
    Tri = 18,

    /// <summary>
    /// A token that holds 16-bit triangle object and material indices.
    /// </summary>
    Tri16 = 19,
}
