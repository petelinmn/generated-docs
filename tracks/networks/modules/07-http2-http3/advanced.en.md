---
title: "HTTP/2, HTTP/3 and QUIC: advanced theory"
lang: en
track: networks
kind: module
doc: advanced
slug: 07-http2-http3
part: 2
tags: [networking, http2, http3, quic, hpack, multiplexing, head-of-line-blocking, udp]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# HTTP/2, HTTP/3 and QUIC: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Integers in HPACK

HPACK writes numbers compactly: small values fit in the "prefix" of the first byte, and larger ones continue in 7-bit groups (the top bit of a group means "more follows"). An example from RFC 7541: the number 10 in a 5-bit prefix takes one byte, and 1337 takes three.

```python
def encode_int(value, prefix_bits, first_byte_flags=0):
    """HPACK integer (RFC 7541, section 5.1): the prefix holds small values, larger ones continue in 7-bit groups."""
    limit = (1 << prefix_bits) - 1
    if value < limit:
        return bytes([first_byte_flags | value])
    out = [first_byte_flags | limit]
    value -= limit
    while value >= 128:
        out.append(value % 128 + 128)
        value //= 128
    out.append(value)
    return bytes(out)


def decode_int(data, prefix_bits, pos=0):
    limit = (1 << prefix_bits) - 1
    value = data[pos] & limit
    pos += 1
    if value < limit:
        return value, pos
    shift = 0
    while True:
        byte = data[pos]
        pos += 1
        value += (byte & 0x7F) << shift
        shift += 7
        if not byte & 0x80:
            return value, pos


print(encode_int(10, 5).hex(), encode_int(1337, 5).hex())      # the examples from the RFC
print(decode_int(bytes.fromhex("1f9a0a"), 5))
```

```text
0a 1f9a0a
(1337, 3)
```

The same scheme is used for table indexes and string lengths.

## Flow control

HTTP/2 has its own flow control on top of TCP: each receiver says how many bytes of `DATA` it is ready to accept, with `WINDOW_UPDATE` frames — separately for each stream and for the whole connection. The initial window is 65,535 bytes. This protects the receiver from being overloaded by one stream, but a small window on a fast network with high latency limits speed just as a TCP window does (see [TCP and UDP](../03-tcp-and-udp/overview.en.md)). The sender is also limited by the number of concurrent streams (`SETTINGS_MAX_CONCURRENT_STREAMS`).

## Head-of-line blocking

HTTP/2 removed head-of-line blocking at the HTTP level, but it remained at the TCP level: bytes are delivered to the application strictly in order, so the loss of one segment holds all streams until retransmission. A model: six packets of three streams go one per millisecond, packet 3 is lost and arrives 100 ms later (the RTT):

```python
RTT = 100          # ms; a lost packet is retransmitted one RTT later
LOST = {3}         # packet number 3 is lost once


def deliveries(per_stream_order):
    """Packets 1..6 arrive one per ms, round-robin over streams A, B, C (A: 1,4  B: 2,5  C: 3,6).

    A transport that delivers strictly in order (TCP) releases a packet only after all earlier ones;
    one with independent streams (QUIC) releases it as soon as the earlier packets *of its own stream* are there.
    """
    stream_of = {1: "A", 2: "B", 3: "C", 4: "A", 5: "B", 6: "C"}
    arrival = {n: (n + RTT if n in LOST else n) for n in stream_of}   # the lost packet is resent and arrives late
    result = {}
    for n in stream_of:
        if per_stream_order:
            blockers = [m for m in stream_of if m < n and stream_of[m] == stream_of[n]]
        else:
            blockers = [m for m in stream_of if m < n]
        result[n] = max([arrival[n]] + [arrival[m] for m in blockers])
    done = {}
    for n, t in result.items():
        done[stream_of[n]] = max(done.get(stream_of[n], 0), t)
    return done


print("TCP (one ordered byte stream):", deliveries(per_stream_order=False))
print("QUIC (independent streams):   ", deliveries(per_stream_order=True))
```

```text
TCP (one ordered byte stream): {'A': 103, 'B': 103, 'C': 103}
QUIC (independent streams):    {'A': 4, 'B': 5, 'C': 103}
```

For TCP all three streams finish only after the retransmission (103). In QUIC streams A and B do not depend on the lost packet of stream C and finish right away. The higher the loss (mobile networks, Wi-Fi), the more noticeable the difference; on a stable wired network the gain is small.

## QUIC: packets and streams

QUIC sends packets in UDP datagrams; inside a packet lie **frames** (STREAM, ACK, CRYPTO and others). A packet with a long header (during the handshake) has a type, a version and connection identifiers. Numbers in QUIC are encoded as **variable-length integers**: the two top bits of the first byte set the length of 1, 2, 4 or 8 bytes.

