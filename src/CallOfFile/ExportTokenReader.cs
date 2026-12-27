// -----------------------------------------------
// Call of File - By Scobalula
// Refer to LICENSE.md for license information.
// -----------------------------------------------
using System.Buffers.Text;
using System.Diagnostics;
using System.Numerics;
using System.Text;

namespace CallOfFile;

/// <summary>
/// A reader that consumes tokens from *_EXPORT files.
/// </summary>
/// <param name="data">The contents of an *_EXPORT file.</param>
public sealed class ExportTokenReader(byte[] data) : TokenReader
{
    private const int ChunkSize = 1 << 19;

    private static readonly double[] PowersOf10 = [1e0, 1e1, 1e2, 1e3, 1e4, 1e5, 1e6, 1e7, 1e8, 1e9, 1e10, 1e11, 1e12, 1e13, 1e14, 1e15];

    private readonly byte[] _buffer = ConvertToUtf8(data);

    private Vector2[] _uvs = new Vector2[1];

    private int _position;

    private int _tokenStart;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExportTokenReader"/> class.
    /// </summary>
    /// <param name="fileName">The path to the file to read from.</param>
    public ExportTokenReader(string fileName) : this(File.ReadAllBytes(fileName))
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ExportTokenReader"/> class.
    /// </summary>
    /// <param name="stream">The stream to read from.</param>
    public ExportTokenReader(Stream stream) : this(ReadAllBytes(stream))
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ExportTokenReader"/> class.
    /// </summary>
    /// <param name="reader">The text reader to read from.</param>
    public ExportTokenReader(TextReader reader) : this(Encoding.UTF8.GetBytes(reader.ReadToEnd()))
    {
    }

    /// <inheritdoc/>
    public override TokenData? ReadToken()
    {
        if (ReadHeader() is not { } token)
            return null;

        return token.DataType switch
        {
            TokenDataType.Comment => new TokenDataComment(token, ReadComment()),
            TokenDataType.Section => new TokenData(token),
            TokenDataType.Short => new TokenDataInt(token, ReadInteger<short>()),
            TokenDataType.UShort => new TokenDataUInt(token, ReadInteger<ushort>()),
            TokenDataType.Int => new TokenDataInt(token, ReadInteger<int>()),
            TokenDataType.UInt => new TokenDataUInt(token, ReadInteger<uint>()),
            TokenDataType.Float => new TokenDataFloat(token, ReadFloat()),
            TokenDataType.Vector2 => new TokenDataVector2(token, ReadVector2()),
            TokenDataType.Vector3 => new TokenDataVector3(token, ReadVector3()),
            TokenDataType.Vector316Bit => new TokenDataVector3(token, ReadVector3()),
            TokenDataType.Vector4 => new TokenDataVector4(token, ReadVector4()),
            TokenDataType.Vector48Bit => new TokenDataVector4(token, ReadVector4()),
            TokenDataType.BoneWeight => new TokenDataBoneWeight(token, ReadInteger<ushort>(), ReadFloat()),
            TokenDataType.BoneInfo => new TokenDataBoneInfo(token, ReadInteger<int>(), ReadInteger<int>(), ReadString()),
            TokenDataType.UVSet => new TokenDataUVSet(token, ReadUVs().ToArray()),
            TokenDataType.UShortString => new TokenDataUIntString(token, ReadInteger<ushort>(), ReadString()),
            TokenDataType.UShortStringX3 => new TokenDataUIntStringX3(token, ReadInteger<ushort>(), ReadString(), ReadString(), ReadString()),
            TokenDataType.IntString => new TokenDataUIntString(token, ReadIntStringValue(), ReadString()),
            TokenDataType.Tri => new TokenDataTri(token, ReadInteger<int>(), ReadTriMaterial()),
            TokenDataType.Tri16 => new TokenDataTri(token, ReadInteger<int>(), ReadTriMaterial()),
            _ => throw new UnreachableException(),
        };
    }

    /// <inheritdoc/>
    public override void CopyTo(TokenWriter writer)
    {
        if (writer is BinaryTokenWriter output && _buffer.Length - _position > ChunkSize)
            _position = OrderedChunks.Convert(_position, _buffer.Length, FindChunkEnd, ConvertChunk, output.Append);

        while (CopyToken(writer))
        {
        }
    }

    private static byte[] ConvertToUtf8(byte[] data)
    {
        if (data.AsSpan().StartsWith(Encoding.UTF8.Preamble))
            return data[Encoding.UTF8.Preamble.Length..];

        if (data.AsSpan().StartsWith(Encoding.Unicode.Preamble) || data.AsSpan().StartsWith(Encoding.BigEndianUnicode.Preamble))
            return Encoding.UTF8.GetBytes(new StreamReader(new MemoryStream(data)).ReadToEnd());

        return data;
    }

    private static bool IsSeparator(byte value) => value is <= (byte)' ' or (byte)',';

