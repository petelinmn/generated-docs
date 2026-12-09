---
title: "Troubleshooting and network security: exercises"
lang: en
track: networks
kind: module
doc: exercises
slug: 12-troubleshooting-and-security
part: 4
tags: [networking, troubleshooting, icmp, ping, traceroute, tcpdump, firewall, vpn, syn-flood, mtu, rate-limiting]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Troubleshooting and network security: exercises

🌐 [Русский](exercises.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basic](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Exercise 1 (🟢). Parsing an ICMP message

Write `parse_icmp(packet)`, which returns the type, code, identifier, number, data and a flag for a correct checksum. Test it on a valid packet and on a packet with a corrupted last byte.

<details>
<summary>Hint</summary>

The header is 8 bytes in the `!BBHHH` format (type, code, checksum, identifier, number). A valid packet gives checksum zero. The `checksum` and `echo_request` functions are from the [basics](basics.en.md).
</details>

<details>
<summary>Solution</summary>

Helper code:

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
import struct


def parse_icmp(packet):
    """Return the fields of an ICMP message and whether its checksum is valid."""
    kind, code, _, ident, seq = struct.unpack("!BBHHH", packet[:8])
    return {"type": kind, "code": code, "id": ident, "seq": seq,
            "payload": packet[8:], "valid": checksum(packet) == 0}


good = echo_request(7, 3, b"hello")
bad = good[:-1] + b"X"
print(parse_icmp(good))
print(parse_icmp(bad)["valid"])
```

```text
{'type': 8, 'code': 0, 'id': 7, 'seq': 3, 'payload': b'hello', 'valid': True}
False
```
</details>

## Exercise 2 (🟡). Path MTU discovery

Implement a search for the largest packet size that passes through a path using binary search: the function `probe(size)` returns whether a packet with the DF bit got through. Return the value found and the number of probes.

<details>
<summary>Hint</summary>

Keep the bounds `low` (passes) and `high` (upper limit). Take the midpoint rounded up and move the appropriate bound.
</details>

<details>
<summary>Solution</summary>

```python
PATH_MTU = 1400


def probe(size):
    """A packet with the DF bit set gets through only if it fits the path MTU."""
    return size <= PATH_MTU


def discover(low=68, high=1500):
    """Binary search for the largest packet size that passes; counts the probes it used."""
    probes = 0
    while low < high:
        mid = (low + high + 1) // 2           # round up so the loop always makes progress
        probes += 1
        if probe(mid):
            low = mid
        else:
            high = mid - 1
    return low, probes


print(discover())
```

```text
(1400, 11)
```

The path with MTU 1400 was found in 11 probes instead of trying every size: binary search takes about `log2(1432)` steps.
</details>

## Exercise 3 (🔴). Timeout in the connection table

Extend the stateful firewall: a connection record must expire after `ttl` seconds without traffic, and every packet let through extends it. Test three lookups at times 10, 35 and 100 after an outgoing packet at time 0 with `ttl=30`.

<details>
<summary>Hint</summary>

Store the time of the last packet for each flow. On a check compare `now - last_seen` with `ttl`; a successful check updates the time.
</details>

<details>
<summary>Solution</summary>

```python
class StatefulFirewall:
    """A connection-tracking table whose entries expire after `ttl` seconds without traffic."""

    def __init__(self, ttl):
        self.ttl, self.table = ttl, {}

    def outgoing(self, flow, now):
        self.table[flow] = now                # refresh the entry on every outgoing packet

    def incoming(self, flow, now):
        seen = self.table.get(flow)
        if seen is None or now - seen > self.ttl:
            self.table.pop(flow, None)        # expired entries are removed lazily
            return False
        self.table[flow] = now
        return True


fw = StatefulFirewall(ttl=30)
flow = ("203.0.113.10", 443, "10.0.0.5", 51000)
fw.outgoing(flow, now=0)
print(fw.incoming(flow, now=10), fw.incoming(flow, now=35), fw.incoming(flow, now=100))
```

```text
True True False
```

At time 10 the record is fresh and is extended to 10; at 35, 25 seconds have passed — still alive; at 100, 65 seconds have passed — the record has expired. Too short a `ttl` breaks idle connections, too long bloats the table.
</details>

## Related materials

- [Basics](basics.en.md), [advanced theory](advanced.en.md), [expert theory](expert.en.md), [quiz](quiz.en.md)
