---
title: "Troubleshooting and network security: expert theory"
lang: en
track: networks
kind: module
doc: expert
slug: 12-troubleshooting-and-security
part: 3
tags: [networking, troubleshooting, icmp, ping, traceroute, tcpdump, firewall, vpn, syn-flood, mtu, rate-limiting]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Troubleshooting and network security: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basic](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Reference

### ICMP messages (IPv4)

| Type | Code | Meaning | Where it is used |
|---|---|---|---|
| 0 | 0 | echo reply | answer to ping |
| 3 | 0, 1, 3 | network, host, port unreachable (code 3 for a UDP port) | report of a closed UDP port |
| 3 | 4 | fragmentation needed and the DF bit is set | path MTU discovery |
| 8 | 0 | echo request | ping |
| 11 | 0 | TTL exceeded in transit | traceroute |

IPv6 uses ICMPv6 with different type numbers (for example, "packet too big" is type 2); in IPv6 routers do not fragment transit packets, so these messages are critical ([RFC 4443](https://www.rfc-editor.org/rfc/rfc4443)).

### TCP flags in tcpdump output

| Notation | Flag | Meaning |
|---|---|---|
| `S` | SYN | start of a connection |
| `.` | ACK | acknowledgement |
| `S.` | SYN+ACK | reply to a connection start |
| `F` | FIN | termination |
| `R` | RST | reset |
| `P` | PSH | push data to the application immediately |

### pcap filters

| Filter | Selects |
|---|---|
| `host 203.0.113.10` | packets from/to the address |
| `src net 10.0.0.0/8` | source from the network |
| `tcp port 443` | TCP with port 443 on either side |
| `tcp dst port 22` | TCP to port 22 |
| `icmp` | ICMP |
| `tcp[tcpflags] & tcp-syn != 0` | packets with the SYN flag |
| `a and b`, `a or b`, `not a` | combinations |

### Tools (Linux)

| Task | Command |
|---|---|
| addresses and routes | `ip addr`, `ip route` |
| listening TCP ports and processes | `ss -tlnp` |
| name resolution | `dig +short name` |
| port and HTTP check | `curl -v URL` |
| echo requests | `ping -c 4 -n host` |
| path and loss | `mtr -n -r -c 10 host` |
| capture | `tcpdump -nn -i interface 'filter'` |
| firewall rules | `nft list ruleset`, `iptables -L -n -v` |
| path MTU check | `ping -M do -s size host` |

> ⚠️ Check: The Windows and macOS equivalents (`tracert`, `ping -n`, `ping -f -l`, `pathping`) and their options — they were not run while preparing the material; consult the help of your system.

### Typical attacks and defences

| Attack | Essence | Defence |
|---|---|---|
| Address spoofing | packets with a forged source address | reverse path check, filtering at the border ([RFC 2827](https://www.rfc-editor.org/rfc/rfc2827)) |
| SYN flood | a stream of SYNs without completing the handshake | SYN cookies, rate limiting |
| Amplification | a short request with a forged address causes a large response to the victim | close open resolvers, filter spoofing |
| Port scanning | trying ports to find services | minimum open ports, detection in logs |
| ARP spoofing | false replies bind someone's IP to one's own MAC in a local network | switch protections, encryption (TLS) |
| Traffic interception | listening to or modifying packets on the path | encryption ([TLS](../06-tls/overview.en.md), VPN) |

## Internals

**The checksum.** The message is split into 16-bit words, their sum is folded with carry, and the result is inverted ([RFC 1071](https://www.rfc-editor.org/rfc/rfc1071)). The checksum field is zero during the calculation; the receiver sums the whole message including the field and expects zero. The sum detects accidental corruption but does not protect against malicious tampering.

The `checksum` function (code from the [basics](basics.en.md)):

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

The example from RFC 1071, section 3:

```python
data = bytes([0x00, 0x01, 0xF2, 0x03, 0xF4, 0xF5, 0xF6, 0xF7])    # the example from RFC 1071, section 3
print(hex(checksum(data)))
```

```text
0x220d
```

**Path MTU discovery (PMTUD).** The sender sets the DF (don't fragment) bit in packets. A router whose next link is smaller than the packet drops it and sends an ICMP "fragmentation needed" (type 3, code 4) with the MTU of the next hop. The sender reduces the size. If ICMP is filtered, the sender does not learn the reason for the loss: a "black hole".

**The connection table.** Netfilter tracks flows by tuple (addresses, ports, protocol) and associates replies with requests; entries live for a limited time and are removed by timeout. Table overflow leads to new connections being dropped.

**Traceroute and asymmetry.** The forward and return paths may differ; ICMP replies come back by another route, and the latency on a "hop" includes the return path. So measurements must be compared from both sides.

## Gotchas

### 1. `ping` and the port are independent

```python
# What the firewall of each host lets through
HOSTS = {
    "web-1": {"icmp": True, "tcp": {443}},
    "web-2": {"icmp": False, "tcp": {443}},       # ICMP filtered, the service works
    "web-3": {"icmp": True, "tcp": set()},        # answers ping, the port is blocked
}

for name, rules in HOSTS.items():
    ping = "ok" if rules["icmp"] else "no reply"
    connect = "ok" if 443 in rules["tcp"] else "timeout"
    print(f"{name}: ping {ping:8} | tcp/443 {connect}")
```

```text
web-1: ping ok       | tcp/443 ok
web-2: ping no reply | tcp/443 ok
web-3: ping ok       | tcp/443 timeout
```

`web-2` does not answer ping but the service works; `web-3` answers ping but the port is closed. Check the protocol you need.

### 2. The MTU "black hole"

```python
PATH_MTU = 1400


def send(size, icmp_allowed, df=True):
    """Returns what the sender learns about a packet of `size` bytes with the Don't Fragment bit set."""
    if size <= PATH_MTU:
        return "delivered"
    if df and icmp_allowed:
        return f"ICMP 'fragmentation needed', next-hop MTU {PATH_MTU}"
    return "silently lost"                          # a black hole: the sender never learns why


for icmp_allowed in (True, False):
    print("ICMP allowed:" if icmp_allowed else "ICMP blocked:")
    for size in (1500, 1400, 100):
        print(f"  {size:5} bytes -> {send(size, icmp_allowed)}")
```

```text
ICMP allowed:
   1500 bytes -> ICMP 'fragmentation needed', next-hop MTU 1400
   1400 bytes -> delivered
    100 bytes -> delivered
ICMP blocked:
   1500 bytes -> silently lost
   1400 bytes -> delivered
    100 bytes -> delivered
```

Small packets (handshake, requests) pass while large ones (responses, downloads) vanish: the connection is established but "hangs" on data transfer. A sign: `ping` works but HTTPS or a file download does not. The way out: let ICMP "fragmentation needed" through, adjust MSS (the TCP segment size limit) at the tunnel border.

### 3. Reverse path check

```python
import ipaddress

ROUTES = {"10.0.0.0/8": "eth1", "0.0.0.0/0": "eth0"}        # internal networks are behind eth1, the rest via eth0


def best_interface(ip):
    nets = [n for n in ROUTES if ipaddress.ip_address(ip) in ipaddress.ip_network(n)]
    return ROUTES[max(nets, key=lambda n: ipaddress.ip_network(n).prefixlen)]   # longest prefix wins


def accept(src, arrived_on):
    """Strict reverse path check: the reply to the source must go out the interface the packet came in on."""
    return best_interface(src) == arrived_on


print(accept("203.0.113.9", "eth0"))      # an ordinary outside client
print(accept("10.0.0.5", "eth0"))         # an "internal" address arriving from outside: spoofed
print(accept("10.0.0.5", "eth1"))         # a real internal host
```

```text
True
False
True
```

A packet with an "internal" address that arrived from outside is dropped: the route to that address goes through another interface. A strict check can break asymmetric routing, so a loose mode is used in such networks.

### 4. Asterisks in traceroute are not necessarily loss

A router may not answer control messages but forward transit traffic. Look at whether there is loss on the following hops and at the endpoint.

### 5. Capture on the same host does not show everything

Capture sees packets before or after firewall filtering depending on the point; with checksum offload on outgoing packets the checksum in the capture may look wrong even though it is correct on the wire. This is a known artefact; compare with a capture on the other side.

### 6. Rate limiting behind NAT

A per-IP limit blocks all users behind a shared address because of one offender; it is better to key by the authenticated subject.

## Trade-offs and alternatives

- **Stateful versus stateless:** with state it is more convenient and safer, but the table consumes memory and is vulnerable to overflow; without state it is faster and simpler at high speeds, but rules for replies must be written by hand.
- **VPN versus zero trust:** a VPN gives access to the whole network, while the zero trust approach checks every request to an application; in practice they are combined.
- **Deep packet inspection** sees the content but does not work with encrypted traffic without TLS termination and complicates operation.

## Interview questions

<details>
<summary>1. Describe the order of diagnosis for "the site does not open".</summary>

From the bottom up: address and route, name resolution, connectivity to the address, path, port, application protocol, packet capture. One hypothesis at each step. See the [basics](basics.en.md).
</details>

<details>
<summary>2. How does traceroute work?</summary>

It sends packets with TTL 1, 2, 3…; each router decrements the TTL, and the one that got zero drops the packet and sends an ICMP "time exceeded". The list of nodes is built from the senders of these messages.
</details>

<details>
<summary>3. (Trick) A host does not answer ping. Does that mean it is unreachable?</summary>

No. ICMP may be filtered while the service works. Check the port.
</details>

<details>
<summary>4. What is TTL and why is it needed?</summary>

A "time to live" counter in the IP header decremented by each router; at zero the packet is dropped. It protects against packets circling endlessly in routing loops and is used in traceroute.
</details>

<details>
<summary>5. What does `R` in reply to a SYN mean?</summary>

The port is closed: there is no listening service on the machine and the kernel resets the connection. If there is no reply at all, the packet was most likely dropped by a firewall or lost.
</details>

<details>
<summary>6. How does the ICMP checksum work and what does it not protect against?</summary>

The inverted folded sum of 16-bit words; checking the whole message gives zero. It finds accidental corruption but not malicious changes: an attacker will recompute the sum.
</details>

<details>
<summary>7. How does a stateful firewall differ from a stateless one?</summary>

A stateful one remembers connections and lets in replies to outgoing requests while dropping unexpected incoming packets; a stateless one checks each packet against the rules independently.
</details>

<details>
<summary>8. Why does the order of firewall rules matter?</summary>

The first matching rule fires. An allow rule before a deny rule for the same network makes the deny useless.
</details>

<details>
<summary>9. How do SYN cookies work?</summary>

The server does not keep the state of a half-open connection: the initial number is computed cryptographically from addresses, ports and a secret. The arriving ACK is recomputed and checked; fake ACKs fail.
</details>

<details>
<summary>10. (Trick) Ping works but an HTTPS page does not load. What should you check?</summary>

The path MTU: small packets pass, large ones are lost, and ICMP "fragmentation needed" is filtered. Check `ping -M do -s size`, reduce the MSS or let ICMP through.
</details>

<details>
<summary>11. What is a token bucket?</summary>

A bucket of tokens refilled at a constant rate up to a limit; a request takes a token. It allows bursts up to the bucket size and limits the average rate.
</details>

<details>
<summary>12. How do you protect against source address spoofing?</summary>

A reverse path check (uRPF) and filtering at the network border ([RFC 2827](https://www.rfc-editor.org/rfc/rfc2827)): packets with an address whose route goes through another interface are dropped.
</details>

<details>
<summary>13. What is an amplification attack?</summary>

An attacker sends a short request in the victim's name to an open server, which answers with a much larger message to the victim's address. Defence: close open resolvers and filter spoofing.
</details>

<details>
<summary>14. Why does a VPN reduce the MTU?</summary>

The tunnel adds headers and control fields, so there is less room inside: `link MTU − overhead`.
</details>

## Cheat sheet

- Diagnose bottom-up: address → name → connectivity → path → port → application → packets.
- `ping` ≠ service; check the port.
- `*` in traceroute is a silent router, not necessarily a loss.
- A SYN without reply — a filter or loss; `R` — the port is closed.
- Firewall rules: first match, default deny, stateful.
- Ping works, HTTPS does not → MTU and ICMP.
- SYN cookies against SYN flood; token bucket for limits; uRPF against spoofing.

## Related materials

- [Basics](basics.en.md), [advanced theory](advanced.en.md), [quiz](quiz.en.md), [exercises](exercises.en.md)
- [Linux: networking](../../../linux/modules/10-networking/overview.en.md), [Linux: security](../../../linux/modules/16-security/overview.en.md)

## Sources

- [RFC 792: ICMP](https://www.rfc-editor.org/rfc/rfc792)
- [RFC 4443: ICMPv6](https://www.rfc-editor.org/rfc/rfc4443)
- [RFC 1071: Computing the Internet Checksum](https://www.rfc-editor.org/rfc/rfc1071)
- [RFC 1191: Path MTU Discovery](https://www.rfc-editor.org/rfc/rfc1191)
- [RFC 4987: TCP SYN Flooding Attacks and Common Mitigations](https://www.rfc-editor.org/rfc/rfc4987)
- [RFC 2827: Network Ingress Filtering](https://www.rfc-editor.org/rfc/rfc2827)
- [pcap-filter(7)](https://www.tcpdump.org/manpages/pcap-filter.7.html)
