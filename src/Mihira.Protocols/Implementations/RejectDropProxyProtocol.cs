using Mihira.Protocols.Abstractions;
using Mihira.Protocols.Models;

namespace Mihira.Protocols.Implementations;

public sealed class RejectDropProxyProtocol : IProxyProtocol
{
    private readonly ProtocolDescriptor _descriptor;

    public RejectDropProxyProtocol(ProtocolDescriptor descriptor)
    {
        _descriptor = descriptor;
    }

    public string Name => "reject-drop";

    public ValueTask<ProtocolConnectResult> ConnectAsync(ProtocolConnectContext context, CancellationToken cancellationToken)
    {
        // Placeholder implementation: always returns a failed connection result for reject-drop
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
