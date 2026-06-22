namespace Mihira.Config.Models.Runtime;

public sealed class ShadowsocksConfig
{
    public required string Server { get; init; }
    public required int Port { get; init; }
    public required string Password { get; init; }
    public required string Cipher { get; init; } // e.g., "2022-blake3-aes-256-gcm"
    public required int KeySize { get; init; } // Key size in bytes
    public required int NonceSize { get; init; } // Nonce size in bytes
    public required int SaltSize { get; init; } // Salt size in bytes
}
