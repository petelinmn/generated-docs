---
title: "Troubleshooting and network security: quiz"
lang: en
track: networks
kind: module
doc: quiz
slug: 12-troubleshooting-and-security
part: 4
tags: [networking, troubleshooting, icmp, ping, traceroute, tcpdump, firewall, vpn, syn-flood, mtu, rate-limiting]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Troubleshooting and network security: quiz

🌐 [Русский](quiz.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basic](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · **4. Quiz**

## Setup

The code questions need these functions:

```python
import struct


def checksum(data: bytes) -> int:
    """Internet checksum (RFC 1071): ones' complement of the ones' complement sum of 16-bit words."""
    if len(data) % 2:
        data += b"\x00"                             # pad odd length with a zero byte
    total = sum(struct.unpack(f"!{len(data) // 2}H", data))
    while total >> 16:
        total = (total & 0xFFFF) + (total >> 16)    # fold the carry back in
    return ~total & 0xFFFF


def echo_request(ident, seq, payload=b"ping"):
    header = struct.pack("!BBHHH", 8, 0, 0, ident, seq)     # type 8 = echo request, checksum 0 for now
    csum = checksum(header + payload)
    return struct.pack("!BBHHH", 8, 0, csum, ident, seq) + payload
```

```python
import ipaddress


def decide(rules, proto, src, dport):
    """First matching rule wins; no match means deny."""
    for action, p, net, port in rules:
        if p == proto and ipaddress.ip_address(src) in ipaddress.ip_network(net) and port in (None, dport):
            return action
    return "deny"
```

## 🟢 Basic

**1.** A host does not answer `ping`. What is true?

- A. The host is definitely off
- B. Perhaps ICMP is filtered and the service works
- C. Port 443 is definitely closed
- D. DNS is broken

<details>
<summary>Answer</summary>

**B.** ICMP is often filtered and this says nothing about the service; check the port (`curl -v`). The other conclusions do not follow from anything. See the [basics](basics.en.md).
</details>

**2.** What does a router do when a packet's TTL has reached zero?

- A. Forwards the packet on
- B. Drops the packet and sends the sender an ICMP "time exceeded"
- C. Increases the TTL
- D. Encrypts the packet

<details>
<summary>Answer</summary>

**B.** Traceroute is based on this. See the [basics](basics.en.md).
</details>

**3.** What does `R` in reply to a SYN mean?

- A. The port is closed
- B. The connection is established
- C. The packet was lost in the network
- D. SYN cookies are enabled

<details>
<summary>Answer</summary>

**A.** RST means reset: there is no listening service. A loss would look like no reply at all. See the [basics](basics.en.md).
</details>

**4.** What does the code print (the example from RFC 1071)?

```python
data = bytes([0x00, 0x01, 0xF2, 0x03, 0xF4, 0xF5, 0xF6, 0xF7])    # the example from RFC 1071, section 3
print(hex(checksum(data)))
```

```text
0x220d
```

<details>
<summary>Answer</summary>

The checksum of the 16-bit words `0001 f203 f4f5 f6f7`: the sum with carry gives `ddf2`, and the inversion is `220d`. See the [expert theory](expert.en.md).
</details>

**5.** What does the code print and why?

```python
RULES = [
    ("allow", "tcp", "0.0.0.0/0", 443),
    ("deny", "tcp", "203.0.113.0/24", None),
]
print(decide(RULES, "tcp", "203.0.113.7", 443), decide(RULES, "tcp", "203.0.113.7", 80))
```

```text
allow deny
```

<details>
<summary>Answer</summary>

For port 443 the first rule fires (allow for everyone), and the deny for the network `203.0.113.0/24` has no effect; for port 80 the first rule does not match and the second fires. The order of rules matters. See the [basics](basics.en.md).
</details>

## 🟡 Advanced

**6.** What problem do SYN cookies solve?

- A. A memory leak in an application
- B. Overflow of the half-open connection queue during a SYN flood
- C. Forging of DNS replies
- D. Packet fragmentation

<details>
<summary>Answer</summary>

**B.** The server keeps no state until a valid ACK arrives. See the [advanced theory](advanced.en.md).
</details>

**7.** How is a stateful firewall better than a stateless one for replies to outgoing requests?

<details>
<summary>Answer</summary>

It remembers the outgoing connection and lets in only the matching replies, without needing wide allow rules for incoming traffic. See the [advanced theory](advanced.en.md).
</details>

**8.** Which statements about the token bucket are correct? (several correct)

- A. It allows short bursts up to the bucket size
- B. It limits the average rate
- C. It allows no bursts at all
- D. Tokens accumulate without limit

<details>
<summary>Answer</summary>

**A and B.** The bucket is limited by `burst` (D is wrong) and allows bursts (C is wrong). See the [advanced theory](advanced.en.md).
</details>

**9.** Why does a VPN reduce the effective MTU?

<details>
<summary>Answer</summary>

The tunnel encapsulates the packet, adding headers and control fields, so for the inner packet there remains `link MTU − overhead`. See the [advanced theory](advanced.en.md).
</details>

**10.** Which `tcpdump` option turns off name and port resolution?

<details>
<summary>Answer</summary>

`-n` turns off name resolution, `-nn` also port names. See the [advanced theory](advanced.en.md).
</details>

## 🔴 Expert

**11.** `ping` works, an HTTPS page does not load. Which hypothesis do you check first and how?

<details>
<summary>Answer</summary>

An MTU "black hole": small packets pass, large ones are lost when ICMP "fragmentation needed" is filtered. Check: `ping -M do -s size host`, picking the size; the fix is to let ICMP through or adjust MSS. See the [expert theory](expert.en.md).
</details>

**12.** Why can a strict reverse path check break a network?

<details>
<summary>Answer</summary>

With asymmetric routing legitimate packets arrive on an interface other than the one through which the route to their source goes, and are dropped. A loose mode is used. See the [expert theory](expert.en.md).
</details>

**13.** There are asterisks in the middle of a traceroute, but no loss at the final node. Is it a problem?

<details>
<summary>Answer</summary>

Most likely not: the intermediate router does not answer control messages but forwards transit traffic. See the [expert theory](expert.en.md).
</details>

## Related materials

- [Basics](basics.en.md), [advanced theory](advanced.en.md), [expert theory](expert.en.md), [exercises](exercises.en.md)

## Sources

- [RFC 1071: Computing the Internet Checksum](https://www.rfc-editor.org/rfc/rfc1071)
- [RFC 4987: TCP SYN Flooding Attacks and Common Mitigations](https://www.rfc-editor.org/rfc/rfc4987)
