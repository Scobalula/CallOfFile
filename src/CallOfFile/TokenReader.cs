// -----------------------------------------------
// Call of File - By Scobalula
// Refer to LICENSE.md for license information.
// -----------------------------------------------
using System.Text;
using System.Text.Unicode;

namespace CallOfFile;

/// <summary>
/// The base class for readers that consume tokens from Call of Duty *_EXPORT and *_BIN files.
/// </summary>
public abstract class TokenReader : IDisposable
{
    /// <summary>
    /// Creates a reader for the provided file based on its extension.
    /// </summary>
    /// <param name="fileName">The path to the file to read from.</param>
    /// <returns>A <see cref="BinaryTokenReader"/> for *_BIN files, or an <see cref="ExportTokenReader"/> for *_EXPORT files.</returns>
    /// <exception cref="NotSupportedException">Thrown if the file extension is not supported.</exception>
    public static TokenReader Create(string fileName) => Path.GetExtension(fileName).ToLowerInvariant() switch
    {
        ".xmodel_bin" or ".xanim_bin" => new BinaryTokenReader(fileName),
        ".xmodel_export" or ".xanim_export" => new ExportTokenReader(fileName),
        _ => throw new NotSupportedException($"Unsupported file type: {fileName}"),
    };

    /// <summary>
    /// Reads the next token.
    /// </summary>
    /// <returns>The next token, or <see langword="null"/> if the end of the file has been reached.</returns>
    public abstract TokenData? ReadToken();

    /// <summary>
    /// Reads the next non-comment token of the expected type and name.
    /// </summary>
    /// <typeparam name="T">The expected token type.</typeparam>
    /// <param name="names">The expected token names.</param>
    /// <returns>The next token as <typeparamref name="T"/>.</returns>
    /// <exception cref="EndOfStreamException">Thrown if the end of the file has been reached.</exception>
    /// <exception cref="InvalidDataException">Thrown if the token does not match the type or any of the names.</exception>
    public T ReadToken<T>(params ReadOnlySpan<string> names) where T : TokenData
    {
        while (true)
        {
            var data = ReadToken() ?? throw new EndOfStreamException($"Expected token {string.Join(" or ", names)} but reached the end of the file.");

            if (data.Token.DataType != TokenDataType.Comment)
                return data.Cast<T>(names);
        }
    }

    /// <summary>
    /// Reads all remaining tokens.
    /// </summary>
    /// <returns>The remaining tokens.</returns>
    public IEnumerable<TokenData> ReadTokens()
    {
        while (ReadToken() is { } data)
            yield return data;
    }

    /// <summary>
    /// Copies all remaining tokens to the provided writer, using multiple threads for large files.
    /// </summary>
    /// <param name="writer">The writer to copy to.</param>
    public virtual void CopyTo(TokenWriter writer) => writer.WriteTokens(ReadTokens());

    /// <summary>
    /// Releases the resources used by the reader.
    /// </summary>
    public virtual void Dispose()
    {
    }

    private protected static byte[] ReadAllBytes(Stream stream)
    {
        if (stream.CanSeek)
        {
            var data = GC.AllocateUninitializedArray<byte>(checked((int)Math.Max(stream.Length - stream.Position, 0)));
            stream.ReadExactly(data);
            return data;
        }

        using var memory = new MemoryStream();
        stream.CopyTo(memory);
        return memory.ToArray();
    }

    private protected static string Decode(ReadOnlySpan<byte> text) => (Utf8.IsValid(text) ? Encoding.UTF8 : Encoding.Latin1).GetString(text);
}
