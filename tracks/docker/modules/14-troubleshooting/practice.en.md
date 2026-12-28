---
title: "Practicum: troubleshooting"
lang: en
track: docker
kind: module
doc: practice
slug: 14-troubleshooting
part: 3
tags: [docker,troubleshooting,debugging,docker-logs,docker-inspect,oom,exit-codes,docker-events]
versions: "Docker Engine 29.6"
status: draft
updated: 2026-12-28
---

# Practicum: troubleshooting

🌐 [Русский](practice.ru.md) · **English**

A crashed container, running out of memory, port and name conflicts, events and disk space. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

```bash
docker pull -q alpine:3.20
docker pull -q nginx:1.27-alpine
```

```text
docker.io/library/alpine:3.20
docker.io/library/nginx:1.27-alpine
```

## Part 1. A container exits at once

```bash
docker run -d --name learn-crash alpine:3.20 sh -c 'echo starting; echo "fatal: config missing" >&2; exit 2'
sleep 1
docker ps -a --filter name=learn-crash --format '{{.Status}}'          # the exit code
docker logs learn-crash                                                # the reason is in the logs
docker exec learn-crash true                                           # exec needs a running container
```

```text
<id>
Exited (2) 1 second ago
fatal: config missing
starting
Error response from daemon: container <id> is not running
```

To look inside a crashed container, copy files out of it or make an image from it.

```bash
docker commit learn-crash learn/crash-debug:1
MSYS_NO_PATHCONV=1 docker run --rm learn/crash-debug:1 cat /etc/alpine-release
```

```text
sha256:<id>
3.20.10
```

## Part 2. Out of memory

```bash
docker run --name learn-oom --memory 16m --memory-swap 16m alpine:3.20 sh -c 'x=a; while true; do x=$x$x; done'
docker inspect -f 'exit={{.State.ExitCode}} oom={{.State.OOMKilled}}' learn-oom
```

```text
exit=137 oom=true
```

**Check:** code 137 and `oom=true`; code 137 without `oom=true` means SIGKILL for another reason.

## Part 3. A port and a name conflict

```bash
docker run -d --name learn-p1 -p 18087:80 nginx:1.27-alpine
docker run -d --name learn-p2 -p 18087:80 nginx:1.27-alpine           # port is already allocated
docker run -d --name learn-p1 nginx:1.27-alpine                       # name is already in use
docker ps -a --filter name=learn-p1 --filter name=learn-p2 --format '{{.Names}} {{.State}}'
```

```text
<id>
<id>
docker: Error response from daemon: failed to set up container networking: driver failed programming external connectivity on endpoint learn-p2 (<id>): Bind ...

Run 'docker run --help' for more information
docker: Error response from daemon: Conflict. The container name "/learn-p1" is already in use by container "<id>". You have to remove (or rename) that conta...

Run 'docker run --help' for more information
learn-p2 created
learn-p1 running
```

## Part 4. Events and disk space

```bash
docker events --since 2m --until 0s --filter container=learn-oom --format '{{.Action}} {{index .Actor.Attributes "exitCode"}}'
```

```text
create
attach
start
oom
die 137
destroy
create
attach
start
oom
die 137
```

```bash
docker system df          # images, containers, volumes and build cache: what takes space
```

## Cleaning up

```bash
docker rm -f learn-crash learn-oom learn-p1 learn-p2
docker rmi learn/crash-debug:1 > /dev/null && echo removed
```

```text
learn-crash
learn-oom
learn-p1
learn-p2
removed
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