    private static (int NumberCount, bool HasString) GetValueLayout(TokenDataType dataType) => dataType switch
    {
        TokenDataType.BoneInfo => (2, true),
        TokenDataType.BoneWeight => (2, false),
        TokenDataType.UShortString => (1, true),
        TokenDataType.IntString => (1, true),
        _ => (1, false),
    };

    private BinaryTokenWriter ConvertChunk(int start, int end)
    {
        var reader = new ExportTokenReader(_buffer[start..end]);
        var writer = new BinaryTokenWriter(Stream.Null);

        while (reader.CopyToken(writer))
        {
        }

        writer.CompleteBlocks();

        return writer;
    }

    private int FindChunkEnd(int start)
    {
        var position = start + (long)ChunkSize;

        while (position < _buffer.Length)
        {
            var length = _buffer.AsSpan((int)position).IndexOf((byte)'\n');

            if (length < 0)
                break;

            position += length + 1;

            if (Token.Find(GetWord(SkipSeparators((int)position))).Length > 0)
                return (int)position;
        }

        return _buffer.Length;
    }

    private bool CopyToken(TokenWriter writer)
    {
        if (ReadHeader() is not { } token)
            return false;

        var name = token.Name;

        switch (token.DataType)
        {
            case TokenDataType.Comment:
                writer.WriteComment(name, ReadComment());
                break;
            case TokenDataType.Section:
                writer.WriteSection(name);
                break;
            case TokenDataType.Short:
                writer.WriteShort(name, ReadInteger<short>());
                break;
            case TokenDataType.UShort:
                writer.WriteUShort(name, ReadInteger<ushort>());
                break;
            case TokenDataType.Int:
                writer.WriteInt(name, ReadInteger<int>());
                break;
            case TokenDataType.UInt:
                writer.WriteUInt(name, ReadInteger<uint>());
                break;
            case TokenDataType.Float:
                writer.WriteFloat(name, ReadFloat());
                break;
            case TokenDataType.Vector2:
                writer.WriteVector2(name, ReadVector2());
                break;
            case TokenDataType.Vector3:
                writer.WriteVector3(name, ReadVector3());
                break;
            case TokenDataType.Vector4:
                writer.WriteVector4(name, ReadVector4());
                break;
            case TokenDataType.Vector316Bit:
                writer.WriteVector316Bit(name, ReadVector3());
                break;
            case TokenDataType.Vector48Bit:
                writer.WriteVector48Bit(name, ReadVector4());
                break;
            case TokenDataType.BoneWeight:
                writer.WriteBoneWeight(name, ReadInteger<ushort>(), ReadFloat());
                break;
            case TokenDataType.BoneInfo:
                writer.WriteBoneInfo(name, ReadInteger<int>(), ReadInteger<int>(), ReadString());
                break;
            case TokenDataType.UVSet:
                writer.WriteUVSet(name, ReadUVs());
                break;
            case TokenDataType.UShortString:
                writer.WriteUShortString(name, ReadInteger<ushort>(), ReadString());
                break;
            case TokenDataType.UShortStringX3:
                writer.WriteUShortStringX3(name, ReadInteger<ushort>(), ReadString(), ReadString(), ReadString());
                break;
            case TokenDataType.IntString:
                writer.WriteIntString(name, ReadIntStringValue(), ReadString());
                break;
            case TokenDataType.Tri:
                writer.WriteTri(name, ReadInteger<int>(), ReadTriMaterial());
                break;
            case TokenDataType.Tri16:
                writer.WriteTri16(name, ReadInteger<int>(), ReadTriMaterial());
                break;
        }

        return true;
    }

    private Token? ReadHeader()
    {
        _position = SkipSeparators(_position);
        _tokenStart = _position;

        if (_position >= _buffer.Length)
            return null;

        var name = IsComment(_position) ? _buffer.AsSpan(_position, _buffer[_position] == ';' ? 1 : 2) : GetWord(_position);
        var tokens = Token.Find(name);

        _position += name.Length;

        return tokens.Length switch
        {
            0 => throw CreateException("Unrecognized token"),
            1 => tokens[0],
            _ => SelectToken(tokens),
        };
    }

    private Token SelectToken(Token[] tokens)
    {
        var position = _position;
        var numberCount = 0;

        while (IsNumber(SkipSeparators(position)))
        {
            position = SkipSeparators(position);
            position += GetWord(position).Length;
            numberCount++;
        }

        var hasString = IsString(position);

        foreach (var token in tokens)
        {
            if (GetValueLayout(token.DataType) == (numberCount, hasString))
                return token;
        }

        throw CreateException("Invalid token");
    }

    private int SkipSeparators(int position)
    {
        while (position < _buffer.Length && IsSeparator(_buffer[position]))
            position++;

        return position;
    }

    private ReadOnlySpan<byte> GetWord(int position)
    {
        var end = position;

        while (end < _buffer.Length && !IsSeparator(_buffer[end]))
            end++;

        return _buffer.AsSpan(position..end);
    }

    private bool IsComment(int position) => _buffer[position] == ';' || _buffer.AsSpan(position).StartsWith("//"u8);

