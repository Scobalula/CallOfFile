// -----------------------------------------------
// Call of File - By Scobalula
// Refer to LICENSE.md for license information.
// -----------------------------------------------
using System.Collections.Frozen;

namespace CallOfFile;

/// <summary>
/// A token that identifies a value within a Call of Duty *_EXPORT or *_BIN file.
/// </summary>
/// <param name="name">The name of the token.</param>
/// <param name="dataType">The data type of the token.</param>
public sealed class Token(string name, TokenDataType dataType)
{
    private static readonly ushort[] CrcTable = CreateCrcTable();

    private static readonly Token[] KnownTokens =
    [
        new(";", TokenDataType.Comment),
        new("//", TokenDataType.Comment),
        new("AMBIENTCOLOR", TokenDataType.Vector4),
        new("ANIMATION", TokenDataType.Section),
        new("BLINN", TokenDataType.Vector2),
        new("BONE", TokenDataType.UShort),
        new("BONE", TokenDataType.BoneWeight),
        new("BONE", TokenDataType.BoneInfo),
        new("BONES", TokenDataType.UShort),
        new("COEFFS", TokenDataType.Vector2),
        new("COLOR", TokenDataType.Vector48Bit),
        new("EXTRA", TokenDataType.Vector4),
        new("FIRSTFRAME", TokenDataType.UShort),
        new("FRAME", TokenDataType.Int),
        new("FRAME", TokenDataType.IntString),
        new("FRAMERATE", TokenDataType.UShort),
        new("GLOW", TokenDataType.Vector2),
        new("IKPITCHLAYER", TokenDataType.Int),
        new("INCANDESCENCE", TokenDataType.Vector4),
        new("MATERIAL", TokenDataType.UShortStringX3),
        new("MODEL", TokenDataType.Section),
        new("NORMAL", TokenDataType.Vector316Bit),
        new("NOTETRACK", TokenDataType.UShort),
        new("NOTETRACKS", TokenDataType.Section),
        new("NUMBONES", TokenDataType.UShort),
        new("NUMCOSMETICBONES", TokenDataType.UInt),
        new("NUMFACES", TokenDataType.UInt),
        new("NUMFRAMES", TokenDataType.UInt),
        new("NUMIKPITCHLAYERS", TokenDataType.UInt),
        new("NUMKEYS", TokenDataType.UShort),
        new("NUMMATERIALS", TokenDataType.UShort),
        new("NUMOBJECTS", TokenDataType.UShort),
        new("NUMPARTS", TokenDataType.UShort),
        new("NUMSBONES", TokenDataType.UInt),
        new("NUMSWEIGHTS", TokenDataType.UInt),
        new("NUMTRACKS", TokenDataType.UShort),
        new("NUMVERTS", TokenDataType.UShort),
        new("NUMVERTS32", TokenDataType.UInt),
        new("OBJECT", TokenDataType.UShortString),
        new("OFFSET", TokenDataType.Vector3),
        new("PART", TokenDataType.UShort),
        new("PART", TokenDataType.UShortString),
        new("PHONG", TokenDataType.Float),
        new("QUATERNION", TokenDataType.Vector4),
        new("REFLECTIVE", TokenDataType.Vector2),
        new("REFLECTIVECOLOR", TokenDataType.Vector4),
        new("REFRACTIVE", TokenDataType.Vector2),
        new("ROTATION", TokenDataType.Vector3),
        new("SCALE", TokenDataType.Vector3),
        new("SPECULARCOLOR", TokenDataType.Vector4),
        new("TRANSPARENCY", TokenDataType.Vector4),
        new("TRI", TokenDataType.Tri),
        new("TRI16", TokenDataType.Tri16),
        new("UV", TokenDataType.UVSet),
        new("VERSION", TokenDataType.UShort),
        new("VERT", TokenDataType.UShort),
        new("VERT32", TokenDataType.UInt),
        new("X", TokenDataType.Vector316Bit),
        new("Y", TokenDataType.Vector316Bit),
        new("Z", TokenDataType.Vector316Bit),
    ];

