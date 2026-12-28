---
title: "Docker internals: advanced"
lang: en
track: docker
kind: module
doc: advanced
slug: 12-internals
part: 3
tags: [docker,internals,namespaces,cgroups,overlayfs,runc,containerd,oci]
versions: "Docker Engine 29.6 (containerd image store, runc, cgroup v2)"
status: draft
updated: 2026-12-28
---

# Docker internals: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basics](basics.en.md). Output is from real runs.

## Shared namespaces

```console
$ docker run -d --name learn-a alpine:3.20 sleep 300
$ docker run -d --name learn-b --network container:learn-a alpine:3.20 sleep 300
$ # compare readlink /proc/self/ns/net and /proc/self/ns/uts inside both containers
net namespace: same
uts namespace: different
```

The `--network container:learn-a` flag starts the second container in the same network namespace: both `/proc/self/ns/net` links matched, while the containers' `uts` differ (each has its own host name). This is how "sidecar" containers work, and in Kubernetes containers of one pod share the network.

## Creating a namespace by hand: unshare

```console
$ docker run --rm --privileged alpine:3.20 unshare --pid --fork --mount-proc ps   # disposable container only
PID USER TIME COMMAND
 1 root 0:00 ps
$ docker run --rm alpine:3.20 unshare --pid --fork ps   # without extra privileges
unshare: unshare(0x20000000): Operation not permitted
```

> ⚠️ Warning: the command with `--privileged` was run in a disposable container; do not use `--privileged` on a shared machine.

`unshare --pid --fork --mount-proc` creates a new PID namespace: `ps` saw only itself (PID 1). Without extra rights the `unshare` system call that creates namespaces is rejected (`Operation not permitted`): the seccomp profile and the lack of `CAP_SYS_ADMIN` protect against this. It shows that namespaces are ordinary kernel features, and Docker just uses them and restricts access.

## The start-up lifecycle

1. `docker run` → a request to the `dockerd` API.
2. `dockerd` prepares the image (pulls if needed), network and volumes.
3. `containerd` creates a task and calls `runc`.
4. `runc` creates namespaces and a cgroup, mounts the overlay, applies limits, capabilities and seccomp, starts the process.
5. The main process becomes PID 1 in its own namespace.

## Best practices

- For debugging enter the container's namespace (`docker exec`) rather than guessing.
- Do not give containers `SYS_ADMIN` or `--privileged`.
- Know the differences between Docker Desktop (a Linux VM) and a Linux host.

## Common mistakes

- ❌ Thinking `--privileged` is harmless → ✅ it removes key isolation barriers.
- ❌ Looking for container files on a Windows host → ✅ they are inside the VM.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)

## Sources

- [namespaces(7) — Linux man page](https://man7.org/linux/man-pages/man7/namespaces.7.html)
- [unshare(1) — Linux man page](https://man7.org/linux/man-pages/man1/unshare.1.html)
- [Seccomp security profiles — Docker Docs](https://docs.docker.com/engine/security/seccomp/)
