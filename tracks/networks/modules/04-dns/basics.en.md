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
updated: 2026-12-24
---

# DNS: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [IP, subnets and routing](../02-ip-and-routing/overview.en.md), [TCP and UDP](../03-tcp-and-udp/overview.en.md) · **Time:** ~1.5 h

## What this module is about

[Module 02](../02-ip-and-routing/basics.en.md) and [module 03](../03-tcp-and-udp/basics.en.md) worked with IP addresses and ports, but people and configurations deal with names. DNS translates names into addresses. By the end of the module the reader can:

- describe the hierarchy of names and the roles of root, TLD and authoritative servers;
- tell a recursive resolver from an authoritative server;
- read record types and explain the role of TTL;
- plan an address change taking caching into account.

## The model: a telephone directory with several levels

**DNS** (domain name system) is a distributed database “name → data”. The analogy is a directory with no single book: the root book refers to the books of top-level domains (`test`, `com`), those to the books of specific domains, and the last one holds the records themselves. A name is read from right to left: `www.example.test.`. The client asks a **recursive resolver** (of a provider, an organisation or a public one); it walks the hierarchy, gets the answer from the **authoritative server** of the domain owner and returns the result. The resolver **caches** the answer for the **TTL** (time to live) given in the record. The record type defines the data: `A` — an IPv4 address, `AAAA` — IPv6, `CNAME` — an alias, `MX` — a mail server, `TXT` — text.

```mermaid
sequenceDiagram
  participant C as Client
  participant R as Resolver (cache)
  participant A as Authoritative server
  C->>R: shop.test?
  alt cached and TTL not expired
    R-->>C: 10.0.0.1 (from cache)
  else not in cache
    R->>A: shop.test?
    A-->>R: 10.0.0.1, TTL 60
    R-->>C: 10.0.0.1
  end
```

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

## Preparation for the scenario

Python 3.12 or newer is needed; no libraries are required. Run: `python app.py`. The classes `Authoritative` and `Resolver` are a model; real queries can be made with the commands `nslookup` and `dig`.

## A scenario: changing a server address and the TTL

The shop `shop.test` moves to a new server, and the record changes its address from `10.0.0.1` to `10.0.0.2`. A caching resolver keeps an answer for as many seconds as the record's TTL says; a client behind the cache asks for the address every second. The model works on a simulated clock (seconds), without a network. It is measured how many seconds after the change the client sees the new address and how many queries the authoritative server has to handle.

`app.py`:

```python
class Authoritative:
    """The owner's name server: records with their TTL; counts queries."""
    def __init__(self, records):
        self.records = records            # name -> (ip, ttl)
        self.queries = 0

    def ask(self, name):
        self.queries += 1
        return self.records.get(name)     # None means NXDOMAIN

class Resolver:
    """A caching recursive resolver driven by a simulated clock."""
    NEGATIVE_TTL = 30

    def __init__(self, upstream):
        self.upstream = upstream
        self.cache = {}                   # name -> (answer, expires_at)

    def resolve(self, name, now):
        hit = self.cache.get(name)
        if hit and now < hit[1]:
            return hit[0]
        answer = self.upstream.ask(name)
        ttl = answer[1] if answer else self.NEGATIVE_TTL
        self.cache[name] = (answer[0] if answer else None, now + ttl)
        return answer[0] if answer else None

def migrate(ttl, lower_at=None, lower_to=30, change_at=4000):
    """Seconds between the address change and the moment a client sees it.

    A client asks the cache every second; the owner optionally lowers the TTL
    at `lower_at` and changes the address at `change_at`.
    """
    ns = Authoritative({"shop.test.": ("10.0.0.1", ttl)})
    resolver = Resolver(ns)
    for now in range(0, 20_000):
        if now == lower_at:
            ns.records["shop.test."] = ("10.0.0.1", lower_to)
        if now == change_at:
            ip, current_ttl = ns.records["shop.test."]
            ns.records["shop.test."] = ("10.0.0.2", current_ttl)
        if resolver.resolve("shop.test.", now) == "10.0.0.2":
            return now - change_at, ns.queries

# 1. a cache absorbs repeated questions
ns = Authoritative({"shop.test.": ("10.0.0.1", 60)})
r = Resolver(ns)
answers = [r.resolve("shop.test.", t) for t in (0, 5, 10, 59)]
print("4 lookups inside the TTL ->", ns.queries, "upstream query")
r.resolve("shop.test.", 60)
print("after the TTL expires    ->", ns.queries, "upstream queries")

# 2. a name that does not exist is cached too
print("unknown name:", r.resolve("nope.test.", 100), r.resolve("nope.test.", 110), "->",
      ns.queries - 2, "extra upstream query (negative cache)")

# 3. changing an address: the cached TTL is the delay clients experience
cases = (("TTL 3600, no preparation", 3600, None),
         ("TTL 3600, lowered to 30 at t=0", 3600, 0),
         ("TTL 3600, lowered to 30 too late (t=3900)", 3600, 3900),
         ("TTL 60 all the time", 60, None))
for label, ttl, lower_at in cases:
    delay, queries = migrate(ttl, lower_at, lower_to=30)
    print(f"{label:44} new address after {delay:5} s, upstream queries: {queries}")
```