    private bool IsNumber(int position) => position < _buffer.Length && "0123456789+-."u8.Contains(_buffer[position]);

    private bool IsString(int position)
    {
        var start = SkipSeparators(position);

        if (start >= _buffer.Length || _buffer[start] == '"')
            return start < _buffer.Length;

        return !_buffer.AsSpan(position..start).ContainsAny((byte)'\r', (byte)'\n') && !IsComment(start) && Token.Find(GetWord(start)).Length == 0;
    }

    private string ReadComment()
    {
        var remaining = _buffer.AsSpan(_position);
        var length = remaining.IndexOfAny((byte)'\r', (byte)'\n');
        var comment = length < 0 ? remaining : remaining[..length];

        _position += comment.Length;

        return Decode(comment.TrimStart(" \t"u8));
    }

    private string ReadString()
    {
        var start = SkipSeparators(_position);

        if (start >= _buffer.Length)
            throw CreateException("Incomplete token");

        if (_buffer[start] != '"')
        {
            var word = GetWord(start);
            _position = start + word.Length;
            return Decode(word);
        }

        var end = ++start;

        while (end < _buffer.Length && !"\"\r\n"u8.Contains(_buffer[end]))
            end += _buffer.AsSpan(end).StartsWith("\\\""u8) ? 2 : 1;

        if (end >= _buffer.Length || _buffer[end] != '"')
            throw CreateException("Unterminated string");

        _position = end + 1;

        return Decode(_buffer.AsSpan(start..end));
    }

    private T ReadInteger<T>() where T : IBinaryInteger<T>, IMinMaxValue<T>
    {
        var value = ReadInteger();

        if (value < long.CreateChecked(T.MinValue) || value > long.CreateChecked(T.MaxValue))
            throw CreateException("Out of range token");

        return T.CreateTruncating(value);
    }

    private uint ReadIntStringValue()
    {
        var value = ReadInteger();

        if (value is < int.MinValue or > uint.MaxValue)
            throw CreateException("Out of range token");

        return unchecked((uint)value);
    }

    private long ReadInteger()
    {
        var start = SkipSeparators(_position);
        var word = GetWord(start);

        if (!Utf8Parser.TryParse(word, out long value, out _))
            throw CreateException("Invalid token");

        _position = start + word.Length;

        return value;
    }

    private float ReadFloat()
    {
        _position = SkipSeparators(_position);

        if (TryReadDecimal(out var value))
            return (float)value;

        var word = GetWord(_position);

        if (!Utf8Parser.TryParse(word, out value, out _))
            throw CreateException("Invalid token");

        _position += word.Length;

        return (float)value;
    }

    private bool TryReadDecimal(out double value)
    {
        var isNegative = _position < _buffer.Length && _buffer[_position] == '-';
        var start = isNegative ? _position + 1 : _position;
        var end = start;
        var pointIndex = -1;
        var mantissa = 0L;

        for (; end < _buffer.Length; end++)
        {
            var digit = (uint)(_buffer[end] - '0');

            if (digit <= 9)
                mantissa = mantissa * 10 + digit;
            else if (_buffer[end] == '.' && pointIndex < 0)
                pointIndex = end;
            else
                break;
        }

        var digitCount = pointIndex < 0 ? end - start : end - start - 1;

        value = 0.0;

        if (digitCount is < 1 or > 15 || (end < _buffer.Length && !IsSeparator(_buffer[end])))
            return false;

        value = pointIndex < 0 ? mantissa : mantissa / PowersOf10[end - pointIndex - 1];

        if (isNegative)
            value = -value;

        _position = end;

        return true;
    }

    private Vector2 ReadVector2() => new(ReadFloat(), ReadFloat());

    private Vector3 ReadVector3() => new(ReadFloat(), ReadFloat(), ReadFloat());

    private Vector4 ReadVector4() => new(ReadFloat(), ReadFloat(), ReadFloat(), ReadFloat());

    private ReadOnlySpan<Vector2> ReadUVs()
    {
        int count = ReadInteger<ushort>();

        if (count == 0 && IsNumber(SkipSeparators(_position)))
            count = 1;

        if (count > _uvs.Length)
            _uvs = new Vector2[count];

        for (var index = 0; index < count; index++)
            _uvs[index] = ReadVector2();

        return _uvs.AsSpan(0, count);
    }

    private int ReadTriMaterial()
    {
        var material = ReadInteger<int>();

        for (var index = 0; index < 2 && IsNumber(SkipSeparators(_position)); index++)
            ReadInteger();

        return material;
    }

    private InvalidDataException CreateException(string message)
    {
        var text = _buffer.AsSpan(_tokenStart);
        var length = text.IndexOfAny((byte)'\r', (byte)'\n');

        return new InvalidDataException($"{message} on line {_buffer.AsSpan(0, _tokenStart).Count((byte)'\n') + 1}: {Decode(length < 0 ? text : text[..length])}");
    }
}
