namespace Mihira.Rules.Models;

/// <summary>
/// 对齐 Mihomo `constant.RuleType` 的规则类型枚举。
/// <para>
/// 说明：本枚举用于 Rules 模块内部目录与工厂分发，不直接替代 Mihomo 的运行时匹配实现。
/// </para>
/// </summary>
public enum RuleKind
{
    /// <summary>
    /// 域名（精确匹配完整域名）
    /// </summary>
    Domain,

    /// <summary>
    /// 域名后缀（匹配以指定后缀结尾的域名，如 .com、google.com）
    /// </summary>
    DomainSuffix,

    /// <summary>
    /// 域名关键词（包含指定关键词即匹配）
    /// </summary>
    DomainKeyword,

    /// <summary>
    /// 域名正则（使用正则表达式匹配域名）
    /// </summary>
    DomainRegex,

    /// <summary>
    /// 域名通配符（支持 * ? 通配符匹配域名）
    /// </summary>
    DomainWildcard,

    /// <summary>
    /// 网站地理信息（基于网站/域名归属地匹配）
    /// </summary>
    GeoSite,

    /// <summary>
    /// 目标IP地理信息（匹配目标IP所属国家/地区）
    /// </summary>
    GeoIp,

    /// <summary>
    /// 源IP地理信息（匹配来源IP所属国家/地区）
    /// </summary>
    SrcGeoIp,

    /// <summary>
    /// 目标IP自治系统号（匹配目标IP的ASN）
    /// </summary>
    IpAsn,

    /// <summary>
    /// 源IP自治系统号（匹配来源IP的ASN）
    /// </summary>
    SrcIpAsn,

    /// <summary>
    /// 目标IP网段（CIDR格式，如 192.168.1.0/24）
    /// </summary>
    IpCidr,

    /// <summary>
    /// 源IP网段（CIDR格式，匹配来源地址段）
    /// </summary>
    SrcIpCidr,

    /// <summary>
    /// 目标IP后缀（匹配IP后缀）
    /// </summary>
    IpSuffix,

    /// <summary>
    /// 源IP后缀（匹配来源IP后缀）
    /// </summary>
    SrcIpSuffix,

    /// <summary>
    /// 源端口（匹配发起连接的端口）
    /// </summary>
    SrcPort,

    /// <summary>
    /// 目标端口（匹配访问的目标端口）
    /// </summary>
    DstPort,

    /// <summary>
    /// 入站端口（匹配流量接收的端口）
    /// </summary>
    InPort,

    /// <summary>
    /// 服务类型/差分服务代码点（网络QoS标记匹配）
    /// </summary>
    Dscp,

    /// <summary>
    /// 入站用户（匹配入站流量对应用户）
    /// </summary>
    InUser,

    /// <summary>
    /// 入站名称（匹配入站标识/名称）
    /// </summary>
    InName,

    /// <summary>
    /// 入站类型（匹配入站协议/类型）
    /// </summary>
    InType,

    /// <summary>
    /// 进程名称（精确匹配进程名）
    /// </summary>
    ProcessName,

    /// <summary>
    /// 进程路径（精确匹配进程文件路径）
    /// </summary>
    ProcessPath,

    /// <summary>
    /// 进程名称正则（正则匹配进程名）
    /// </summary>
    ProcessNameRegex,

    /// <summary>
    /// 进程路径正则（正则匹配进程路径）
    /// </summary>
    ProcessPathRegex,

    /// <summary>
    /// 进程名称通配符（通配符匹配进程名）
    /// </summary>
    ProcessNameWildcard,

    /// <summary>
    /// 进程路径通配符（通配符匹配进程路径）
    /// </summary>
    ProcessPathWildcard,

    /// <summary>
    /// 规则集（引用外部预定义规则集合）
    /// </summary>
    RuleSet,

    /// <summary>
    /// 网络类型（匹配网络名称/标识）
    /// </summary>
    Network,

    /// <summary>
    /// 用户ID（匹配系统用户UID）
    /// </summary>
    Uid,

    /// <summary>
    /// 子规则（嵌套包含一组子规则）
    /// </summary>
    SubRules,

    /// <summary>
    /// 强制匹配（无条件匹配）
    /// </summary>
    Match,

    /// <summary>
    /// 逻辑与（所有子规则必须同时满足）
    /// </summary>
    And,

    /// <summary>
    /// 逻辑或（任意一个子规则满足即可）
    /// </summary>
    Or,

    /// <summary>
    /// 逻辑非（对规则结果取反）
    /// </summary>
    Not,
}

