// -----------------------------------------------
// Call of File - By Scobalula
// Refer to LICENSE.md for license information.
// -----------------------------------------------
using System.Buffers.Binary;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using K4os.Compression.LZ4;

namespace CallOfFile;

/// <summary>
/// A reader that consumes tokens from *_BIN files.
/// </summary>
/// <param name="data">The contents of a *_BIN file.</param>
/// <exception cref="InvalidDataException">Thrown if the data is not a valid *_BIN file.</exception>
public sealed class BinaryTokenReader(ReadOnlySpan<byte> data) : TokenReader
{
    private readonly byte[] _buffer = Decompress(data);

    private int _position;

    /// <summary>
    /// Initializes a new instance of the <see cref="BinaryTokenReader"/> class.
    /// </summary>
    /// <param name="fileName">The path to the file to read from.</param>
    public BinaryTokenReader(string fileName) : this(File.ReadAllBytes(fileName))
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="BinaryTokenReader"/> class.
    /// </summary>
    /// <param name="stream">The stream to read from.</param>
    public BinaryTokenReader(Stream stream) : this(ReadAllBytes(stream))
    {
    }

    /// <inheritdoc/>
    public override TokenData? ReadToken()
    {
        Align();

        if (_position >= _buffer.Length)
            return null;

        var hash = Read<ushort>();
        var token = Token.Find(hash) ?? throw new InvalidDataException($"Unrecognized token hash 0x{hash:X4} at offset {_position - 2}.");

        return token.DataType switch
        {
            TokenDataType.Comment => new TokenDataComment(token, ReadString()),
            TokenDataType.Section => new TokenData(token),
            TokenDataType.Short => new TokenDataInt(token, Read<short>()),
            TokenDataType.UShort => new TokenDataUInt(token, Read<ushort>()),
            TokenDataType.Int => new TokenDataInt(token, ReadAligned<int>()),
            TokenDataType.UInt => new TokenDataUInt(token, ReadAligned<uint>()),
            TokenDataType.Float => new TokenDataFloat(token, ReadAligned<float>()),
            TokenDataType.Vector2 => new TokenDataVector2(token, ReadAligned<Vector2>()),
            TokenDataType.Vector3 => new TokenDataVector3(token, ReadAligned<Vector3>()),
            TokenDataType.Vector4 => new TokenDataVector4(token, ReadAligned<Vector4>()),
            TokenDataType.Vector316Bit => new TokenDataVector3(token, new Vector3(Read<short>(), Read<short>(), Read<short>()) / short.MaxValue),
            TokenDataType.Vector48Bit => new TokenDataVector4(token, new Vector4(ReadAligned<byte>(), Read<byte>(), Read<byte>(), Read<byte>()) / byte.MaxValue),
            TokenDataType.BoneWeight => new TokenDataBoneWeight(token, Read<ushort>(), Read<float>()),
            TokenDataType.BoneInfo => new TokenDataBoneInfo(token, ReadAligned<int>(), Read<int>(), ReadString()),
            TokenDataType.UVSet => new TokenDataUVSet(token, ReadUVs()),
            TokenDataType.UShortString => new TokenDataUIntString(token, Read<ushort>(), ReadString()),
            TokenDataType.UShortStringX3 => new TokenDataUIntStringX3(token, Read<ushort>(), ReadString(), ReadString(), ReadString()),
            TokenDataType.IntString => new TokenDataUIntString(token, ReadAligned<uint>(), ReadString()),
            TokenDataType.Tri => new TokenDataTri(token, Read<byte>(), Read<byte>()),
            TokenDataType.Tri16 => new TokenDataTri(token, ReadAligned<ushort>(), Read<ushort>()),
            _ => throw new UnreachableException(),
        };
    }

    private static byte[] Decompress(ReadOnlySpan<byte> data)
    {
        if (!data.StartsWith("*LZ4*"u8))
        {
            if (data.Length >= 4 && data.Length % 4 == 0 && Token.Find(BinaryPrimitives.ReadUInt16LittleEndian(data)) != null)
                return data.ToArray();

            throw new InvalidDataException("Data is not a valid *_BIN file.");
        }

        if (data.Length < 9)
            throw new InvalidDataException("Incomplete *_BIN compression header.");

        var buffer = GC.AllocateUninitializedArray<byte>(BinaryPrimitives.ReadInt32LittleEndian(data[5..]));

        if (LZ4Codec.Decode(data[9..], buffer) != buffer.Length)
            throw new InvalidDataException("Failed to decompress *_BIN file.");

        return buffer;
    }

    private static byte[] ReadAllBytes(Stream stream)
    {
        using var memory = new MemoryStream();
        stream.CopyTo(memory);
        return memory.ToArray();
    }

    private void Align() => _position = (_position + 3) & ~3;

    private T Read<T>() where T : unmanaged
    {
        var value = MemoryMarshal.Read<T>(_buffer.AsSpan(_position));
        _position += Unsafe.SizeOf<T>();
        return value;
    }

    private T ReadAligned<T>() where T : unmanaged
    {
        Align();
        return Read<T>();
    }

    private string ReadString()
    {
        Align();

        var remaining = _buffer.AsSpan(_position);
        var length = remaining.IndexOf((byte)0);

        if (length < 0)
            throw new InvalidDataException($"Unterminated string at offset {_position}.");

        _position += length + 1;
        return Encoding.UTF8.GetString(remaining[..length]);
    }

    private Vector2[] ReadUVs()
    {
        var size = Math.Max((int)Read<ushort>(), 1) * Unsafe.SizeOf<Vector2>();
        var uvs = MemoryMarshal.Cast<byte, Vector2>(_buffer.AsSpan(_position, size)).ToArray();
        _position += size;
        return uvs;
    }
}
