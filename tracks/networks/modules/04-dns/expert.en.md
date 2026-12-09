---
title: "DNS: expert theory"
lang: en
track: networks
kind: module
doc: expert
slug: 04-dns
part: 3
tags: [networking, dns, resolver, ttl, caching, recursion, record-types]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# DNS: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

An application calls `getaddrinfo`; the system resolver checks `hosts` and the local cache, then sends the query to the configured recursive resolver (often with recursion requested by the RD flag). The recursive resolver looks in its cache; if the answer is not there, it goes to a root server, gets a **referral** to the TLD servers, then to the zone's authoritative servers. Referrals are accompanied by **glue records** — addresses of name servers inside the zone itself, so as to avoid a vicious circle ("learn the address of `ns.example.test` by asking `ns.example.test`"). The answer returns to the client and is stored in the cache for the TTL.

```mermaid
sequenceDiagram
    participant C as Client
    participant R as Recursive resolver
    participant Root as Root
    participant TLD as TLD
    participant A as Authoritative
    C->>R: www.example.test A?
    R->>Root: www.example.test A?
    Root-->>R: referral to TLD
    R->>TLD: www.example.test A?
    TLD-->>R: referral to authoritative
    R->>A: www.example.test A?
    A-->>R: 203.0.113.7, TTL 300
    R-->>C: 203.0.113.7
```

## Reference

### Message header (12 bytes)

| Field | Size | Note |
|---|---|---|
| Identifier | 2 bytes | matches a response to its query |
| Flags | 2 bytes | QR (response), Opcode (4 bits), AA, TC, RD, RA, Z, RCODE (4 bits) |
| QDCOUNT, ANCOUNT, NSCOUNT, ARCOUNT | 2 bytes each | number of records in the sections |

The AA bit (0x0400) means the answer is authoritative, TC (0x0200) the answer is truncated, RD (0x0100) recursion is desired, RA (0x0080) recursion is available.

### Response codes (RCODE)

| Code | Name | Meaning |
|---|---|---|
| 0 | NOERROR | success (the answer may still be empty) |
| 1 | FORMERR | malformed query |
| 2 | SERVFAIL | the server could not process the query |
| 3 | NXDOMAIN | the name does not exist |
| 4 | NOTIMP | not implemented |
| 5 | REFUSED | the server refused to answer |

### Record types

| Type | Number | Purpose |
|---|---|---|
| A | 1 | IPv4 address |
| NS | 2 | name server of the zone |
| CNAME | 5 | alias |
| SOA | 6 | zone parameters (serial number, intervals, negative TTL) |
| PTR | 12 | name from an address |
| MX | 15 | mail exchanger with a priority |
| TXT | 16 | text |
| AAAA | 28 | IPv6 address |
| SRV | 33 | service: host, port, priority, weight |
| CAA | 257 | which certificate authorities may issue certificates |

### Limits

| What | Limit |
|---|---|
| Label | up to 63 bytes |
| Full name | up to 255 bytes in wire format (253 characters as text) |
| UDP response without EDNS | 512 bytes |
| TXT string | up to 255 bytes (longer — several strings) |

Case in names does not matter: `EXAMPLE.test` and `example.test` are the same name.

## Name compression

To avoid repeating a name, a **pointer** is put in its place: two bytes whose top two bits are `11` and whose remaining 14 bits are an offset from the start of the message. That is why a label length cannot exceed 63: the top two bits of the length byte are reserved for flags. Parsing a response with compression and a CNAME record:

