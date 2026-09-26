// -----------------------------------------------
// Call of File - By Philip Maher
// Refer to LICENSE.md for license information.
// -----------------------------------------------
using System.Globalization;
using System.Numerics;

namespace CallOfFile;

/// <summary>
/// A writer that produces *_EXPORT files.
/// </summary>
/// <param name="writer">The text writer to write to, flushed and left open when the writer is disposed.</param>
public sealed class ExportTokenWriter(TextWriter writer) : TokenWriter
{
    private readonly bool _ownsWriter;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExportTokenWriter"/> class.
    /// </summary>
    /// <param name="fileName">The path to the file to write to.</param>
    public ExportTokenWriter(string fileName) : this(new StreamWriter(fileName))
    {
        _ownsWriter = true;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ExportTokenWriter"/> class. The stream is flushed and left open when the writer is disposed.
    /// </summary>
    /// <param name="stream">The stream to write to.</param>
    public ExportTokenWriter(Stream stream) : this(new StreamWriter(stream, leaveOpen: true))
    {
        _ownsWriter = true;
    }

    /// <inheritdoc/>
    public override void WriteSection(string name)
    {
        writer.WriteLine(name);
    }

    /// <inheritdoc/>
    public override void WriteComment(string name, string value)
    {
        writer.WriteLine($"{name} {value}");
    }

    /// <inheritdoc/>
    public override void WriteBoneInfo(string name, int boneIndex, int parentIndex, string boneName)
    {
        writer.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{name} {boneIndex} {parentIndex} \"{boneName}\""));
    }

    /// <inheritdoc/>
    public override void WriteFloat(string name, float value)
    {
        writer.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{name} {value}"));
    }

    /// <inheritdoc/>
    public override void WriteInt(string name, int value)
    {
        writer.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{name} {value}"));
    }

    /// <inheritdoc/>
    public override void WriteUInt(string name, uint value)
    {
        writer.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{name} {value}"));
    }

    /// <inheritdoc/>
    public override void WriteShort(string name, short value)
    {
        writer.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{name} {value}"));
    }

    /// <inheritdoc/>
    public override void WriteUShort(string name, ushort value)
    {
        writer.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{name} {value}"));
    }

    /// <inheritdoc/>
    public override void WriteVector2(string name, Vector2 value)
    {
        writer.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{name} {value.X} {value.Y}"));
    }

    /// <inheritdoc/>
    public override void WriteVector3(string name, Vector3 value)
    {
        writer.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{name} {value.X} {value.Y} {value.Z}"));
    }

    /// <inheritdoc/>
    public override void WriteVector316Bit(string name, Vector3 value)
    {
        WriteVector3(name, value);
    }

    /// <inheritdoc/>
    public override void WriteVector4(string name, Vector4 value)
    {
        writer.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{name} {value.X} {value.Y} {value.Z} {value.W}"));
    }

    /// <inheritdoc/>
    public override void WriteVector48Bit(string name, Vector4 value)
    {
        WriteVector4(name, value);
    }

    /// <inheritdoc/>
    public override void WriteBoneWeight(string name, int boneIndex, float boneWeight)
    {
        writer.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{name} {boneIndex} {boneWeight}"));
    }

    /// <inheritdoc/>
    public override void WriteTri(string name, int objectIndex, int materialIndex)
    {
        writer.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{name} {objectIndex} {materialIndex} 0 0"));
    }

    /// <inheritdoc/>
    public override void WriteTri16(string name, int objectIndex, int materialIndex)
    {
        WriteTri(name, objectIndex, materialIndex);
    }

    /// <inheritdoc/>
    public override void WriteUVSet(string name, ReadOnlySpan<Vector2> values)
    {
        writer.Write(string.Create(CultureInfo.InvariantCulture, $"{name} {values.Length}"));

        foreach (var value in values)
            writer.Write(string.Create(CultureInfo.InvariantCulture, $" {value.X} {value.Y}"));

        writer.WriteLine();
    }

    /// <inheritdoc/>
    public override void WriteUShortString(string name, ushort integerValue, string stringValue)
    {
        writer.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{name} {integerValue} \"{stringValue}\""));
    }

    /// <inheritdoc/>
    public override void WriteIntString(string name, uint integerValue, string stringValue)
    {
        writer.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{name} {integerValue} \"{stringValue}\""));
    }

    /// <inheritdoc/>
    public override void WriteUShortStringX3(string name, ushort integerValue, string stringValue1, string stringValue2, string stringValue3)
    {
        writer.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{name} {integerValue} \"{stringValue1}\" \"{stringValue2}\" \"{stringValue3}\""));
    }

    /// <inheritdoc/>
    public override void Dispose()
    {
        if (_ownsWriter)
            writer.Dispose();
        else
            writer.Flush();
    }
}
