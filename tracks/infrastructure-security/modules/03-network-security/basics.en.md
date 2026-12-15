---
title: "Network security: basics"
lang: en
track: infrastructure-security
kind: module
doc: basics
slug: 03-network-security
part: 1
tags: [network-segmentation, firewall, vpn, wireguard, zero-trust-network, cidr, default-deny, bastion, x25519]
versions: "Python 3.14, cryptography 51, WireGuard (протокол / protocol)"
status: draft
updated: 2026-12-15
---

# Network security: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [infrastructure security fundamentals](../01-fundamentals/basics.en.md), [networks](../../../networks/overview.en.md) · **Time:** ~2 h

The code below was verified by running (Python 3.14, `ipaddress` and `cryptography`); the output was copied from the run.

## Segmentation

A segment is a group of nodes with a common trust level and common rules. An address range in CIDR notation is split into subnets by zones.

```python
import ipaddress, base64
from cryptography.hazmat.primitives.asymmetric.x25519 import X25519PrivateKey
from cryptography.hazmat.primitives import serialization

# --- segmentation: split a /22 into zones ---
vpc = ipaddress.ip_network("10.20.0.0/22")
zones = dict(zip(["web", "app", "data", "mgmt"], vpc.subnets(new_prefix=24)))
for n, s in zones.items():
    print(n, s, s.num_addresses - 2, "hosts")
print("overlap web/app:", zones["web"].overlaps(zones["app"]))
print("10.20.1.7 in:", [n for n, s in zones.items() if ipaddress.ip_address("10.20.1.7") in s])
```

```text
web 10.20.0.0/24 254 hosts
app 10.20.1.0/24 254 hosts
data 10.20.2.0/24 254 hosts
mgmt 10.20.3.0/24 254 hosts
overlap web/app: False
10.20.1.7 in: ['app']
```

The zones do not overlap, and an address always tells which segment it is.

## Deny-by-default rules

Rules are checked in order; no match means traffic is denied. Only the needed flows are allowed: from the internet to web (443), web → app (8080), app → data (5432), mgmt → everything over SSH.

```python
RULES = [
    ("allow", "any", "web", 443),
    ("allow", "web", "app", 8080),
    ("allow", "app", "data", 5432),
    ("allow", "mgmt", "any", 22),
]

def zone_of(ip):
    a = ipaddress.ip_address(ip)
    for n, s in zones.items():
        if a in s:
            return n
    return "internet"

def decide(src, dst, port):
    zs, zd = zone_of(src), zone_of(dst)
    for act, rs, rd, rp in RULES:
        if rs in ("any", zs) and rd in ("any", zd) and rp == port:
            return act
    return "deny"

for t in [("198.51.100.9", "10.20.0.5", 443), ("10.20.0.5", "10.20.1.5", 8080),
          ("10.20.0.5", "10.20.2.5", 5432), ("10.20.1.5", "10.20.2.5", 5432),
          ("198.51.100.9", "10.20.2.5", 5432), ("10.20.3.5", "10.20.2.5", 22)]:
    print(t, "->", decide(*t))
```

```text
('198.51.100.9', '10.20.0.5', 443) -> allow
('10.20.0.5', '10.20.1.5', 8080) -> allow
('10.20.0.5', '10.20.2.5', 5432) -> deny
('10.20.1.5', '10.20.2.5', 5432) -> allow
('198.51.100.9', '10.20.2.5', 5432) -> deny
('10.20.3.5', '10.20.2.5', 22) -> allow
```

The direct path web → data (5432) is denied although both nodes are "inside": compromising a web node does not give direct access to the database. That is the goal of segmentation.

## VPN and a bastion

A VPN creates an encrypted tunnel, and people reach internal resources as if from the network. WireGuard uses Curve25519 keys: private and public of 32 bytes each, in text — Base64 of 44 characters.

```python
priv = X25519PrivateKey.generate()
pb = priv.private_bytes(serialization.Encoding.Raw, serialization.PrivateFormat.Raw, serialization.NoEncryption())
pub = priv.public_key().public_bytes(serialization.Encoding.Raw, serialization.PublicFormat.Raw)
print("private b64 length:", len(base64.b64encode(pb)), "| public b64 length:", len(base64.b64encode(pub)))
other = X25519PrivateKey.generate()
s1 = priv.exchange(other.public_key()); s2 = other.exchange(priv.public_key())
print("shared secret equal:", s1 == s2, "| bytes:", len(s1))
```

```text
private b64 length: 44 | public b64 length: 44
shared secret equal: True | bytes: 32
```

Both sides get the same shared secret from their own private and the other's public key.

A **bastion** is an entry node to the management zone: the only place with SSH access from outside, with enhanced protection and a detailed log.

> ⚠️ Verify: configuring WireGuard itself (`wg`, `wg-quick`, the `wg0` interface) and `nftables`/`ufw` rules was not run: the test environment has no `wg` and no rights over network interfaces. Check the configuration file format against the WireGuard documentation (`wg(8)`, `wg-quick(8)`). Only the model was verified: the key format and route choice.

## Not only inbound traffic

Limit outbound connections: a database server usually does not need internet access. This hinders data exfiltration and malware's contact with a command server.

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [WireGuard: Quick Start](https://www.wireguard.com/quickstart/)
- [WireGuard: Protocol & Cryptography](https://www.wireguard.com/protocol/)
- [Python: ipaddress](https://docs.python.org/3/library/ipaddress.html)
- [NIST SP 800-207: Zero Trust Architecture](https://csrc.nist.gov/pubs/sp/800/207/final)
- [nftables wiki](https://wiki.nftables.org/wiki-nftables/index.php/Main_Page)
