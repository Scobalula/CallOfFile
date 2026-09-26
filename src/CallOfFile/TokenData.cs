// -----------------------------------------------
// Call of File - By Philip Maher
// Refer to LICENSE.md for license information.
// -----------------------------------------------
namespace CallOfFile;

/// <summary>
/// A token without a value, and the base class for all tokens with values.
/// </summary>
/// <param name="token">The token.</param>
public class TokenData(Token token)
{
    /// <summary>
    /// Gets the token.
    /// </summary>
    public Token Token { get; } = token;

    /// <summary>
    /// Casts this token to the provided type, ensuring its name is one of the expected names.
    /// </summary>
    /// <typeparam name="T">The type to cast to.</typeparam>
    /// <param name="names">The expected token names.</param>
    /// <returns>This token as <typeparamref name="T"/>.</returns>
    /// <exception cref="InvalidDataException">Thrown if the token does not match the type or any of the names.</exception>
    public T Cast<T>(params ReadOnlySpan<string> names) where T : TokenData
    {
        if (this is T result && names.Contains(Token.Name))
            return result;

        throw new InvalidDataException($"Expected token {string.Join(" or ", names)} of type {typeof(T).Name} but got {Token.Name} of type {GetType().Name}.");
    }

    /// <inheritdoc/>
    public override string ToString() => Token.Name;
}
