---
title: "Docker troubleshooting: basics"
lang: en
track: docker
kind: module
doc: basics
slug: 14-troubleshooting
part: 3
tags: [docker,troubleshooting,debugging,docker-logs,docker-inspect,oom,exit-codes,docker-events]
versions: "Docker Engine 29.6"
status: draft
updated: 2026-12-03
---

# Docker troubleshooting: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [module 01](../01-containers-and-docker/advanced.en.md#exit-codes). Output is from real runs.

## A container crashed: status, logs, exit code

```console
$ docker run -d --name learn-crash alpine:3.20 sh -c 'echo starting; echo "fatal: config missing" >&2; exit 2'
$ docker ps -a --filter name=learn-crash --format '{{.Status}}'
Exited (2) <t> ago
$ docker logs learn-crash
fatal: config missing
starting
$ docker exec learn-crash true   # container is not running
Error response from daemon: container <id> …
```

- `docker ps -a` also shows stopped containers: `Exited (2)` — exit code 2.
- `docker logs` printed both lines: first the application's stderr line (`fatal: config missing`), then stdout (`starting`) — `docker logs` prints the streams separately; the cause of the crash is visible in the log.
- `docker exec` into a stopped container gives an error: "container is not running". To look inside the image, run it again with another command, for example `docker run --rm -it --entrypoint sh image`.

## The algorithm

1. `docker ps -a` — the state and the code.
2. `docker logs [--tail N] [-f]` — what the application said.
3. `docker inspect` — `State`, `Config`, `HostConfig`.
4. Reproduce with an interactive shell.
5. Check the environment: network, volumes, variables.

## Common beginner mistakes

- ❌ Restarting without reading logs → ✅ `logs` and the exit code first.
- ❌ `docker exec` into a crashed container → ✅ run the image with a shell.
- ❌ Looking for the cause in Docker when the application crashes → ✅ the exit code and the application log.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [01 · Containers and Docker](../01-containers-and-docker/basics.en.md)

## Sources

- [docker container logs — Docker Docs](https://docs.docker.com/reference/cli/docker/container/logs/)
- [docker container inspect — Docker Docs](https://docs.docker.com/reference/cli/docker/container/inspect/)
- [docker container ls — Docker Docs](https://docs.docker.com/reference/cli/docker/container/ls/)
