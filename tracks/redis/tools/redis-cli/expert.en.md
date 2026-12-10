---
title: "redis-cli: expert"
lang: en
track: redis
kind: library
doc: expert
slug: redis-cli
part: 2
tags: [redis-cli, redis, resp, acl, rdb, cluster, lua]
versions: "Redis 8.12.2; redis-cli 8.12.2"
status: draft
updated: 2026-12-10
---

# redis-cli: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic](basics.en.md) and [advanced](advanced.en.md) theory; [14 · Security and operations](../../modules/14-security-and-operations/overview.en.md) · **Time:** ~2 h

All output was captured on Redis 8.12.2 and redis-cli 8.12.2 in the shell of the `learn-redis` container. The full list of flags is `redis-cli --help`; below it is grouped by purpose.

## Reference

### Connection and authentication

| Flag | What it does | Default |
|---|---|---|
| `-h <host>`, `-p <port>` | address and port | `127.0.0.1`, `6379` |
| `-s <socket>` | Unix socket | — |
| `-u <uri>` | `redis://[user:pass@]host:port/db`, `rediss://` for TLS | — |
| `-n <db>` | database number | `0` |
| `-a <password>`, `--pass` | password (prints a warning) | — |
| `--user <name>` | ACL user name (together with `-a`) | `default` |
| `--askpass` | read the password from stdin without echo; takes precedence over `-a` and `REDISCLI_AUTH` | — |
| `--no-auth-warning` | do not print the warning about a password on the command line | — |
| `-t <seconds>` | connection timeout (fractional) | `0` — no limit (depends on the OS) |
| `--name <name>` | client name (`CLIENT SETNAME`) | — |
| `-2`, `-3` | RESP2 or RESP3 protocol | RESP2 (RESP3 with `--json`) |
| `-c` | cluster mode: follow `MOVED`/`ASK` redirections | off |
| `-4`, `-6` | prefer IPv4 or IPv6 when resolving the name | — |
| `--tls`, `--sni`, `--cacert`, `--cacertdir`, `--insecure`, `--cert`, `--key`, `--tls-ciphers`, `--tls-ciphersuites` | TLS | off |

### Input and execution

| Flag | What it does | Default |
|---|---|---|
| `-r <n>` | repeat the command `n` times (`-1` — forever) | 1 |
| `-i <seconds>` | pause between repeats; in `--scan`, `--bigkeys` — a pause per 100 `SCAN` calls | 0 |
| `-x` | the last argument comes from stdin | — |
| `-X <tag>` | the argument equal to `<tag>` comes from stdin | — |
| `-e` | non-zero exit code when a command fails | off |
| `--quoted-input` | arguments are quoted strings with escapes (`"a\x00b"`) | off |
| `--eval <file>` | run a Lua script: `keys , args` | — |
| `--ldb`, `--ldb-sync-mode` | Lua debugger (with `--eval`); sync mode blocks the server | — |
| `--pipe`, `--pipe-timeout <s>` | mass insertion of RESP from stdin | 30 s timeout |

### Output format

| Flag | What it does |
|---|---|
| `--raw` / `--no-raw` | raw or formatted output (default: tty → formatted) |
| `-d <delim>` | delimiter between reply elements in raw mode (`\n`) |
| `-D <delim>` | delimiter between replies in raw mode (`\n`) |
| `--csv` | CSV |
| `--json`, `--quoted-json` | JSON; the second prints strings using ASCII characters only, with escapes |
| `--show-pushes yes\|no` | print RESP3 push messages (by default — if stdout is a tty) |
| `--verbose` | verbose mode |

### Diagnostic and maintenance modes

