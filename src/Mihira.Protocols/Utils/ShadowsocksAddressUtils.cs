using System;
using System.Buffers.Binary;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Mihira.Protocols.Utils;

public static class ShadowsocksAddressUtils
{
    // SOCKS5 address types
    private const byte ATYP_IPV4 = 0x01;
    private const byte ATYP_DOMAIN = 0x03;
    private const byte ATYP_IPV6 = 0x04;

    /// <summary>
    /// Encodes a target address (host and port) into Shadowsocks SOCKS5 address format.
    /// </summary>
    /// <param name="host">The target host (IP address or domain name).</param>
    /// <param name="port">The target port.</param>
    /// <returns>A byte array representing the encoded address.</returns>
    /// <exception cref="ArgumentException">Thrown if the host is invalid or unsupported.</exception>
    public static byte[] EncodeAddress(string host, int port)
    {
        byte[] addressBytes;
        byte atyp;

        if (IPAddress.TryParse(host, out IPAddress? ipAddress))
        {
            if (ipAddress.AddressFamily == AddressFamily.InterNetwork) // IPv4
            {
                atyp = ATYP_IPV4;
                addressBytes = ipAddress.GetAddressBytes();
            }
            else if (ipAddress.AddressFamily == AddressFamily.InterNetworkV6) // IPv6
            {
                atyp = ATYP_IPV6;
                addressBytes = ipAddress.GetAddressBytes();
            }
            else
            {
                throw new ArgumentException("Unsupported IP address family.", nameof(host));
            }
        }
        else // Domain name
        {
            atyp = ATYP_DOMAIN;
            var domainBytes = Encoding.UTF8.GetBytes(host);
            if (domainBytes.Length > 255)
            {
                throw new ArgumentException("Domain name too long (max 255 bytes).", nameof(host));
            }
            addressBytes = new byte[1 + domainBytes.Length];
            addressBytes[0] = (byte)domainBytes.Length;
            Buffer.BlockCopy(domainBytes, 0, addressBytes, 1, domainBytes.Length);
        }

        var portBytes = new byte[2];
        BinaryPrimitives.WriteUInt16BigEndian(portBytes, (ushort)port);

        var result = new byte[1 + addressBytes.Length + portBytes.Length];
        result[0] = atyp;
        Buffer.BlockCopy(addressBytes, 0, result, 1, addressBytes.Length);
        Buffer.BlockCopy(portBytes, 0, result, 1 + addressBytes.Length, portBytes.Length);

        return result;
    }

    /// <summary>
    /// Decodes a Shadowsocks SOCKS5 address format into host and port.
    /// </summary>
    /// <param name="buffer">The buffer containing the encoded address.</param>
    /// <param name="host">The decoded host.</param>
    /// <param name="port">The decoded port.</param>
    /// <returns>The number of bytes consumed by the address.</returns>
    /// <exception cref="ArgumentException">Thrown if the address format is invalid or unsupported.</exception>
    public static int DecodeAddress(ReadOnlySpan<byte> buffer, out string host, out int port)
    {
        if (buffer.IsEmpty)
        {
            throw new ArgumentException("Buffer cannot be empty.", nameof(buffer));
        }

        byte atyp = buffer[0];
        int addressLength;
        int bytesConsumed = 1; // For ATYP

        switch (atyp)
        {
            case ATYP_IPV4:
                addressLength = 4;
                if (buffer.Length < bytesConsumed + addressLength + 2)
                {
                    throw new ArgumentException("Buffer too short for IPv4 address.", nameof(buffer));
                }
                host = new IPAddress(buffer.Slice(bytesConsumed, addressLength)).ToString();
                bytesConsumed += addressLength;
                break;
            case ATYP_DOMAIN:
                if (buffer.Length < bytesConsumed + 1)
                {
                    throw new ArgumentException("Buffer too short for domain name length byte.", nameof(buffer));
                }
                addressLength = buffer[bytesConsumed]; // Domain length
                bytesConsumed += 1; // For domain length byte
                if (buffer.Length < bytesConsumed + addressLength + 2)
                {
                    throw new ArgumentException("Buffer too short for domain name.", nameof(buffer));
                }
                host = Encoding.UTF8.GetString(buffer.Slice(bytesConsumed, addressLength));
                bytesConsumed += addressLength;
                break;
            case ATYP_IPV6:
                addressLength = 16;
                if (buffer.Length < bytesConsumed + addressLength + 2)
                {
                    throw new ArgumentException("Buffer too short for IPv6 address.", nameof(buffer));
                }
                host = new IPAddress(buffer.Slice(bytesConsumed, addressLength)).ToString();
                bytesConsumed += addressLength;
                break;
            default:
                throw new ArgumentException($"Unsupported address type: {atyp}.", nameof(buffer));
        }

        if (buffer.Length < bytesConsumed + 2)
        {
            throw new ArgumentException("Buffer too short for port.", nameof(buffer));
        }
        port = BinaryPrimitives.ReadUInt16BigEndian(buffer.Slice(bytesConsumed, 2));
        bytesConsumed += 2; // For port

        return bytesConsumed;
    }
}
