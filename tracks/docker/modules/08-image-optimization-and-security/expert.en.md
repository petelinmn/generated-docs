---
title: "Image optimization and security: expert"
lang: en
track: docker
kind: module
doc: expert
slug: 08-image-optimization-and-security
part: 2
tags: [docker,image-size,non-root,read-only,capabilities,hardening,least-privilege]
versions: "Docker Engine 29.6"
status: draft
updated: 2026-12-03
---

# Image optimization and security: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). Versions: Docker Engine 29.6.

## Reference

| Flag / instruction | Purpose |
|---|---|
| `USER uid[:gid]` | user for the next steps and the run |
| `--user` | override the user at run time |
| `--read-only` | a read-only root file system |
| `--tmpfs path` | in-memory writing for temporary files |
| `--cap-drop`, `--cap-add` | remove/add capabilities |
| `--security-opt` | `no-new-privileges`, `seccomp=…`, `apparmor=…` |
| `--pids-limit` | limit the number of processes |
| `--privileged` | almost all host rights (avoid) |
| `--userns-remap` (daemon) | map container root to an unprivileged host user |

## Internals

- **Capabilities:** the kernel splits root's privileges into separate bits; the `CapEff` field in `/proc/self/status` shows the effective ones. Docker keeps a trimmed set by default.
- **seccomp:** a system call filter; the default profile blocks dangerous calls.
- **User namespace:** when enabled, container root is mapped to an ordinary host user; it is off by default, and container UID 0 is host UID 0 (with a limited set of rights).
- **Rootless mode:** the daemon and containers run without root on the host.
- **Size:** image size is the sum of layers; deleting files in a later layer does not shrink it ([module 03](../03-dockerfile/expert.en.md)).

## Gotchas

### 1. Unreadable files after `USER`

Files copied as root may be inaccessible to the user; use `COPY --chown`.

### 2. Ports below 1024

An unprivileged process cannot bind a port < 1024 without the needed capability; listen on a high port and forward with `-p`.

### 3. `--read-only` and writes to `/tmp`

Many programs write to temporary directories: add `--tmpfs /tmp` or a volume.

### 4. Dropping capabilities breaks a program

Start with `--cap-drop ALL` and add capabilities one by one until it works.

### 5. Alpine and glibc

Prebuilt binaries and Python wheels for glibc may require building from source on Alpine.

## Trade-offs and alternatives

- **alpine, slim or distroless:** size and attack surface against compatibility and ease of debugging.
- **Rootless Docker or Podman:** host security against feature compatibility.
- **Strict profiles or simplicity:** security against configuration effort.

## Interview questions

<details><summary>1. Why not run a process as root in a container?</summary>

A compromise of the application gives root rights inside the container, which makes escaping it and corrupting data easier.

→ [Basics](basics.en.md#running-as-non-root)

</details>

<details><summary>2. How to run a process as non-root?</summary>

`USER` in the Dockerfile (preferably a numeric UID) or `--user` at run time.

→ [Basics](basics.en.md#running-as-non-root)

</details>

<details><summary>3. What does `--read-only` do?</summary>

Makes the root file system read-only; writing remains in volumes and tmpfs.

→ [Basics](basics.en.md#a-read-only-file-system)

</details>

<details><summary>4. What are capabilities?</summary>

A split of root's rights into separate kernel capabilities (changing owner, binding ports < 1024 and so on).

→ [Advanced](advanced.en.md#kernel-capabilities)

</details>

<details><summary>5. What does `--cap-drop ALL` do?</summary>

Removes all capabilities: for example `chown` of someone else's file gives `Operation not permitted`.

→ [Advanced](advanced.en.md#kernel-capabilities)

</details>

<details><summary>6. Why is `--privileged` dangerous?</summary>

It gives a container almost all host rights and access to devices; the isolation boundary practically disappears.

→ [Advanced](advanced.en.md#extra-protections)

</details>

<details><summary>7. Why is mounting `docker.sock` into a container dangerous?</summary>

Access to the Docker API is equivalent to root on the host: a privileged container can be started.

→ [Advanced](advanced.en.md#extra-protections)

</details>

<details><summary>8. What does `no-new-privileges` do?</summary>

Forbids a process from gaining new rights (for example through setuid binaries).

→ [Advanced](advanced.en.md#extra-protections)

</details>

<details><summary>9. Alpine or slim: how to choose?</summary>

Alpine is smaller (musl), but binary packages built for glibc may not work; slim is Debian (glibc) and more compatible. Measure and test.

→ [Basics](basics.en.md#base-image-size)

</details>

<details><summary>10. Why scan images?</summary>

To find known vulnerabilities in packages and rebuild the image in time.

→ [Advanced](advanced.en.md#scanning-and-updates)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)
- In Kubernetes: [Security](../../../kubernetes/modules/17-security/overview.en.md)
- Foundation: the [Linux track](../../../linux/overview.en.md)

## Sources

- [Docker security — Docker Docs](https://docs.docker.com/engine/security/)
- [Seccomp security profiles — Docker Docs](https://docs.docker.com/engine/security/seccomp/)
- [Rootless mode — Docker Docs](https://docs.docker.com/engine/security/rootless/)
- [User namespace remap — Docker Docs](https://docs.docker.com/engine/security/userns-remap/)
