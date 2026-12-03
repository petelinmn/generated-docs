---
title: "Docker internals: expert"
lang: en
track: docker
kind: module
doc: expert
slug: 12-internals
part: 3
tags: [docker,internals,namespaces,cgroups,overlayfs,runc,containerd,oci]
versions: "Docker Engine 29.6 (containerd image store, runc, cgroup v2)"
status: draft
updated: 2026-12-03
---

# Docker internals: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). Versions: Docker Engine 29.6, runc, containerd, cgroup v2.

## Reference

| Kernel mechanism | What it gives | Where it is visible |
|---|---|---|
| `pid` namespace | its own process numbering | `ps` inside |
| `net` namespace | its own interfaces and routes | `ip addr`, `/proc/self/ns/net` |
| `mnt` namespace | its own mount points | `/proc/self/mountinfo` |
| `uts` namespace | its own host name | `hostname` |
| `ipc`, `time`, `cgroup`, `user` | isolation of IPC, time, cgroup view, UIDs | `/proc/self/ns` |
| cgroups v2 | accounting and limits of CPU, memory, I/O | `/sys/fs/cgroup` |
| overlayfs | a layered FS | `mountinfo` |
| capabilities | splitting root's rights | `CapEff` |
| seccomp | a system call filter | `Operation not permitted` |

| OCI specification | What it describes |
|---|---|
| Image Spec | the image format: manifest, configuration, layers |
| Runtime Spec | container configuration and lifecycle for the runtime |
| Distribution Spec | the registry HTTP API |

## Internals

- **Runtime configuration:** `containerd` builds an OCI specification (JSON: namespaces, cgroup, mounts, capabilities, seccomp) and passes it to `runc`.
- **Image → rootfs:** layers are unpacked by a snapshotter and combined by overlayfs (lowerdir — image layers, upperdir — the writable layer).
- **shim:** a small intermediary process works between `containerd` and `runc`, which allows restarting the daemon without stopping containers.
- **Other runtimes:** gVisor and Kata Containers replace `runc`, strengthening isolation.

## Gotchas

### 1. A "container" is not an object in the kernel

The kernel has no "container" entity: it is a set of namespaces, a cgroup and restrictions on an ordinary process.

### 2. cgroup visibility

Inside a container `/proc/self/cgroup` shows `0::/`, but on the host it is a path under the Docker hierarchy.

### 3. Storage depends on the version

The storage driver (`overlay2` or a containerd snapshotter) depends on the Docker version and settings.

### 4. A shared kernel

A kernel vulnerability affects all containers of the host; for strong isolation use VMs or sandbox runtimes.

### 5. Docker Desktop

On Windows and macOS kernel commands are visible inside the VM, not on the host.

## Trade-offs and alternatives

- **runc or gVisor/Kata:** speed and compatibility against isolation.
- **Docker or Podman/containerd directly:** convenience and ecosystem against minimalism and no daemon.
- **overlayfs or other snapshotters:** performance and support.

## Interview questions

<details><summary>1. What does Docker consist of?</summary>

The `docker` CLI, the `dockerd` daemon, the `containerd` manager and the `runc` runtime.

→ [Basics](basics.en.md#components)

</details>

<details><summary>2. What does `runc` do?</summary>

Creates namespaces and a cgroup per the OCI specification and starts the container process.

→ [Advanced](advanced.en.md#the-start-up-lifecycle)

</details>

<details><summary>3. Which namespaces does a container have?</summary>

`cgroup`, `ipc`, `mnt`, `net`, `pid`, `time`, `user`, `uts` (and `*_for_children`).

→ [Basics](basics.en.md#components)

</details>

<details><summary>4. What does `/proc/self/cgroup` show inside a container on cgroup v2?</summary>

`0::/` — the root of its own cgroup.

→ [Basics](basics.en.md#components)

</details>

<details><summary>5. What file system is the container root?</summary>

`overlay` (overlayfs): read-only image layers plus a writable layer.

→ [Basics](basics.en.md#components)

</details>

<details><summary>6. How do two containers share a network?</summary>

`--network container:name` — a shared net namespace; `uts` stays different.

→ [Advanced](advanced.en.md#shared-namespaces)

</details>

<details><summary>7. Why does `unshare` not work in an ordinary container?</summary>

No `CAP_SYS_ADMIN` and the seccomp profile forbids the call; in a disposable `--privileged` one it works.

→ [Advanced](advanced.en.md#creating-a-namespace-by-hand-unshare)

</details>

<details><summary>8. What is OCI?</summary>

Open specifications: the image format, the runtime and image distribution.

→ [Expert](expert.en.md#reference)

</details>

<details><summary>9. Where are images stored in Docker 29?</summary>

In our environment — in the containerd store (`storage=overlayfs`).

→ [Basics](basics.en.md#components)

</details>

<details><summary>10. Why is `uname -s` in a container on Windows Linux?</summary>

Docker Desktop runs containers in a Linux VM (WSL2); the kernel is shared with the VM.

→ [Basics](basics.en.md#common-beginner-mistakes)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)
- In Kubernetes: [Containers](../../../kubernetes/modules/01-containers/overview.en.md)
- Foundation: the [Linux track](../../../linux/overview.en.md)

## Sources

- [OCI Runtime Specification](https://github.com/opencontainers/runtime-spec/blob/main/spec.md)
- [OCI Image Format Specification](https://github.com/opencontainers/image-spec/blob/main/spec.md)
- [overlayfs — Linux kernel documentation](https://docs.kernel.org/filesystems/overlayfs.html)
- [cgroups v2 — Linux kernel documentation](https://docs.kernel.org/admin-guide/cgroup-v2.html)
