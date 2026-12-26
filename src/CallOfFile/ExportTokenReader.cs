// -----------------------------------------------
// Call of File - By Scobalula
// Refer to LICENSE.md for license information.
// -----------------------------------------------
using System.Buffers;
using System.Diagnostics;
using System.Globalization;
using System.Numerics;

namespace CallOfFile;

/// <summary>
/// A reader that consumes tokens from *_EXPORT files.
/// </summary>
/// <param name="reader">The text reader to read from.</param>
public sealed class ExportTokenReader(TextReader reader) : TokenReader
{
    private static readonly SearchValues<char> Separators = SearchValues.Create(" \t,");

    private readonly List<Range> _arguments = new(16);

    private readonly bool _ownsReader;

    private string _line = string.Empty;

    private int _lineNumber;
    private int _argument;
    private int _tokenStart;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExportTokenReader"/> class.
    /// </summary>
    /// <param name="fileName">The path to the file to read from.</param>
    public ExportTokenReader(string fileName) : this(new StreamReader(fileName))
    {
        _ownsReader = true;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ExportTokenReader"/> class.
    /// </summary>
    /// <param name="stream">The stream to read from.</param>
    public ExportTokenReader(Stream stream) : this(new StreamReader(stream, leaveOpen: true))
    {
        _ownsReader = true;
    }

    /// <inheritdoc/>
    public override TokenData? ReadToken()
    {
        while (_argument >= _arguments.Count)
        {
            if (reader.ReadLine() is not { } line)
                return null;

            _line = line;
            _lineNumber++;
            _argument = 0;

            var content = line.AsSpan().Trim();
            var commentLength = content.StartsWith("//") ? 2 : content.StartsWith(";") ? 1 : 0;

            if (commentLength > 0)
            {
                _arguments.Clear();
                return new TokenDataComment(Token.Find(content[..commentLength], 1, false)!, content[commentLength..].TrimStart().ToString());
            }

            Tokenize();
        }

        _tokenStart = _argument;
        var name = _line.AsSpan(_arguments[_tokenStart]);
        var token = FindToken(name) ?? throw new InvalidDataException($"Unrecognized token on line {_lineNumber}: {_line}");

        try
        {
            return Parse(token);
        }
        catch (Exception exception) when (exception is FormatException or OverflowException or ArgumentOutOfRangeException)
        {
            throw new InvalidDataException($"Invalid {token.Name} token on line {_lineNumber}: {_line}", exception);
        }
    }

    /// <inheritdoc/>
    public override void Dispose()
    {
        if (_ownsReader)
            reader.Dispose();
    }

    private Token? FindToken(ReadOnlySpan<char> name)
    {
        for (int i = _tokenStart + 1; i < _arguments.Count; i++)
        {
            var range = _arguments[i];
            bool quoted = range.End.Value < _line.Length && _line[range.End.Value] == '"' && _line[range.Start.Value - 1] == '"';
            if (quoted || !Token.IsTextToken(_line.AsSpan(range)))
                continue;

            if (Token.Find(name, i - _tokenStart - 1, true) is { } token)
            {
                _argument = i;
                return token;
            }
        }

        _argument = _arguments.Count;
        return Token.Find(name, _argument - _tokenStart - 1, false);
    }

    private void Tokenize()
    {
        _arguments.Clear();

        var position = 0;

        while (true)
        {
            var start = _line.AsSpan(position).IndexOfAnyExcept(Separators);

            if (start < 0)
                return;

            position += start;

            if (_line[position] == ';' || _line.AsSpan(position).StartsWith("//"))
                return;

            if (_line[position] == '"')
            {
                var length = _line.AsSpan(position + 1).IndexOf('"');

                if (length < 0)
                    throw new InvalidDataException($"Unterminated string on line {_lineNumber}: {_line}");

                _arguments.Add(new Range(position + 1, position + 1 + length));
                position += length + 2;
            }
            else
            {
                var length = _line.AsSpan(position).IndexOfAny(Separators);

                if (length < 0)
                    length = _line.Length - position;

                _arguments.Add(new Range(position, position + length));
                position += length;
            }
        }
    }

    private TokenData Parse(Token token) => token.DataType switch
    {
        TokenDataType.Section => new TokenData(token),
        TokenDataType.Short => new TokenDataInt(token, Parse<short>(1)),
        TokenDataType.UShort => new TokenDataUInt(token, Parse<ushort>(1)),
        TokenDataType.Int => new TokenDataInt(token, Parse<int>(1)),
        TokenDataType.UInt => new TokenDataUInt(token, Parse<uint>(1)),
        TokenDataType.Float => new TokenDataFloat(token, Parse<float>(1)),
        TokenDataType.Vector2 => new TokenDataVector2(token, new Vector2(Parse<float>(1), Parse<float>(2))),
        TokenDataType.Vector3 or TokenDataType.Vector316Bit => new TokenDataVector3(token, new Vector3(Parse<float>(1), Parse<float>(2), Parse<float>(3))),
        TokenDataType.Vector4 or TokenDataType.Vector48Bit => new TokenDataVector4(token, new Vector4(Parse<float>(1), Parse<float>(2), Parse<float>(3), Parse<float>(4))),
        TokenDataType.BoneWeight => new TokenDataBoneWeight(token, Parse<ushort>(1), Parse<float>(2)),
        TokenDataType.BoneInfo => new TokenDataBoneInfo(token, Parse<int>(1), Parse<int>(2), Parse<string>(3)),
        TokenDataType.UVSet => new TokenDataUVSet(token, ParseUVs()),
        TokenDataType.UShortString => new TokenDataUIntString(token, Parse<ushort>(1), Parse<string>(2)),
        TokenDataType.UShortStringX3 => new TokenDataUIntStringX3(token, Parse<ushort>(1), Parse<string>(2), Parse<string>(3), Parse<string>(4)),
        TokenDataType.IntString => new TokenDataUIntString(token, ParseIntStringValue(), Parse<string>(2)),
        TokenDataType.Tri or TokenDataType.Tri16 => new TokenDataTri(token, Parse<int>(1), Parse<int>(2)),
        _ => throw new UnreachableException(),
    };

    private T Parse<T>(int index) where T : ISpanParsable<T> => T.Parse(_line.AsSpan(_arguments[_tokenStart + index]), CultureInfo.InvariantCulture);

    private uint ParseIntStringValue()
    {
        var value = _line.AsSpan(_arguments[_tokenStart + 1]);
        if (uint.TryParse(value, CultureInfo.InvariantCulture, out uint bits))
            return bits;

        return unchecked((uint)int.Parse(value, CultureInfo.InvariantCulture));
    }

    private Vector2[] ParseUVs()
    {
        var uvs = new Vector2[Math.Max(Parse<int>(1), 1)];

        for (var index = 0; index < uvs.Length; index++)
            uvs[index] = new Vector2(Parse<float>(2 + index * 2), Parse<float>(3 + index * 2));

        return uvs;
    }
}
