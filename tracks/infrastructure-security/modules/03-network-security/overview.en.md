---
title: "Network security"
lang: en
track: infrastructure-security
kind: module
doc: overview
slug: 03-network-security
part: 1
levels: [1, 2, 3, 4]
tags: [network-segmentation, firewall, vpn, wireguard, zero-trust-network, cidr, default-deny, bastion, x25519]
versions: "Python 3.14, cryptography 51, WireGuard (протокол / protocol)"
status: draft
updated: 2026-12-15
---

# Network security

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Network security limits who can talk to whom. The network is divided into zones (segmentation), deny-by-default rules sit between zones, internal resources are reached through a VPN or a bastion, and trust in the "internal" network is not considered enough (zero trust). The goal is that compromising one node does not open the whole network (lateral movement).

## Key ideas

- Segmentation: the network is split into zones (web, app, data, mgmt) with different address ranges.
- Deny-by-default rules: only what is explicitly described is allowed.
- Minimal flows: web→app→data, the direct web→data path is closed.
- Management is a separate zone and access goes through a VPN or a bastion.
- A VPN (for example WireGuard) joins networks and people with an encrypted tunnel.
- The internal network is not trusted: services still authenticate (zero trust).
- Outbound traffic is limited too: this hinders leaks and contact with a command server.

## Minimal example

```python
import ipaddress
vpc = ipaddress.ip_network("10.20.0.0/22")
zones = dict(zip(["web", "app", "data", "mgmt"], vpc.subnets(new_prefix=24)))
print(zones["app"], zones["app"].num_addresses - 2, "hosts")
```

```text
10.20.1.0/24 254 hosts
```

## When to use and when not to

- ✅ Any network with several services; especially with databases and management interfaces.
- ✅ People's access to internal resources from anywhere.
- ❌ Relying on the perimeter only: "everyone inside is trusted".
- ❌ "Allow all between zones" rules for simplicity.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | zones, CIDR addresses, firewall rules |
| [2. Advanced](advanced.en.md) | VPN and WireGuard, a bastion, outbound traffic |
| [3. Expert](expert.en.md) | zero trust, gotchas, checklist, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: host hardening](../02-host-hardening/overview.en.md)
- [Next module: secrets management](../04-secrets-management/overview.en.md)
- [Infrastructure security fundamentals](../01-fundamentals/overview.en.md)
- [Networks: IP addressing](../../../networks/overview.en.md)
- [Linux: networking and firewall](../../../linux/overview.en.md)
- [Identity: Zero Trust](../../../identity/modules/14-zero-trust-and-authz-at-scale/overview.en.md)
- [Track glossary](../../glossary.en.md)