| Mode | What it does | Key parameters |
|---|---|---|
| `--scan` | keys via `SCAN` | `--pattern`, `--quoted-pattern`, `--count` (10) |
| `--bigkeys` | the biggest key of each type by element count | `-i` |
| `--memkeys` | the same by memory (`MEMORY USAGE`) | `--memkeys-samples <n>` |
| `--keystats` | top by memory, percentiles, per-type summary | `--top <n>` (10), `--cursor <n>`, `--keystats-samples` |
| `--hotkeys` | the most frequently used keys (LFU policy only) | — |
| `--stat` | a statistics line every second | `-i` |
| `--latency`, `--latency-history`, `--latency-dist` | `PING` latency, ms | `-i` (15 s for history) |
| `--intrinsic-latency <s>` | the host's own latency, no server involved | — |
| `--lru-test <keys>` | simulate a cache with an 80/20 distribution | — |
| `--replica` | show the replication stream as if the client were a replica | — |
| `--rdb <file>`, `--functions-rdb <file>` | take an RDB snapshot (or just the functions) over the replication protocol | — |
| `--cluster <cmd>` | cluster manager: `create`, `check`, `info`, `fix`, `reshard`, `rebalance`, `add-node`, `del-node`, `call`, … | `--cluster-yes` |

### Environment variables and files

| Name | Purpose |
|---|---|
| `REDISCLI_AUTH` | password that does not show up in the process list |
| `REDISCLI_HISTFILE` | history file (default `~/.rediscli_history`; `/dev/null` — do not save) |
| `REDISCLI_RCFILE` | settings file (default `~/.redisclirc`), for example `:set hints` / `:set nohints` |
| `REDISCLI_CLUSTER_YES` | answer `--cluster` prompts automatically |

## Internals

### How the format is chosen

At startup the client checks `isatty(stdout)`. A terminal gets formatted output (`(integer) 1`, `1) "a"`); a file or a pipe gets raw output. `--raw`/`--no-raw` override the choice. The same check controls `--show-pushes` and the in-place line update in `--latency`: into a pipe `--latency` prints a single final line `min max avg samples`.

### The protocol

Each command is a RESP array: `*<number of arguments>`, then `$<length in bytes>` and the bytes themselves. This is why `redis-cli` safely passes any binary value, and the shell is only involved in splitting the arguments. With `-3` the client opens the session with `HELLO 3`, and replies arrive with RESP3 types: maps, sets, doubles, push messages.

```bash
redis-cli -3 --no-raw HELLO | head -3
```

```text
1# "server" => "redis"
2# "version" => "8.12.2"
3# "proto" => (integer) 3
```

### How `--pipe` works

The client writes stdin to the socket without waiting for replies and at the same time reads replies, counting them and the errors. At the end it sends an `ECHO` with a random 20-byte string: once that string comes back, all earlier replies have certainly arrived. Hence the `Waiting for the last reply...` message and the `--pipe-timeout` timeout.

### How `--rdb` and `--replica` work

Both modes pretend to be a replica: they send `REPLCONF` and `SYNC`. The server takes a snapshot (fork) and transfers it; `--rdb` saves the stream to a file, `--replica` prints the commands the master sends to its replicas.

```sh
redis-cli --rdb /tmp/dump.rdb
sending REPLCONF capa eof
sending REPLCONF rdb-only 1
SYNC sent to master, writing bytes of bulk transfer until EOF marker to '/tmp/dump.rdb'
Transfer finished with success after 13169 bytes
```

The size depends on the data. The snapshot is taken on the server side — a fork and copy-on-write of pages, as with `BGSAVE` ([06 · Persistence](../../modules/06-persistence/overview.en.md)).

## Pitfalls

### 1. A wrong password does not stop the command

```bash
redis-cli SET report:day 42 > /dev/null
redis-cli ACL SETUSER reporter on '>s3cret' '~report:*' '+get' '+set' '+acl|whoami' > /dev/null
REDISCLI_AUTH=bad redis-cli -e --user reporter ACL WHOAMI; echo "rc=$?"
REDISCLI_AUTH=s3cret redis-cli --user reporter ACL WHOAMI
```

```text
AUTH failed: WRONGPASS invalid username-password pair or user is disabled.
default
rc=0
reporter
```

**Why:** the client prints the `AUTH` error and still runs the command on the same connection — as the `default` user. Even `-e` does not change the exit code: it was authentication that failed, not the command. If `default` has no password (as on the training server), a script with a typo in the password silently works with someone else's permissions. Protection: disable `default` (`ACL SETUSER default off`) or check `ACL WHOAMI`.

### 2. `xargs` deletes the wrong keys

