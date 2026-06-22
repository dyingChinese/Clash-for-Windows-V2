using System;

namespace Mihira.Crypto.Abstractions;

public interface IBlake3Hasher :IHashAlgorithm
{
    /// <summary>
    /// Computes the BLAKE3 hash of the input data.
    /// </summary>
    /// <param name="input">The input data to hash.</param>
    /// <param name="outputLength">The desired output hash length in bytes.</param>
    /// <returns>The computed BLAKE3 hash.</returns>
    byte[] ComputeHash(ReadOnlySpan<byte> input, int outputLength);

    /// <summary>
    /// Computes the BLAKE3 keyed hash of the input data.
    /// </summary>
    /// <param name="key">The secret key for keyed hashing.</param>
    /// <param name="input">The input data to hash.</param>
    /// <param name="outputLength">The desired output hash length in bytes.</param>
    /// <returns>The computed BLAKE3 keyed hash.</returns>
    byte[] ComputeKeyedHash(ReadOnlySpan<byte> key, ReadOnlySpan<byte> input, int outputLength);

    /// <summary>
    /// Derives a key using BLAKE3's key derivation mode.
    /// </summary>
    /// <param name="context">The context string for key derivation.</param>
    /// <param name="keyMaterial">The key material (e.g., PSK + salt).</param>
    /// <param name="outputLength">The desired output key length in bytes.</param>
    /// <returns>The derived key.</returns>
    byte[] DeriveKey(string context, ReadOnlySpan<byte> keyMaterial, int outputLength);
}
