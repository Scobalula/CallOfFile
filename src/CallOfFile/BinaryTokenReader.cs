// -----------------------------------------------
// Call of File - By Scobalula
// Refer to LICENSE.md for license information.
// -----------------------------------------------
using System.Buffers.Binary;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using K4os.Compression.LZ4;

namespace CallOfFile;

/// <summary>
/// A reader that consumes tokens from *_BIN files.
/// </summary>
/// <param name="data">The contents of a *_BIN file.</param>
/// <exception cref="InvalidDataException">Thrown if the data is not a valid *_BIN file.</exception>
public sealed class BinaryTokenReader(ReadOnlySpan<byte> data) : TokenReader
{
    private const int ChunkSize = 1 << 18;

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
        if (ReadHeader() is not { } token)
            return null;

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
            TokenDataType.Vector316Bit => new TokenDataVector3(token, ReadVector316Bit()),
            TokenDataType.Vector48Bit => new TokenDataVector4(token, ReadVector48Bit()),
            TokenDataType.BoneWeight => new TokenDataBoneWeight(token, Read<ushort>(), Read<float>()),
            TokenDataType.BoneInfo => new TokenDataBoneInfo(token, ReadAligned<int>(), Read<int>(), ReadString()),
            TokenDataType.UVSet => new TokenDataUVSet(token, ReadUVs().ToArray()),
            TokenDataType.UShortString => new TokenDataUIntString(token, Read<ushort>(), ReadString()),
            TokenDataType.UShortStringX3 => new TokenDataUIntStringX3(token, Read<ushort>(), ReadString(), ReadString(), ReadString()),
            TokenDataType.IntString => new TokenDataUIntString(token, ReadAligned<uint>(), ReadString()),
            TokenDataType.Tri => new TokenDataTri(token, Read<byte>(), Read<byte>()),
            TokenDataType.Tri16 => new TokenDataTri(token, ReadAligned<ushort>(), Read<ushort>()),
            _ => throw new UnreachableException(),
        };
    }

    /// <inheritdoc/>
    public override void CopyTo(TokenWriter writer)
    {
        if (writer is ExportTokenWriter output && _buffer.Length - _position > ChunkSize)
            _position = OrderedChunks.Convert(_position, _buffer.Length, FindChunkEnd, ConvertChunk, output.Append);

        while (CopyToken(writer))
        {
        }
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

        var length = BinaryPrimitives.ReadInt32LittleEndian(data[5..]);

        if (length < 0 || length > (data.Length - 9) * 255L)
            throw new InvalidDataException("Invalid *_BIN decompressed size.");

        var buffer = GC.AllocateUninitializedArray<byte>(length);

        if (LZ4Codec.Decode(data[9..], buffer) != buffer.Length)
            throw new InvalidDataException("Failed to decompress *_BIN file.");

        return buffer;
    }

    private static int GetFixedSize(TokenDataType dataType) => dataType switch
    {
        TokenDataType.Comment => 4,
        TokenDataType.Section => 4,
        TokenDataType.Short => 4,
        TokenDataType.UShort => 4,
        TokenDataType.UShortString => 4,
        TokenDataType.UShortStringX3 => 4,
        TokenDataType.Tri => 4,
        TokenDataType.Vector2 => 12,
        TokenDataType.BoneInfo => 12,
        TokenDataType.Vector3 => 16,
        TokenDataType.Vector4 => 20,
        _ => 8,
    };

    private static int GetStringCount(TokenDataType dataType) => dataType switch
    {
        TokenDataType.Comment => 1,
        TokenDataType.BoneInfo => 1,
        TokenDataType.UShortString => 1,
        TokenDataType.IntString => 1,
        TokenDataType.UShortStringX3 => 3,
        _ => 0,
    };

    private MemoryStream ConvertChunk(int start, int end)
    {
        var reader = new BinaryTokenReader(_buffer.AsSpan(start..end));
        var output = new MemoryStream(ChunkSize * 4);

        using var writer = new ExportTokenWriter(output);

        while (reader.CopyToken(writer))
        {
        }

        return output;
    }

    private int FindChunkEnd(int start)
    {
        var position = start;

        while (position < _buffer.Length && position - start < ChunkSize)
            position = SkipToken(position);

        return Math.Min(position, _buffer.Length);
    }

    private int SkipToken(int position)
    {
        if (_buffer.Length - position < 4 || Token.Find(BitConverter.ToUInt16(_buffer, position)) is not { } token)
            return _buffer.Length;

        if (token.DataType == TokenDataType.UVSet)
            return position + 4 + Math.Max((int)BitConverter.ToUInt16(_buffer, position + 2), 1) * 8;

        return SkipStrings(position + GetFixedSize(token.DataType), GetStringCount(token.DataType));
    }

    private int SkipStrings(int position, int count)
    {
        for (var index = 0; index < count && position < _buffer.Length; index++)
        {
            var length = _buffer.AsSpan(position).IndexOf((byte)0);

            if (length < 0)
                return _buffer.Length;

            position = (position + length + 4) & ~3;
        }

        return position;
    }

    private bool CopyToken(TokenWriter writer)
    {
        if (ReadHeader() is not { } token)
            return false;

        var name = token.Name;

        switch (token.DataType)
        {
            case TokenDataType.Comment:
                writer.WriteComment(name, ReadString());
                break;
            case TokenDataType.Section:
                writer.WriteSection(name);
                break;
            case TokenDataType.Short:
                writer.WriteShort(name, Read<short>());
                break;
            case TokenDataType.UShort:
                writer.WriteUShort(name, Read<ushort>());
                break;
            case TokenDataType.Int:
                writer.WriteInt(name, ReadAligned<int>());
                break;
            case TokenDataType.UInt:
                writer.WriteUInt(name, ReadAligned<uint>());
                break;
            case TokenDataType.Float:
                writer.WriteFloat(name, ReadAligned<float>());
                break;
            case TokenDataType.Vector2:
                writer.WriteVector2(name, ReadAligned<Vector2>());
                break;
            case TokenDataType.Vector3:
                writer.WriteVector3(name, ReadAligned<Vector3>());
                break;
            case TokenDataType.Vector4:
                writer.WriteVector4(name, ReadAligned<Vector4>());
                break;
            case TokenDataType.Vector316Bit:
                writer.WriteVector316Bit(name, ReadVector316Bit());
                break;
            case TokenDataType.Vector48Bit:
                writer.WriteVector48Bit(name, ReadVector48Bit());
                break;
            case TokenDataType.BoneWeight:
                writer.WriteBoneWeight(name, Read<ushort>(), Read<float>());
                break;
            case TokenDataType.BoneInfo:
                writer.WriteBoneInfo(name, ReadAligned<int>(), Read<int>(), ReadString());
                break;
            case TokenDataType.UVSet:
                writer.WriteUVSet(name, ReadUVs());
                break;
            case TokenDataType.UShortString:
                writer.WriteUShortString(name, Read<ushort>(), ReadString());
                break;
            case TokenDataType.UShortStringX3:
                writer.WriteUShortStringX3(name, Read<ushort>(), ReadString(), ReadString(), ReadString());
                break;
            case TokenDataType.IntString:
                writer.WriteIntString(name, ReadAligned<uint>(), ReadString());
                break;
            case TokenDataType.Tri:
                writer.WriteTri(name, Read<byte>(), Read<byte>());
                break;
            case TokenDataType.Tri16:
                writer.WriteTri16(name, ReadAligned<ushort>(), Read<ushort>());
                break;
        }

        return true;
    }

    private Token? ReadHeader()
    {
        Align();

        if (_position >= _buffer.Length)
            return null;

        var hash = Read<ushort>();

        return Token.Find(hash) ?? throw new InvalidDataException($"Unrecognized token hash 0x{hash:X4} at offset {_position - 2}.");
    }

    private void Align() => _position = (_position + 3) & ~3;

    private T Read<T>() where T : unmanaged
    {
        if (_buffer.Length - _position < Unsafe.SizeOf<T>())
            throw new InvalidDataException($"Unexpected end of file at offset {_position}.");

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

        var remaining = _buffer.AsSpan(Math.Min(_position, _buffer.Length));
        var length = remaining.IndexOf((byte)0);

        if (length < 0)
            throw new InvalidDataException($"Unterminated string at offset {_position}.");

        _position += length + 1;
        return Decode(remaining[..length]);
    }

    private Vector3 ReadVector316Bit() => new Vector3(Read<short>(), Read<short>(), Read<short>()) / short.MaxValue;

    private Vector4 ReadVector48Bit() => new Vector4(ReadAligned<byte>(), Read<byte>(), Read<byte>(), Read<byte>()) * (1.0f / byte.MaxValue);

    private ReadOnlySpan<Vector2> ReadUVs()
    {
        var size = Math.Max((int)Read<ushort>(), 1) * Unsafe.SizeOf<Vector2>();

        if (_buffer.Length - _position < size)
            throw new InvalidDataException($"Unexpected end of file at offset {_position}.");

        var uvs = MemoryMarshal.Cast<byte, Vector2>(_buffer.AsSpan(_position, size));
        _position += size;
        return uvs;
    }
}
