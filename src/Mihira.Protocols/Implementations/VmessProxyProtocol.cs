using Mihira.Protocols.Abstractions;
using Mihira.Protocols.Models; // Assuming ProtocolDescriptor is needed for constructor

namespace Mihira.Protocols.Implementations;

public sealed class VmessProxyProtocol : IProxyProtocol
{
    private readonly ProtocolDescriptor _descriptor;

    public VmessProxyProtocol(ProtocolDescriptor descriptor)
    {
        _descriptor = descriptor;
    }

    public string Name => "vmess";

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
