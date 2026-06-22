using Mihira.Crypto.Abstractions;
using System;
using System.Security.Cryptography;
using System.Text;

namespace Mihira.Crypto.Implementations;

public sealed class ShadowsocksKeyDeriver : IShadowsocksKeyDeriver
{
    private readonly IBlake3Hasher _blake3Hasher;

    public ShadowsocksKeyDeriver(IBlake3Hasher blake3Hasher)
    {
        _blake3Hasher = blake3Hasher;
    }

    public byte[] DeriveKey(ReadOnlySpan<byte> psk, ReadOnlySpan<byte> salt, int keyLength)
    {
        var keyMaterial = new byte[psk.Length + salt.Length];
        psk.CopyTo(keyMaterial);
        salt.CopyTo(keyMaterial.AsSpan(psk.Length));

        return _blake3Hasher.DeriveKey("shadowsocks 2022 session subkey", keyMaterial, keyLength);
    }

    public byte[] DeriveSessionKey(string password, ReadOnlySpan<byte> salt, int keyLength)
    {
        var passwordBytes = Encoding.UTF8.GetBytes(password);
        return HKDF.DeriveKey(HashAlgorithmName.SHA1, passwordBytes, keyLength, salt.ToArray(), Encoding.UTF8.GetBytes("ss-subkey"));
    }
}
