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
updated: 2026-12-28
---

# Redis internals: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Prerequisites:** [01 · Redis basics](../01-redis-basics/overview.en.md) · **Time:** ~2 h

In scripts use the address `127.0.0.1`, not `localhost`.

## What this module is about

The previous modules used Redis as a black box: a command goes out and an answer comes back. Here the box is opened and what appears in the outputs is explained: why `GET` returns `$-1`, where `embstr` in `OBJECT ENCODING` comes from, why keys vanish without being touched. The module relies on [module 01](../01-redis-basics/basics.en.md) (single thread) and [module 05](../05-caching/basics.en.md) (TTL). By the end of the module the reader can:

- describe the path of a command from the socket to the answer;
- read the bytes of the RESP protocol and understand the type prefixes;
- explain why an event loop is needed and what `hz` means;
- name the string encodings and tell the two ways keys expire.

## The model: one dispatcher at the phones

A **protocol** is an agreement on the format of messages. Redis uses **RESP** (REdis Serialization Protocol): text with a type prefix and a length. The **event loop** is a dispatcher who does not wait on one line but asks the operating system on which of thousands of connections something arrived (the `epoll` multiplexer) and serves them in turn. An analogy: a dispatcher with one phone and a hundred lines: every call is short so there is almost no waiting, but one long call delays the others. An **encoding** is an internal storage format of a value that Redis chooses by itself by size and content.

```mermaid
flowchart LR
  S[socket] -->|"bytes"| EL["event loop (epoll)"]
  EL --> P["parse RESP: array of args"]
  P --> X["execute in main thread"]
  X --> B[output buffer]
  B --> S
  EL -.->|"hz times per second"| T["background tasks: expiry, stats"]
```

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

## When to use what

| Question | What to know | Wrong conclusion |
|---|---|---|
| why does one slow command slow everyone | a command runs in the main thread entirely | "Redis is parallel" |
| why did the client get `$-1` | RESP2: null is not an error, there is no value | "the key is broken" |
| can a value hold any bytes | yes, a block carries a length | "only text" |
| when is a key with a TTL actually removed | on access or by a background check | "exactly at the TTL" |
| why does a short string take less memory | the `int` and `embstr` encodings | "all strings are the same" |

Comparison with analogues: Single-threaded execution with an event loop is also used by Node.js ([JavaScript](../../../javascript/overview.en.md)) and Nginx; multi-process servers such as [PostgreSQL](../../../postgresql/overview.en.md) allot a process per connection and pay for switching but use all cores on heavy queries. The general theory is in [operating systems](../../../operating-systems/overview.en.md) and [networks](../../../networks/overview.en.md). More in the [advanced theory](advanced.en.md).

## Try it yourself

1. Which reply bytes do `INCR cnt` on an empty key and `GET cnt` after it return?
2. Which encoding does `OBJECT ENCODING` show for the value `007`, for `9223372036854775807` and for `9223372036854775808`?
3. Keys with `PX 1000` are read by nobody but after a couple of seconds `DBSIZE` falls to zero. Who removed them?

<details>
<summary>Answers</summary>

1. `:1` for `INCR` (an integer: the prefix `:`) and `$1` with the data `1` for `GET` (a byte block: a length and then the value); each part ends with `\r\n`.
2. `embstr` for `007` (the string is not equal to the written form of a number: `int` stores only values that read back unchanged), `int` for the maximal 64-bit number and `embstr` for the number one larger that does not fit in 64 bits.
3. The active expiry cycle: `hz` times a second it checks random keys with a TTL and removes expired ones; in the measurement of the module it removed all 200,000 keys (`expired_keys_active`) though nobody touched them.

</details>

## Common beginner mistakes

- ❌ Thinking execution is parallel → ✅ commands run one at a time; a long one blocks the rest.
- ❌ Treating `$-1` as an error → ✅ it is an ordinary null (no key).
- ❌ Expecting expired keys to vanish exactly at the TTL → ✅ they are unavailable at once, but memory is freed by the cycle.

## Summary

- A command runs in the main thread entirely: while one runs the others wait.
- RESP is text with the prefixes `+`, `-`, `:`, `$`, `*`; a byte block carries a length so values are binary-safe; `$-1` is null and not an error.
- An `epoll` event loop serves thousands of connections with one thread; `hz` sets the frequency of background tasks.
- Strings are stored in the encodings `int`, `embstr` and `raw`; Redis chooses by the value.
- An expired key is removed lazily on access or by the active cycle by sampling; memory is not freed instantly.

**Next:** internal structures of keys and tables, encodings of collections and the `embstr` threshold — in the [advanced theory](advanced.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md). Modules: [01 · Basics](../01-redis-basics/overview.en.md), [13 · Performance and memory](../13-performance-and-memory/overview.en.md).
- Other tracks: [Operating systems](../../../operating-systems/overview.en.md), [Networks](../../../networks/overview.en.md).

## Sources

- [Redis serialization protocol specification](https://redis.io/docs/latest/develop/reference/protocol-spec/)
- [`EXPIRE`](https://redis.io/docs/latest/commands/expire/), [`OBJECT ENCODING`](https://redis.io/docs/latest/commands/object-encoding/), [`INFO`](https://redis.io/docs/latest/commands/info/)
