using Blake3;
using Mihira.Crypto.Abstractions;
using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace Mihira.Crypto.Implementations;

public sealed class Blake3Hasher : IBlake3Hasher
{
    public int HashSize => 32; // Default to 32 bytes (256 bits) for Blake3

    public byte[] ComputeHash(ReadOnlySpan<byte> input, int outputLength)
    {
        using var hasher = Hasher.New();
        hasher.Update(input);
        var output = new byte[outputLength];
        hasher.Finalize(output);
        return output;
    }

    public ValueTask<byte[]> ComputeHashAsync(byte[] data)
    {
        return ValueTask.FromResult(ComputeHash(data, HashSize));
    }

    public async ValueTask<byte[]> ComputeHashAsync(Stream data)
    {
        using var hasher = Hasher.New();
        byte[] buffer = new byte[4096]; // Read in chunks
        int bytesRead;
        while ((bytesRead = await data.ReadAsync(buffer, 0, buffer.Length)) > 0)
        {
            hasher.Update(buffer.AsSpan(0, bytesRead));
        }
        var output = new byte[HashSize];
        hasher.Finalize(output);
        return output;
    }

    public byte[] ComputeKeyedHash(ReadOnlySpan<byte> key, ReadOnlySpan<byte> input, int outputLength)
    {
        using var hasher = Hasher.NewKeyed(key.ToArray());
        hasher.Update(input);
        var output = new byte[outputLength];
        hasher.Finalize(output);
        return output;
    }

    public byte[] DeriveKey(string context, ReadOnlySpan<byte> keyMaterial, int outputLength)
    {
        using var hasher = Hasher.NewDeriveKey(context);
        hasher.Update(keyMaterial);
        var output = new byte[outputLength];
        hasher.Finalize(output);
        return output;
    }
}
