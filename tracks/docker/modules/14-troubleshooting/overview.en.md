---
title: "Docker troubleshooting"
lang: en
track: docker
kind: module
doc: overview
slug: 14-troubleshooting
part: 3
levels: [1, 2, 3, 4]
tags: [docker,troubleshooting,debugging,docker-logs,docker-inspect,oom,exit-codes,docker-events]
versions: "Docker Engine 29.6"
status: draft
updated: 2026-12-28
---

# Docker troubleshooting

🌐 [Русский](overview.ru.md) · **English**

> Most container problems are solved by three questions: what the logs say, what the exit code is and what `inspect` shows.

## In short

The diagnostic order: **status** (`docker ps -a`), **logs** (`docker logs`), **exit code and cause** (`docker inspect`: `ExitCode`, `OOMKilled`), **state from inside** (`docker exec`, `docker top`), **events** (`docker events`) and **resources** (`docker system df`, `docker stats`). Typical causes: an application crash, running out of memory (OOM), port and name conflicts, wrong configuration.

## Key ideas

- **The exit code** hints at the cause: 1/2 — an application error, 126/127 — the command, 137 — SIGKILL or OOM.
- **`OOMKilled`:** `docker inspect` shows whether the process was killed because of memory.
- **Logs remain after exit:** `docker logs` reads them for a stopped container too.
- **`exec` works only in a running container:** for a crashed one, read the logs and run the image with another command.
- **Conflicts:** a taken host port, a taken name.
- **Events:** `docker events` shows what happened.

## Minimal example

```console
$ docker run -d --name learn-oom --memory 20m --memory-swap 20m python:3.12-alpine \
    python -c "x = bytearray(200*1024*1024); print(len(x))"
$ docker inspect -f 'status={{.State.Status}} exit={{.State.ExitCode}} oom={{.State.OOMKilled}}' learn-oom
status=exited exit=137 oom=true
```

Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Symptom | Where to look |
|---|---|
| The container is `Exited` at once | `docker logs`, `ExitCode` |
| Code 137 | `OOMKilled`, a `docker stop` timeout |
| `port is already allocated` | `docker ps`, another port |
| No network between containers | network and DNS ([module 05](../05-networking/overview.en.md)) |
| The disk is full | `docker system df` |

- ❌ Do not restart a container blindly: logs and the exit code first.

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | status, logs, exit code, `exec` |
| [2. Advanced theory](advanced.en.md) | OOM, conflicts, events, disk space |
| [3. Expert theory](expert.en.md) | command reference, a checklist, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn docker 14-troubleshooting level 5` |
| 6. Tests | not created yet — `/learn docker 14-troubleshooting level 6` |

## Related materials

- Before: [01 · Containers and Docker](../01-containers-and-docker/overview.en.md), [10 · Runtime configuration](../10-runtime-configuration/overview.en.md)
- Next: [15 · Multi-platform and supply chain](../15-multi-platform-and-supply-chain/overview.en.md)
- In Kubernetes: [Troubleshooting](../../../kubernetes/modules/21-troubleshooting/overview.en.md)
- [lazydocker](../../tools/lazydocker/overview.en.md)