```bash
redis-cli FLUSHALL > /dev/null
redis-cli SET "tmp:my key" 1 > /dev/null
redis-cli SET tmp:my 2 > /dev/null
redis-cli SET key 3 > /dev/null
redis-cli --scan --pattern 'tmp:*' | xargs redis-cli DEL
redis-cli --no-raw --scan
```

```text
2
"tmp:my key"
```

**Why:** `xargs` splits lines on spaces, and the name `tmp:my key` turned into two keys, `tmp:my` and `key`. Both were deleted, even though `key` did not match the pattern, and the intended key survived. For arbitrary names, delete with a Lua script on the server (`SCAN` + `UNLINK`) or with a client library.

### 3. The password warning ends up in the output

```bash
redis-cli SET report:day 42 > /dev/null
redis-cli --user reporter -a s3cret GET report:day 2>&1
```

```text
Warning: Using a password with '-a' or '-u' option on the command line interface may not be safe.
42
```

**Why:** the warning goes to stderr; with `2>&1` it mixes with the data. Besides, a password given with `-a` is visible in `ps` and in the shell history. Use `REDISCLI_AUTH`, `--askpass` or at least `--no-auth-warning`.

### 4. `--cluster` on a standalone server

```bash
redis-cli --cluster info 127.0.0.1:6379; echo "rc=$?"
```

```text
[ERR] Node 127.0.0.1:6379 is not configured as a cluster node.
rc=1
```

**Why:** `--cluster` is the cluster manager, not a connection mode. To run commands against a cluster you need `-c`: without it the client prints a `MOVED` error instead of moving to the right node ([10 · Redis Cluster](../../modules/10-cluster/overview.en.md)).

### 5. Output depends on the environment

The same command prints `(integer) 1` in a terminal and `1` in cron or in `$(...)`. A script tested by hand in a terminal can behave differently in cron. Set the format explicitly (`--raw`, `--csv`, `--json`).

### 6. Binary key names

```bash
redis-cli FLUSHALL > /dev/null
redis-cli --quoted-input SET '"a\x00b"' v
redis-cli --no-raw --scan
```

```text
OK
"a\x00b"
```

**Why:** without `--quoted-input` the shell cannot pass a zero byte in an argument. In raw mode the name would be printed with a real `\0` and break line processing, while `--no-raw` escapes it.

### 7. The load of diagnostics

According to the documentation, even a single `MONITOR` client can cut the server's throughput by more than half; `--bigkeys`/`--memkeys` on a database with hundreds of millions of keys run for hours and load the server (`-i 0.1` reduces the load). It is safer to run them on a replica.

## Trade-offs and alternatives

| Tool | Best for | Limitations |
|---|---|---|
| `redis-cli` | one-off commands, diagnostics, shell scripts, mass insertion | parsing output in shell is fragile; no connection pool |
| A client library ([redis-py](../../libraries/redis-py/overview.en.md)) | logic, loops, arbitrary key names, retries | needs code and an environment |
| Redis Insight | browsing data and memory with a mouse, profiler | GUI; not for scripts |
| `--rdb` + offline analysis | memory analysis of a large database without loading the server (except the fork) | the snapshot is stale immediately |

## Interview questions

<details><summary>1. Why does `redis-cli GET k` print differently in a terminal and in a script?</summary>

The format is chosen by `isatty(stdout)`: a terminal gets formatted output (`"value"`, `(integer) 1`, `(nil)`), a pipe or a file gets raw output. Explicitly: `--raw`/`--no-raw`.

</details>

<details><summary>2. Why is `--scan` better than `KEYS *`?</summary>

`KEYS` walks the whole keyspace in one call and blocks the single-threaded server; `--scan` makes many short cursor-based `SCAN` calls. The price is possible duplicates and an undefined order.

</details>

<details><summary>3. A key can show up twice in `--scan`. Why?</summary>

`SCAN` guarantees that keys present for the whole scan are returned at least once, but when the hash table is rebuilt (rehash) an element may come back again. Processing must be idempotent.

</details>

<details><summary>4. How do `--bigkeys` and `--memkeys` differ?</summary>

`--bigkeys` measures the element count (for strings, the length), `--memkeys` the memory via `MEMORY USAGE`. A hash of 10 elements of a megabyte each is "small" for the first and "big" for the second. `--keystats` shows both metrics and percentiles.

