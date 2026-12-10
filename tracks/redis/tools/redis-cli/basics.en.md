---
title: "redis-cli: basics"
lang: en
track: redis
kind: library
doc: basics
slug: redis-cli
part: 2
tags: [redis-cli, redis, cli, resp]
versions: "Redis 8.12.2; redis-cli 8.12.2"
status: draft
updated: 2026-12-10
---

# redis-cli: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [01 · Redis basics](../../modules/01-redis-basics/overview.en.md) · **Time:** ~45 min

All output was captured on Redis 8.12.2 and redis-cli 8.12.2 in the `learn-redis` container from the [track overview](../../overview.en.md). Commands in `bash` blocks run in the container's shell: `docker exec -it learn-redis sh`.

## Why it matters

`redis-cli` is the standard Redis command-line client. It ships with the server and is used to run a command by hand, look at keys, check a connection, write a shell script or investigate a running server. The client speaks the RESP protocol (the same one libraries use), so its commands are exactly those of your application code.

## Two modes: interactive and single command

Without a command in its arguments, `redis-cli` opens an interactive shell (REPL) with an `address:port>` prompt, history and syntax hints:

```text
$ redis-cli
127.0.0.1:6379> SET greeting "hello world"
OK
127.0.0.1:6379> GET greeting
"hello world"
127.0.0.1:6379> INCR visits
(integer) 1
127.0.0.1:6379> GET missing
(nil)
127.0.0.1:6379> exit
```

When the command is passed as arguments, the client runs it, prints the reply and exits. This is how scripts call `redis-cli`:

```bash
redis-cli FLUSHALL
redis-cli PING
redis-cli SET greeting "hello world"
redis-cli GET greeting
redis-cli INCR visits
```

```text
OK
PONG
OK
hello world
1
```

`FLUSHALL` deletes every key in every database: only run it on a training server.

## Formatted and raw output

The replies in the two examples above look different, and that is no accident. If standard output is a terminal (tty), the client **formats** the reply: it labels the type (`(integer)`, `(nil)`), quotes strings and numbers list elements. If output is redirected to a file or a pipe, **raw** mode is on: only values, one per line — convenient for `grep`, `while read` and the like.

You can choose the mode explicitly: `--no-raw` always formats, `--raw` never does.

```bash
redis-cli --no-raw INCR visits
redis-cli --no-raw GET missing
redis-cli --no-raw RPUSH langs python go rust
redis-cli --no-raw LRANGE langs 0 -1
redis-cli LRANGE langs 0 -1
```

```text
(integer) 2
(nil)
(integer) 3
1) "python"
2) "go"
3) "rust"
python
go
rust
```

In raw mode a missing key and an empty string are indistinguishable: both print an empty line.

```bash
redis-cli GET missing
redis-cli SET empty ""
redis-cli GET empty
```

```text

OK

```

## Connecting: host, port, database

| Flag | What it sets | Default |
|---|---|---|
| `-h <host>` | server address | `127.0.0.1` |
| `-p <port>` | port | `6379` |
| `-s <socket>` | Unix socket (instead of `-h`/`-p`) | — |
| `-n <db>` | database number | `0` |
| `-u <uri>` | everything at once: `redis://user:pass@host:port/db` (`rediss://` for TLS) | — |

Each database has its own set of keys:

```bash
redis-cli -n 1 SET only.in.db1 yes
redis-cli -n 1 DBSIZE
redis-cli DBSIZE
redis-cli -u redis://127.0.0.1:6379/1 GET only.in.db1
```

```text
OK
1
4
yes
```

In interactive mode you switch databases with `SELECT 1`, and the prompt shows the number: `127.0.0.1:6379[1]>`.

## Arguments with spaces and values from stdin

The shell parses the arguments, so a value with a space is quoted (`SET greeting "hello world"`). A long or multi-line value is easier to pass through standard input: the `-x` flag appends what it reads from stdin as the command's last argument.

```bash
printf 'line one\nline two' | redis-cli -x SET note
redis-cli --no-raw GET note
```

```text
OK
"line one\nline two"
```

The same way you store a file's contents in Redis: `redis-cli -x SET config < app.json`.

## Errors and the exit code

The client prints a server error but by default exits with code 0 — a "success" for a script. The `-e` flag makes the exit code non-zero:

```bash
redis-cli INCR langs; echo "exit=$?"
redis-cli -e INCR langs; echo "exit=$?"
```

```text
WRONGTYPE Operation against a key holding the wrong kind of value

exit=0
WRONGTYPE Operation against a key holding the wrong kind of value
exit=1
```

In scripts with `set -e`, use `redis-cli -e`, or a Redis error will go unnoticed.

## Repeating a command

`-r <count>` repeats a command a given number of times, `-i <seconds>` sets a pause between repeats (fractions are allowed: `-i 0.1`). `-r -1` repeats forever — handy for watching a value.

```bash
redis-cli -r 3 INCR counter
```

```text
1
2
3
```

## Command help

In interactive mode `HELP <command>` prints the syntax, a short summary, the version it appeared in and its group; `HELP @string` lists every command of a group. The Tab key completes command names.

```text
127.0.0.1:6379> HELP SET

  SET key value [NX|XX|IFEQ ifeq-value|IFNE ifne-value|IFDEQ ifdeq-digest|IFDNE ifdne-digest] [GET] [EX seconds|PX milliseconds|EXAT unix-time-seconds|PXAT unix-time-milliseconds|KEEPTTL]
  summary: Sets the string value of a key, ignoring its type. The key is created if it doesn't exist.
  since: 1.0.0
  group: string
```

The full list of client flags is `redis-cli --help`.

## Common beginner mistakes

- ❌ Parsing `redis-cli` output in a script and expecting `(integer) 1` → ✅ in a pipe the output is raw (`1`); the format depends on whether stdout is a terminal.
- ❌ Checking `$?` after `redis-cli` without `-e` → ✅ without `-e` a Redis error gives exit code 0.
- ❌ `SET greeting hello world` → ✅ `SET greeting "hello world"`: without quotes these are four arguments and a syntax error.
- ❌ Forgetting `-n` and looking for a key in the wrong database → ✅ the database number shows in the prompt as `[1]`.
- ❌ Running `FLUSHALL` on the wrong server → ✅ check the `host:port` prompt first.

## Related materials

- Next: [advanced theory](advanced.en.md) — finding keys, memory analysis, latency, mass insertion.
- [01 · Redis basics](../../modules/01-redis-basics/overview.en.md); [02 · Strings and keys](../../modules/02-strings-and-keys/overview.en.md).
- A client for code: [redis-py](../../libraries/redis-py/overview.en.md).
