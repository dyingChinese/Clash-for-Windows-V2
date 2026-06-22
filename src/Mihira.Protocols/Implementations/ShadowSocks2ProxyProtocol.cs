using Mihira.Protocols.Abstractions;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mihira.Protocols.Implementations;

public class ShadowSocks2ProxyProtocol : IProxyProtocol
{
    private readonly ProtocolDescriptor _descriptor;

    public ShadowSocks2ProxyProtocol(ProtocolDescriptor descriptor)
    {
        _descriptor = descriptor;
    }

    public string Name => "shadowsocks2";

    public ValueTask<ProtocolConnectResult> ConnectAsync(ProtocolConnectContext context, CancellationToken cancellationToken)
    {
        return ValueTask.FromResult(new ProtocolConnectResult
        {
            Connected = false,
            SupportsUdpRelay = false,
            ServerStream = Stream.Null,
            Attributes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["error"] = "shadowsocks2 not yet implemented",
            },
        });
    }
}
