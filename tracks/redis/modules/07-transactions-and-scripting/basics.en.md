---
title: "Transactions and scripting: basics"
lang: en
track: redis
kind: module
doc: basics
slug: 07-transactions-and-scripting
part: 2
tags: [redis, transactions, multi-exec, watch, lua, eval]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-28
---

# Transactions and scripting: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Prerequisites:** [02 · Strings and keys](../02-strings-and-keys/overview.en.md) · **Time:** ~1.5 h

## What this module is about

A single Redis command is atomic, but "read, decide, write" consists of several commands and another client may squeeze in between them. In [module 02](../02-strings-and-keys/basics.en.md) a lock was released by a conditional `DELEX` command; this module covers the general mechanism. By the end of the module the reader can:

- assemble a group of commands into a `MULTI` / `EXEC` transaction;
- explain why Redis has no rollback and what happens on an error;
- protect a read-modify-write with `WATCH`;
- run atomic logic on the server with a Lua script.

## The model: a checkout line without cutting in

**Atomicity** means an operation is executed entirely and nobody sees an intermediate state. A Redis **transaction** is a queue of commands that the server executes in a row without letting commands of other clients between them. An analogy: a shopper hands the cashier all items as a list and the cashier rings them up without being distracted by others. There is no rollback: if one item is wrong the others are rung up anyway. **Optimistic locking** (`WATCH`) does not forbid others to change data but cancels the transaction if the data changed. A Lua **script** is code that runs inside the server as one command.

```mermaid
flowchart LR
  C[client] -->|"MULTI"| Q[queue of commands]
  Q -->|"EXEC"| S[server runs all in a row]
  C -->|"WATCH key"| W{key changed by others?}
  W -->|"yes"| N["EXEC returns nil: retry"]
  W -->|"no"| S
```

## Why it matters

One command is atomic by itself, so `INCR` never loses an update. But "withdraw money only if the balance is enough" is two steps: read, then write. Another client can slip in between and both of you spend the same money. Redis gives you ways to make a group of steps indivisible.

## `MULTI` and `EXEC`

`MULTI` starts a transaction. Each following command is not run but queued (the reply is `QUEUED`). `EXEC` runs them all in order, with no other client's command in between, and returns one reply per command:

```text
> MULTI
OK
> SET a 1
QUEUED
> INCR a
QUEUED
> GET a
QUEUED
> EXEC
1) OK
2) (integer) 2
3) "2"
```

`DISCARD` throws the queue away:

```text
> MULTI
OK
> SET f 1
QUEUED
> DISCARD
OK
> EXEC
(error) ERR EXEC without MULTI
```

You cannot nest `MULTI`:

```text
> MULTI
OK
> MULTI
(error) ERR MULTI calls can not be nested
```

## Errors: there is no rollback

Two different things can go wrong. A command that is **rejected while queuing** (an unknown command, wrong number of arguments) makes the whole transaction fail at `EXEC`:

```text
> MULTI
OK
> SET d 1
QUEUED
> FOOBAR
(error) ERR unknown command 'FOOBAR'
> SET e 2
QUEUED
> EXEC
(error) EXECABORT Transaction discarded because of previous errors.
> GET d
(nil)
```

A command that **fails when it runs** (for example the wrong type) does not stop the others, and nothing is undone:

```text
> SET b 1
OK
> MULTI
OK
> SET c 3
QUEUED
> LPUSH b x
QUEUED
> SET g 4
QUEUED
> EXEC
1) OK
2) (error) WRONGTYPE Operation against a key holding the wrong kind of value
3) OK
```

`c` and `g` were set even though `LPUSH` failed. Redis has no rollback by design: errors inside a transaction come from programming mistakes, and a rollback would complicate and slow every command.

A transaction also cannot use the result of one command in the next: inside `MULTI` every `GET` just returns `QUEUED`. When the next step depends on a read, use `WATCH` or a script.

## `WATCH`: optimistic locking

`WATCH key` marks keys to monitor. If any watched key is modified by another client before `EXEC`, `EXEC` does nothing and returns `(nil)`:

```text
> SET balance 100
OK
> WATCH balance
OK
> GET balance
"100"
              (another client runs: SET balance 50)
> MULTI
OK
> SET balance 150
QUEUED
> EXEC
(nil)
> GET balance
"50"
```

The transaction was refused because `balance` changed after the `WATCH`. The usual response is to retry: watch again, read the new value, compute, and try `EXEC` again.

```text
> WATCH balance
OK
> GET balance
"50"
> MULTI
OK
> SET balance 60
QUEUED
> EXEC
1) OK
```

`EXEC` or `DISCARD` clears the watches; `UNWATCH` clears them by hand. It is called "optimistic" because nothing is locked: you assume nobody interferes and check at the end.

## A first Lua script

`EVAL script numkeys key ... arg ...` runs a Lua script on the server, atomically. Inside, `KEYS[1]`, `ARGV[1]` hold the key names and the other arguments, and `redis.call` runs a Redis command:

