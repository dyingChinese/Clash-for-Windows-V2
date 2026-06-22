using Mihira.Protocols.Abstractions;
using Mihira.Protocols.Models;

namespace Mihira.Protocols.Implementations;

public sealed class VlessProxyProtocol : IProxyProtocol
{
    private readonly ProtocolDescriptor _descriptor;

    public VlessProxyProtocol(ProtocolDescriptor descriptor)
    {
        _descriptor = descriptor;
    }

    public string Name => "vless";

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
