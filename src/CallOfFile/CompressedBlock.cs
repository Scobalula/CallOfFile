// -----------------------------------------------
// Call of File - By Scobalula
// Refer to LICENSE.md for license information.
// -----------------------------------------------
using K4os.Compression.LZ4;

namespace CallOfFile;

/// <summary>
/// An independently compressed LZ4 block that can be joined with others into a single block.
/// </summary>
internal sealed class CompressedBlock
{
    private readonly byte[] _data;

    private readonly int _length;

    private readonly Range _firstLiterals;

    private readonly Range _lastLiterals;

    private readonly int _lastSequence;

    /// <summary>
    /// Initializes a new instance of the <see cref="CompressedBlock"/> class.
    /// </summary>
    /// <param name="payload">The data to compress.</param>
    /// <exception cref="InvalidDataException">Thrown if the data could not be compressed.</exception>
    public CompressedBlock(ReadOnlySpan<byte> payload)
    {
        _data = GC.AllocateUninitializedArray<byte>(LZ4Codec.MaximumOutputSize(payload.Length));
        _length = LZ4Codec.Encode(payload, _data);

        if (_length <= 0)
            throw new InvalidDataException("Failed to compress *_BIN file.");

        var position = 0;

        while (position < _length)
        {
            _lastSequence = position;

            var token = _data[position++];
            var literalCount = ReadLength(token >> 4, ref position);

            _lastLiterals = position..(position + literalCount);
            position += literalCount;

            if (_lastSequence == 0)
                _firstLiterals = _lastLiterals;

            if (position < _length)
            {
                position += sizeof(ushort);
                ReadLength(token & 15, ref position);
            }
        }
    }

    /// <summary>
    /// Writes the provided blocks as a single LZ4 block.
    /// </summary>
    /// <param name="output">The stream to write to.</param>
    /// <param name="blocks">The blocks to write.</param>
    public static void Write(Stream output, IEnumerable<CompressedBlock> blocks)
    {
        var literals = new MemoryStream();

        foreach (var block in blocks)
        {
            literals.Write(block._data.AsSpan(block._firstLiterals));

            if (block._lastSequence == 0)
                continue;

            WriteLiterals(output, literals, block._data[0] & 15);
            output.Write(block._data.AsSpan(block._firstLiterals.End.Value..block._lastSequence));
            literals.Write(block._data.AsSpan(block._lastLiterals));
        }

        WriteLiterals(output, literals, 0);
    }

    private static void WriteLiterals(Stream output, MemoryStream literals, int matchLength)
    {
        var count = (int)literals.Length;

        output.WriteByte((byte)(Math.Min(count, 15) << 4 | matchLength));

        if (count >= 15)
        {
            for (count -= 15; count >= byte.MaxValue; count -= byte.MaxValue)
                output.WriteByte(byte.MaxValue);

            output.WriteByte((byte)count);
        }

        literals.WriteTo(output);
        literals.SetLength(0);
    }

    private int ReadLength(int length, ref int position)
    {
        if (length < 15)
            return length;

        byte extra;

        do
        {
            extra = _data[position++];
            length += extra;
        }
        while (extra == byte.MaxValue);

        return length;
    }
}
