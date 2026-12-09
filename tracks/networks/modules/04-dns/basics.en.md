---
title: "DNS: basics"
lang: en
track: networks
kind: module
doc: basics
slug: 04-dns
part: 1
tags: [networking, dns, resolver, ttl, caching, recursion, record-types]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# DNS: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [IP, subnets and routing](../02-ip-and-routing/overview.en.md), [TCP and UDP](../03-tcp-and-udp/overview.en.md) · **Time:** ~1.5 h

## Why it matters

People remember names, networks work with addresses. DNS links them and lets you change a server's address without changing its name. When a site "does not open" because of a wrong address, DNS is often to blame.

## The name hierarchy

A name consists of labels separated by dots and is read right to left: `www.example.test.` The trailing dot is the root. Next comes the top-level domain (`test`), the second-level domain (`example`) and the host (`www`). Each level has its own servers:

- **root servers** know who is responsible for top-level domains;
- **TLD servers** know who is responsible for a particular domain;
- **authoritative servers** of the domain owner store the records themselves.

A client almost never walks the hierarchy itself. It asks a **recursive resolver** (at the provider, in the organization or a public one), which visits the servers and returns the result.

## How a name is resolved

A simplified model of the hierarchy: each server either answers or refers the resolver to a lower one:

```python
# Toy DNS hierarchy: each server either answers or refers the resolver to a lower level.
SERVERS = {
    "root":        {"test.": ("referral", "tld-test")},
    "tld-test":    {"example.test.": ("referral", "ns-example")},
    "ns-example":  {"www.example.test.": ("answer", "203.0.113.7"),
                    "mail.example.test.": ("answer", "203.0.113.9")},
}

def iterative_resolve(name, start="root"):
    name = name if name.endswith(".") else name + "."
    server, trace = start, []
    while True:
        table = SERVERS[server]
        if name in table:
            kind, value = table[name]
        else:
            match = [z for z in table if name.endswith("." + z) or name == z]
            if not match:
                trace.append(f"{server}: NXDOMAIN")
                return None, trace
            kind, value = table[max(match, key=len)]
        if kind == "answer":
            trace.append(f"{server}: {value}")
            return value, trace
        trace.append(f"{server}: refer to {value}")
        server = value

ip, trace = iterative_resolve("www.example.test")
print(ip)
for step in trace:
    print(step)
print(iterative_resolve("ghost.example.test")[1][-1])
```

```text
203.0.113.7
root: refer to tld-test
tld-test: refer to ns-example
ns-example: 203.0.113.7
ns-example: NXDOMAIN
```

The address `203.0.113.7` is taken from the documentation range. A name absent from the zone yields an **NXDOMAIN** ("no such name") answer.

## Record types

| Type | What it holds |
|---|---|
| `A` | an IPv4 address |
| `AAAA` | an IPv6 address |
| `CNAME` | an alias: the name points to another name |
| `MX` | the mail server of the domain |
| `NS` | the servers responsible for the zone |
| `TXT` | arbitrary text (ownership checks, SPF) |
| `PTR` | reverse lookup: a name from an address |

## The system resolver

Programs usually do not build DNS queries themselves but call `getaddrinfo`, which takes into account the `hosts` file, the resolver settings and the system cache:

```python
import socket

print(socket.getaddrinfo("localhost", 80, socket.AF_INET, socket.SOCK_STREAM)[0][4])
print(socket.gethostbyname("localhost"))
try:
    socket.getaddrinfo("name.invalid", 80)
except socket.gaierror as e:
    print(type(e).__name__)
```

```text
('127.0.0.1', 80)
127.0.0.1
gaierror
```

The `.invalid` domain is reserved and never exists, so the error is guaranteed. A name resolution error in Python is `socket.gaierror`.

## The DNS message

A query and a response share one format: a 12-byte header followed by the question, answer, authority and additional sections. A name is encoded as labels: each is preceded by its length, and a zero byte ends the name.

```python
import struct

def encode_name(name):
    out = b""
    for label in name.rstrip(".").split("."):
        out += bytes([len(label)]) + label.encode()
    return out + b"\x00"

def build_query(name, qtype=1, ident=0x1234):
    header = struct.pack("!HHHHHH", ident, 0x0100, 1, 0, 0, 0)     # RD (recursion desired) flag set
    return header + encode_name(name) + struct.pack("!HH", qtype, 1)

q = build_query("example.test")
print(len(q), q.hex())
```

```text
30 123401000001000000000000076578616d706c6504746573740000010001
```

The header: identifier `1234`, flags `0100` (the "recursion desired" bit), one question and zero records in the other sections. Then comes the name `7example4test0`, type `0001` (A) and class `0001` (IN, the internet).

## Cache and TTL

Every record has a **TTL** (time to live) — how many seconds the answer may be kept. While the TTL has not expired, the resolver answers from its cache without contacting authoritative servers:

```python
class Resolver:
    """Caching resolver with a fake clock: answers are reused until their TTL expires."""
    def __init__(self, upstream):
        self.upstream, self.cache, self.now, self.upstream_calls = upstream, {}, 0, 0

    def resolve(self, name):
        hit = self.cache.get(name)
        if hit and hit[1] > self.now:
            return hit[0]
        ip, ttl = self.upstream[name]
        self.upstream_calls += 1
        self.cache[name] = (ip, self.now + ttl)
        return ip

r = Resolver({"www.example.test": ("203.0.113.7", 300)})
for t in (0, 100, 299, 300, 301):
    r.now = t
    r.resolve("www.example.test")
    print(t, r.upstream_calls)
```

```text
0 1
100 1
299 1
300 2
301 2
```

From second 0 to 299 the resolver contacted the authoritative server once; at second 300 the TTL expired and the query went out again. That is why after an address change some clients see the old one for up to TTL seconds.

## Beginner mistakes

- ❌ Changing a record and expecting an instant effect → ✅ account for the TTL: lower it beforehand, then change.
- ❌ Confusing "the name does not exist" (NXDOMAIN) with "the server did not answer" → ✅ these are different situations with different causes.
- ❌ Thinking `ping` and DNS are the same thing → ✅ `ping` uses DNS only to obtain an address.

## Related materials

- [Module overview](overview.en.md), [advanced theory](advanced.en.md)
- [IP, subnets and routing](../02-ip-and-routing/overview.en.md), [TCP and UDP](../03-tcp-and-udp/overview.en.md)

## Sources

- [RFC 1034: Domain Names — Concepts and Facilities](https://www.rfc-editor.org/rfc/rfc1034)
- [RFC 1035: Domain Names — Implementation and Specification](https://www.rfc-editor.org/rfc/rfc1035)
- [RFC 2606: Reserved Top Level DNS Names](https://www.rfc-editor.org/rfc/rfc2606)
- [Python: socket.getaddrinfo](https://docs.python.org/3/library/socket.html#socket.getaddrinfo)
