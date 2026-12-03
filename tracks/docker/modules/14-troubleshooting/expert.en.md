---
title: "Docker troubleshooting: expert"
lang: en
track: docker
kind: module
doc: expert
slug: 14-troubleshooting
part: 3
tags: [docker,troubleshooting,debugging,docker-logs,docker-inspect,oom,exit-codes,docker-events]
versions: "Docker Engine 29.6"
status: draft
updated: 2026-12-03
---

# Docker troubleshooting: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). Versions: Docker Engine 29.6.

## Reference

| Command | What it shows |
|---|---|
| `docker ps -a` | all containers and their status |
| `docker logs [--tail] [-f] [--since]` | the output of the main process |
| `docker inspect -f '{{…}}'` | `State.ExitCode`, `State.OOMKilled`, `State.Health`, `HostConfig`, `NetworkSettings` |
| `docker top` | the container's processes |
| `docker stats [--no-stream]` | CPU, memory, network |
| `docker diff` | file system changes |
| `docker events` | daemon events |
| `docker system df` | disk usage |
| `docker exec -it … sh` | a shell in a running container |
| `docker run --rm -it --entrypoint sh image` | a shell in an image |
| `docker port` | published ports |
| `docker network inspect` | attached containers and addresses |

The checklist: exit code → logs → `OOMKilled` → configuration (`inspect`) → network → volumes → host resources.

## Internals

- **The container state** is stored in the Engine; `inspect` outputs its JSON.
- **OOM:** the kernel kills the process when `memory.max` in the cgroup is exceeded; the Engine records the `OOMKilled` flag.
- **Logs:** the driver (`json-file` by default) stores stdout/stderr apart from the container file system.
- **Events:** the Engine publishes a stream of events (create, start, die, oom and so on).

## Gotchas

### 1. Code 137 is not always OOM

It is also `kill` and a `stop` timeout; check `OOMKilled`.

### 2. Logs vanish on `docker rm`

To keep logs use an external collector.

### 3. `Created` after a network error

The container is created but not started: an error while configuring the network; remove it.

### 4. Diagnostics on Docker Desktop

Docker files are inside the VM: the path `/var/lib/docker` is not visible on a Windows host.

### 5. Limits of `exec`

For images without a shell (`scratch`, distroless) `exec sh` does not work; use a debug image or `docker cp`.

## Trade-offs and alternatives

- **Debug images or a shell in production:** convenience against attack surface.
- **Logs in Docker or an external collector:** simplicity against long-term storage.
- **Manual diagnostics or monitoring:** speed of investigation against automation.

## Interview questions

<details><summary>1. A container is `Exited` at once. What to do?</summary>

`docker ps -a` (the code), `docker logs` (the cause), `docker inspect` (`ExitCode`, `OOMKilled`), then reproduce with a shell.

→ [Basics](basics.en.md#the-algorithm)

</details>

<details><summary>2. How to look inside an image if the container crashes on start?</summary>

Run the image with another command: `docker run --rm -it --entrypoint sh image`.

→ [Basics](basics.en.md#a-container-crashed-status-logs-exit-code)

</details>

<details><summary>3. What does code 137 mean and how to tell OOM?</summary>

137 = SIGKILL; OOM is confirmed by `docker inspect -f '{{.State.OOMKilled}}'`.

→ [Advanced](advanced.en.md#out-of-memory-oom)

</details>

<details><summary>4. Can you read the logs of a stopped container?</summary>

Yes, `docker logs` works for stopped ones (until the container is removed).

→ [Basics](basics.en.md#a-container-crashed-status-logs-exit-code)

</details>

<details><summary>5. Why does `docker exec` into a crashed container not work?</summary>

`exec` runs in a running container; a stopped one has no processes.

→ [Basics](basics.en.md#a-container-crashed-status-logs-exit-code)

</details>

<details><summary>6. What does `port is already allocated` mean?</summary>

The host port is already taken by another process or container; choose another port.

→ [Advanced](advanced.en.md#port-and-name-conflicts)

</details>

<details><summary>7. What remains after a failed `docker run` because of a port?</summary>

A container in the `Created` state; it must be removed.

→ [Advanced](advanced.en.md#port-and-name-conflicts)

</details>

<details><summary>8. How to find out what takes disk space?</summary>

`docker system df` by category (Images, Containers, Local Volumes, Build Cache).

→ [Advanced](advanced.en.md#events-and-disk-space)

</details>

<details><summary>9. How to see daemon events?</summary>

`docker events` with filters by type, event and time.

→ [Advanced](advanced.en.md#events-and-disk-space)

</details>

<details><summary>10. An application does not 'see' a neighbor by name. Where to look?</summary>

The network: names are resolved only in a user-defined network (see module 05).

→ [Expert](expert.en.md#reference)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)
- In Kubernetes: [Troubleshooting](../../../kubernetes/modules/21-troubleshooting/overview.en.md)

## Sources

- [docker container inspect — Docker Docs](https://docs.docker.com/reference/cli/docker/container/inspect/)
- [docker events — Docker Docs](https://docs.docker.com/reference/cli/docker/system/events/)
- [Troubleshoot Docker Engine — Docker Docs](https://docs.docker.com/engine/daemon/troubleshoot/)
