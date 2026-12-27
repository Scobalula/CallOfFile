// -----------------------------------------------
// Call of File - By Scobalula
// Refer to LICENSE.md for license information.
// -----------------------------------------------
using System.Buffers.Binary;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace CallOfFile;

/// <summary>
/// A writer that produces *_BIN files.
/// </summary>
/// <param name="output">The stream to write to.</param>
public sealed class BinaryTokenWriter(Stream output) : TokenWriter
{
    private const int BufferSize = 1 << 16;

    private const int BlockSize = 1 << 20;

    private const int MaximumUVCount = 16;

    private readonly bool _ownsOutput;

    private readonly List<CompressedBlock> _blocks = [];

    private byte[] _buffer = new byte[BufferSize];

    private int _position;

    private int _completedLength;

    /// <summary>
    /// Initializes a new instance of the <see cref="BinaryTokenWriter"/> class.
    /// </summary>
    /// <param name="fileName">The path to the file to write to.</param>
    public BinaryTokenWriter(string fileName) : this(File.Create(fileName))
    {
        _ownsOutput = true;
    }

    /// <inheritdoc/>
    public override void WriteSection(string name)
    {
        WriteHash(name, TokenDataType.Section);
    }

    /// <inheritdoc/>
    public override void WriteComment(string name, string value)
    {
        WriteHash(name, TokenDataType.Comment);
        WriteString(value);
    }

    /// <inheritdoc/>
    public override void WriteBoneInfo(string name, int boneIndex, int parentIndex, string boneName)
    {
        WriteHash(name, TokenDataType.BoneInfo);
        Align();
        Write(boneIndex);
        Write(parentIndex);
        WriteString(boneName);
    }

    /// <inheritdoc/>
    public override void WriteFloat(string name, float value)
    {
        WriteHash(name, TokenDataType.Float);
        Align();
        Write(value);
    }

    /// <inheritdoc/>
    public override void WriteInt(string name, int value)
    {
        WriteHash(name, TokenDataType.Int);
        Align();
        Write(value);
    }

    /// <inheritdoc/>
    public override void WriteUInt(string name, uint value)
    {
        WriteHash(name, TokenDataType.UInt);
        Align();
        Write(value);
    }

    /// <inheritdoc/>
    public override void WriteShort(string name, short value)
    {
        WriteHash(name, TokenDataType.Short);
        Write(value);
    }

    /// <inheritdoc/>
    public override void WriteUShort(string name, ushort value)
    {
        WriteHash(name, TokenDataType.UShort);
        Write(value);
    }

    /// <inheritdoc/>
    public override void WriteVector2(string name, Vector2 value)
    {
        WriteHash(name, TokenDataType.Vector2);
        Align();
        Write(value);
    }

    /// <inheritdoc/>
    public override void WriteVector3(string name, Vector3 value)
    {
        WriteHash(name, TokenDataType.Vector3);
        Align();
        Write(value);
    }

    /// <inheritdoc/>
    public override void WriteVector316Bit(string name, Vector3 value)
    {
        WriteHash(name, TokenDataType.Vector316Bit);
        Write(ToNormalizedShort(value.X));
        Write(ToNormalizedShort(value.Y));
        Write(ToNormalizedShort(value.Z));
    }

    /// <inheritdoc/>
    public override void WriteVector4(string name, Vector4 value)
    {
        WriteHash(name, TokenDataType.Vector4);
        Align();
        Write(value);
    }

    /// <inheritdoc/>
    public override void WriteVector48Bit(string name, Vector4 value)
    {
        WriteHash(name, TokenDataType.Vector48Bit);
        Align();
        Write(ToNormalizedByte(value.X));
        Write(ToNormalizedByte(value.Y));
        Write(ToNormalizedByte(value.Z));
        Write(ToNormalizedByte(value.W));
    }

    /// <inheritdoc/>
    public override void WriteBoneWeight(string name, int boneIndex, float boneWeight)
    {
        WriteHash(name, TokenDataType.BoneWeight);
        Write(ToUShort(name, boneIndex));
        Write(Math.Clamp(boneWeight, 0.0f, 1.0f));
    }

    /// <inheritdoc/>
    public override void WriteTri(string name, int objectIndex, int materialIndex)
    {
        WriteHash(name, TokenDataType.Tri);
        Write(ToByte(name, objectIndex));
        Write(ToByte(name, materialIndex));
    }

