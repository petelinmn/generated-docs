---
title: "Redis internals: basics"
lang: en
track: redis
kind: module
doc: basics
slug: 15-internals
part: 3
tags: [redis, internals, resp, event-loop, expiry, embstr]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-09
---

# Redis internals: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [01 · Redis basics](../01-redis-basics/overview.en.md) · **Time:** ~2 h

All outputs were obtained on Redis 8.12.2 (`redis:8`), with redis-py 8.2.0 and a raw Python socket. In scripts use the address `127.0.0.1`, not `localhost`.

## Why this matters

Redis seems simple until you meet the non-obvious: `GET` returned `$-1`, a key vanished without `DEL`, a 45-character string is stored differently from a 10-character one. All of this follows from a few decisions: a single executing thread, a simple text protocol, lazy and background expiry, compact encodings.

## The path of a command

1. The client sends bytes to a TCP socket.
2. The event loop (the `epoll` multiplexer) notices that the socket is ready to read.
3. The server parses the RESP request into a list of arguments.
4. The command **runs in the main thread** until it finishes.
5. The reply is put in the client's output buffer and sent to the socket.

Point 4 gives the main consequence: while one command runs, the others wait (more in [module 01](../01-redis-basics/advanced.en.md#the-single-thread-model)).

## The RESP protocol

RESP (REdis Serialization Protocol) is a text protocol with type prefixes. A request is an array of bulks; `\r\n` ends each line. The request `SET k hi`, then `GET k`, sent to a raw socket:

```python
import socket

def raw(payload, wait=0.3):
    with socket.create_connection(("127.0.0.1", 6379)) as s:
        s.settimeout(wait); s.sendall(payload); out = b""
        try:
            while chunk := s.recv(65536):
                out += chunk
        except socket.timeout:
            pass
    return out

print(raw(b"*3\r\n$3\r\nSET\r\n$1\r\nk\r\n$2\r\nhi\r\n*2\r\n$3\r\nGET\r\n$1\r\nk\r\n"))
print(raw(b"GET nokey\r\n"))
print(raw(b"FOO\r\n"))
```

```text
b'+OK\r\n$2\r\nhi\r\n'
b'$-1\r\n'
b"-ERR unknown command 'FOO'\r\n"
```

| Prefix | Type | Example from the output |
|---|---|---|
| `+` | simple string | `+OK` |
| `-` | error | `-ERR unknown command 'FOO'` |
| `:` | integer | `:1` |
| `$` | byte block: length, then data | `$2\r\nhi` |
| `*` | array: element count | `*3` |

- `$-1` means "no value" (null) in RESP2.
- The line "`GET nokey`" without prefixes is an **inline command**: the server accepts such text too, so you can connect to Redis with `telnet`.
- A bulk carries its length, so values are binary-safe: they may contain any bytes, including `\r\n`.

## The event loop

`INFO server` shows the multiplexer is `epoll`, and `INFO stats` shows loop counters:

```text
multiplexing_api: epoll
hz: 10
io_threads_active: 0
eventloop_cycles: 18131
instantaneous_eventloop_cycles_per_sec: 9
```

`hz` is how many times per second background tasks run (expiry, client maintenance); the default is `10`. The loop also wakes on socket events, so at idle the number of cycles per second is close to `hz`.

## String encodings

A string has one of three kinds (`OBJECT ENCODING`):

| Encoding | When |
|---|---|
| `int` | the value is an integer that fits in 64 bits |
| `embstr` | a short string, stored with the key in one block |
| `raw` | everything else |

```python
r.set("k", "12345");  print(r.object("encoding", "k"))   # int
r.set("k", "a" * 40); print(r.object("encoding", "k"))   # embstr
r.set("k", "a" * 44); print(r.object("encoding", "k"))   # raw
```

```text
int
embstr
raw
```

The `embstr` boundary depends on the key length: see [advanced](advanced.en.md#the-embstr-threshold).

## Key expiry

A key with a TTL is removed in two ways:

- **lazily**: on access the server sees the time is up and deletes the key;
- **actively**: a periodic cycle (`hz` times per second) checks random keys with a TTL and deletes the expired ones.

Measurement: 200,000 keys with `PX 1000`, `DBSIZE` every 0.5 s:

```text
0.5 s: 97,979 keys
1.0 s: 18,778
1.5 s: 4        (4 ordinary keys remained)
```

All 200,000 were deleted by the active cycle (`expired_keys_active` = 200000), although nobody touched the keys.

## Common beginner mistakes

- ❌ Thinking execution is parallel → ✅ commands run one at a time; a long one blocks the rest.
- ❌ Treating `$-1` as an error → ✅ it is an ordinary null (no key).
- ❌ Expecting expired keys to vanish exactly at the TTL → ✅ they are unavailable at once, but memory is freed by the cycle.

## Related materials

- Next: [advanced theory](advanced.en.md). Modules: [01 · Basics](../01-redis-basics/overview.en.md), [13 · Performance and memory](../13-performance-and-memory/overview.en.md).
- Other tracks: [Operating systems](../../../operating-systems/overview.en.md), [Networks](../../../networks/overview.en.md).

## Sources

- [Redis serialization protocol specification](https://redis.io/docs/latest/develop/reference/protocol-spec/)
- [`EXPIRE`](https://redis.io/docs/latest/commands/expire/), [`OBJECT ENCODING`](https://redis.io/docs/latest/commands/object-encoding/), [`INFO`](https://redis.io/docs/latest/commands/info/)
