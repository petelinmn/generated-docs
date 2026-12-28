---
title: "Security and operations"
lang: en
track: redis
kind: module
doc: overview
slug: 14-security-and-operations
part: 3
levels: [1, 2, 3, 4]
tags: [redis, security, acl, tls, authentication, configuration, monitoring, operations, hotkeys]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-28
---

# Security and operations

🌐 [Русский](overview.ru.md) · **English**

## In brief

By default Redis is designed for a trusted network: the `default` user without a password can run any command on any key. Before production use it is closed with three layers: **network isolation** (binding to the right interface, a firewall), **authentication and permissions** (ACL, access control lists: each user has its own commands, keys and channels) and **encryption** (TLS). Operations also means managing configuration (`CONFIG`, `aclfile`), observability (`INFO`, `CLIENT LIST`, `HOTKEYS`) and safe upgrades.

## Key ideas

- Right after startup access is open to everyone: `ACL LIST` shows `user default on nopass ~* &* +@all`.
- **ACL** describes a user with rules: `on`/`off`, a password (`>password`), keys (`~pattern`), channels (`&pattern`), commands (`+@category`, `-command`).
- A denial of permission is a clear error: `No permissions to access a key` or `User app has no permissions to run the 'flushall' command`. `ACL DRYRUN` checks permissions without executing, `ACL LOG` keeps denials.
- Passwords are stored as SHA-256; the list of users can be kept in a file (`aclfile`) and reloaded (`ACL LOAD`, `ACL SAVE`).
- **TLS** is enabled with `tls-*` parameters; the server may require a client certificate (`tls-auth-clients yes`).
- Dangerous features (`DEBUG`, some `CONFIG`) are off by default.
- Metrics come from `INFO`; Redis 8 added the `Threads`, `Keysizes`, `Hotkeys` sections and the `HOTKEYS` command.

## Minimal example

```text
> ACL SETUSER app on >s3cret ~app:* +@read +@write -@dangerous
OK
> AUTH app s3cret
OK
> SET app:1 x
OK
> GET other
(error) NOPERM No permissions to access a key
> FLUSHALL
(error) NOPERM User app has no permissions to run the 'flushall' command
```

## When to use and when not to

- ✅ Any server reachable not only locally: separate users with minimal permissions.
- ✅ Data transfer over an untrusted network: TLS.
- ✅ Several applications on one Redis: each gets its own user and its own key prefix.
- ❌ ACL does not replace network isolation: Redis must not be reachable from the internet.
- ❌ Key ACLs are not data isolation: users share one memory and one command queue, and one can slow the others down.
- ❌ Do not keep passwords in the startup command or in a repository: use files and platform secrets.

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basics](basics.en.md) | open access by default, ACL users, permission checks, `ACL LOG` |
| [2. Advanced](advanced.en.md) | categories and selectors, `aclfile`, TLS and client certificates, configuration, monitoring, `HOTKEYS` |
| [3. Expert](expert.en.md) | rule reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | [quiz](quiz.en.md) and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet: `/learn redis 14 level 5` |
| 6. Tests | not created yet: `/learn redis 14 level 6` |

## Related materials

- Prerequisites: [01 · Redis basics](../01-redis-basics/overview.en.md); [06 · Persistence](../06-persistence/overview.en.md); [09 · Replication and Sentinel](../09-replication-and-sentinel/overview.en.md).
- Nearby: [13 · Performance and memory](../13-performance-and-memory/overview.en.md); next [15 · Internals](../15-internals/overview.en.md).
- Analogues in other tracks: [Kubernetes](../../../kubernetes/overview.en.md), [PostgreSQL](../../../postgresql/overview.en.md).
Authentication and diagnostics in [redis-cli](../../tools/redis-cli/overview.en.md).