    /// <inheritdoc/>
    public override void WriteTri16(string name, int objectIndex, int materialIndex)
    {
        WriteHash(name, TokenDataType.Tri16);
        Align();
        Write(ToUShort(name, objectIndex));
        Write(ToUShort(name, materialIndex));
    }

    /// <inheritdoc/>
    public override void WriteUVSet(string name, ReadOnlySpan<Vector2> values)
    {
        if (values.Length > MaximumUVCount)
            throw new InvalidDataException($"{name} has {values.Length} UV layers but the maximum is {MaximumUVCount}.");

        WriteHash(name, TokenDataType.UVSet);
        Write((ushort)values.Length);

        foreach (var value in values)
            Write(value);
    }

    /// <inheritdoc/>
    public override void WriteUShortString(string name, ushort integerValue, string stringValue)
    {
        WriteHash(name, TokenDataType.UShortString);
        Write(integerValue);
        WriteString(stringValue);
    }

    /// <inheritdoc/>
    public override void WriteIntString(string name, uint integerValue, string stringValue)
    {
        WriteHash(name, TokenDataType.IntString);
        Align();
        Write(integerValue);
        WriteString(stringValue);
    }

    /// <inheritdoc/>
    public override void WriteUShortStringX3(string name, ushort integerValue, string stringValue1, string stringValue2, string stringValue3)
    {
        WriteHash(name, TokenDataType.UShortStringX3);
        Write(integerValue);
        WriteString(stringValue1);
        WriteString(stringValue2);
        WriteString(stringValue3);
    }

    /// <summary>
    /// Compresses the buffered tokens and writes them to the output.
    /// </summary>
    public override void Dispose()
    {
        try
        {
            CompleteBlocks();

            Span<byte> header = stackalloc byte[9];
            "*LZ4*"u8.CopyTo(header);
            BinaryPrimitives.WriteInt32LittleEndian(header[5..], _completedLength);

            output.Write(header);
            CompressedBlock.Write(output, _blocks);
            output.Flush();
        }
        finally
        {
            if (_ownsOutput)
                output.Dispose();
        }
    }

    /// <summary>
    /// Compresses the tokens written so far.
    /// </summary>
    internal void CompleteBlocks()
    {
        Align();

        if (_position == 0)
            return;

        EnsureCapacity(0);

        var payload = _buffer.AsMemory(0, _position);
        var blocks = new CompressedBlock[(_position - 1) / BlockSize + 1];

        Parallel.For(0, blocks.Length, index => blocks[index] = new CompressedBlock(payload.Span[(index * BlockSize)..Math.Min((index + 1) * BlockSize, payload.Length)]));

        _blocks.AddRange(blocks);
        _completedLength = checked(_completedLength + _position);
        _buffer = [];
        _position = 0;
    }

    /// <summary>
    /// Appends the completed tokens of another writer.
    /// </summary>
    /// <param name="other">The writer to append.</param>
    internal void Append(BinaryTokenWriter other)
    {
        CompleteBlocks();
        _blocks.AddRange(other._blocks);
        _completedLength = checked(_completedLength + other._completedLength);
    }

    private static short ToNormalizedShort(float value) => (short)(Math.Clamp(value, -1.0f, 1.0f) * short.MaxValue + (value < 0.0f ? -0.5f : 0.5f));

    private static byte ToNormalizedByte(float value) => (byte)(Math.Clamp(value, 0.0f, 1.0f) * byte.MaxValue + 0.5f);

    private static byte ToByte(string name, int value) => value is >= byte.MinValue and <= byte.MaxValue ? (byte)value : throw new InvalidDataException($"{value} is out of range for {name}.");

    private void Align() => _position = (_position + 3) & ~3;

    private void EnsureCapacity(int size)
    {
        if (_position + size > _buffer.Length)
            Array.Resize(ref _buffer, Math.Max(Math.Max(_buffer.Length * 2, BufferSize), _position + size));
    }

    private void Write<T>(T value) where T : unmanaged
    {
        EnsureCapacity(Unsafe.SizeOf<T>());
        MemoryMarshal.Write(_buffer.AsSpan(_position), in value);
        _position += Unsafe.SizeOf<T>();
    }

    private void WriteHash(string name, TokenDataType dataType)
    {
        Align();
        Write(Token.CalculateHash(name, dataType));
    }

    private void WriteString(string value)
    {
        Align();
        EnsureCapacity(Encoding.UTF8.GetMaxByteCount(value.Length) + 1);
        _position += Encoding.UTF8.GetBytes(value, _buffer.AsSpan(_position));
        _buffer[_position++] = 0;
    }
}
