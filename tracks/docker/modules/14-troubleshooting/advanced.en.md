---
title: "Docker troubleshooting: advanced"
lang: en
track: docker
kind: module
doc: advanced
slug: 14-troubleshooting
part: 3
tags: [docker,troubleshooting,debugging,docker-logs,docker-inspect,oom,exit-codes,docker-events]
versions: "Docker Engine 29.6"
status: draft
updated: 2026-12-28
---

# Docker troubleshooting: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basics](basics.en.md). Output is from real runs.

## Out of memory (OOM)

```console
$ docker run -d --name learn-oom --memory 20m --memory-swap 20m python:3.12-alpine \
    python -c "x = bytearray(200*1024*1024); print(len(x))"
$ docker inspect -f 'status={{.State.Status}} exit={{.State.ExitCode}} oom={{.State.OOMKilled}}' learn-oom
status=exited exit=137 oom=true
```

The process tried to allocate 200 MiB with a limit of 20 MiB: the kernel killed it, exit code `137`, `OOMKilled=true`. Code 137 also appears after `docker kill`/a `stop` timeout, so look at `OOMKilled`. Solutions: raise the limit, reduce the application's consumption, check for leaks.

## Port and name conflicts

```console
$ docker run -d --name learn-p1 -p 18095:80 nginx:1.27-alpine
$ docker run -d --name learn-p2 -p 18095:80 nginx:1.27-alpine   # same host port
docker: Error response from daemon: failed to set up container networking: driver failed programming external connectivity on endpoint learn-p2 (<id>): Bind for 0.0.0.0:18095 failed: port is already allocated
$ docker ps -a --filter name=learn-p --format '{{.Names}} {{.Status}}'
learn-p2 Created
learn-p1 Up 2 seconds
$ docker run -d --name learn-p1 alpine:3.20 sleep 1   # same name
docker: Error response from daemon: Conflict. The container name "/learn-p1" is already in use by container "<id>". You have to remove (or rename) that container to be able to reuse that name.
```

- With a taken host port `docker run` failed with `port is already allocated`; the second container stayed in the `Created` state and must be removed.
- A container name is unique: reusing it gives `Conflict`; remove the old container (`docker rm`) or choose another name.

## Events and disk space

- `docker events --since 2m --filter type=container --filter event=die` shows container terminations over an interval (the format is set with `--format`).
- `docker system df` shows disk usage by category: `Images`, `Containers`, `Local Volumes`, `Build Cache`.
- Clean up by names and prefixes; do not use broad `prune` commands on a shared machine.

## Best practices

- Logs to stdout/stderr, clear configuration error messages.
- Resource limits and `OOMKilled` monitoring.
- Unique names and free ports (random ports in tests).
- A diagnostic routine: `ps -a` → `logs` → `inspect`.

## Common mistakes

- ❌ Assuming 137 is always OOM → ✅ check `OOMKilled`.
- ❌ Leaving `Created` containers after an error → ✅ `docker rm`.
- ❌ Not watching the disk → ✅ `docker system df`.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)

## Sources

- [docker system df — Docker Docs](https://docs.docker.com/reference/cli/docker/system/df/)
- [docker events — Docker Docs](https://docs.docker.com/reference/cli/docker/system/events/)
- [Resource constraints — Docker Docs](https://docs.docker.com/engine/containers/resource_constraints/)