```python
import struct

def encode_name(name):
    out = b""
    for label in name.rstrip(".").split("."):
        out += bytes([len(label)]) + label.encode()
    return out + b"\x00"

def decode_name(msg, pos):
    labels, jumped, end = [], False, None
    while True:
        n = msg[pos]
        if n == 0:
            pos += 1
            break
        if n & 0xC0 == 0xC0:                       # compression pointer: 14-bit offset
            ptr = ((n & 0x3F) << 8) | msg[pos + 1]
            if not jumped:
                end = pos + 2
            pos, jumped = ptr, True
            continue
        labels.append(msg[pos + 1:pos + 1 + n].decode())
        pos += 1 + n
    return ".".join(labels), (end if jumped else pos)

def parse_response(msg):
    ident, flags, qd, an, ns, ar = struct.unpack("!HHHHHH", msg[:12])
    pos = 12
    for _ in range(qd):
        _, pos = decode_name(msg, pos)
        pos += 4                                   # skip QTYPE and QCLASS
    answers = []
    for _ in range(an):
        name, pos = decode_name(msg, pos)
        rtype, rclass, ttl, rdlen = struct.unpack("!HHIH", msg[pos:pos + 10])
        pos += 10
        if rtype == 1:
            value = ".".join(str(b) for b in msg[pos:pos + rdlen])
        elif rtype == 5:
            value = decode_name(msg, pos)[0]       # the target name may use compression too
        else:
            value = msg[pos:pos + rdlen].hex()
        pos += rdlen
        answers.append((name, rtype, ttl, value))
    return {"rcode": flags & 0xF, "aa": bool(flags & 0x0400), "ra": bool(flags & 0x0080), "answers": answers}

question = encode_name("www.example.test") + struct.pack("!HH", 1, 1)
resp = struct.pack("!HHHHHH", 0x1234, 0x8580, 1, 2, 0, 0) + question
resp += b"\xc0\x0c" + struct.pack("!HHIH", 5, 1, 60, 2) + b"\xc0\x10"      # www CNAME example.test (pointer to offset 16)
resp += b"\xc0\x10" + struct.pack("!HHIH", 1, 1, 300, 4) + bytes([203, 0, 113, 7])
print(parse_response(resp))
```

```text
{'rcode': 0, 'aa': True, 'ra': True, 'answers': [('www.example.test', 5, 60, 'example.test'), ('example.test', 1, 300, '203.0.113.7')]}
```

The first pointer `c00c` leads to offset 12 (the question name `www.example.test`), the second `c010` to offset 16, where `example.test` begins inside the same name. The response contains a chain: `www` is an alias of `example.test`, which has an A record.

### Label sizes in bits

```python
print(format(63, "08b"), format(64, "08b"), format(0xC0 | 12, "08b"))
```

```text
00111111 01000000 11001100
```

63 is the largest label length: 64 already has the `01` bits set, which are reserved. A pointer byte starts with `11`.

## Security

- **DNSSEC** signs records so that a resolver can verify the answer is genuine and unmodified (`RRSIG`, `DNSKEY`, `DS` records, a chain of trust from the root). It protects integrity but does not encrypt queries.
- **DNS over TLS** (DoT, port 853) and **DNS over HTTPS** (DoH) encrypt the channel between client and resolver, hiding queries from outside observers on the path.
- Attacks: cache poisoning, DDoS amplification through open resolvers, data tunneling over DNS. Random identifiers and source ports, DNSSEC and recursion restrictions reduce the risk.

## Gotchas

### `NOERROR` but no answer

A response with code 0 and an empty answer section means "the name exists but there is no record of this type" (NODATA). This is not the same as NXDOMAIN. A client that asked only for `AAAA` may get NODATA even though the name has an `A`.

### CNAME and other records

A name with a `CNAME` cannot have other records. That is why CNAME is not placed on a bare domain (apex): SOA and NS are already there.

### TTL differs along the chain

In a CNAME → A chain each record has its own TTL; the cache stores each separately. The effective refresh time is determined by the largest of the values involved if resolvers cache independently.

### `ndots` and extra queries

A resolver with a `search` setting tries suffixes for names with few dots: a query for `api` turns into several attempts (`api.svc.cluster.local`, `api.cluster.local` and so on) before the real query. In Kubernetes this produces noticeable extra traffic.

## Trade-offs and alternatives

- **A provider's recursion vs your own resolver**: your own gives control and privacy but requires operating it.
- **DNS vs service discovery** (Consul, the Kubernetes API): DNS is universal and cacheable but updates more slowly and knows nothing about node health.
- **DNS balancing vs a load balancer**: DNS is simpler but does not check liveness and depends on the TTL.
- **DoH vs DoT**: DoH is indistinguishable from ordinary HTTPS traffic, DoT is easier to filter and manage.

## Interview questions

