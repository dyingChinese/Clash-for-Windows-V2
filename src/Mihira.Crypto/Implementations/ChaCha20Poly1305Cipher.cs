using Mihira.Crypto.Abstractions;
using System;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace Mihira.Crypto.Implementations;

public sealed class ChaCha20Poly1305Cipher : IAeadCipher
{
    private readonly byte[] _key;
    public int KeySize { get; }
    public int NonceSize => 12;
    public int TagSize => 16;

    public ChaCha20Poly1305Cipher(byte[] key)
    {
        if (key.Length != 32)
        {
            throw new ArgumentOutOfRangeException(nameof(key), "ChaCha20-Poly1305 key size must be 32 bytes.");
        }

        _key = key;
        KeySize = key.Length;
    }

    public (byte[] ciphertext, byte[] tag) Encrypt(ReadOnlySpan<byte> key, ReadOnlySpan<byte> nonce, ReadOnlySpan<byte> plaintext, ReadOnlySpan<byte> associatedData = default)
    {
        if (key.Length != KeySize) throw new ArgumentException($"Key must be {KeySize} bytes.", nameof(key));
        if (nonce.Length != NonceSize) throw new ArgumentException($"Nonce must be {NonceSize} bytes.", nameof(nonce));

        var ciphertext = new byte[plaintext.Length];
        var tag = new byte[TagSize];

        using var chacha = new ChaCha20Poly1305(key);
        chacha.Encrypt(nonce, plaintext, ciphertext, tag, associatedData);

        return (ciphertext, tag);
    }

    public byte[] Decrypt(ReadOnlySpan<byte> key, ReadOnlySpan<byte> nonce, ReadOnlySpan<byte> ciphertext, ReadOnlySpan<byte> tag, ReadOnlySpan<byte> associatedData = default)
    {
        if (key.Length != KeySize) throw new ArgumentException($"Key must be {KeySize} bytes.", nameof(key));
        if (nonce.Length != NonceSize) throw new ArgumentException($"Nonce must be {NonceSize} bytes.", nameof(nonce));
        if (tag.Length != TagSize) throw new ArgumentException($"Tag must be {TagSize} bytes.", nameof(tag));

        var plaintext = new byte[ciphertext.Length];

        using var chacha = new ChaCha20Poly1305(key);
        chacha.Decrypt(nonce, ciphertext, tag, plaintext, associatedData);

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
