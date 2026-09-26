// -----------------------------------------------
// Call of File - By Philip Maher
// Refer to LICENSE.md for license information.
// -----------------------------------------------
using K4os.Compression.LZ4;

namespace CallOfFile.UnitTests;

[TestClass]
public sealed class CorpusTests
{
    [TestMethod]
    public void BinaryFilesRoundTripByteExact()
    {
        var directory = Environment.GetEnvironmentVariable("COF_TEST_FILES_DIR");

        if (directory is null || !Directory.Exists(directory))
            Assert.Inconclusive("Set COF_TEST_FILES_DIR to a folder of *_BIN files to run this test.");

        foreach (var file in Directory.EnumerateFiles(directory, "*_bin"))
        {
            var original = File.ReadAllBytes(file);
            var text = new StringWriter();

            using (var reader = new BinaryTokenReader(original))
            using (var writer = new ExportTokenWriter(text))
                writer.WriteTokens(reader.ReadTokens());

            using var binary = new MemoryStream();

            using (var reader = new ExportTokenReader(new StringReader(text.ToString())))
            using (var writer = new BinaryTokenWriter(binary))
                writer.WriteTokens(reader.ReadTokens());

            CollectionAssert.AreEqual(Decompress(original), Decompress(binary.ToArray()), Path.GetFileName(file));
        }
    }

    private static byte[] Decompress(byte[] file)
    {
        var payload = new byte[BitConverter.ToInt32(file, 5)];
        LZ4Codec.Decode(file.AsSpan(9), payload);
        return payload;
    }
}
