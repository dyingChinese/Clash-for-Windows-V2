using Mihira.Protocols.Abstractions;
using Mihira.Protocols.Models;

namespace Mihira.Protocols.Implementations;

public sealed class Hysteria2ProxyProtocol : IProxyProtocol
{
    private readonly ProtocolDescriptor _descriptor;

    public Hysteria2ProxyProtocol(ProtocolDescriptor descriptor)
    {
        _descriptor = descriptor;
    }

    public string Name => "hysteria2";

    public ValueTask<ProtocolConnectResult> ConnectAsync(ProtocolConnectContext context, CancellationToken cancellationToken)
    {
        // Placeholder implementation: return a failed connection result
        return ValueTask.FromResult(new ProtocolConnectResult
        {
            Connected = false,
            SupportsUdpRelay = false,
            ServerStream = null!, // This will be null if not connected, but needs to be initialized
            TraceId = context.TraceId,
            Attributes = context.Attributes,
        });
    }
}
