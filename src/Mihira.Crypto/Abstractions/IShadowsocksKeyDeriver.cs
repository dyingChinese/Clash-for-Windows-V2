using System;

namespace Mihira.Crypto.Abstractions;

public interface IShadowsocksKeyDeriver
{
    byte[] DeriveKey(ReadOnlySpan<byte> psk, ReadOnlySpan<byte> salt, int keyLength);

    byte[] DeriveSessionKey(string password, ReadOnlySpan<byte> salt, int keyLength);
}
