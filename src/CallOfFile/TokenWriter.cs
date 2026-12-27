// -----------------------------------------------
// Call of File - By Scobalula
// Refer to LICENSE.md for license information.
// -----------------------------------------------
using System.Numerics;

namespace CallOfFile;

/// <summary>
/// The base class for writers that produce Call of Duty *_EXPORT and *_BIN files.
/// </summary>
public abstract class TokenWriter : IDisposable
{
    /// <summary>
    /// Creates a writer for the provided file based on its extension.
    /// </summary>
    /// <param name="fileName">The path to the file to write to.</param>
    /// <returns>A <see cref="BinaryTokenWriter"/> for *_BIN files, or an <see cref="ExportTokenWriter"/> for *_EXPORT files.</returns>
    /// <exception cref="NotSupportedException">Thrown if the file extension is not supported.</exception>
    public static TokenWriter Create(string fileName) => Path.GetExtension(fileName).ToLowerInvariant() switch
    {
        ".xmodel_bin" or ".xanim_bin" => new BinaryTokenWriter(fileName),
        ".xmodel_export" or ".xanim_export" => new ExportTokenWriter(fileName),
        _ => throw new NotSupportedException($"Unsupported file type: {fileName}"),
    };

    /// <summary>
    /// Writes a section token.
    /// </summary>
    /// <param name="name">The name of the token.</param>
    public abstract void WriteSection(string name);

    /// <summary>
    /// Writes a comment token.
    /// </summary>
    /// <param name="name">The name of the token.</param>
    /// <param name="value">The comment.</param>
    public abstract void WriteComment(string name, string value);

    /// <summary>
    /// Writes a bone definition token.
    /// </summary>
    /// <param name="name">The name of the token.</param>
    /// <param name="boneIndex">The index of the bone.</param>
    /// <param name="parentIndex">The index of the parent bone, or -1 for a root bone.</param>
    /// <param name="boneName">The name of the bone.</param>
    public abstract void WriteBoneInfo(string name, int boneIndex, int parentIndex, string boneName);

    /// <summary>
    /// Writes a single precision float token.
    /// </summary>
    /// <param name="name">The name of the token.</param>
    /// <param name="value">The value.</param>
    public abstract void WriteFloat(string name, float value);

    /// <summary>
    /// Writes a signed 32-bit integer token.
    /// </summary>
    /// <param name="name">The name of the token.</param>
    /// <param name="value">The value.</param>
    public abstract void WriteInt(string name, int value);

    /// <summary>
    /// Writes an unsigned 32-bit integer token.
    /// </summary>
    /// <param name="name">The name of the token.</param>
    /// <param name="value">The value.</param>
    public abstract void WriteUInt(string name, uint value);

    /// <summary>
    /// Writes a signed 16-bit integer token.
    /// </summary>
    /// <param name="name">The name of the token.</param>
    /// <param name="value">The value.</param>
    public abstract void WriteShort(string name, short value);

    /// <summary>
    /// Writes an unsigned 16-bit integer token.
    /// </summary>
    /// <param name="name">The name of the token.</param>
    /// <param name="value">The value.</param>
    public abstract void WriteUShort(string name, ushort value);

    /// <summary>
    /// Writes a 2D vector token.
    /// </summary>
    /// <param name="name">The name of the token.</param>
    /// <param name="value">The value.</param>
    public abstract void WriteVector2(string name, Vector2 value);

    /// <summary>
    /// Writes a 3D vector token.
    /// </summary>
    /// <param name="name">The name of the token.</param>
    /// <param name="value">The value.</param>
    public abstract void WriteVector3(string name, Vector3 value);

    /// <summary>
    /// Writes a normalized 3D vector token, stored as 16-bit components in *_BIN files.
    /// </summary>
    /// <param name="name">The name of the token.</param>
    /// <param name="value">The value, with components in the range -1 to 1.</param>
    public abstract void WriteVector316Bit(string name, Vector3 value);

    /// <summary>
    /// Writes a 4D vector token.
    /// </summary>
    /// <param name="name">The name of the token.</param>
    /// <param name="value">The value.</param>
    public abstract void WriteVector4(string name, Vector4 value);

    /// <summary>
    /// Writes a normalized 4D vector token, stored as 8-bit components in *_BIN files.
    /// </summary>
    /// <param name="name">The name of the token.</param>
    /// <param name="value">The value, with components in the range 0 to 1.</param>
    public abstract void WriteVector48Bit(string name, Vector4 value);

    /// <summary>
    /// Writes a bone weight token.
    /// </summary>
    /// <param name="name">The name of the token.</param>
    /// <param name="boneIndex">The index of the bone.</param>
    /// <param name="boneWeight">The weight assigned to the bone.</param>
    public abstract void WriteBoneWeight(string name, int boneIndex, float boneWeight);

    /// <summary>
    /// Writes a triangle token with 8-bit indices.
    /// </summary>
    /// <param name="name">The name of the token.</param>
    /// <param name="objectIndex">The index of the object the triangle belongs to.</param>
    /// <param name="materialIndex">The index of the material assigned to the triangle.</param>
    public abstract void WriteTri(string name, int objectIndex, int materialIndex);

    /// <summary>
    /// Writes a triangle token with 16-bit indices.
    /// </summary>
    /// <param name="name">The name of the token.</param>
    /// <param name="objectIndex">The index of the object the triangle belongs to.</param>
    /// <param name="materialIndex">The index of the material assigned to the triangle.</param>
    public abstract void WriteTri16(string name, int objectIndex, int materialIndex);

