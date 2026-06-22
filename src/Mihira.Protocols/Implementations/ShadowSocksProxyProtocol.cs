using Mihira.Crypto.Abstractions;
using Mihira.Crypto.Implementations;
using Mihira.Protocols.Abstractions;
using Mihira.Protocols.Utils;
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;

namespace Mihira.Protocols.Implementations;

public sealed class ShadowSocksProxyProtocol : IProxyProtocol
{
    private readonly ProtocolDescriptor _descriptor;

    public ShadowSocksProxyProtocol(ProtocolDescriptor descriptor)
    {
        _descriptor = descriptor;
    }

    public string Name => "shadowsocks";

    public async ValueTask<ProtocolConnectResult> ConnectAsync(ProtocolConnectContext context, CancellationToken cancellationToken)
    {
        var server = Runtime.ProtocolOptionReader.GetRequiredString(_descriptor, "server");
        var port = Runtime.ProtocolOptionReader.GetRequiredInt(_descriptor, "port");
        var cipherName = Runtime.ProtocolOptionReader.GetRequiredString(_descriptor, "cipher");
        var passwordOrPsk = Runtime.ProtocolOptionReader.GetRequiredString(_descriptor, "password");

        var cipherKind = ResolveCipherKind(cipherName);
        var (keySize, nonceSize, saltSize) = ResolveCipherParams(cipherName, cipherKind);

        var salt = RandomNumberGenerator.GetBytes(saltSize);

        var sessionKey = cipherKind switch
        {
            ShadowsocksCipherKind.Sip022 => DeriveKeySip022(passwordOrPsk, salt, keySize),
            _ => DeriveSessionKeySip004(passwordOrPsk, salt, keySize),
        };

        var cipher = CreateCipher(cipherName, sessionKey, nonceSize);

        var remoteStream = await context.ConnectToAsync(server, port, cancellationToken);

        await remoteStream.WriteAsync(salt, cancellationToken);
        await remoteStream.FlushAsync(cancellationToken);

        var initialNonce = new byte[nonceSize];
        var ssStream = new ShadowsocksStream(remoteStream, cipher, sessionKey, initialNonce, saltSize);

        var addressBytes = ShadowsocksAddressUtils.EncodeAddress(context.TargetHost, context.TargetPort);
        await ssStream.WriteAsync(addressBytes, 0, addressBytes.Length, cancellationToken);
        await ssStream.FlushAsync(cancellationToken);

        return new ProtocolConnectResult
        {
            TraceId = context.TraceId,
            Connected = true,
            SupportsUdpRelay = false,
            ServerStream = ssStream,
            DisposeServerStreamOnCompletion = true,
            DisposeClientStreamOnCompletion = false,
            Attributes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["via"] = "shadowsocks",
                ["cipher"] = cipherName,
                ["mode"] = cipherKind == ShadowsocksCipherKind.Sip022 ? "sip022" : "sip004",
            },
        };
    }

    private static ShadowsocksCipherKind ResolveCipherKind(string cipherName)
    {
        if (cipherName.StartsWith("2022-blake3-", StringComparison.OrdinalIgnoreCase))
        {
            return ShadowsocksCipherKind.Sip022;
        }

        return ShadowsocksCipherKind.Sip004;
    }

    private static (int keySize, int nonceSize, int saltSize) ResolveCipherParams(string cipherName, ShadowsocksCipherKind kind)
    {
        var normalized = cipherName.ToLowerInvariant();

        if (kind == ShadowsocksCipherKind.Sip022)
        {
            return normalized switch
            {
                "2022-blake3-aes-128-gcm" => (16, 12, 16),
                "2022-blake3-aes-256-gcm" => (32, 12, 32),
                "2022-blake3-chacha20-poly1305" => (32, 12, 32),
                "2022-blake3-chacha12-poly1305" => (32, 12, 32),
                "2022-blake3-chacha8-poly1305" => (32, 12, 32),
                _ => (32, 12, 32),
            };
        }

        return normalized switch
        {
            "aes-128-gcm" => (16, 12, 16),
            "aes-256-gcm" => (32, 12, 32),
            "chacha20-ietf-poly1305" => (32, 12, 32),
            "chacha20-poly1305" => (32, 12, 32),
            "xchacha20-ietf-poly1305" => (32, 24, 32),
            _ => (32, 12, 32),
        };
    }

    private byte[] DeriveKeySip022(string pskBase64, byte[] salt, int keySize)
    {
        var psk = Convert.FromBase64String(pskBase64);
        var blake3 = new Blake3Hasher();
        var keyDeriver = new ShadowsocksKeyDeriver(blake3);
        return keyDeriver.DeriveKey(psk, salt, keySize);
    }

    private static byte[] DeriveSessionKeySip004(string password, byte[] salt, int keySize)
    {
        var blake3 = new Blake3Hasher();
        var keyDeriver = new ShadowsocksKeyDeriver(blake3);
        return keyDeriver.DeriveSessionKey(password, salt, keySize);
    }

    private static IAeadCipher CreateCipher(string cipherName, byte[] sessionKey, int nonceSize)
    {
        var normalized = cipherName.ToLowerInvariant();

        if (normalized.Contains("chacha", StringComparison.OrdinalIgnoreCase))
        {
            return new ChaCha20Poly1305Cipher(sessionKey);
        }

        return new AesGcmCipher(sessionKey, nonceSize);
    }
}

