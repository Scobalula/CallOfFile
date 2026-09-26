// -----------------------------------------------
// Call of File - By Philip Maher
// Refer to LICENSE.md for license information.
// -----------------------------------------------
using System.Buffers.Binary;

namespace CallOfFile.UnitTests;

[TestClass]
public sealed class BinaryTokenTests
{
    [TestMethod]
    public void RoundTripsEveryDataType()
    {
        using var reader = new BinaryTokenReader(WriteSample());

        TokenSample.Verify(reader);
    }

    [TestMethod]
    public void PadsPayloadToFourBytes()
    {
        using var stream = new MemoryStream();

        using (var writer = new BinaryTokenWriter(stream))
            writer.WriteComment("//", "abc");

        Assert.AreEqual(8, BinaryPrimitives.ReadInt32LittleEndian(stream.ToArray().AsSpan(5)));
    }

    [TestMethod]
    public void RejectsInvalidMagic()
    {
        Assert.ThrowsExactly<InvalidDataException>(() => new BinaryTokenReader("*LZ5*\0\0\0\0"u8));
    }

    private static byte[] WriteSample()
    {
        using var stream = new MemoryStream();

        using (var writer = new BinaryTokenWriter(stream))
            TokenSample.Write(writer);

        return stream.ToArray();
    }
}
