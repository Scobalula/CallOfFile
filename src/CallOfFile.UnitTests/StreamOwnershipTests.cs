// -----------------------------------------------
// Call of File - By Philip Maher
// Refer to LICENSE.md for license information.
// -----------------------------------------------
namespace CallOfFile.UnitTests;

[TestClass]
public sealed class StreamOwnershipTests
{
    [TestMethod]
    public void BinaryLeavesStreamsOpen()
    {
        using var stream = new MemoryStream();

        using (var writer = new BinaryTokenWriter(stream))
            TokenSample.Write(writer);

        stream.Position = 0;

        using (var reader = new BinaryTokenReader(stream))
            TokenSample.Verify(reader);

        Assert.IsTrue(stream.CanRead);
    }

    [TestMethod]
    public void ExportLeavesStreamsOpen()
    {
        using var stream = new MemoryStream();

        using (var writer = new ExportTokenWriter(stream))
            TokenSample.Write(writer);

        stream.Position = 0;

        using (var reader = new ExportTokenReader(stream))
            TokenSample.Verify(reader);

        Assert.IsTrue(stream.CanRead);
    }
}
