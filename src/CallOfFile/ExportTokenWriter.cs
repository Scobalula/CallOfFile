// -----------------------------------------------
// Call of File - By Scobalula
// Refer to LICENSE.md for license information.
// -----------------------------------------------
using System.Globalization;
using System.Numerics;
using System.Text;

namespace CallOfFile;

/// <summary>
/// A writer that produces *_EXPORT files.
/// </summary>
public sealed class ExportTokenWriter : TokenWriter
{
    private const int FlushSize = 1 << 16;

    private const int MaximumValueLength = 32;

    private readonly Stream? _stream;

    private readonly TextWriter? _writer;

    private readonly bool _ownsStream;

    private readonly byte[] _newLine;

    private byte[] _buffer = new byte[FlushSize * 2];

    private int _position;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExportTokenWriter"/> class.
    /// </summary>
    /// <param name="fileName">The path to the file to write to.</param>
    public ExportTokenWriter(string fileName) : this(File.Create(fileName))
    {
        _ownsStream = true;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ExportTokenWriter"/> class.
    /// </summary>
    /// <param name="stream">The stream to write to.</param>
    public ExportTokenWriter(Stream stream)
    {
        _stream = stream;
        _newLine = Encoding.UTF8.GetBytes(Environment.NewLine);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ExportTokenWriter"/> class.
    /// </summary>
    /// <param name="writer">The text writer to write to.</param>
    public ExportTokenWriter(TextWriter writer)
    {
        _writer = writer;
        _newLine = Encoding.UTF8.GetBytes(writer.NewLine);
    }

    /// <inheritdoc/>
    public override void WriteSection(string name)
    {
        Write(name);
        WriteLine();
    }

    /// <inheritdoc/>
    public override void WriteComment(string name, string value)
    {
        Write(name);
        Write(" ");
        Write(value);
        WriteLine();
    }

    /// <inheritdoc/>
    public override void WriteBoneInfo(string name, int boneIndex, int parentIndex, string boneName)
    {
        Write(name);
        WriteValue(boneIndex);
        WriteValue(parentIndex);
        WriteQuoted(boneName);
        WriteLine();
    }

    /// <inheritdoc/>
    public override void WriteFloat(string name, float value)
    {
        Write(name);
        WriteValue(value);
        WriteLine();
    }

    /// <inheritdoc/>
    public override void WriteInt(string name, int value)
    {
        Write(name);
        WriteValue(value);
        WriteLine();
    }

    /// <inheritdoc/>
    public override void WriteUInt(string name, uint value)
    {
        Write(name);
        WriteValue(value);
        WriteLine();
    }

    /// <inheritdoc/>
    public override void WriteShort(string name, short value)
    {
        Write(name);
        WriteValue(value);
        WriteLine();
    }

    /// <inheritdoc/>
    public override void WriteUShort(string name, ushort value)
    {
        Write(name);
        WriteValue(value);
        WriteLine();
    }

    /// <inheritdoc/>
    public override void WriteVector2(string name, Vector2 value)
    {
        Write(name);
        WriteValue(value.X);
        WriteValue(value.Y);
        WriteLine();
    }

    /// <inheritdoc/>
    public override void WriteVector3(string name, Vector3 value)
    {
        Write(name);
        WriteValue(value.X);
        WriteValue(value.Y);
        WriteValue(value.Z);
        WriteLine();
    }

    /// <inheritdoc/>
    public override void WriteVector316Bit(string name, Vector3 value)
    {
        WriteVector3(name, value);
    }

    /// <inheritdoc/>
    public override void WriteVector4(string name, Vector4 value)
    {
        Write(name);
        WriteValue(value.X);
        WriteValue(value.Y);
        WriteValue(value.Z);
        WriteValue(value.W);
        WriteLine();
    }

    /// <inheritdoc/>
    public override void WriteVector48Bit(string name, Vector4 value)
    {
        WriteVector4(name, value);
    }

    /// <inheritdoc/>
    public override void WriteBoneWeight(string name, int boneIndex, float boneWeight)
    {
        Write(name);
        WriteValue(boneIndex);
        WriteValue(boneWeight);
        WriteLine();
    }

    /// <inheritdoc/>
    public override void WriteTri(string name, int objectIndex, int materialIndex)
    {
        Write(name);
        WriteValue(objectIndex);
        WriteValue(materialIndex);
        Write(" 0 0");
        WriteLine();
    }

    /// <inheritdoc/>
    public override void WriteTri16(string name, int objectIndex, int materialIndex)
    {
        WriteTri(name, objectIndex, materialIndex);
    }

    /// <inheritdoc/>
    public override void WriteUVSet(string name, ReadOnlySpan<Vector2> values)
    {
        Write(name);
        WriteValue(values.Length);

        foreach (var value in values)
        {
            WriteValue(value.X);
            WriteValue(value.Y);
        }

        WriteLine();
    }

    /// <inheritdoc/>
    public override void WriteUShortString(string name, ushort integerValue, string stringValue)
    {
        Write(name);
        WriteValue(integerValue);
        WriteQuoted(stringValue);
        WriteLine();
    }

    /// <inheritdoc/>
    public override void WriteIntString(string name, uint integerValue, string stringValue)
    {
        Write(name);
        WriteValue(unchecked((int)integerValue));
        WriteQuoted(stringValue);
        WriteLine();
    }

    /// <inheritdoc/>
    public override void WriteUShortStringX3(string name, ushort integerValue, string stringValue1, string stringValue2, string stringValue3)
    {
        Write(name);
        WriteValue(integerValue);
        WriteQuoted(stringValue1);
        WriteQuoted(stringValue2);
        WriteQuoted(stringValue3);
        WriteLine();
    }

    /// <inheritdoc/>
    public override void Dispose()
    {
        if (_stream is { CanWrite: false })
            return;

        try
        {
            Flush();
            _writer?.Flush();
            _stream?.Flush();
        }
        finally
        {
            if (_ownsStream)
                _stream?.Dispose();
        }
    }

    /// <summary>
    /// Appends text produced by another writer.
    /// </summary>
    /// <param name="text">The text to append.</param>
    internal void Append(MemoryStream text)
    {
        Flush();
        Write(text.GetBuffer().AsSpan(0, (int)text.Length));
    }

    private void Flush()
    {
        Write(_buffer.AsSpan(0, _position));
        _position = 0;
    }

    private void Write(ReadOnlySpan<byte> text)
    {
        _stream?.Write(text);
        _writer?.Write(Encoding.UTF8.GetString(text));
    }

    private void EnsureCapacity(int size)
    {
        if (_position + size > _buffer.Length)
            Array.Resize(ref _buffer, Math.Max(_buffer.Length * 2, _position + size));
    }

    private void Write(string text)
    {
        EnsureCapacity(Encoding.UTF8.GetMaxByteCount(text.Length));
        _position += Encoding.UTF8.GetBytes(text, _buffer.AsSpan(_position));
    }

    private void WriteQuoted(string text)
    {
        Write(" \"");
        Write(text);
        Write("\"");
    }

    private void WriteValue(long value)
    {
        EnsureCapacity(MaximumValueLength);
        _buffer[_position++] = (byte)' ';
        value.TryFormat(_buffer.AsSpan(_position), out var length, default, CultureInfo.InvariantCulture);
        _position += length;
    }

    private void WriteValue(float value)
    {
        EnsureCapacity(MaximumValueLength);
        _buffer[_position++] = (byte)' ';
        value.TryFormat(_buffer.AsSpan(_position), out var length, default, CultureInfo.InvariantCulture);
        _position += length;
    }

    private void WriteLine()
    {
        EnsureCapacity(_newLine.Length);
        _newLine.CopyTo(_buffer, _position);
        _position += _newLine.Length;

        if (_writer is not null || _position >= FlushSize)
            Flush();
    }
}