</details>

<details><summary>5. How do you pass a password safely?</summary>

`REDISCLI_AUTH` or `--askpass`; not `-a` — it is visible in `ps` and the shell history. With ACL, together with `--user`.

</details>

<details><summary>6. Trick question: a script with a wrong password worked. How?</summary>

An `AUTH` error does not stop `redis-cli`: the command runs as `default`, and the exit code is 0 even with `-e`. If `default` has no password, the error goes unnoticed. Disable `default` in production environments.

</details>

<details><summary>7. What is `-e` for?</summary>

Without it a Redis error (`WRONGTYPE`, `ERR`) gives exit code 0, and `set -e` in a script will not notice it. With `-e` the code is non-zero.

</details>

<details><summary>8. How do you load a million keys fast?</summary>

Generate the commands in the RESP protocol and feed them to `redis-cli --pipe`: the client sends the stream without waiting for replies and checks the reply count at the end. Separate `redis-cli SET` calls in a loop are bound by a connection and a network round trip per command.

</details>

<details><summary>9. How does `--pipe` know the last reply has arrived?</summary>

It appends an `ECHO` with a random 20-byte string and waits for it to come back: replies arrive in order, so all earlier ones have already been received.

</details>

<details><summary>10. What does the comma in `--eval script.lua a b , 1 2` mean?</summary>

It separates key names (`KEYS[1]=a`, `KEYS[2]=b`) from arguments (`ARGV`). The comma must be a separate argument, with spaces around it.

</details>

<details><summary>11. How do you take a data snapshot from a remote server without access to its disk?</summary>

`redis-cli --rdb dump.rdb`: the client poses as a replica, the server takes a snapshot (fork) and sends it over the network.

</details>

<details><summary>12. How does `-c` differ from `--cluster`?</summary>

`-c` is a mode for connecting to a cluster: the client follows `MOVED`/`ASK`. `--cluster` is the manager: creating a cluster, checking it, moving slots, adding nodes.

</details>

<details><summary>13. Why does `--latency` show 0.1 ms while the application sees 5 ms?</summary>

`--latency` measures `PING` — the cheapest command — from the machine running the client. The application also pays for heavy commands, large replies, its own network, the connection pool and garbage collector pauses. To find slow commands, use `SLOWLOG` and `LATENCY` ([13 · Performance and memory](../../modules/13-performance-and-memory/overview.en.md)).

</details>

## Cheat sheet

```text
connect:  -h -p -n | -u redis://user:pass@host:port/db | --tls | -c (cluster)
auth:     REDISCLI_AUTH=… redis-cli --user u   (not -a)
scripts:  --raw | --csv | --json ; -e for exit code ; -x / -X from stdin
keys:     --scan --pattern 'p:*' --count 100
size:     --bigkeys | --memkeys | --keystats --top 20   (-i 0.1 to go easy)
health:   --latency | --latency-history | --intrinsic-latency 5 | --stat
debug:    MONITOR (seconds only) ; --eval f.lua k , a ; --ldb
bulk:     gen-resp | redis-cli --pipe
backup:   --rdb dump.rdb
```

## Related materials

- Back: [advanced theory](advanced.en.md); self-check: [quiz](quiz.en.md), [exercises](exercises.en.md).
- [14 · Security and operations](../../modules/14-security-and-operations/overview.en.md); [06 · Persistence](../../modules/06-persistence/overview.en.md); [10 · Redis Cluster](../../modules/10-cluster/overview.en.md); [15 · Redis internals](../../modules/15-internals/overview.en.md).

## Sources

- [Redis CLI (redis.io)](https://redis.io/docs/latest/develop/tools/cli/)
- [Bulk loading](https://redis.io/docs/latest/develop/clients/patterns/bulk-loading/)
- [SCAN](https://redis.io/docs/latest/commands/scan/), [MONITOR](https://redis.io/docs/latest/commands/monitor/), [MEMORY USAGE](https://redis.io/docs/latest/commands/memory-usage/)
- [Redis serialization protocol specification](https://redis.io/docs/latest/develop/reference/protocol-spec/)
- [`redis-cli.c` (source code)](https://github.com/redis/redis/blob/unstable/src/redis-cli.c)
