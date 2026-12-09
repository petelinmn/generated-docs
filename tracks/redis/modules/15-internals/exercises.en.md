---
title: "Exercises: Redis internals"
lang: en
track: redis
kind: module
doc: exercises
slug: 15-internals
part: 3
tags: [redis, internals, resp, expiry, embstr]
status: draft
updated: 2026-12-09
---

# Exercises: Redis internals

🌐 [Русский](exercises.ru.md) · **English**

> The exercises run on `redis:8` from the [track overview](../../overview.en.md). Try on your own first; hints and solutions are under spoilers.

Common setup:

```python
import socket, time, redis

def raw(payload, wait=0.3):
    with socket.create_connection(("127.0.0.1", 6379)) as s:
        s.settimeout(wait); s.sendall(payload); out = b""
        try:
            while chunk := s.recv(65536):
                out += chunk
        except socket.timeout:
            pass
    return out

r = redis.Redis(host="127.0.0.1", decode_responses=True)
r.flushall()
```

## 1. Manual RESP

Send `SET k hi` and `GET k` in one request through a raw socket, then `GET nokey` and the unknown command `FOO`. Explain the reply prefixes.

<details><summary>Hint</summary>

A request is an array of bulks: `*3\r\n$3\r\nSET\r\n…`. See [RESP](basics.en.md#the-resp-protocol).

</details>

<details><summary>Solution</summary>

```python
print(raw(b"*3\r\n$3\r\nSET\r\n$1\r\nk\r\n$2\r\nhi\r\n*2\r\n$3\r\nGET\r\n$1\r\nk\r\n"))
print(raw(b"GET nokey\r\n"))
print(raw(b"FOO\r\n"))
```

```text
b'+OK\r\n$2\r\nhi\r\n'
b'$-1\r\n'
b"-ERR unknown command 'FOO'\r\n"
```

`+OK` is a simple string, `$2\r\nhi` is a 2-byte bulk, `$-1` is null, `-ERR …` is an error.

</details>

## 2. RESP2 versus RESP3

Send the same sequence `HSET h f 1`, `HGETALL h`, `GET nokey`, `ZADD z 1.5 a`, `ZSCORE z a` after `HELLO 2` and after `HELLO 3`. Compare the replies.

<details><summary>Hint</summary>

Cut off the `HELLO` reply at the end of the module list: `out.split(b"args\r\n*0\r\n")[-1]`. See [RESP2 and RESP3](advanced.en.md#resp2-and-resp3).

</details>

<details><summary>Solution</summary>

```python
cmds = b"HSET h f 1\r\nHGETALL h\r\nGET nokey\r\nZADD z 1.5 a\r\nZSCORE z a\r\n"
for v in (b"2", b"3"):
    out = raw(b"HELLO " + v + b"\r\n" + cmds, 0.5)
    print(v, out.split(b"args\r\n*0\r\n")[-1])
```

```text
b'2' b':1\r\n*2\r\n$1\r\nf\r\n$1\r\n1\r\n$-1\r\n:1\r\n$3\r\n1.5\r\n'
b'3' b':0\r\n%1\r\n$1\r\nf\r\n$1\r\n1\r\n_\r\n:0\r\n,1.5\r\n'
```

RESP3: a map `%1`, null `_`, a double `,1.5`. (`:0` in the second run: the field and the element already exist.)

</details>

## 3. Active expiry

Create 20,000 keys with `PX 1000` and print `DBSIZE` every 0.5 s without touching the keys.

<details><summary>Hint</summary>

A pipeline without a transaction, then a `time.sleep(0.5)` loop. See [expiry](basics.en.md#key-expiry).

</details>

<details><summary>Solution</summary>

```python
p = r.pipeline(transaction=False)
for i in range(20000): p.set(f"x:{i}", "v", px=1000)
p.execute()
seen = []
for _ in range(6):
    seen.append(r.dbsize()); time.sleep(0.5)
print(seen)
```

```text
[20002, 20002, 367, 2, 2, 2]
```

The background cycle deleted the keys; the remainder (`2`) is the keys `h` and `z` from exercise 2. Values depend on the machine.

</details>

## 4. The `embstr` boundary

For keys of length 1, 10 and 30 find the longest value for which the string stays `embstr`, and add it to the key length.

<details><summary>Hint</summary>

`r.object("encoding", key)` in a loop over the value length. See [the embstr threshold](advanced.en.md#the-embstr-threshold).

</details>

<details><summary>Solution</summary>

```python
for L in (1, 10, 30):
    key = "k" * L; last = 0
    for n in range(1, 80):
        r.set(key, "a" * n)
        if r.object("encoding", key) != "embstr":
            last = n - 1; break
    print(L, last, L + last)
```

```text
1 40 41
10 31 41
30 11 41
```

The sum is constant: 41 bytes.

</details>

## 5. Which arguments are keys

Use `COMMAND GETKEYS` to find the keys of `MSET a 1 b 2` and `ZUNIONSTORE d 2 a b`.

<details><summary>Hint</summary>

Send `COMMAND GETKEYS …` as a RESP array. See [`COMMAND`](advanced.en.md#the-command-table-command).

</details>

<details><summary>Solution</summary>

```python
def cmd(*a):
    p = f"*{len(a)}\r\n" + "".join(f"${len(x)}\r\n{x}\r\n" for x in a)
    return raw(p.encode())

print(cmd("COMMAND", "GETKEYS", "MSET", "a", "1", "b", "2"))
print(cmd("COMMAND", "GETKEYS", "ZUNIONSTORE", "d", "2", "a", "b"))
```

```text
b'*2\r\n$1\r\na\r\n$1\r\nb\r\n'
b'*3\r\n$1\r\nd\r\n$1\r\na\r\n$1\r\nb\r\n'
```

The values `1`, `2` and the key count `2` are not counted as keys.

</details>
