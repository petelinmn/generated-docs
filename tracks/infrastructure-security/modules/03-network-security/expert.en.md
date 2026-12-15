---
title: "Network security: expert"
lang: en
track: infrastructure-security
kind: module
doc: expert
slug: 03-network-security
part: 1
tags: [network-segmentation, firewall, vpn, wireguard, zero-trust-network, cidr, default-deny, bastion, x25519]
versions: "Python 3.14, cryptography 51, WireGuard (протокол / protocol)"
status: draft
updated: 2026-12-15
---

# Network security: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**CIDR.** The address `10.20.0.0/22` — the first 22 bits give the network, the remaining 10 give hosts. Splitting into `/24` gives 4 subnets of 254 hosts (minus the network and broadcast addresses; verified). `ipaddress.overlaps` checks range overlap.

**Packet filtering.** A firewall matches a packet against rules by addresses, ports and protocol; in Linux this is `netfilter` (the `nftables` and `iptables` interfaces). The chain's default policy (`drop`/`accept`) defines behavior when nothing matches. Connection tracking (conntrack) lets replies through.

**WireGuard.** A protocol built on Noise: a Curve25519 handshake (X25519, as verified), ChaCha20-Poly1305 encryption, BLAKE2s hash; peers are identified by a public key, and `AllowedIPs` defines cryptographic routing. The protocol has a small code size and no algorithm negotiation.

**Zero trust.** Per NIST SP 800-207 trust is not granted by network location; the access decision is made for each request by identity, device state and policy.

> ⚠️ Verify: configuring WireGuard itself (`wg`, `wg-quick`, the `wg0` interface) and `nftables`/`ufw` rules was not run: the test environment has no `wg` and no rights over network interfaces. Check the configuration file format against the WireGuard documentation (`wg(8)`, `wg-quick(8)`). Only the model was verified: the key format and route choice.

## Reference

| Concept | What it does | Example |
|---|---|---|
| CIDR | defines a network and size | `10.20.0.0/22` |
| segment/zone | a group with common trust | web, app, data, mgmt |
| default deny | deny without explicit allow | chain policy `drop` |
| stateful | passes replies | conntrack |
| bastion | a single entry to management | a dedicated host |
| WireGuard | a VPN on Curve25519 | `AllowedIPs` |
| egress filter | restricting outbound | an address allowlist |
| mTLS | mutual service authentication | certificates on both sides |

## Gotchas

### Gotcha 1. Rule order

A general allow before a specific deny makes the deny dead; the first match wins.

### Gotcha 2. Longest prefix

`10.8.0.2/32` beats `10.8.0.0/24` (verified); the broad `0.0.0.0/0` catches the rest.

### Gotcha 3. Network and broadcast addresses

A `/24` has 256 addresses but 254 hosts (verified).

### Gotcha 4. Internal ≠ trusted

Compromising one node turns the "internal" network into a field for lateral movement.

### Gotcha 5. An open management port

SSH or a console on the internet is a frequent entry point; use a VPN/bastion.

### Gotcha 6. No outbound rules

Malware freely contacts a command server and exfiltrates data.

## Code review checklist

- [ ] The network is split into zones; environments (dev/prod) do not share a range.
- [ ] Between zones the policy is deny-by-default, flows are described explicitly.
- [ ] Management ports are not open to the internet; entry through a VPN/bastion.
- [ ] Outbound traffic is restricted or logged.
- [ ] Internal traffic between services is authenticated and encrypted.
- [ ] Rules are reviewed and kept as code; obsolete ones are removed.
- [ ] Connection logs between zones are collected.

## Interview questions

**1. Why segment the network?**

<details><summary>Answer</summary>

So that compromising one node does not give access to the whole network (less lateral movement).

</details>

**2. What does "deny by default" mean?**

<details><summary>Answer</summary>

Only explicitly described traffic is allowed; with no rule match — deny.

</details>

**3. (Trick) (Trick) How many hosts are in a `/24`?**

<details><summary>Answer</summary>

254: the network and broadcast addresses are subtracted from 256 (verified).

</details>

**4. Why must the web node not reach the database directly?**

<details><summary>Answer</summary>

Compromising the web node must not give direct access to data; the path goes through app (verified on the model).

</details>

**5. Which route will WireGuard choose for `10.8.0.2` with `/32`, `/24`, `/0`?**

<details><summary>Answer</summary>

`/32`: the longest prefix wins.

</details>

**6. (Trick) (Trick) Since the network is inside a VPN, may services skip authentication?**

<details><summary>Answer</summary>

No: zero trust; the internal network is not trusted, a compromised node inside bypasses it.

</details>

**7. What is a bastion?**

<details><summary>Answer</summary>

A hardened single entry to the management zone with a detailed log.

</details>

**8. Why restrict outbound traffic?**

<details><summary>Answer</summary>

Hinders data exfiltration and malware's contact with a command server.

</details>

**9. (Trick) (Trick) Why is "any → any temporarily" dangerous?**

<details><summary>Answer</summary>

Such rules get forgotten; the temporary becomes permanent and nullifies segmentation.

</details>

**10. What is a WireGuard key made of?**

<details><summary>Answer</summary>

A Curve25519 key of 32 bytes, in Base64 — 44 characters (verified).

</details>

## Cheat sheet

```text
CIDR zones   default deny   flows web→app→data
VPN/bastion for management   egress filter
zero trust: authentication inside too
first match; longest prefix
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- [WireGuard: Quick Start](https://www.wireguard.com/quickstart/)
- [WireGuard: Protocol & Cryptography](https://www.wireguard.com/protocol/)
- [Python: ipaddress](https://docs.python.org/3/library/ipaddress.html)
- [NIST SP 800-207: Zero Trust Architecture](https://csrc.nist.gov/pubs/sp/800/207/final)
- [nftables wiki](https://wiki.nftables.org/wiki-nftables/index.php/Main_Page)
