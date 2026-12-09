---
title: "Troubleshooting and network security: basics"
lang: en
track: networks
kind: module
doc: basics
slug: 12-troubleshooting-and-security
part: 1
tags: [networking, troubleshooting, icmp, ping, traceroute, tcpdump, firewall, vpn, syn-flood, mtu, rate-limiting]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Troubleshooting and network security: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basic** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [IP and routing](../02-ip-and-routing/overview.en.md), [TCP and UDP](../03-tcp-and-udp/overview.en.md) · **Time:** ~1.5 h

## Order of diagnosis

Go from the bottom up and check one hypothesis at a time:

1. **Address and local network.** Does the machine have an address and a default route (`ip addr`, `ip route`)?
2. **Name.** Does the name resolve to an address ([DNS](../04-dns/overview.en.md); `dig +short name`)?
3. **Connectivity to the address.** Does the host answer `ping` (remembering that ICMP may be filtered)?
4. **Path.** Where does the route break or slow down (`mtr`, `traceroute`)?
5. **Port.** Does the service accept a TCP connection (`curl -v`, `ss -tln` on the server)?
6. **Application protocol.** What do HTTP and [TLS](../06-tls/overview.en.md) answer (`curl -v`)?
7. **Packets.** If nothing explains it, look on the wire (`tcpdump`).

The commands were checked against the help of the tools on Linux (iputils `ping` 20211215, iproute2 5.15, tcpdump 4.99.1, mtr 0.95, curl 7.81); names and options on other systems may differ.

## ICMP and ping

**ICMP** (Internet Control Message Protocol) is a control protocol on top of IP whose messages report errors and test connectivity. The `ping` command sends an **echo request** (type 8) and waits for an **echo reply** (type 0); loss and latency are computed from the replies. An ICMP message has a checksum: the sum of the 16-bit words of the message with the "fitted" field must give zero when checked.

Helper code — the checksum and building an echo request:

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

We build a packet and check it:

```python
packet = echo_request(0x1234, 1)
print(packet.hex())
print("checksum of the whole packet:", checksum(packet))
damaged = bytearray(packet)
damaged[-1] ^= 0x01                                          # flip one bit in the payload
print("after one flipped bit:", checksum(bytes(damaged)))
```

```text
080006fa1234000170696e67
checksum of the whole packet: 0
after one flipped bit: 1
```