**1. What happens at the DNS level when you type a site name into a browser?**

<details><summary>Answer</summary>

The application calls the system resolver; it checks `hosts` and the cache, then asks the recursive resolver. If there is no cache, that resolver goes to the root, the TLD and the authoritative server, and returns the address, caching it for the TTL.

</details>

**2. How does a recursive resolver differ from an authoritative server?**

<details><summary>Answer</summary>

An authoritative server stores the records of its zone and is responsible for it. A recursive one looks up answers for clients by walking the hierarchy, and caches them.

</details>

**3. What is the TTL for and how is it chosen?**

<details><summary>Answer</summary>

The time an answer is kept in the cache. A large one reduces load but slows down record changes; before a migration it is lowered in advance.

</details>

**4. How does NXDOMAIN differ from NODATA?**

<details><summary>Answer</summary>

NXDOMAIN (RCODE 3) — the name does not exist at all. NODATA — RCODE 0 with an empty answer: the name exists but there is no record of the requested type.

</details>

**5. Why can't you put a CNAME at the domain apex?**

<details><summary>Answer</summary>

A name with a CNAME cannot have other records, while the zone apex must have SOA and NS.

</details>

**6. What is a glue record?**

<details><summary>Answer</summary>

The address of a name server located inside the zone it serves; it is stored in the parent zone to avoid a circular dependency.

</details>

**7. Why is a DNS response sometimes sent over TCP?**

<details><summary>Answer</summary>

If the answer does not fit in UDP (the TC bit), and also for zone transfers and in DNS over TLS.

</details>

**8. (Tricky) A record was changed, more than the TTL has passed, yet some users still see the old address. Why?**

<details><summary>Answer</summary>

Application and system caches keep an address longer than the TTL (the JVM, browsers, open connections), and negative or intermediate resolver caches live by their own rules. Check with different resolvers and restart long-lived clients.

</details>

**9. (Tricky) What happens to a query for `api` if `search` has three suffixes and `ndots` is 5?**

<details><summary>Answer</summary>

The name has fewer than five dots, so the suffixes from `search` are tried first (one query for each, AAAA included) and only then the name itself is queried — extra traffic and latency.

</details>

**10. What does DNSSEC give and what does it not?**

<details><summary>Answer</summary>

Record signatures: authenticity and integrity of the answer. It does not encrypt queries or hide them from observers.

</details>

**11. How does name compression work in a DNS message?**

<details><summary>Answer</summary>

Instead of a repeated name a 2-byte pointer is placed (top bits `11`, then a 14-bit offset from the start of the message).

</details>

**12. How do you find a name from an IP address?**

<details><summary>Answer</summary>

By a PTR query for the name made from the address in reverse order with the suffix `in-addr.arpa` (`ip6.arpa` for IPv6).

</details>

## Cheat sheet

- A name is read right to left: root → TLD → the owner's zone.
- RCODE: 0 success, 2 SERVFAIL, 3 NXDOMAIN, 5 REFUSED.
- TTL sets the lifetime in the cache; the negative one comes from the SOA.
- UDP 512 bytes, beyond that TC → TCP or EDNS.
- Do not put a CNAME at the zone apex.

## Related materials

- [Basics](basics.en.md), [advanced theory](advanced.en.md), [quiz](quiz.en.md)
- [TCP and UDP](../03-tcp-and-udp/overview.en.md), [IP and routing](../02-ip-and-routing/overview.en.md)
- [Cryptography](../../../cryptography/overview.en.md): signatures and chains of trust on which DNSSEC is built

## Sources

- [RFC 1035: Domain Names — Implementation and Specification](https://www.rfc-editor.org/rfc/rfc1035)
- [RFC 4034: Resource Records for the DNS Security Extensions](https://www.rfc-editor.org/rfc/rfc4034)
- [RFC 7858: DNS over TLS](https://www.rfc-editor.org/rfc/rfc7858)
- [RFC 8484: DNS Queries over HTTPS (DoH)](https://www.rfc-editor.org/rfc/rfc8484)
- [RFC 2181: Clarifications to the DNS Specification](https://www.rfc-editor.org/rfc/rfc2181)
