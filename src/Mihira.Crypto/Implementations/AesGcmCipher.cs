using Mihira.Crypto.Abstractions;
using System;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace Mihira.Crypto.Implementations;

public sealed class AesGcmCipher : IAeadCipher
{
    private readonly byte[] _key;
    public int KeySize { get; }
    public int NonceSize { get; }
    public int TagSize => 16; // AES-GCM tag size is typically 16 bytes

    public AesGcmCipher(byte[] key, int nonceSize)
    {
        if (key.Length != 16 && key.Length != 24 && key.Length != 32)
        {
            throw new ArgumentOutOfRangeException(nameof(key), "AES key size must be 16, 24, or 32 bytes.");
        }
        if (nonceSize <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(nonceSize), "Nonce size must be positive.");
        }

        _key = key;
        KeySize = key.Length;
        NonceSize = nonceSize;
    }

    public (byte[] ciphertext, byte[] tag) Encrypt(ReadOnlySpan<byte> key, ReadOnlySpan<byte> nonce, ReadOnlySpan<byte> plaintext, ReadOnlySpan<byte> associatedData = default)
    {
        if (key.Length != KeySize) throw new ArgumentException($"Key must be {KeySize} bytes.", nameof(key));
        if (nonce.Length != NonceSize) throw new ArgumentException($"Nonce must be {NonceSize} bytes.", nameof(nonce));

        var ciphertext = new byte[plaintext.Length];
        var tag = new byte[TagSize];

        using (var aesGcm = new AesGcm(key, TagSize))
        {
            aesGcm.Encrypt(nonce, plaintext, ciphertext, tag, associatedData);
        }

        return (ciphertext, tag);
    }

    public byte[] Decrypt(ReadOnlySpan<byte> key, ReadOnlySpan<byte> nonce, ReadOnlySpan<byte> ciphertext, ReadOnlySpan<byte> tag, ReadOnlySpan<byte> associatedData = default)
    {
        if (key.Length != KeySize) throw new ArgumentException($"Key must be {KeySize} bytes.", nameof(key));
        if (nonce.Length != NonceSize) throw new ArgumentException($"Nonce must be {NonceSize} bytes.", nameof(nonce));
        if (tag.Length != TagSize) throw new ArgumentException($"Tag must be {TagSize} bytes.", nameof(tag));

        var plaintext = new byte[ciphertext.Length];

        using (var aesGcm = new AesGcm(key, TagSize))
        {
            aesGcm.Decrypt(nonce, ciphertext, tag, plaintext, associatedData);
        }

        return plaintext;
    }

    public ValueTask<byte[]> EncryptAsync(byte[] nonce, byte[] plaintext, byte[]? associatedData = null)
    {
        var (ciphertext, tag) = Encrypt(_key, nonce, plaintext, associatedData ?? ReadOnlySpan<byte>.Empty);
        var result = new byte[ciphertext.Length + tag.Length];
        Buffer.BlockCopy(ciphertext, 0, result, 0, ciphertext.Length);
        Buffer.BlockCopy(tag, 0, result, ciphertext.Length, tag.Length);
        return ValueTask.FromResult(result);
    }

    public ValueTask<byte[]> DecryptAsync(byte[] nonce, byte[] ciphertextAndTag, byte[]? associatedData = null)
    {
        var ciphertext = new byte[ciphertextAndTag.Length - TagSize];
        var tag = new byte[TagSize];
        Buffer.BlockCopy(ciphertextAndTag, 0, ciphertext, 0, ciphertext.Length);
        Buffer.BlockCopy(ciphertextAndTag, ciphertext.Length, tag, 0, tag.Length);

        var plaintext = Decrypt(_key, nonce, ciphertext, tag, associatedData ?? ReadOnlySpan<byte>.Empty);
        return ValueTask.FromResult(plaintext);
    }
}