    /// <summary>
    /// Writes a UV set token.
    /// </summary>
    /// <param name="name">The name of the token.</param>
    /// <param name="values">The UVs, one per UV layer.</param>
    public abstract void WriteUVSet(string name, ReadOnlySpan<Vector2> values);

    /// <summary>
    /// Writes an unsigned 16-bit integer and string token.
    /// </summary>
    /// <param name="name">The name of the token.</param>
    /// <param name="integerValue">The integer value.</param>
    /// <param name="stringValue">The string value.</param>
    public abstract void WriteUShortString(string name, ushort integerValue, string stringValue);

    /// <summary>
    /// Writes a 32-bit integer and string token.
    /// </summary>
    /// <param name="name">The name of the token.</param>
    /// <param name="integerValue">The integer value.</param>
    /// <param name="stringValue">The string value.</param>
    public abstract void WriteIntString(string name, uint integerValue, string stringValue);

    /// <summary>
    /// Writes an unsigned 16-bit integer and three string token.
    /// </summary>
    /// <param name="name">The name of the token.</param>
    /// <param name="integerValue">The integer value.</param>
    /// <param name="stringValue1">The first string value.</param>
    /// <param name="stringValue2">The second string value.</param>
    /// <param name="stringValue3">The third string value.</param>
    public abstract void WriteUShortStringX3(string name, ushort integerValue, string stringValue1, string stringValue2, string stringValue3);

    /// <summary>
    /// Writes a token.
    /// </summary>
    /// <param name="data">The token to write.</param>
    /// <exception cref="InvalidDataException">Thrown if the token type does not match its data type.</exception>
    public void WriteToken(TokenData data)
    {
        var name = data.Token.Name;

        switch (data.Token.DataType, data)
        {
            case (TokenDataType.Comment, TokenDataComment comment):
                WriteComment(name, comment.Comment);
                break;
            case (TokenDataType.Section, _):
                WriteSection(name);
                break;
            case (TokenDataType.Short, TokenDataInt integer):
                WriteShort(name, (short)integer.Value);
                break;
            case (TokenDataType.UShort, TokenDataUInt integer):
                WriteUShort(name, ToUShort(name, integer.Value));
                break;
            case (TokenDataType.Int, TokenDataInt integer):
                WriteInt(name, integer.Value);
                break;
            case (TokenDataType.UInt, TokenDataUInt integer):
                WriteUInt(name, integer.Value);
                break;
            case (TokenDataType.Float, TokenDataFloat value):
                WriteFloat(name, value.Value);
                break;
            case (TokenDataType.Vector2, TokenDataVector2 vector):
                WriteVector2(name, vector.Value);
                break;
            case (TokenDataType.Vector3, TokenDataVector3 vector):
                WriteVector3(name, vector.Value);
                break;
            case (TokenDataType.Vector316Bit, TokenDataVector3 vector):
                WriteVector316Bit(name, vector.Value);
                break;
            case (TokenDataType.Vector4, TokenDataVector4 vector):
                WriteVector4(name, vector.Value);
                break;
            case (TokenDataType.Vector48Bit, TokenDataVector4 vector):
                WriteVector48Bit(name, vector.Value);
                break;
            case (TokenDataType.BoneWeight, TokenDataBoneWeight weight):
                WriteBoneWeight(name, weight.BoneIndex, weight.BoneWeight);
                break;
            case (TokenDataType.BoneInfo, TokenDataBoneInfo bone):
                WriteBoneInfo(name, bone.BoneIndex, bone.BoneParentIndex, bone.Name);
                break;
            case (TokenDataType.UVSet, TokenDataUVSet uvSet):
                WriteUVSet(name, uvSet.UVs);
                break;
            case (TokenDataType.UShortString, TokenDataUIntString value):
                WriteUShortString(name, ToUShort(name, value.IntegerValue), value.StringValue);
                break;
            case (TokenDataType.UShortStringX3, TokenDataUIntStringX3 value):
                WriteUShortStringX3(name, ToUShort(name, value.IntegerValue), value.StringValue1, value.StringValue2, value.StringValue3);
                break;
            case (TokenDataType.IntString, TokenDataUIntString value):
                WriteIntString(name, value.IntegerValue, value.StringValue);
                break;
            case (TokenDataType.Tri, TokenDataTri tri):
                WriteTri(name, tri.ObjectIndex, tri.MaterialIndex);
                break;
            case (TokenDataType.Tri16, TokenDataTri tri):
                WriteTri16(name, tri.ObjectIndex, tri.MaterialIndex);
                break;
            default:
                throw new InvalidDataException($"Token {name} of data type {data.Token.DataType} cannot be written from {data.GetType().Name}.");
        }
    }

    /// <summary>
    /// Writes each of the provided tokens.
    /// </summary>
    /// <param name="tokens">The tokens to write.</param>
    public void WriteTokens(IEnumerable<TokenData> tokens)
    {
        foreach (var data in tokens)
            WriteToken(data);
    }

    /// <summary>
    /// Completes the file and releases the resources used by the writer.
    /// </summary>
    public abstract void Dispose();

    private protected static ushort ToUShort(string name, long value) => value is >= ushort.MinValue and <= ushort.MaxValue ? (ushort)value : throw new InvalidDataException($"{value} is out of range for {name}.");
}