public sealed class ShadowsocksStream : Stream
{
    private readonly Stream _innerStream;
    private readonly IAeadCipher _cipher;
    private readonly byte[] _key;
    private readonly byte[] _nonce;
    private readonly byte[] _receiveNonce;
    private readonly int _saltSize;

    private bool _isDisposed;

    public ShadowsocksStream(Stream innerStream, IAeadCipher cipher, byte[] key, byte[] initialNonce, int saltSize)
    {
        _innerStream = innerStream ?? throw new ArgumentNullException(nameof(innerStream));
        _cipher = cipher ?? throw new ArgumentNullException(nameof(cipher));
        _key = key ?? throw new ArgumentNullException(nameof(key));
        _nonce = initialNonce ?? throw new ArgumentNullException(nameof(initialNonce));
        _saltSize = saltSize;

        if (_key.Length != _cipher.KeySize)
        {
            throw new ArgumentException($"Key length must be {_cipher.KeySize} bytes.", nameof(key));
        }
        if (_nonce.Length != _cipher.NonceSize)
        {
            throw new ArgumentException($"Initial nonce length must be {_cipher.NonceSize} bytes.", nameof(initialNonce));
        }

        _receiveNonce = new byte[_cipher.NonceSize];
        Buffer.BlockCopy(_nonce, 0, _receiveNonce, 0, _cipher.NonceSize);
    }

    public override bool CanRead => _innerStream.CanRead;
    public override bool CanSeek => false;
    public override bool CanWrite => _innerStream.CanWrite;
    public override long Length => throw new NotSupportedException();
    public override long Position
    {
        get => throw new NotSupportedException();
        set => throw new NotSupportedException();
    }

    public override void Flush() => _innerStream.Flush();
    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
    public override void SetLength(long value) => throw new NotSupportedException();

    public override int Read(byte[] buffer, int offset, int count)
    {
        return ReadAsync(buffer, offset, count, CancellationToken.None).GetAwaiter().GetResult();
    }

    public override async Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
    {
        var encryptedLengthBuffer = new byte[_cipher.TagSize + 2];
        await ReadExactlyAsync(encryptedLengthBuffer, cancellationToken);

        var decryptedLengthBuffer = _cipher.Decrypt(_key, _receiveNonce, encryptedLengthBuffer.AsSpan(0, 2), encryptedLengthBuffer.AsSpan(2), associatedData: default);
        IncrementNonce(_receiveNonce);

        var dataLength = BinaryPrimitives.ReadUInt16BigEndian(decryptedLengthBuffer);
        if (dataLength > count)
        {
            throw new IOException($"Received chunk size {dataLength} exceeds buffer capacity {count}");
        }

        var encryptedDataBuffer = new byte[_cipher.TagSize + dataLength];
        await ReadExactlyAsync(encryptedDataBuffer, cancellationToken);

        var decryptedData = _cipher.Decrypt(_key, _receiveNonce, encryptedDataBuffer.AsSpan(0, dataLength), encryptedDataBuffer.AsSpan(dataLength), associatedData: default);
        IncrementNonce(_receiveNonce);

        Buffer.BlockCopy(decryptedData, 0, buffer, offset, decryptedData.Length);
        return decryptedData.Length;
    }

    public override void Write(byte[] buffer, int offset, int count)
    {
        WriteAsync(buffer, offset, count, CancellationToken.None).GetAwaiter().GetResult();
    }

    public override async Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
    {
        var lengthBuffer = new byte[2];
        BinaryPrimitives.WriteUInt16BigEndian(lengthBuffer, (ushort)count);
        var (encryptedLength, lengthTag) = _cipher.Encrypt(_key, _nonce, lengthBuffer, associatedData: default);
        IncrementNonce(_nonce);

        await _innerStream.WriteAsync(encryptedLength, 0, encryptedLength.Length, cancellationToken);
        await _innerStream.WriteAsync(lengthTag, 0, lengthTag.Length, cancellationToken);

        var (encryptedData, dataTag) = _cipher.Encrypt(_key, _nonce, buffer.AsSpan(offset, count), associatedData: default);
        IncrementNonce(_nonce);

        await _innerStream.WriteAsync(encryptedData, 0, encryptedData.Length, cancellationToken);
        await _innerStream.WriteAsync(dataTag, 0, dataTag.Length, cancellationToken);
    }

    private async ValueTask ReadExactlyAsync(byte[] buffer, CancellationToken cancellationToken)
    {
        int totalRead = 0;
        while (totalRead < buffer.Length)
        {
            int bytesRead = await _innerStream.ReadAsync(buffer, totalRead, buffer.Length - totalRead, cancellationToken);
            if (bytesRead == 0)
            {
                throw new EndOfStreamException("Unexpected end of stream.");
            }
            totalRead += bytesRead;
        }
    }

    private static void IncrementNonce(byte[] nonce)
    {
        for (int i = 0; i < nonce.Length; i++)
        {
            if (nonce[i] == 255)
            {
                nonce[i] = 0;
            }
            else
            {
                nonce[i]++;
                break;
            }
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (_isDisposed) return;

        if (disposing)
        {
            _innerStream.Dispose();
        }

        _isDisposed = true;
        base.Dispose(disposing);
    }
}