    private static readonly FrozenDictionary<ushort, Token> TokensByHash = KnownTokens.ToFrozenDictionary(token => token.Hash);

    private static readonly Token[] TextOnlyTokens =
    [
        new("SBONES", TokenDataType.UShort),
        new("SBONE", TokenDataType.BoneWeight),
    ];

    private static readonly FrozenDictionary<string, Token[]>.AlternateLookup<ReadOnlySpan<char>> TokensByName = KnownTokens.Concat(TextOnlyTokens).GroupBy(token => token.Name).ToFrozenDictionary(group => group.Key, group => group.ToArray(), StringComparer.Ordinal).GetAlternateLookup<ReadOnlySpan<char>>();

    /// <summary>
    /// Gets the name of the token.
    /// </summary>
    public string Name { get; } = name;

    /// <summary>
    /// Gets the data type of the token.
    /// </summary>
    public TokenDataType DataType { get; } = dataType;

    /// <summary>
    /// Gets the binary hash of the token.
    /// </summary>
    public ushort Hash { get; } = CalculateHash(name, dataType);

    /// <inheritdoc/>
    public override string ToString() => Name;

    /// <summary>
    /// Calculates the binary hash for a token.
    /// </summary>
    /// <param name="name">The name of the token.</param>
    /// <param name="dataType">The data type of the token.</param>
    /// <returns>The binary hash of the token.</returns>
    internal static ushort CalculateHash(string name, TokenDataType dataType)
    {
        var hash = (ushort)dataType;

        foreach (var character in name)
            hash = (ushort)((hash << 8) ^ CrcTable[(byte)((hash >> 8) ^ character)]);

        return hash;
    }

    /// <summary>
    /// Finds a known token by its binary hash.
    /// </summary>
    /// <param name="hash">The binary hash of the token.</param>
    /// <returns>The matching token, or <see langword="null"/> if the hash is unknown.</returns>
    internal static Token? Find(ushort hash) => TokensByHash.GetValueOrDefault(hash);

    /// <summary>
    /// Finds a known token by name and argument count.
    /// </summary>
    /// <param name="name">The name of the token.</param>
    /// <param name="argumentCount">The number of arguments that follow the name.</param>
    /// <param name="exact">Whether the argument count must match a token with a single representation.</param>
    /// <returns>The matching token, or <see langword="null"/> if no token matches.</returns>
    internal static Token? Find(ReadOnlySpan<char> name, int argumentCount, bool exact)
    {
        if (!TokensByName.TryGetValue(name, out var candidates))
            return null;

        foreach (var candidate in candidates)
        {
            if ((!exact && candidates.Length == 1) || GetArgumentCount(candidate.DataType) == argumentCount)
                return candidate;
        }

        return null;
    }

    internal static bool IsTextToken(ReadOnlySpan<char> name) => TokensByName.ContainsKey(name);

    private static int GetArgumentCount(TokenDataType dataType) => dataType switch
    {
        TokenDataType.Section => 0,
        TokenDataType.Vector2 or TokenDataType.BoneWeight or TokenDataType.UShortString or TokenDataType.IntString => 2,
        TokenDataType.Vector3 or TokenDataType.Vector316Bit or TokenDataType.BoneInfo => 3,
        TokenDataType.Vector4 or TokenDataType.Vector48Bit or TokenDataType.UShortStringX3 or TokenDataType.Tri or TokenDataType.Tri16 => 4,
        _ => 1,
    };

    private static ushort[] CreateCrcTable()
    {
        var table = new ushort[256];

        for (var index = 0; index < table.Length; index++)
        {
            var crc = index << 8;

            for (var bit = 0; bit < 8; bit++)
                crc = (crc & 0x8000) != 0 ? (crc << 1) ^ 0x1021 : crc << 1;

            table[index] = (ushort)crc;
        }

        return table;
    }
}
