// -----------------------------------------------
// Call of File - By Philip Maher
// Refer to LICENSE.md for license information.
// -----------------------------------------------
using System.Globalization;
using System.Numerics;

namespace CallOfFile.UnitTests;

[TestClass]
public sealed class ExportTokenTests
{
    [TestMethod]
    [DataRow("en-US")]
    [DataRow("de-DE")]
    public void RoundTripsEveryDataType(string culture)
    {
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);

        var text = new StringWriter();

        using (var writer = new ExportTokenWriter(text))
            TokenSample.Write(writer);

        using var reader = new ExportTokenReader(new StringReader(text.ToString()));

        TokenSample.Verify(reader);
    }

    [TestMethod]
    public void ParsesHandWrittenSyntax()
    {
        const string text = "// comment\r\n\r\n; legacy comment\r\nMODEL\r\n\tOFFSET 1.5, -2, 3 // trailing\r\nBONE 0 -1 \"bone with spaces\"\r\nBONE 2\r\nBONE 1 0.5\r\n";

        using var reader = new ExportTokenReader(new StringReader(text));

        Assert.AreEqual("comment", reader.ReadToken()!.Cast<TokenDataComment>("//").Comment);
        Assert.AreEqual("legacy comment", reader.ReadToken()!.Cast<TokenDataComment>(";").Comment);
        Assert.AreEqual("MODEL", reader.ReadToken<TokenData>("MODEL").Token.Name);
        Assert.AreEqual(new Vector3(1.5f, -2.0f, 3.0f), reader.ReadToken<TokenDataVector3>("OFFSET").Value);
        Assert.AreEqual("bone with spaces", reader.ReadToken<TokenDataBoneInfo>("BONE").Name);
        Assert.AreEqual(2u, reader.ReadToken<TokenDataUInt>("BONE").Value);
        Assert.AreEqual(0.5f, reader.ReadToken<TokenDataBoneWeight>("BONE").BoneWeight);
        Assert.IsNull(reader.ReadToken());
    }

    [TestMethod]
    public void ReportsLineOfInvalidToken()
    {
        using var reader = new ExportTokenReader(new StringReader("MODEL\nVERSION seven\n"));

        reader.ReadToken();

        var exception = Assert.ThrowsExactly<InvalidDataException>(() => reader.ReadToken());
        StringAssert.Contains(exception.Message, "line 2");
    }
}
