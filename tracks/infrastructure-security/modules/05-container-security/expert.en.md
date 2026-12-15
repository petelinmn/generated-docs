---
title: "Container security: expert"
lang: en
track: infrastructure-security
kind: module
doc: expert
slug: 05-container-security
part: 1
tags: [container-security, linux-capabilities, seccomp, namespaces, rootless, no-new-privs, dockerfile, image-scanning, non-root]
versions: "Ubuntu 24.04 (WSL2), Python 3.14; Docker/OCI (концепции / concepts)"
status: draft
updated: 2026-12-15
---

# Container security: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Namespaces.** The kernel supports namespaces for PID, network, mount, UTS, IPC, user and cgroup. In the example: in a new PID namespace the process gets PID 1 (and sees a few processes instead of all), in a new network one — only `lo` (verified).

**The user namespace.** `unshare -U -r` maps internal UID 0 to an external unprivileged one; inside, the full capability set is available (`000001ffffffffff`), but it acts only over the resources of this namespace. So "root in a container" without `--privileged` and without rootless mode is more dangerous than in a user namespace.

**Capabilities.** The set in `/proc/<pid>/status`: `CapEff` — effective ones. `capsh --drop=all` zeroes them (verified). The mask `a80425fb` decodes into 14 capabilities.

**`no_new_privs`.** Once set, the flag is inherited and forbids `execve` from raising rights through setuid and file capabilities (verified: `NoNewPrivs: 1`).

**seccomp.** A BPF system-call filter: `Seccomp: 2` — filter mode (in an ordinary process without a container it is `0`, as shown in [host hardening](../02-host-hardening/expert.en.md)).

**Escapes.** Typical paths: privileged mode, access to the Docker socket, sensitive host mounts, kernel and runtime vulnerabilities.

> ⚠️ Verify: `docker run`, images, `docker scan`/Trivy, seccomp and AppArmor profiles were not run: the test environment has no Docker daemon. Only kernel mechanisms (namespaces, capabilities, `no_new_privs`) were verified through `unshare`/`capsh`/`setpriv` in WSL2. Check the mask `a80425fb` as Docker's default capability set and the `docker run` flags against the Docker documentation.

## Reference

| Mechanism | Purpose | Check |
|---|---|---|
| namespaces | visibility isolation | `unshare` |
| cgroups | resource limits | `--memory`, `--cpus` |
| capabilities | fine-grained privileges | `capsh --decode`, `CapEff` |
| `no_new_privs` | ban on privilege raise | `NoNewPrivs` |
| seccomp | a system-call filter | `Seccomp` |
| rootless | the daemon not as root | user namespace |
| `USER` | non-root in the image | Dockerfile linter |
| digest | an immutable image reference | `@sha256:` |

## Gotchas

### Gotcha 1. Root inside a container

`id -u` = 0 inside a namespace does not yet mean host root (verified), but without rootless/limits it is an escape risk.

### Gotcha 2. The Docker socket

Mounting `/var/run/docker.sock` is equivalent to root on the host.

### Gotcha 3. `latest` and tags

A tag is mutable; the linter catches `latest` and a missing digest (verified).

### Gotcha 4. A secret in an image layer

Removal in a later layer does not remove it from the previous one; `ENV` with a token is also visible to everyone.

### Gotcha 5. `USER` not set

Root by default: the linter reports `runs as root` (verified).

### Gotcha 6. A container ≠ a VM

A shared kernel: untrusted code needs a sandbox.

## Code review checklist

- [ ] The image is minimal, pinned by digest, built from a checked Dockerfile.
- [ ] `USER` is not root, `--cap-drop=ALL` and only the needed capabilities.
- [ ] `no-new-privileges`, a custom/standard seccomp, `--read-only`.
- [ ] No `--privileged`, host modes or the Docker socket.
- [ ] Resource limits are set.
- [ ] Images are scanned at build and regularly; no secrets in layers.
- [ ] The host is hardened and updated (shared kernel).

## Interview questions

**1. How does a container differ from a virtual machine?**

<details><summary>Answer</summary>

It is a process on a shared kernel, isolated by namespaces/cgroups/capabilities/seccomp.

</details>

**2. (Trick) (Trick) `id -u` shows 0 in `unshare -U -r`. Is it host root?**

<details><summary>Answer</summary>

No: an internal mapping to an unprivileged user (verified).

</details>

**3. What does `--cap-drop=ALL` do?**

<details><summary>Answer</summary>

Drops all capabilities (`CapEff` becomes zero, verified through `capsh --drop=all`).

</details>

**4. What does `NoNewPrivs: 1` mean?**

<details><summary>Answer</summary>

The process and its descendants cannot raise rights through setuid and file capabilities.

</details>

**5. (Trick) (Trick) Why is mounting the Docker socket dangerous?**

<details><summary>Answer</summary>

It gives control of the daemon and thus root access to the host.

</details>

**6. Why is `FROM ubuntu:latest` bad?**

<details><summary>Answer</summary>

The tag is mutable: the build is not reproducible; pin by digest.

</details>

**7. Why a multi-stage build?**

<details><summary>Answer</summary>

Build tools do not reach the final image: a smaller attack surface.

</details>

**8. (Trick) (Trick) A secret was removed in a later Dockerfile layer. Is it gone?**

<details><summary>Answer</summary>

No: it remains in the earlier image layer.

</details>

**9. When is a container not enough?**

<details><summary>Answer</summary>

For untrusted code: a sandbox with a separate kernel (gVisor, Kata) is needed.

</details>

**10. What does rootless mode give?**

<details><summary>Answer</summary>

An escape gives ordinary user rights, not host root.

</details>

## Cheat sheet

```text
namespaces + cgroups + caps + seccomp + no_new_privs
USER not root   --cap-drop=ALL   read-only
no --privileged or docker.sock
image: slim, digest, scan, no secrets
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- [Docker: Security](https://docs.docker.com/engine/security/)
- [Docker: Dockerfile best practices](https://docs.docker.com/build/building/best-practices/)
- [capabilities(7)](https://man7.org/linux/man-pages/man7/capabilities.7.html)
- [namespaces(7)](https://man7.org/linux/man-pages/man7/namespaces.7.html)
- [seccomp(2)](https://man7.org/linux/man-pages/man2/seccomp.2.html)
- [CIS Docker Benchmark](https://www.cisecurity.org/benchmark/docker)