```text
> EVAL "return {KEYS[1], ARGV[1], ARGV[2]}" 1 mykey a1 a2
1) "mykey"
2) "a1"
3) "a2"
> EVAL "return redis.call('SET', KEYS[1], ARGV[1])" 1 k v
OK
> EVAL "return redis.call('GET', KEYS[1])" 1 k
"v"
```

This is the "release a lock only if I own it" script, which reads, compares and deletes as one step:

```text
> SET lock owner1
OK
> EVAL "if redis.call('GET', KEYS[1]) == ARGV[1] then return redis.call('DEL', KEYS[1]) else return 0 end" 1 lock owner2
(integer) 0
> EVAL "if redis.call('GET', KEYS[1]) == ARGV[1] then return redis.call('DEL', KEYS[1]) else return 0 end" 1 lock owner1
(integer) 1
```

The first call is refused (`0`) because `owner2` is not the owner; the second deletes the lock. No other client can act between the `GET` and the `DEL`. Scripts are covered in the [advanced theory](advanced.en.md).

## Which tool?

| Need | Use |
|---|---|
| A fixed group of writes that must not interleave | `MULTI`/`EXEC` |
| Read, then write based on what you read, rarely contended | `WATCH` + `MULTI`/`EXEC`, retry on `nil` |
| Read, decide, write; heavy contention; a reusable operation | a Lua script or a function |

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| several writes in a row without other clients squeezing in | `MULTI` / `EXEC` | separate commands |
| read, compute, write under rare contention | `WATCH` and a retry on `nil` | `MULTI` without `WATCH` |
| the same logic under high contention or as a reusable operation | a Lua script or a function | a `WATCH` retry loop |
| a rollback on a business-rule error | a [database](../../../postgresql/modules/06-transactions/overview.en.md) transaction | `MULTI` (no rollback) |
| long computations | move into the application | a Lua script (blocks the server) |

Comparison with analogues: A relational database transaction ([PostgreSQL](../../../postgresql/modules/06-transactions/overview.en.md)) is rolled back as a whole and isolates readers; a Redis transaction only excludes interleaving and does not roll back. In exchange it is simpler and faster. Advanced techniques are in the [advanced theory](advanced.en.md).

## Try it yourself

1. Queue `SET d 1`, then a nonexistent command `FOOBAR`, then call `EXEC`. What happens and is `d` written?
2. Set `SET s abc`, queue `INCR s` and `SET z 1` in a transaction, run `EXEC`. Is `z` written?
3. Run `WATCH w`, then in the same connection `SET w 2`, then `MULTI`, `SET w 3`, `EXEC`. Is the transaction executed?

<details>
<summary>Answers</summary>

1. `EXEC` returns `EXECABORT`: a command rejected at queueing time cancels the whole transaction, `d` is not written (checked in the section on errors).
2. Yes: `INCR` fails with `value is not an integer or out of range` but `SET z 1` is executed and `GET z` returns `1`. An error at execution time does not stop the other commands.
3. No: `EXEC` returns `nil`, `GET w` returns `2`. `WATCH` reacts to any change of the watched key, including one made by the same connection before `MULTI`.

</details>

## Beginner mistakes

- ❌ Expecting `EXEC` to roll back when one command fails → ✅ the rest still run.
- ❌ Using a `GET` result inside `MULTI` → ✅ it is `QUEUED`; read before, with `WATCH`, or use a script.
- ❌ Forgetting to retry after `nil` from `EXEC` → ✅ loop until it succeeds (with a limit).
- ❌ Touching keys in a script that are not in `KEYS` → ✅ pass every key in `KEYS`.
- ❌ Writing long loops in Lua → ✅ scripts block the whole server.

## Summary

- `MULTI` queues commands and `EXEC` executes them in a row without other clients interleaving.
- There is no rollback: a command rejected at queueing time cancels the whole transaction and one that fails at execution does not stop the others.
- `WATCH` cancels `EXEC` (reply `nil`) if a watched key changed; the response is to retry.
- Inside `MULTI` the result of one command cannot be used in the next: such logic needs a script.
- A Lua script (`EVAL`) runs atomically, keys are passed in `KEYS`, the rest in `ARGV`; long scripts block the server.

**Next:** how to broadcast messages to subscribers and keep an event log with consumer groups — in [module 08](../08-pubsub-and-streams/basics.en.md).

## Related materials

- Previous: [06 · Persistence](../06-persistence/overview.en.md). Next: [advanced theory](advanced.en.md).
- [Recipe: distributed lock](../../recipes/distributed-lock/overview.en.md).

## Sources

- [Transactions](https://redis.io/docs/latest/develop/using-commands/transactions/)
- [Scripting with Lua](https://redis.io/docs/latest/develop/programmability/eval-intro/)
- [`MULTI`](https://redis.io/docs/latest/commands/multi/), [`WATCH`](https://redis.io/docs/latest/commands/watch/), [`EVAL`](https://redis.io/docs/latest/commands/eval/)
