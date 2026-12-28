---
title: "Practicum: security and operations"
lang: en
track: redis
kind: module
doc: practice
slug: 14-security-and-operations
part: 3
tags: [redis, security, acl, authentication, permissions]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-28
---

# Practicum: security and operations

🌐 [Русский](practice.ru.md) · **English**

An ACL user with minimal rights, checking permissions, the denial log and disabling the default user. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

Docker is required. The server runs in its own container `redis-practice` with no published ports and commands are executed by the `redis-cli` inside it. The `--no-raw` option keeps the replies looking as they do in the interactive console.

```bash
export MSYS_NO_PATHCONV=1      # Git Bash on Windows: do not rewrite paths inside containers
docker run -d --name redis-practice redis:8 > /dev/null
r() { docker exec -i redis-practice redis-cli --no-raw "$@"; }
until r PING > /dev/null 2>&1; do sleep 1; done; r PING
```

```text
PONG
```

## Part 1. What is open now

```bash
r ACL WHOAMI
r ACL LIST
r CONFIG GET protected-mode
```

```text
"default"
1) "user default on nopass sanitize-payload ~* &* +@all"
1) "protected-mode"
2) "no"
```

## Part 2. An application user

The password `s3cret` is for practice.

```bash
r ACL SETUSER app on '>s3cret' '~app:*' '&chan:*' +@read +@write -@dangerous
r ACL DRYRUN app GET app:1
r ACL DRYRUN app GET other
r ACL DRYRUN app FLUSHALL
a() { docker exec -i redis-practice redis-cli --no-raw --user app --pass s3cret --no-auth-warning "$@"; }
a SET app:1 ok
a GET other
a CONFIG GET save
r ACL LOG 1 | head -12
```

```text
OK
OK
"User app has no permissions to access the 'other' key"
"User app has no permissions to run the 'flushall' command"
OK
(error) NOPERM No permissions to access a key
(error) NOPERM User app has no permissions to run the 'config|get' command
1)  1) "count"
    2) (integer) 1
    3) "reason"
    4) "command"
    5) "context"
    6) "toplevel"
    7) "object"
    8) "config|get"
    9) "username"
   10) "app"
   11) "age-seconds"
   12) "0.52"
```

## Part 3. Disabling the default user

Create an administrator first, otherwise nobody can manage the server.

```bash
r ACL SETUSER admin on '>admin-secret' '~*' '&*' +@all
r ACL SETUSER default off
r PING
docker exec -i redis-practice redis-cli --no-raw --user admin --pass admin-secret --no-auth-warning PING
docker exec -i redis-practice redis-cli --no-raw --user admin --pass admin-secret --no-auth-warning ACL SETUSER default on
r PING
```

```text
OK
OK
(error) NOAUTH Authentication required.
PONG
OK
PONG
```

## Cleaning up

```bash
docker rm -f -v redis-practice
```

```text
redis-practice
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
