---
title: "Network security: advanced"
lang: en
track: infrastructure-security
kind: module
doc: advanced
slug: 03-network-security
part: 1
tags: [network-segmentation, firewall, vpn, wireguard, zero-trust-network, cidr, default-deny, bastion, x25519]
versions: "Python 3.14, cryptography 51, WireGuard (протокол / protocol)"
status: draft
updated: 2026-12-15
---

# Network security: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## State and rule order

A stateful firewall passes replies to allowed connections automatically; a stateless one needs rules in both directions. In the model above order matters: the first match wins, so specific denies go before general allows.

## Routing in WireGuard

A peer's `AllowedIPs` parameter is both a filter for incoming addresses and a table of outgoing routes: the longest prefix is chosen. Verified on the model:

```python
peers = {"10.8.0.2/32": "alice", "10.8.0.0/24": "office", "0.0.0.0/0": "gateway"}
def route(ip):
    a = ipaddress.ip_address(ip)
    best = max((ipaddress.ip_network(k) for k in peers if a in ipaddress.ip_network(k)), key=lambda n: n.prefixlen)
    return peers[str(best)]
```

```text
10.8.0.2 -> alice
10.8.0.9 -> office
8.8.8.8 -> gateway
```

`10.8.0.2` hits the `/32` (alice), not the `/24` — the longest prefix wins; everything else goes to the gateway.

## Network policies beyond the host

In the cloud and in Kubernetes zones are defined by security groups and network policies ([Kubernetes](../06-kubernetes-security/overview.en.md), [cloud](../07-cloud-security/overview.en.md)); the principle is the same: deny by default, explicit flows.

## DNS, outbound traffic and detection

- Control DNS: anomalous queries reveal data tunneling.
- Outbound traffic through a proxy or with an address allowlist.
- Connection logs between zones are needed for detection ([detection](../11-detection-and-monitoring/overview.en.md)).

## Zero trust for networks

Network location gives no trust: each request is authenticated and authorized, traffic is encrypted even inside (mTLS, [PKI](../13-pki-operations/overview.en.md)). Segmentation remains: it limits damage when authentication is bypassed.

## Mistakes

- An "any → any" rule "temporarily".
- A shared flat range for all environments (development and production).
- A management port on the internet.
- Forgotten rules: review the rules every quarter.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- [WireGuard: Quick Start](https://www.wireguard.com/quickstart/)
- [WireGuard: Protocol & Cryptography](https://www.wireguard.com/protocol/)
- [Python: ipaddress](https://docs.python.org/3/library/ipaddress.html)
- [NIST SP 800-207: Zero Trust Architecture](https://csrc.nist.gov/pubs/sp/800/207/final)
- [nftables wiki](https://wiki.nftables.org/wiki-nftables/index.php/Main_Page)
