---
title: "Exercises: HTTP/2, HTTP/3 and QUIC"
lang: en
track: networks
kind: module
doc: exercises
slug: 07-http2-http3
part: 4
tags: [networking, http2, http3, quic, hpack, multiplexing, head-of-line-blocking, udp]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Exercises: HTTP/2, HTTP/3 and QUIC

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own before opening the hints. Solutions are under spoilers.

## 1. 🟢 A PING frame

**Task:** build an HTTP/2 `PING` frame (type 6) with the eight bytes `12345678` on stream 0, and then the reply frame: the same type, the `ACK` flag (`0x1`) and the same eight bytes.

**Expected result:**

```text
0000080600000000003132333435363738
0000080601000000003132333435363738
True True 1
```

<details><summary>Hint</summary>

The header: the length in three bytes, then the type, flags and stream number in the `!BBI` format.

</details>

<details><summary>Solution</summary>

```python
import struct


def pack_frame(ftype, flags, stream_id, payload=b""):
    return len(payload).to_bytes(3, "big") + struct.pack("!BBI", ftype, flags, stream_id) + payload


PING, ACK = 6, 0x1
ping = pack_frame(PING, 0, 0, b"12345678")                 # PING carries exactly 8 opaque bytes on stream 0
reply = pack_frame(PING, ACK, 0, ping[9:])                 # the answer echoes the payload with the ACK flag
print(ping.hex())
print(reply.hex())
print(reply[9:] == b"12345678", reply[3] == PING, reply[4] & ACK)
```

```text
0000080600000000003132333435363738
0000080601000000003132333435363738
True True 1
```

Exactly one byte differs — the flags: `00` versus `01`.

</details>

## 2. 🟡 HPACK integers

**Task:** implement `encode_int(value, prefix_bits)` and `decode_int(data, prefix_bits)` following the HPACK scheme and check that encoding and decoding return the original number for a set of values. Print the lengths of the encoded numbers with a 5-bit prefix.

**Expected result:**

```text
True
[1, 1, 2, 2, 2, 3, 4]
```

<details><summary>Hint</summary>

Values smaller than `2**prefix - 1` fit in the prefix. For the rest put the maximum in the prefix and split the remainder into 7-bit groups: set the top bit in every group except the last.

</details>

<details><summary>Solution</summary>

```python
def encode_int(value, prefix_bits, flags=0):
    limit = (1 << prefix_bits) - 1
    if value < limit:
        return bytes([flags | value])
    out, value = [flags | limit], value - limit
    while value >= 128:
        out.append(value % 128 + 128)
        value //= 128
    out.append(value)
    return bytes(out)


def decode_int(data, prefix_bits):
    limit = (1 << prefix_bits) - 1
    value, shift = data[0] & limit, 0
    if value < limit:
        return value
    for byte in data[1:]:
        value += (byte & 0x7F) << shift
        shift += 7
        if not byte & 0x80:
            return value
    raise ValueError("truncated integer")


values = [0, 30, 31, 127, 128, 1337, 100000]
print(all(decode_int(encode_int(v, 5), 5) == v for v in values))
print([len(encode_int(v, 5)) for v in values])
```

```text
True
[1, 1, 2, 2, 2, 3, 4]
```

The values 0 and 30 fit in the prefix, 31 and 127 need one more byte, 1337 two, 100,000 three.

</details>

## 3. 🔴 Head-of-line blocking on a model

**Task:** six packets of three streams (A: 1 and 4, B: 2 and 5, C: 3 and 6) arrive one per millisecond; lost packets arrive one RTT later (100 ms). Write `completion(lost, in_order)` that returns each stream's completion time: with `in_order=True` a packet is handed to the application only after all earlier ones (TCP), otherwise after the earlier packets of its own stream (QUIC). Check it with losses `{2}` and `{2, 5}`.

**Expected result:**

```text
[2] TCP: {'A': 102, 'B': 102, 'C': 102} QUIC: {'A': 4, 'B': 102, 'C': 6}
[2, 5] TCP: {'A': 102, 'B': 105, 'C': 105} QUIC: {'A': 4, 'B': 105, 'C': 6}
```

<details><summary>Hint</summary>

A packet's release time is the maximum of its arrival and the arrivals of the "blocking" packets. For TCP the blockers are all with a smaller number, for QUIC only those with a smaller number in the same stream. A stream's time is the maximum over its packets.

</details>

<details><summary>Solution</summary>

```python
def completion(lost, in_order, rtt=100):
    """Six packets arrive one per ms (streams A, B, C round-robin); lost packets arrive rtt later."""
    stream_of = {1: "A", 2: "B", 3: "C", 4: "A", 5: "B", 6: "C"}
    arrival = {n: n + rtt if n in lost else n for n in stream_of}
    done = {}
    for n, stream in stream_of.items():
        earlier = [m for m in stream_of if m < n and (in_order or stream_of[m] == stream)]
        done[stream] = max(done.get(stream, 0), arrival[n], *(arrival[m] for m in earlier))
    return done


for lost in ({2}, {2, 5}):
    print(sorted(lost), "TCP:", completion(lost, True), "QUIC:", completion(lost, False))
```

```text
[2] TCP: {'A': 102, 'B': 102, 'C': 102} QUIC: {'A': 4, 'B': 102, 'C': 6}
[2, 5] TCP: {'A': 102, 'B': 105, 'C': 105} QUIC: {'A': 4, 'B': 105, 'C': 6}
```

In TCP the loss of packet 2 delays all three streams, in QUIC only stream B, to which it belongs.

</details>
