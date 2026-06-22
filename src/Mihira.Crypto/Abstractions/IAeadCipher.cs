using System;

namespace Mihira.Crypto.Abstractions;

public interface IAeadCipher
{
    /// <summary>
    /// Encrypts plaintext using AEAD.
    /// </summary>
    /// <param name="key">The encryption key.</param>
    /// <param name="nonce">The nonce (or IV).</param>
    /// <param name="plaintext">The data to encrypt.</param>
    /// <param name="associatedData">Optional associated data.</param>
    /// <returns>The ciphertext and authentication tag.</returns>
    (byte[] ciphertext, byte[] tag) Encrypt(ReadOnlySpan<byte> key, ReadOnlySpan<byte> nonce, ReadOnlySpan<byte> plaintext, ReadOnlySpan<byte> associatedData = default);

    /// <summary>
    /// Decrypts ciphertext using AEAD.
    /// </summary>
    /// <param name="key">The decryption key.</param>
    /// <param name="nonce">The nonce (or IV).</param>
    /// <param name="ciphertext">The data to decrypt.</param>
    /// <param name="tag">The authentication tag.</param>
    /// <param name="associatedData">Optional associated data.</param>
    /// <returns>The decrypted plaintext.</returns>
    /// <exception cref="System.Security.Cryptography.CryptographicException">Thrown if decryption or authentication fails.</exception>
    byte[] Decrypt(ReadOnlySpan<byte> key, ReadOnlySpan<byte> nonce, ReadOnlySpan<byte> ciphertext, ReadOnlySpan<byte> tag, ReadOnlySpan<byte> associatedData = default);

    /// <summary>
    /// Gets the required key size in bytes.
    /// </summary>
    int KeySize { get; }

    /// <summary>
    /// Gets the required nonce size in bytes.
    /// </summary>
    int NonceSize { get; }

    /// <summary>
    /// Gets the required tag size in bytes.
    /// </summary>
    int TagSize { get; }

    ValueTask<byte[]> EncryptAsync(byte[] nonce, byte[] plaintext, byte[]? associatedData = null);
    ValueTask<byte[]> DecryptAsync(byte[] nonce, byte[] ciphertext, byte[]? associatedData = null);
}
