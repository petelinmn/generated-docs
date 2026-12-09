---
title: "Troubleshooting and network security: advanced theory"
lang: en
track: networks
kind: module
doc: advanced
slug: 12-troubleshooting-and-security
part: 2
tags: [networking, troubleshooting, icmp, ping, traceroute, tcpdump, firewall, vpn, syn-flood, mtu, rate-limiting]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Troubleshooting and network security: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basic](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Packet capture

`tcpdump` reads packets from an interface; a **filter** in pcap syntax (`tcp port 443`, `host 203.0.113.10`, `icmp`) cuts off the unneeded already in the kernel. Useful options: `-i` interface, `-n` and `-nn` without name and port resolution, `-c` number of packets, `-w file` write to a file (which is then opened in Wireshark), `-r file` read. Example: `tcpdump -nn -i any 'tcp port 443 and host 203.0.113.10'`. Capture usually requires administrator rights.

What to look for:

- **Repeated SYNs** without SYN-ACK — packets do not arrive or the port is filtered.
- **RST in reply to SYN** — the port is closed, no service is listening.
- **Retransmissions** and duplicate ACKs — loss on the path ([congestion control](../10-congestion-control/overview.en.md)).
- **Zero window** — the receiver cannot keep up reading.
- **A long pause** between request and response — a slow application, not the network.

If the traffic is encrypted ([TLS](../06-tls/overview.en.md)), the content is not visible, but addresses, sizes, timings and the handshake are.

## Stateful firewall

Filtering each packet separately would need rules for both requests and replies. A **stateful** firewall (with connection tracking) remembers outgoing connections and lets in only the replies to them:

```python
class StatefulFirewall:
    """Outgoing connections are remembered, so only their replies are let back in."""

    def __init__(self):
        self.table = set()

    def outgoing(self, src, sport, dst, dport):
        self.table.add((dst, dport, src, sport))             # the reverse flow is now expected

    def incoming(self, src, sport, dst, dport):
        return (src, sport, dst, dport) in self.table


fw = StatefulFirewall()
fw.outgoing("10.0.0.5", 51000, "203.0.113.10", 443)
print("reply to our request:", fw.incoming("203.0.113.10", 443, "10.0.0.5", 51000))
print("unsolicited packet:  ", fw.incoming("203.0.113.99", 443, "10.0.0.5", 51000))
```

```text
reply to our request: True
unsolicited packet:   False
```

The reply to our request is allowed, and an unexpected packet from another address is dropped. The connection table is limited in size and entries are removed by timeout, so too short a timeout breaks long idle connections, while a long one bloats the table (see the [exercise](exercises.en.md)). On Linux this filtering is done by netfilter, and it is configured with `nftables` (`nft list ruleset`) or `iptables` (`iptables -L -n -v`).

## VPN and MTU

A **VPN** (virtual private network) builds a protected channel across an untrusted network: the original packet is encrypted, placed inside a new packet (**encapsulation**) and sent to the other end, where it is extracted. The new headers and control fields take space, so the maximum size of the inner packet decreases: if the link passes 1500 bytes and the tunnel overhead is `N` bytes, the inner MTU is `1500 − N`. The exact `N` depends on the protocol. Packets that are too large are either fragmented or lost (see the MTU gotcha in the [expert theory](expert.en.md)).

Types: network-to-network (site-to-site) and connecting a single client (remote access). Good practice: allow only the needed networks through the VPN (split tunnel) and use modern protocols with proven cryptography rather than home-made solutions (see [cryptography: TLS](../../../cryptography/modules/09-tls/overview.en.md)).

## SYN flood and SYN cookies

On receiving a SYN the server keeps a record of a "half-open" connection until the ACK arrives. A **SYN flood** is a stream of SYNs with forged addresses to which the SYN-ACK goes nowhere: the queue of half-open connections fills up and real clients are refused. **SYN cookies** remove the state: the server's initial number is computed cryptographically from addresses, ports and a secret; on receiving an ACK the server recomputes the value and, if it matches, creates the connection. No record had to be stored. A model:

```python
import hashlib
import hmac

SECRET = b"server-secret"


def cookie(src, sport, dst, dport):
    msg = f"{src}:{sport}>{dst}:{dport}".encode()
    return int.from_bytes(hmac.new(SECRET, msg, hashlib.sha256).digest()[:4], "big")   # becomes the server's ISN


class Server:
    def __init__(self, use_cookies, backlog=5):
        self.use_cookies, self.backlog, self.half_open = use_cookies, backlog, set()

    def syn(self, src, sport):
        if self.use_cookies:
            return True                                      # nothing is stored: the state lives in the cookie
        if len(self.half_open) >= self.backlog:
            return False                                     # backlog full, the SYN is dropped
        self.half_open.add((src, sport))
        return True

    def ack(self, src, sport, ack_number):
        if self.use_cookies:
            return ack_number == (cookie(src, sport, "server", 443) + 1) % 2**32
        return (src, sport) in self.half_open


for use_cookies in (False, True):
    server = Server(use_cookies)
    for port in range(1000, 1010):                           # a flood of forged SYNs that never complete
        server.syn("198.51.100.66", port)
    accepted = server.syn("10.0.0.5", 51000)
    print("cookies" if use_cookies else "backlog", "- legitimate SYN accepted:", accepted)

server = Server(True)
good = (cookie("10.0.0.5", 51000, "server", 443) + 1) % 2**32
print("valid ACK:", server.ack("10.0.0.5", 51000, good), "| guessed ACK:", server.ack("198.51.100.66", 1000, 12345))
```

```text
backlog - legitimate SYN accepted: False
cookies - legitimate SYN accepted: True
valid ACK: True | guessed ACK: False
```

Without cookies the queue is stuffed with fake SYNs and the legitimate client is dropped; with cookies it is accepted, and a randomly guessed ACK fails the check. On Linux this is controlled by `net.ipv4.tcp_syncookies` ([Linux: networking](../../../linux/modules/10-networking/overview.en.md)); implementation details are outside the model.

## Rate limiting

Rate limiting is used against overload. The **token bucket** algorithm: "tokens" accumulate in the bucket at rate `rate`, but no more than `burst`; a request takes a token, and without a token it is rejected. This allows short bursts and limits the average rate:

```python
class TokenBucket:
    """Allows `rate` requests per second on average and bursts of up to `burst`."""

    def __init__(self, rate, burst):
        self.rate, self.burst, self.tokens, self.last = rate, burst, burst, 0.0

    def allow(self, now):
        self.tokens = min(self.burst, self.tokens + (now - self.last) * self.rate)   # refill since the last call
        self.last = now
        if self.tokens >= 1:
            self.tokens -= 1
            return True
        return False


bucket = TokenBucket(rate=5, burst=10)
print("at t=0:", sum(bucket.allow(0.0) for _ in range(15)), "of 15 allowed")
print("at t=1:", sum(bucket.allow(1.0) for _ in range(15)), "of 15 allowed")
```

```text
at t=0: 10 of 15 allowed
at t=1: 5 of 15 allowed
```

At time 0 ten requests are allowed (the bucket capacity); after a second five tokens have accumulated. The limit is set on the edge proxy or balancer ([balancing](../11-load-balancing-and-cdn/overview.en.md)); the key is an IP address, a user token or an API key. Remember that behind a shared NAT many users have one address.

## Best practices

- Diagnose by layers and write down what was checked; change one thing at a time.
- Capture with precise filters and a packet count limit; keep dumps as sensitive data (they may contain content).
- Firewall rules: default deny, minimum necessary permissions, comments on rules, checking the order.
- Allow the necessary ICMP types (in particular "fragmentation needed") rather than blocking ICMP entirely.
- Enable address-spoofing protection (reverse path check) at the border.
- Limit the rate at the entrance and monitor rejections to tell an attack from a load spike.

## Common mistakes

- ❌ Blocking all ICMP "for security" → ✅ keep the control types needed for MTU and diagnosis.
- ❌ A stateless firewall, so wide port ranges have to be opened for replies → ✅ a stateful firewall.
- ❌ A long queue of half-open connections as the only defence against SYN flood → ✅ SYN cookies.
- ❌ A per-IP limit that ignores NAT → ✅ key by user or token where possible.

## Comparison with other technologies

- In clouds the firewall is set with security groups and network ACLs; the former are usually stateful, the latter stateless.

> ⚠️ Check: The exact properties of security groups and network ACLs at a particular cloud provider.

- In [Kubernetes](../../../kubernetes/overview.en.md) traffic between pods is restricted by network policies (NetworkPolicy), which are implemented by the network plugin.

## Related materials

- [Basics](basics.en.md), [expert theory](expert.en.md)
- [IP and routing](../02-ip-and-routing/overview.en.md), [congestion control](../10-congestion-control/overview.en.md), [Linux: security](../../../linux/modules/16-security/overview.en.md)

## Sources

- [RFC 4987: TCP SYN Flooding Attacks and Common Mitigations](https://www.rfc-editor.org/rfc/rfc4987)
- [RFC 791: IP](https://www.rfc-editor.org/rfc/rfc791)
- [pcap-filter(7)](https://www.tcpdump.org/manpages/pcap-filter.7.html)
- [nftables wiki](https://wiki.nftables.org/)
- [RFC 2827: Network Ingress Filtering (BCP 38)](https://www.rfc-editor.org/rfc/rfc2827)
