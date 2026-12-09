---
title: "Security and operations: basics"
lang: en
track: redis
kind: module
doc: basics
slug: 14-security-and-operations
part: 3
tags: [redis, security, acl, authentication, permissions]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-09
---

# Security and operations: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [01 · Redis basics](../01-redis-basics/overview.en.md) · **Time:** ~2 h

All outputs were obtained on Redis 8.12.2 (`redis:8`) and redis-py 8.2.0. The examples change permissions in a learning container; do not repeat them on someone else's server.

## Why this matters

Redis was created for a trusted network, and a fresh server lets in anyone who can reach the port: the `default` user needs no password and can do everything. If the port is reachable from outside, a stranger will read, overwrite or wipe all data (`FLUSHALL`) in seconds. So before a production launch you close network access and introduce users with minimal permissions.

## What is open by default

```text
> ACL WHOAMI
"default"
> ACL LIST
1) "user default on nopass sanitize-payload ~* &* +@all"
> CONFIG GET bind
1) "bind"
2) "* -::*"
> CONFIG GET protected-mode
1) "protected-mode"
2) "no"
```

Decoding the user line: `default` is the name, `on` means enabled, `nopass` means no password is needed, `~*` means all keys are available, `&*` all Pub/Sub channels, `+@all` all commands. The `bind` parameter is `* -::*`: the server listens on all interfaces. In the `redis:8` image the protected mode `protected-mode` is off (in an ordinary installation it is on and restricts access from outside until a password or `bind` is set).

> ⚠️ Verify: that `protected-mode` is `yes` by default outside the Docker image and how exactly it restricts access (per the documentation); only the value `no` in the `redis:8` image is confirmed here.

The `learn-redis` container from this course listens only on your machine, but a real server must not be left like this.

## ACL users

**ACL** (Access Control List) describes users with rules. A user is created by `ACL SETUSER`:

```text
> ACL SETUSER app on >s3cret ~app:* &chan:* +@read +@write -@dangerous +set
OK
> ACL GETUSER app
 1) "flags"
 2) 1) "on"
    2) "sanitize-payload"
 3) "passwords"
 4) 1) "1ec1c26b50d5d3c58d9583181af8076655fe00756bf7285940ba3670f99fcba0"
 5) "commands"
 6) "-@all +@read +@write -@dangerous +set"
 7) "keys"
 8) "~app:*"
 9) "channels"
10) "&chan:*"
11) "selectors"
12) (empty array)
```

The main rules:

| Rule | Meaning |
|---|---|
| `on` / `off` | the user is enabled or disabled |
| `>password` | add a password (stored as SHA-256, not in plain text) |
| `nopass` | no password is needed |
| `~pattern` | allow keys by pattern (`~app:*`) |
| `&pattern` | allow Pub/Sub channels |
| `+@category`, `-@category` | allow/deny a command category (`@read`, `@write`, `@dangerous`) |
| `+command`, `-command` | allow/deny a single command |

Rules are applied in order. A new user's commands are denied at first (`-@all`), so the list shows `-@all +@read +@write -@dangerous +set`: first everything is denied, then reads and writes are allowed, then dangerous commands are excluded. The order matters: `+@all -@dangerous` means "everything except dangerous", while `-@dangerous +@all` would bring everything back.

You can log in as a user with `AUTH user password`, and in redis-py with client parameters:

```python
import redis
app = redis.Redis(decode_responses=True, username="app", password="s3cret")
print(app.set("app:1", "x"), app.get("app:1"))
```

```text
True x
```

## What happens when permissions are missing

```python
for cmd in (("GET", "other"), ("FLUSHALL",), ("KEYS", "*"), ("CONFIG", "GET", "maxmemory")):
    try:
        app.execute_command(*cmd)
    except redis.ResponseError as e:
        print(cmd[0], "->", e)
```

```text
GET -> No permissions to access a key
FLUSHALL -> User app has no permissions to run the 'flushall' command
KEYS -> User app has no permissions to run the 'keys' command
CONFIG -> User app has no permissions to run the 'config|get' command
```

Two different reasons for denial: **no permission for the command** and **no permission for the key** (the key `other` does not match the pattern `app:*`). For commands with subcommands the message gives the full name (`config|get`). Even `ACL WHOAMI` is denied for this user: the `@dangerous` category includes `ACL` commands.

## Checking permissions without executing

`ACL DRYRUN` answers whether a command is allowed for a user and executes nothing:

```text
> ACL DRYRUN app GET other
"User app has no permissions to access the 'other' key"
> ACL DRYRUN app GET app:1
OK
> ACL DRYRUN app FLUSHALL
"User app has no permissions to run the 'flushall' command"
```

It is handy for checking the rules before handing a user to an application.

## The denial log: `ACL LOG`

Redis remembers denials:

```text
> ACL LOG 1
1)  1) "count"
    2) (integer) 1
    3) "reason"
    4) "key"
    5) "context"
    6) "toplevel"
    7) "object"
    8) "ro:1"
    9) "username"
   10) "rw"
   11) "age-seconds"
   12) "0.001"
   13) "client-info"
   14) "id=13 addr=172.17.0.1:50160 ..."
```

The `reason` field is the cause (`command`, `key`, `channel`, `auth`), `object` is what was accessed, `username` is who, `count` is how many times in a row. Failed login attempts get into the log with the reason `auth`. The log size is set by `acllog-max-len` (128), and it is cleared with `ACL LOG RESET`.

## Deleting and protecting the `default` user

```text
> ACL DELUSER app
(integer) 1
> ACL DELUSER default
(error) ERR The 'default' user cannot be removed
```

The `default` user cannot be deleted, but it can be changed: give it a password or disable it. Disabling needs care (see the [gotchas](expert.en.md#1-acl-setuser-default-off-locks-the-server-out)): without another user with administrator rights you lose access. The safe order is to create an administrator first, check the login, and only then close `default`.

## What to choose

| Task | Remedy |
|---|---|
| Close the server to strangers | `bind` to the right interface, a firewall, a separate network |
| Different permissions for different applications | separate ACL users and key prefixes |
| Find out why something was denied | `ACL LOG`, `ACL DRYRUN` |
| Generate a strong password | `ACL GENPASS` |
| Channel encryption | TLS (see the [advanced level](advanced.en.md#tls)) |

## Common beginner mistakes

- ❌ Leaving `default` without a password on a server reachable from the network → ✅ close the network and create users.
- ❌ Giving an application `+@all` → ✅ only the needed categories and key patterns.
- ❌ Inventing passwords by hand → ✅ `ACL GENPASS`.
- ❌ Disabling `default` without checking another administrator → ✅ check the login first.
- ❌ Treating ACL as protection from the external network → ✅ it is the second layer after network isolation.

## Related materials

- Back: [13 · Performance and memory](../13-performance-and-memory/overview.en.md). Next: [advanced theory](advanced.en.md).
- [01 · Redis basics](../01-redis-basics/overview.en.md); [Kubernetes](../../../kubernetes/overview.en.md) for storing secrets and network policies.

## Sources

- [ACL](https://redis.io/docs/latest/operate/oss_and_stack/management/security/acl/), [Security](https://redis.io/docs/latest/operate/oss_and_stack/management/security/)
- [`ACL SETUSER`](https://redis.io/docs/latest/commands/acl-setuser/), [`ACL DRYRUN`](https://redis.io/docs/latest/commands/acl-dryrun/), [`ACL LOG`](https://redis.io/docs/latest/commands/acl-log/)
