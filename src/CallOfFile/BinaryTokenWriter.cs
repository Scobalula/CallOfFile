// -----------------------------------------------
// Call of File - By Philip Maher
// Refer to LICENSE.md for license information.
// -----------------------------------------------
using System.Buffers.Binary;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using K4os.Compression.LZ4;

namespace CallOfFile;

/// <summary>
/// A writer that produces *_BIN files. Tokens are buffered in memory and compressed to the output when the writer is disposed.
/// </summary>
/// <param name="output">The stream to write to, flushed and left open when the writer is disposed.</param>
public sealed class BinaryTokenWriter(Stream output) : TokenWriter
{
    private readonly bool _ownsOutput;

    private byte[] _buffer = new byte[65536];

    private int _position;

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
        var scaled = Vector3.Round(value * short.MaxValue);

        WriteHash(name, TokenDataType.Vector316Bit);
        Write((short)scaled.X);
        Write((short)scaled.Y);
        Write((short)scaled.Z);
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
        var scaled = Vector4.Round(value * byte.MaxValue);

        WriteHash(name, TokenDataType.Vector48Bit);
        Align();
        Write((byte)scaled.X);
        Write((byte)scaled.Y);
        Write((byte)scaled.Z);
        Write((byte)scaled.W);
    }

    /// <inheritdoc/>
    public override void WriteBoneWeight(string name, int boneIndex, float boneWeight)
    {
        WriteHash(name, TokenDataType.BoneWeight);
        Write((ushort)boneIndex);
        Write(boneWeight);
    }

    /// <inheritdoc/>
    public override void WriteTri(string name, int objectIndex, int materialIndex)
    {
        WriteHash(name, TokenDataType.Tri);
        Write((byte)objectIndex);
        Write((byte)materialIndex);
    }

    /// <inheritdoc/>
    public override void WriteTri16(string name, int objectIndex, int materialIndex)
    {
        WriteHash(name, TokenDataType.Tri16);
        Write((ushort)objectIndex);
        Write((ushort)materialIndex);
    }

    /// <inheritdoc/>
    public override void WriteUVSet(string name, ReadOnlySpan<Vector2> values)
    {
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
    /// Compresses the buffered tokens to the output and flushes it, closing it only if the writer opened it.
    /// </summary>
    public override void Dispose()
    {
        try
        {
            Align();
            EnsureCapacity(0);

            var compressed = GC.AllocateUninitializedArray<byte>(LZ4Codec.MaximumOutputSize(_position));
            var compressedLength = LZ4Codec.Encode(_buffer.AsSpan(0, _position), compressed);

            Span<byte> header = stackalloc byte[9];
            "*LZ4*"u8.CopyTo(header);
            BinaryPrimitives.WriteInt32LittleEndian(header[5..], _position);

            output.Write(header);
            output.Write(compressed, 0, compressedLength);
            output.Flush();
        }
        finally
        {
            if (_ownsOutput)
                output.Dispose();
        }
    }

    private void Align() => _position = (_position + 3) & ~3;

    private void EnsureCapacity(int size)
    {
        if (_position + size > _buffer.Length)
            Array.Resize(ref _buffer, Math.Max(_buffer.Length * 2, _position + size));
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