```text
4 lookups inside the TTL -> 1 upstream query
after the TTL expires    -> 2 upstream queries
unknown name: None None -> 1 extra upstream query (negative cache)
TTL 3600, no preparation                     new address after  3200 s, upstream queries: 3
TTL 3600, lowered to 30 at t=0               new address after    20 s, upstream queries: 135
TTL 3600, lowered to 30 too late (t=3900)    new address after  3200 s, upstream queries: 3
TTL 60 all the time                          new address after    20 s, upstream queries: 68
```

### Walkthrough

- Four lookups within the TTL (at 0, 5, 10 and 59 s with TTL 60) caused one query to the authoritative server: the cache answered the rest. At the 60th second the record expired and it had to be asked again (`2 upstream queries`). A cache saves queries and reduces latency, but an answer may be stale for the TTL time.
- A name that does not exist is also cached (a negative cache, 30 s here): the repeated question for `nope.test.` did not create a new query. In this way real resolvers keep the answer “no such name” (NXDOMAIN) from loading the servers.
- Without preparation at TTL 3600 the client saw the new address only 3200 s (about 53 minutes) after the change: the cache was filled before the change and held the old answer. The authoritative server got just 3 queries.
- If the TTL is lowered to 30 s in advance (at `t=0`, long before the change), the delay was 20 s, but in the same time the server handled 135 queries: the price of a short TTL is load. A TTL lowered too late (at `t=3900`, after the cache had received the record with TTL 3600) did not help: again 3200 s. The TTL must be lowered no later than the old TTL before the change, and after the move a large value is restored.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| changing a server without changing the name | an `A` record with a small TTL before the move | addresses in client configuration |
| several names for one service | a `CNAME` to the main name | duplicating addresses |
| routing the mail of a domain | an `MX` record | an A record |
| spreading load between servers | several `A` records or DNS balancing ([module 11](../11-load-balancing-and-cdn/overview.en.md)) | DNS as the only fault tolerance mechanism: the cache slows switching |
| proving ownership of a domain | a `TXT` record | a file on a server |
| diagnosing “the site does not open” | `dig`, `nslookup`, comparing resolvers | rebooting the computer |

Comparison with analogues: DNS is sped up by the cache but pays with staleness: a change of a record reaches clients within the TTL (and longer if resolvers violate the TTL). The `hosts` file and direct addresses exclude DNS but do not scale. Service names inside a cluster are served by its own DNS ([Kubernetes](../../../kubernetes/overview.en.md)). DNS is by default neither encrypted nor signed; protection is DNSSEC (signing of records) and DNS over TLS or HTTPS ([module 12](../12-troubleshooting-and-security/overview.en.md)). The next step after obtaining an address is HTTP ([module 05](../05-http/overview.en.md)).

## Try it yourself

1. Set TTL 10 instead of 60 in the first experiment. How many queries does the authoritative server get for lookups at 0, 5, 10, 59 s?
2. Lower the TTL at `t=3590` instead of `t=0`. After how many seconds does the client see the new address? And at `t=3610`?
3. How many queries per day does one resolver make for one name at TTL 30 and at TTL 3600?

<details>
<summary>Answers</summary>

1. Three: at 0 s (the cache is empty), at 10 s (the record expired, `now < expires` is false) and at 59 s. The lookup at 5 s is served from the cache.
2. At `t=3590` — after 20 s: the cache refreshes at `t=3600` and gets TTL 30. At `t=3610` — after 3200 s: the cache already took the record with TTL 3600 and holds it until 7200. The lowering must reach the cache before the change.
3. At TTL 30 about 2880 queries (86,400 / 30), at TTL 3600 about 24. A short TTL is more flexible but loads the servers and increases the share of slow answers.

</details>

## Summary

- DNS is a hierarchical distributed database of names; a name is read from right to left.
- The client asks a recursive resolver, which walks the root, TLD and authoritative servers.
- An answer is cached for the TTL, including negative ones (NXDOMAIN).
- A change of a record reaches clients no faster than the TTL: the TTL is lowered in advance.
- A short TTL is flexible but creates load; a long one saves queries but slows changes.

**Next:** what is transferred to the found address — the HTTP protocol — is in [module 05](../05-http/basics.en.md).

## Related materials

- [Module overview](overview.en.md), [advanced theory](advanced.en.md)
- [IP, subnets and routing](../02-ip-and-routing/overview.en.md), [TCP and UDP](../03-tcp-and-udp/overview.en.md)

## Sources

- [RFC 1034: Domain Names — Concepts and Facilities](https://www.rfc-editor.org/rfc/rfc1034)
- [RFC 1035: Domain Names — Implementation and Specification](https://www.rfc-editor.org/rfc/rfc1035)
- [RFC 2606: Reserved Top Level DNS Names](https://www.rfc-editor.org/rfc/rfc2606)
- [Python: socket.getaddrinfo](https://docs.python.org/3/library/socket.html#socket.getaddrinfo)
