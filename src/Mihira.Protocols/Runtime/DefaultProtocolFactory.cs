using Mihira.Core.Logging;
using Mihira.Protocols.Abstractions;
using Mihira.Protocols.Implementations;

namespace Mihira.Protocols.Runtime;

public sealed class DefaultProtocolFactory : IProtocolFactory
{
    public ProtocolFactoryRuntimeState State { get; } = new();

    public IProxyProtocol Create(ProtocolDescriptor descriptor, IMihiraLogger logger)
    {
        try
        {
            IProxyProtocol protocol = descriptor.Type.ToLowerInvariant() switch
            {
                "direct" => new DirectProxyProtocol(),
                "socks5" or "socks" => new Socks5ProxyProtocol(descriptor),
                "http" => new HttpConnectProxyProtocol(descriptor),
                "vmess" => new VmessProxyProtocol(descriptor),
                "vless" => new VlessProxyProtocol(descriptor),
                "trojan" => new TrojanProxyProtocol(descriptor),
                "tuic" => new TuicProxyProtocol(descriptor),
                "reject" => new RejectProxyProtocol(descriptor),
                "reject-drop" => new RejectDropProxyProtocol(descriptor),
                "pass" => new PassProxyProtocol(descriptor),
                "compatible" => new CompatibleProxyProtocol(descriptor),
                "snell" => new SnellProxyProtocol(descriptor),
                "hysteria" => new HysteriaProxyProtocol(descriptor),
                "hysteria2" => new Hysteria2ProxyProtocol(descriptor),
                "ss" or "shadowsocks" => new ShadowSocksProxyProtocol(descriptor),
                "shadowsocks2" => new ShadowSocks2ProxyProtocol(descriptor),
                "shadowsocksr" => new ShadowsocksRProxyProtocol(descriptor),
                "wireguard" => new WireGuardProxyProtocol(descriptor),
                _ => throw new InvalidOperationException($"Unsupported protocol type: {descriptor.Type}"),
            };
            State.RecordCreated(descriptor.Type, protocol.Name);
            return protocol;
        }
        catch (Exception ex)
        {
            State.RecordFailed(descriptor.Type, ex);
            throw;
        }
    }
}
