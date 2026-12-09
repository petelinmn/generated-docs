---
title: "Exercises: DNS"
lang: en
track: networks
kind: module
doc: exercises
slug: 04-dns
part: 4
tags: [networking, dns, resolver, ttl, caching, recursion, record-types]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Exercises: DNS

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own before opening the hints. Solutions are under spoilers.

## 1. 🟢 A name for a reverse lookup

**Task:** write `reverse_name(ip)` that returns the name for a PTR query from an IPv4 address. Check it on `198.51.100.25`.

**Expected result:**

```text
25.100.51.198.in-addr.arpa
```

<details><summary>Hint</summary>

Split the address by dots, reverse the list and append the suffix `.in-addr.arpa`.

</details>

<details><summary>Solution</summary>

```python
def reverse_name(ip):
    return ".".join(reversed(ip.split("."))) + ".in-addr.arpa"


print(reverse_name("198.51.100.25"))
```

```text
25.100.51.198.in-addr.arpa
```

An address reads from general to specific left to right, while a name reads right to left, so the address is reversed.

</details>

## 2. 🟡 How many times the resolver contacts the server

**Task:** the TTL of the `api.example.test` record is 60 seconds. Clients ask for it at 0, 30, 59, 60, 61 and 150 seconds. How many times will a caching resolver contact the authoritative server? Implement a cache with a "fake" clock.

**Expected result:**

```text
3
```

<details><summary>Hint</summary>

Store the expiry time in the cache: the moment of writing plus the TTL. An entry is valid while that time is greater than the current one.

</details>

<details><summary>Solution</summary>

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


r = Resolver({"api.example.test": ("203.0.113.8", 60)})
for t in (0, 30, 59, 60, 61, 150):
    r.now = t
    r.resolve("api.example.test")
print(r.upstream_calls)
```

```text
3
```

The contacts happen at 0, 60 and 150: exactly when the entry is absent or has expired.

</details>

## 3. 🔴 Parse a response with name compression

**Task:** parse a ready-made DNS response (in hexadecimal) and print the chain: the alias and the final address with its TTL. You will have to handle compression pointers and a CNAME record.

The response:

```text
12348580000100020000000003777777076578616d706c6504746573740000010001c00c000500010000003c0002c010c010000100010000012c0004cb007107
```

**Expected result:**

```text
['www.example.test -> example.test', 'example.test = 203.0.113.7 (ttl 300)']
```

<details><summary>Hint</summary>

Read the name in a loop: if the length byte starts with two set bits it is a pointer to an offset (14 bits), otherwise a label. Remember the position after the name before the first jump. In a CNAME the record data is a compressed name too.

</details>

<details><summary>Solution</summary>

```python
import struct


def read_name(msg, pos):
    labels, end = [], None
    while True:
        n = msg[pos]
        if n == 0:
            return ".".join(labels), (end if end is not None else pos + 1)
        if n & 0xC0 == 0xC0:
            if end is None:
                end = pos + 2
            pos = ((n & 0x3F) << 8) | msg[pos + 1]
        else:
            labels.append(msg[pos + 1:pos + 1 + n].decode())
            pos += 1 + n


def final_address(msg):
    qd, an = struct.unpack("!HH", msg[4:8])
    pos = 12
    for _ in range(qd):
        pos = read_name(msg, pos)[1] + 4
    chain = []
    for _ in range(an):
        name, pos = read_name(msg, pos)
        rtype, _, ttl, rdlen = struct.unpack("!HHIH", msg[pos:pos + 10])
        pos += 10
        if rtype == 5:
            chain.append(f"{name} -> {read_name(msg, pos)[0]}")
        elif rtype == 1:
            chain.append(f"{name} = {'.'.join(map(str, msg[pos:pos + rdlen]))} (ttl {ttl})")
        pos += rdlen
    return chain


msg = bytes.fromhex("12348580000100020000000003777777076578616d706c6504746573740000010001c00c000500010000003c0002c010c010000100010000012c0004cb007107")
print(final_address(msg))
```

```text
['www.example.test -> example.test', 'example.test = 203.0.113.7 (ttl 300)']
```

Compression saves bytes: the pointer `c010` refers to `example.test` inside the already written question.

</details>
