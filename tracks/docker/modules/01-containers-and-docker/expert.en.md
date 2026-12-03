---
title: "Containers and Docker: expert"
lang: en
track: docker
kind: module
doc: expert
slug: 01-containers-and-docker
part: 1
tags: [docker,containers,namespaces,cgroups,docker-run,container-lifecycle]
versions: "Docker Engine 29.6 (checked on Docker Desktop, WSL2)"
status: draft
updated: 2026-12-03
---

# Containers and Docker: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). Versions: Docker Engine 29.6.

## Reference

| `docker run` flag | Purpose | Default |
|---|---|---|
| `-d` | background mode | off |
| `-it` | interactive terminal (stdin + tty) | off |
| `--rm` | remove the container after exit | off |
| `--name` | container name | random |
| `-e`, `--env-file` | environment variables | — |
| `-p host:container` | publish a port | none published |
| `--hostname` | host name inside | container id |
| `--memory`, `--cpus` | resource limits | no limits |
| `--restart` | restart policy | `no` |
| `--entrypoint` | replace the image ENTRYPOINT | from the image |
| `--init` | PID 1 is `docker-init`, which forwards signals and reaps zombies | off |
| `--user` | user inside | from the image (often root) |
| `--read-only` | read-only root file system | off |

| Command | Purpose |
|---|---|
| `create`, `start`, `stop`, `kill`, `restart`, `pause` | lifecycle |
| `ps`, `inspect`, `top`, `stats`, `diff` | observation |
| `logs`, `exec`, `cp`, `attach` | working with a running container |
| `rm`, `container prune` | removal |

Container statuses (`State.Status`): `created`, `running`, `paused`, `restarting`, `removing`, `exited`, `dead`.

## Internals

- **Namespaces:** `pid` (own process numbers — your process is PID 1 inside), `net` (own network stack), `mnt` (own mount points), `uts` (host name — which is why `--hostname` works), `ipc`, `user`, `cgroup`.
- **cgroups:** a hierarchy in which the kernel accounts and limits CPU, memory and I/O. The `--memory`/`--cpus` flags are written into `memory.max`/`cpu.max` files (we read them from inside the container).
- **Runtime:** the `dockerd` daemon manages images and networks, delegates the start to `containerd`, which uses a low-level runtime (`runc`) that creates namespaces and cgroups.
- **File system:** an image is a set of read-only layers, a container adds a writable layer on top (copy-on-write). See [module 02](../02-images-and-registries/basics.en.md).
- **Docker Desktop:** on Windows and macOS containers run in a Linux VM; hence `uname -s` is `Linux`.

## Gotchas

### 1. The container exited at once

```console
$ docker run -d alpine:3.20 echo hi
```

`echo` exits — the container is `exited`. For a container to "live", the main process must keep running (`sleep`, a server).

### 2. `docker stop` is not instant

A PID 1 process without a SIGTERM handler ignores the signal: Docker waits 10 s and sends SIGKILL (code 137). Fixes — see [module 03](../03-dockerfile/advanced.en.md): exec form, `--init`.

### 3. The container name is taken

`docker run --name learn-x …` a second time gives a name conflict until the old container is removed (`docker rm`).

### 4. The host port is taken

`-p 8080:80` fails if 8080 is already in use (for example by another container). Pick another host port.

### 5. Error in `docker rm` for a running container

You need `stop` or `rm -f`: otherwise you get `container is running`.

## Trade-offs and alternatives

- **A container or a VM:** speed and density against isolation.
- **Docker or Podman:** Podman is daemonless and rootless by default; the CLI is almost compatible.
- **One container or several processes:** one process per container by default; several — via an init or several containers (module 06 · Compose).
- **Docker or Kubernetes:** Docker runs containers on one host; Kubernetes orchestrates them across a cluster.

## Interview questions

<details><summary>1. How does a container differ from a virtual machine?</summary>

A container has no kernel of its own: it is an isolated process on the host kernel. A VM runs a guest OS with its own kernel on top of a hypervisor. So a container starts faster and is lighter, but the isolation is weaker.

→ [Basics](basics.en.md)

</details>

<details><summary>2. What provides isolation in a container?</summary>

Namespaces (pid, net, mnt, uts, ipc, user, cgroup) limit what a process sees; cgroups limit resource consumption; plus capability restrictions, seccomp and AppArmor/SELinux.

→ [Reference](expert.en.md#reference)

</details>

<details><summary>3. When does a container exit?</summary>

When its main process (PID 1) exits. If the command exits at once, the container goes to `exited` at once.

→ [Basics](basics.en.md#background-containers-and-the-lifecycle)

</details>

<details><summary>4. What does exit code 137 mean?</summary>

128 + 9: the process was killed by SIGKILL — `docker kill`, a `docker stop` timeout or the OOM killer.

→ [Advanced](advanced.en.md#exit-codes)

</details>

<details><summary>5. What is the difference between `docker run` and `docker exec`?</summary>

`run` creates a new container from an image and runs a command in it; `exec` runs an extra command in an already running container.

→ [Basics](basics.en.md#background-containers-and-the-lifecycle)

</details>

<details><summary>6. Gotcha: `docker run -d alpine echo hi` — is the container running?</summary>

No. `echo` exits at once, the container goes to `exited`; the output stays in `docker logs`.

→ [Basics](basics.en.md)

</details>

<details><summary>7. What does `docker stop` do?</summary>

Sends SIGTERM to the main process, waits for the timeout (10 s by default, `-t`), then sends SIGKILL.

→ [Basics](basics.en.md#background-containers-and-the-lifecycle)

</details>

<details><summary>8. Gotcha: `uname -s` in a container on Windows prints `Linux`. Why?</summary>

Docker Desktop runs containers in a Linux VM (WSL2), and the containers use its kernel.

→ [Basics](basics.en.md#what-the-process-sees-inside)

</details>

<details><summary>9. How does `--restart unless-stopped` differ from `always`?</summary>

Both restart the container after a failure and after the daemon restarts, but `unless-stopped` does not bring back a container that was stopped manually.

→ [Advanced](advanced.en.md#restart-policies)

</details>

<details><summary>10. Are files written into a container kept after it is removed?</summary>

No: the writable layer is deleted with the container. For data you need volumes or a bind mount.

→ [Advanced](advanced.en.md#ephemerality-and-cleanup)

</details>

<details><summary>11. What does `-p 8080:80` mean?</summary>

Port 8080 of the host is forwarded to port 80 of the container. The format is `host:container`.

→ [Basics](basics.en.md#publishing-ports)

</details>

<details><summary>12. How to limit container memory and what happens on excess?</summary>

`--memory=64m`: the kernel sets `memory.max` in the cgroup; on excess the process is killed by the OOM killer, exit code 137.

→ [Advanced](advanced.en.md#resource-limits)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)
- In Kubernetes: [Containers](../../../kubernetes/modules/01-containers/overview.en.md)
- Foundation: the [Linux track](../../../linux/overview.en.md)

## Sources

- [Docker Engine overview — Docker Docs](https://docs.docker.com/engine/)
- [Resource constraints — Docker Docs](https://docs.docker.com/engine/containers/resource_constraints/)
- [namespaces(7) — Linux man page](https://man7.org/linux/man-pages/man7/namespaces.7.html)
- [cgroups(7) — Linux man page](https://man7.org/linux/man-pages/man7/cgroups.7.html)
