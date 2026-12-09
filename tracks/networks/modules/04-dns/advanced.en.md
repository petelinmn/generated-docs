---
title: "DNS: advanced theory"
lang: en
track: networks
kind: module
doc: advanced
slug: 04-dns
part: 2
tags: [networking, dns, resolver, ttl, caching, recursion, record-types]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# DNS: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## A mini DNS server on sockets

The protocol is simple enough that an authoritative server fits in a few lines. This loopback server answers A-record queries from a dictionary and returns code 3 (NXDOMAIN) for unknown names; the client builds the query by hand:

```python
import socket
import struct
import threading

ZONE = {"www.example.test": ("203.0.113.7", 300), "api.example.test": ("203.0.113.8", 60)}


def qname(msg):
    """Read the question name (queries carry no compression pointers)."""
    pos, labels = 12, []
    while msg[pos]:
        n = msg[pos]
        labels.append(msg[pos + 1:pos + 1 + n].decode())
        pos += 1 + n
    return ".".join(labels)


def serve(sock, seen):
    while True:
        data, addr = sock.recvfrom(512)
        if data == b"stop":
            return
        ident = data[:2]
        name = qname(data)
        seen.append(name)
        record = ZONE.get(name)
        question = data[12:]
        if record is None:                                   # NXDOMAIN: response code 3
            sock.sendto(ident + struct.pack("!HHHHH", 0x8183, 1, 0, 0, 0) + question, addr)
        else:
            ip, ttl = record
            sock.sendto(ident + struct.pack("!HHHHH", 0x8180, 1, 1, 0, 0) + question
                        + b"\xc0\x0c" + struct.pack("!HHIH", 1, 1, ttl, 4)
                        + bytes(int(x) for x in ip.split(".")), addr)


def query(name, addr):
    q = struct.pack("!HHHHHH", 0xABCD, 0x0100, 1, 0, 0, 0)
    q += b"".join(bytes([len(p)]) + p.encode() for p in name.split(".")) + b"\x00" + struct.pack("!HH", 1, 1)
    c = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
    c.settimeout(2)
    c.sendto(q, addr)
    resp = c.recvfrom(512)[0]
    rcode = struct.unpack("!H", resp[2:4])[0] & 0xF
    answer_count = struct.unpack("!H", resp[6:8])[0]
    ip = ".".join(str(b) for b in resp[-4:]) if answer_count else None
    return rcode, ip


sock = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
sock.bind(("127.0.0.1", 0))
seen = []
t = threading.Thread(target=serve, args=(sock, seen))
t.start()
print(query("www.example.test", sock.getsockname()))
print(query("nope.example.test", sock.getsockname()))
socket.socket(socket.AF_INET, socket.SOCK_DGRAM).sendto(b"stop", sock.getsockname())
t.join()
print(seen)
```

```text
(0, '203.0.113.7')
(3, None)
['www.example.test', 'nope.example.test']
```

Two things to notice. First, the response repeats the question and refers to the name in it with the pointer `c0 0c` ("the name at offset 12") so as not to duplicate bytes (name compression, see the [expert theory](expert.en.md)). Second, all of this is one UDP packet in each direction.

## Negative caching

A resolver caches **negative** answers as well: NXDOMAIN is remembered for the time given in the zone's SOA record (RFC 2308). So a freshly created record may be "invisible" to clients that recently asked for the nonexistent name. To avoid waiting, create records before anything starts referring to them.

## TCP and EDNS

A classic DNS response over UDP is limited to 512 bytes. If the answer is larger, the server sets the **TC** (truncated) bit and the client repeats the query over TCP. The **EDNS(0)** extension (RFC 6891) lets the client advertise a larger UDP response size; to avoid IP fragmentation it is usually capped at around 1232 bytes. TCP is also needed for zone transfers between servers and, in modern implementations, for DNS over TLS.

## TTL strategy

- A **long TTL** (hours, days) reduces load on authoritative servers and speeds up resolution, but slows down address changes.
- A **short TTL** (seconds, minutes) allows quick traffic switching but increases the number of queries.
- Before a planned migration, lower the TTL ahead of time (for at least the previous TTL), then change the record, then restore a large value.
- Some clients and applications (the JVM, browsers, custom caches) keep addresses longer than the TTL: do not count on instant switching through DNS.

## Balancing and CNAME

- Several `A` records for one name give **DNS round robin**: resolvers return the addresses in varying order. It is crude balancing: DNS does not know whether a server is alive.
- `CNAME` points a name to another name; at the zone apex (`example.com`) CNAME is not allowed, because other records (SOA, NS) must be there. Providers offer workarounds such as ALIAS or ANAME.
- A `CNAME` chain increases the number of queries; keep it short.

## Reverse lookups

To find a name from an address, a `PTR` record in a special zone is used: the address is written in reverse order and `in-addr.arpa` is appended.

```python
def reverse_name(ip):
    return ".".join(reversed(ip.split("."))) + ".in-addr.arpa"

print(reverse_name("203.0.113.7"))
```

```text
7.113.0.203.in-addr.arpa
```

Reverse records are needed, for example, by mail servers to check a sender and by logs for readable names.

## Best practices

- Change the TTL in advance, not at the moment of the switch.
- Keep at least two authoritative servers in different networks.
- Do not use DNS as the only liveness check: load balancers have health checks for that.
- Verify the result with different resolvers, not only the local cache.

## Common mistakes

- ❌ Putting a CNAME at the domain apex → ✅ use A/AAAA or the provider's ALIAS.
- ❌ Expecting everyone to see the new address immediately after a change → ✅ account for the TTL and the negative cache.
- ❌ Forgetting IPv6: an `AAAA` with a wrong address while `A` is right → ✅ watch both types.

## Comparison with other tracks

- In [Kubernetes](../../../kubernetes/overview.en.md) the cluster's internal DNS names services and pods; the search rules (`search`, `ndots`) affect the number of extra queries.
- In [Linux](../../../linux/overview.en.md) resolver settings live in `/etc/resolv.conf`, static names in `/etc/hosts`.

## Related materials

- [Basics](basics.en.md), [expert theory](expert.en.md)
- [TCP and UDP](../03-tcp-and-udp/overview.en.md)

## Sources

- [RFC 2308: Negative Caching of DNS Queries](https://www.rfc-editor.org/rfc/rfc2308)
- [RFC 6891: Extension Mechanisms for DNS (EDNS(0))](https://www.rfc-editor.org/rfc/rfc6891)
- [RFC 1035: Domain Names — Implementation and Specification](https://www.rfc-editor.org/rfc/rfc1035)
- [RFC 1912: Common DNS Operational and Configuration Errors](https://www.rfc-editor.org/rfc/rfc1912)
