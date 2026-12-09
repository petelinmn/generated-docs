---
title: "Quiz: DNS"
lang: en
track: networks
kind: module
doc: quiz
slug: 04-dns
part: 4
tags: [networking, dns, resolver, ttl, caching, recursion, record-types]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Quiz: DNS

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 In what order is the name `www.example.test.` read during resolution?

- A) left to right: `www`, then `example`, then `test`
- B) right to left: root, `test`, `example`, `www`
- C) in arbitrary order
- D) only the last label

<details><summary>Answer</summary>

**B.** The hierarchy goes from the root down: root servers know the TLDs, TLD servers know the domain, the owner's authoritative servers store the records.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Which record is needed for a name to point to an IPv6 address?

- A) `A`
- B) `AAAA`
- C) `MX`
- D) `CNAME`

<details><summary>Answer</summary>

**B.** `A` holds IPv4, `MX` a mail server, `CNAME` an alias to another name.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the code print?

```python
import socket

try:
    socket.getaddrinfo("name.invalid", 80)
except socket.gaierror as e:
    print(type(e).__name__)
```

<details><summary>Answer</summary>

```text
gaierror
```

The top-level domain `.invalid` is reserved and never exists; a name resolution error in Python is `socket.gaierror`.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does TTL mean in a DNS record?

- A) the number of packet hops
- B) how many seconds the answer may be kept in the cache
- C) the server's response delay
- D) the priority of the record

<details><summary>Answer</summary>

**B.** When the TTL expires the cache must request the record again. (The number of packet hops is the TTL in the IP header, a different thing.)
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does the mini server from the advanced theory return for a name that is not in the zone?

- A) code 0 and the address `0.0.0.0`
- B) code 3 (NXDOMAIN) and an empty answer
- C) code 2 (SERVFAIL)
- D) nothing, the server stays silent

<details><summary>Answer</summary>

**B.** The server sets response code 3 and a zero record count in the answer section.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does the code print?

```python
def reverse_name(ip):
    return ".".join(reversed(ip.split("."))) + ".in-addr.arpa"

print(reverse_name("203.0.113.7"))
```

<details><summary>Answer</summary>

```text
7.113.0.203.in-addr.arpa
```

For a PTR query the address is written in reverse order: from host to network, like the name hierarchy.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Choose the correct statements

- [ ] A) An NXDOMAIN answer is cached too
- [ ] B) A CNAME can be placed at the zone apex together with SOA and NS
- [ ] C) If a UDP response does not fit, the server sets the TC bit and the client repeats the query over TCP
- [ ] D) Before a planned address change the TTL should be lowered in advance

<details><summary>Answer</summary>

**A, C, D.** B is wrong: a name with a CNAME cannot have other records, while the zone apex must have SOA and NS.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is DNS round robin?

- A) encryption of answers
- B) several A records for one name whose order varies
- C) a caching algorithm
- D) a zone signing method

<details><summary>Answer</summary>

**B.** It is crude balancing: DNS does not know whether a server is alive and does not account for load.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What does the code print (given `class Resolver` from the basics)?

```python
class Resolver:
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

<details><summary>Answer</summary>

```text
3
```

The query at second 0 goes to the server; 30 and 59 come from the cache; at 60 the TTL has expired, a second query; 61 comes from the cache; at 150 again. Three in total.
→ [Basics](basics.en.md)

</details>

## 10. 🔴 Find the error in the reasoning

"A DNS response came back with code 0 and an empty answer section. So this domain does not exist."

<details><summary>Answer</summary>

Code 0 (NOERROR) with an empty answer is NODATA: the name exists but has no record of the requested type (for example `AAAA`). A nonexistent name gives code 3 (NXDOMAIN).
→ [Expert](expert.en.md)

</details>

## 11. 🔴 Open question

After moving a site to a new server, some users still land on the old one a day later. Which causes will you check?

<details><summary>Key points of the answer</summary>

- The real TTL of the records (and of the CNAME chain): was it lowered in advance?
- Resolver and application caches that hold an address longer than the TTL; long-lived connections.
- `AAAA` records left on the old address; several authoritative servers with different content (zone not synchronized).
- Checking with different resolvers and directly at the authoritative servers.

</details>
