// -----------------------------------------------
// Call of File - By Philip Maher
// Refer to LICENSE.md for license information.
// -----------------------------------------------
using System.Numerics;

namespace CallOfFile.UnitTests;

public static class TokenSample
{
    public static void Write(TokenWriter writer)
    {
        writer.WriteComment("//", "Call of File");
        writer.WriteSection("MODEL");
        writer.WriteUShort("VERSION", 7);
        writer.WriteBoneInfo("BONE", 0, -1, "tag_origin");
        writer.WriteVector3("OFFSET", new Vector3(1.5f, -2.25f, 1e-7f));
        writer.WriteVector316Bit("X", new Vector3(1.0f, -0.5f, 0.123f));
        writer.WriteUInt("NUMVERTS32", 70000);
        writer.WriteBoneWeight("BONE", 3, 0.75f);
        writer.WriteTri16("TRI16", 300, 2);
        writer.WriteTri("TRI", 1, 4);
        writer.WriteVector48Bit("COLOR", new Vector4(1.0f, 0.5f, 0.0f, 0.2f));
        writer.WriteUVSet("UV", [new Vector2(0.25f, 0.75f), new Vector2(-1.0f, 2.0f)]);
        writer.WriteUShortString("OBJECT", 0, "mesh name");
        writer.WriteUShortStringX3("MATERIAL", 1, "mtl_test", "Phong", "images/test.png");
        writer.WriteVector4("AMBIENTCOLOR", new Vector4(0.1f, 0.2f, 0.3f, 1.0f));
        writer.WriteVector2("BLINN", new Vector2(-1.0f, 0.5f));
        writer.WriteFloat("PHONG", 0.1f);
        writer.WriteInt("FRAME", -5);
        writer.WriteIntString("FRAME", 10, "note with spaces");
    }

    public static void Verify(TokenReader reader)
    {
        Assert.AreEqual("Call of File", reader.ReadToken()!.Cast<TokenDataComment>("//").Comment);
        Assert.AreEqual("MODEL", reader.ReadToken<TokenData>("MODEL").Token.Name);
        Assert.AreEqual(7u, reader.ReadToken<TokenDataUInt>("VERSION").Value);

        var bone = reader.ReadToken<TokenDataBoneInfo>("BONE");
        Assert.AreEqual((0, -1, "tag_origin"), (bone.BoneIndex, bone.BoneParentIndex, bone.Name));

        Assert.AreEqual(new Vector3(1.5f, -2.25f, 1e-7f), reader.ReadToken<TokenDataVector3>("OFFSET").Value);
        AssertNear(new Vector3(1.0f, -0.5f, 0.123f), reader.ReadToken<TokenDataVector3>("X").Value, 1.0f / short.MaxValue);
        Assert.AreEqual(70000u, reader.ReadToken<TokenDataUInt>("NUMVERTS32").Value);

        var weight = reader.ReadToken<TokenDataBoneWeight>("BONE");
        Assert.AreEqual((3, 0.75f), (weight.BoneIndex, weight.BoneWeight));

        var tri16 = reader.ReadToken<TokenDataTri>("TRI16");
        Assert.AreEqual((300, 2), (tri16.ObjectIndex, tri16.MaterialIndex));

        var tri = reader.ReadToken<TokenDataTri>("TRI");
        Assert.AreEqual((1, 4), (tri.ObjectIndex, tri.MaterialIndex));

        var color = reader.ReadToken<TokenDataVector4>("COLOR").Value;
        AssertNear(new Vector3(1.0f, 0.5f, 0.0f), new Vector3(color.X, color.Y, color.Z), 1.0f / byte.MaxValue);
        Assert.AreEqual(0.2f, color.W, 1.0f / byte.MaxValue);

        CollectionAssert.AreEqual(new[] { new Vector2(0.25f, 0.75f), new Vector2(-1.0f, 2.0f) }, reader.ReadToken<TokenDataUVSet>("UV").UVs);

        var mesh = reader.ReadToken<TokenDataUIntString>("OBJECT");
        Assert.AreEqual((0u, "mesh name"), (mesh.IntegerValue, mesh.StringValue));

        var material = reader.ReadToken<TokenDataUIntStringX3>("MATERIAL");
        Assert.AreEqual((1u, "mtl_test", "Phong", "images/test.png"), (material.IntegerValue, material.StringValue1, material.StringValue2, material.StringValue3));

        Assert.AreEqual(new Vector4(0.1f, 0.2f, 0.3f, 1.0f), reader.ReadToken<TokenDataVector4>("AMBIENTCOLOR").Value);
        Assert.AreEqual(new Vector2(-1.0f, 0.5f), reader.ReadToken<TokenDataVector2>("BLINN").Value);
        Assert.AreEqual(0.1f, reader.ReadToken<TokenDataFloat>("PHONG").Value);
        Assert.AreEqual(-5, reader.ReadToken<TokenDataInt>("FRAME").Value);

        var note = reader.ReadToken<TokenDataUIntString>("FRAME");
        Assert.AreEqual((10u, "note with spaces"), (note.IntegerValue, note.StringValue));

        Assert.IsNull(reader.ReadToken());
    }

    private static void AssertNear(Vector3 expected, Vector3 actual, float delta)
    {
        Assert.AreEqual(expected.X, actual.X, delta);
        Assert.AreEqual(expected.Y, actual.Y, delta);
        Assert.AreEqual(expected.Z, actual.Z, delta);
    }
}