```python
def encode_varint(value):
    """QUIC variable-length integer (RFC 9000, section 16): the two top bits give the length 1, 2, 4 or 8."""
    for prefix, size in ((0b00, 1), (0b01, 2), (0b10, 4), (0b11, 8)):
        if value < (1 << (8 * size - 2)):
            return ((prefix << (8 * size - 2)) | value).to_bytes(size, "big")
    raise ValueError("value does not fit in 62 bits")


def decode_varint(data):
    size = 1 << (data[0] >> 6)
    return int.from_bytes(data[:size], "big") & ((1 << (8 * size - 2)) - 1), size


for number in (37, 15293, 494878333):                      # the examples from the RFC
    encoded = encode_varint(number)
    print(number, encoded.hex(), decode_varint(encoded))
```

```text
37 25 (37, 1)
15293 7bbd (15293, 2)
494878333 9d7f3e7d (494878333, 4)
```

The long header of an `Initial` packet (in the example, before header protection, which in a real transmission hides the low bits of the first byte and the packet number):

```python
import struct

PACKET_TYPES = {0: "Initial", 1: "0-RTT", 2: "Handshake", 3: "Retry"}


def build_long_header(packet_type, version, dcid, scid):
    first = 0b1100_0000 | (packet_type << 4)                # long header form + fixed bit + type
    return (bytes([first]) + struct.pack("!I", version)
            + bytes([len(dcid)]) + dcid + bytes([len(scid)]) + scid)


def parse_long_header(data):
    first, version = data[0], struct.unpack("!I", data[1:5])[0]
    dcid_len = data[5]
    dcid = data[6:6 + dcid_len]
    scid_len = data[6 + dcid_len]
    scid = data[7 + dcid_len:7 + dcid_len + scid_len]
    return {"long_header": bool(first & 0x80), "type": PACKET_TYPES[(first >> 4) & 0b11],
            "version": version, "dcid": dcid.hex(), "scid": scid.hex()}


packet = build_long_header(0, 1, bytes.fromhex("8394c8f03e515708"), bytes.fromhex("aabb"))
print(packet.hex())
print(parse_long_header(packet))
```

```text
c000000001088394c8f03e51570802aabb
{'long_header': True, 'type': 'Initial', 'version': 1, 'dcid': '8394c8f03e515708', 'scid': 'aabb'}
```

The Connection ID lets the server and a load balancer identify the connection independently of the client's address.

## Connection migration

In TCP a connection is defined by the four-tuple of addresses and ports: when the network changes (Wi-Fi → mobile) it breaks. QUIC identifies a connection by the Connection ID, so after an address change the client continues the same connection (after validating the new path). For the user it means a download is not interrupted on leaving Wi-Fi coverage.

## Deploying HTTP/3

- The server announces HTTP/3 with the `Alt-Svc` header in HTTP/2 responses; the client tries QUIC on UDP 443 and on failure returns to TCP.
- Load balancers and firewalls must pass UDP 443 and take the Connection ID into account when distributing packets.
- Because the whole transport is encrypted, classic diagnostic tools see less: decryption requires the client's keys.

## Best practices

- Enable HTTP/2 everywhere there is HTTPS; add HTTP/3 as a supplement with a TCP fallback.
- Do not bundle resources or multiply domains "for parallelism": with HTTP/2 caching and size matter more.
- Watch window and stream-count settings on proxies and in clients.
- Measure on real networks (loss, mobile clients): the gain of HTTP/3 depends on them.

## Common mistakes

- ❌ Expecting HTTP/2 to solve packet loss → ✅ loss hits all streams as long as the transport is TCP.
- ❌ Closing UDP 443 and not noticing that HTTP/3 does not work → ✅ monitor the share of requests by protocol version.
- ❌ Leaving a tiny stream window on a fast link → ✅ size windows by the bandwidth–delay product.
- ❌ Using server push as an optimization → ✅ it is practically unused and has been removed from some clients.

## Comparison with other tracks

- In [system design](../../../system-design/overview.en.md) the protocol version is one of the settings of a CDN and a reverse proxy: services themselves more often talk over HTTP/2 (gRPC) inside and HTTP/3 outside.
- In [Linux](../../../linux/overview.en.md) the sizes of the kernel's UDP buffers affect the speed of user-space QUIC.

## Related materials

- [Basics](basics.en.md), [expert theory](expert.en.md)
- [TLS and certificates](../06-tls/overview.en.md), [TCP and UDP](../03-tcp-and-udp/overview.en.md)

## Sources

- [RFC 9113: HTTP/2](https://www.rfc-editor.org/rfc/rfc9113)
- [RFC 7541: HPACK](https://www.rfc-editor.org/rfc/rfc7541)
- [RFC 9000: QUIC](https://www.rfc-editor.org/rfc/rfc9000)
- [RFC 9001: Using TLS to Secure QUIC](https://www.rfc-editor.org/rfc/rfc9001)
- [RFC 9114: HTTP/3](https://www.rfc-editor.org/rfc/rfc9114)
