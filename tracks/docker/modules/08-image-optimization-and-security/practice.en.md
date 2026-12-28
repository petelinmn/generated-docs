---
title: "Practicum: image size and security"
lang: en
track: docker
kind: module
doc: practice
slug: 08-image-optimization-and-security
part: 2
tags: [docker,image-size,non-root,read-only,capabilities,hardening,least-privilege]
versions: "Docker Engine 29.6"
status: draft
updated: 2026-12-28
---

# Practicum: image size and security

🌐 [Русский](practice.ru.md) · **English**

The size of base images, running as non-root, dropping capabilities and a read-only file system. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

```bash
docker pull -q alpine:3.20
docker pull -q python:3.12-alpine
docker pull -q python:3.12-slim
mkdir -p /tmp/docker08 && cd /tmp/docker08
```

```text
docker.io/library/alpine:3.20
docker.io/library/python:3.12-alpine
docker.io/library/python:3.12-slim
```

## Part 1. Size starts with the base image

```bash
for i in alpine:3.20 python:3.12-alpine python:3.12-slim; do echo "$i: $(( $(docker image inspect $i --format '{{.Size}}') / 1048576 )) MiB"; done
```

```text
alpine:3.20: 3 MiB
python:3.12-alpine: 17 MiB
python:3.12-slim: 41 MiB
```

## Part 2. Not root

```bash
printf 'FROM alpine:3.20\nRUN adduser -D -u 10001 appuser\nUSER 10001\nCMD ["id"]\n' > Dockerfile
docker build -q -t learn/nonroot:1 .
docker run --rm alpine:3.20 id -u                  # default: 0, root
docker run --rm learn/nonroot:1 id                 # the user from USER
MSYS_NO_PATHCONV=1 docker run --rm learn/nonroot:1 sh -c 'echo x > /etc/f'     # expect: Permission denied
```

```text
sha256:<id>
0
uid=10001(appuser) gid=10001(appuser) groups=10001(appuser)
sh: can't create /etc/f: Permission denied
```

## Part 3. Capabilities

```bash
docker run --rm alpine:3.20 sh -c 'touch f && chown 1:1 f && echo "chown ok"'
docker run --rm --cap-drop ALL alpine:3.20 sh -c 'touch f && chown 1:1 f && echo "chown ok"'          # expect: Operation not permitted
docker run --rm --cap-drop ALL --cap-add CHOWN alpine:3.20 sh -c 'touch f && chown 1:1 f && echo "chown ok"'
docker run --rm --security-opt no-new-privileges alpine:3.20 grep NoNewPrivs proc/self/status
```

```text
chown ok
chown: f: Operation not permitted
chown ok
NoNewPrivs:	1
```

## Part 4. Read-only

```bash
MSYS_NO_PATHCONV=1 docker run --rm --read-only alpine:3.20 sh -c 'echo x > /f'                       # expect: Read-only file system
MSYS_NO_PATHCONV=1 docker run --rm --read-only --tmpfs /tmp alpine:3.20 sh -c 'echo x > /tmp/f && echo ok'
```

```text
sh: can't create /f: Read-only file system
ok
```

**Check:** writing to `/` is refused, writing to the `tmpfs` works.

## Cleaning up

```bash
docker rmi learn/nonroot:1 >/dev/null && echo removed
cd ~ && rm -rf /tmp/docker08
```

```text
removed
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