The message in hexadecimal: type `08`, code `00`, checksum `06fa`, identifier `1234`, number `0001` and data `ping`. Checking the whole packet gives `0`, and any corruption (here one bit was changed) gives a non-zero value, and the receiver discards such a packet. The Internet checksum is described in [RFC 1071](https://www.rfc-editor.org/rfc/rfc1071).

## Traceroute

The IP header has a **TTL** (time to live) field: every router decrements it by one, and at zero it discards the packet and sends the sender an ICMP "time exceeded" (type 11). `traceroute` sends probe packets with TTL 1, 2, 3… and learns the routers on the path from the replies; when the packet reaches the destination, the destination answers itself. In place of a router that does not answer such messages an asterisk is printed. The model from the [overview](overview.en.md) shows exactly this logic:

```python
# A path of routers; None is a router that does not send ICMP "time exceeded".
PATH = ["192.168.0.1", "10.1.0.1", None, "198.51.100.1"]
DESTINATION = "198.51.100.77"


def send_probe(ttl):
    """Every router decrements the TTL; the one that sees it reach 0 drops the packet and reports."""
    for router in PATH:
        ttl -= 1
        if ttl == 0:
            return ("time-exceeded", router)
    return ("echo-reply", DESTINATION)


for ttl in range(1, 6):
    kind, who = send_probe(ttl)
    print(ttl, who or "*", kind if who else "(no answer)")
```

```text
1 192.168.0.1 time-exceeded
2 10.1.0.1 time-exceeded
3 * (no answer)
4 198.51.100.1 time-exceeded
5 198.51.100.77 echo-reply
```

`mtr` combines `ping` and `traceroute`: it continuously measures loss and latency on each hop. An asterisk in the middle of the path does not yet mean packets are lost: often the router simply does not answer control messages but forwards transit traffic.

## What is visible in a packet

Packet capture (`tcpdump`, Wireshark) parses headers layer by layer: IP (addresses, TTL, protocol), TCP (ports, numbers, flags). TCP flags: `S` — SYN (start of a connection), `.` — ACK, `F` — FIN, `R` — RST (reset), `P` — PSH. Parsing headers by hand, in a format similar to `tcpdump` output:

Helper code — building and parsing IPv4 and TCP headers:

```python
import socket
import struct


def build(src, dst, sport, dport, seq, flags, ack=0):
    tcp = struct.pack("!HHIIBBHHH", sport, dport, seq, ack, 5 << 4, flags, 64240, 0, 0)
    ip = struct.pack("!BBHHHBBH4s4s", 0x45, 0, 20 + len(tcp), 0x1C46, 0x4000, 64, 6, 0,
                     socket.inet_aton(src), socket.inet_aton(dst))
    return ip + tcp


def describe(packet):
    """A tcpdump-like one-line summary of an IPv4 + TCP packet."""
    ver_ihl, _, total, _, _, ttl, _, _, src, dst = struct.unpack("!BBHHHBBH4s4s", packet[:20])
    ihl = (ver_ihl & 0x0F) * 4                              # header length is counted in 32-bit words
    sport, dport, seq, ack, offset, flags, win, _, _ = struct.unpack("!HHIIBBHHH", packet[ihl:ihl + 20])
    names = "".join(n for bit, n in ((0x02, "S"), (0x01, "F"), (0x04, "R"), (0x08, "P")) if flags & bit)
    if flags & 0x10:
        names += "."                                         # tcpdump writes ACK as a dot
    payload = total - ihl - (offset >> 4) * 4
    return (f"IP {socket.inet_ntoa(src)}.{sport} > {socket.inet_ntoa(dst)}.{dport}: "
            f"Flags [{names}], seq {seq}, ack {ack}, win {win}, ttl {ttl}, length {payload}")
```

We build two packets and print them:

```python
syn = build("10.0.0.5", "203.0.113.10", 51000, 443, 1000, 0x02)
synack = build("203.0.113.10", "10.0.0.5", 443, 51000, 7000, 0x12, ack=1001)
print(len(syn), "bytes")
print(describe(syn))
print(describe(synack))
```

```text
40 bytes
IP 10.0.0.5.51000 > 203.0.113.10.443: Flags [S], seq 1000, ack 0, win 64240, ttl 64, length 0
IP 203.0.113.10.443 > 10.0.0.5.51000: Flags [S.], seq 7000, ack 1001, win 64240, ttl 64, length 0
```

The first packet is the client's SYN, the second is the server's SYN-ACK with the acknowledgement `ack 1001` (one more than the client's initial number). This is the same three-step exchange as in [TCP and UDP](../03-tcp-and-udp/overview.en.md). Typical signs of problems: repeated SYNs with no answer (the packet is lost or the port is filtered), `R` in reply to a SYN (the port is closed), long pauses between packets.

## Firewall

A **firewall** decides by rules whether to pass a packet. Main principles:

- rules are checked **in order**, the **first** matching one fires;
- if none matched, the **default** rule applies — better "deny" (default deny);
- a rule describes the protocol, addresses, ports and the action.

```python
import ipaddress

# (action, protocol, source network, destination port or None for any): the FIRST match wins
RULES = [
    ("deny", "tcp", "203.0.113.0/24", None),
    ("allow", "tcp", "0.0.0.0/0", 443),
    ("allow", "tcp", "10.0.0.0/8", 22),
]


def decide(rules, proto, src, dport):
    for action, p, net, port in rules:
        if p == proto and ipaddress.ip_address(src) in ipaddress.ip_network(net) and port in (None, dport):
            return action
    return "deny"                                            # default deny


for args in [("tcp", "198.51.100.5", 443), ("tcp", "203.0.113.7", 443), ("tcp", "10.1.2.3", 22),
             ("tcp", "198.51.100.5", 22), ("udp", "198.51.100.5", 443)]:
    print(args, "->", decide(RULES, *args))
```

```text
('tcp', '198.51.100.5', 443) -> allow
('tcp', '203.0.113.7', 443) -> deny
('tcp', '10.1.2.3', 22) -> allow
('tcp', '198.51.100.5', 22) -> deny
('udp', '198.51.100.5', 443) -> deny
```

The packet from `203.0.113.7` to port 443 is denied because the deny rule stands before the allow rule; the packet to port 22 from outside matches no rule and is dropped by default.

## Common beginner mistakes

- ❌ Considering a host unreachable because it does not answer `ping` → ✅ check the service port (`curl -v`, `nc`).
- ❌ Putting an allow rule before a deny rule for the same network → ✅ order matters.
- ❌ Opening ports "just in case" → ✅ allow only what is needed, everything else is denied by default.
- ❌ Looking for the problem in the application right away → ✅ go through the layers from the bottom up.

## Related materials

- [Module overview](overview.en.md), [advanced theory](advanced.en.md)
- [IP and routing](../02-ip-and-routing/overview.en.md), [TCP and UDP](../03-tcp-and-udp/overview.en.md), [DNS](../04-dns/overview.en.md)
- [Linux: networking](../../../linux/modules/10-networking/overview.en.md)

## Sources

- [RFC 792: Internet Control Message Protocol](https://www.rfc-editor.org/rfc/rfc792)
- [RFC 1071: Computing the Internet Checksum](https://www.rfc-editor.org/rfc/rfc1071)
- [RFC 9293: Transmission Control Protocol](https://www.rfc-editor.org/rfc/rfc9293)
- [tcpdump(1) and pcap-filter(7)](https://www.tcpdump.org/manpages/tcpdump.1.html)
