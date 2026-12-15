---
title: "Container security"
lang: en
track: infrastructure-security
kind: module
doc: overview
slug: 05-container-security
part: 1
levels: [1, 2, 3, 4]
tags: [container-security, linux-capabilities, seccomp, namespaces, rootless, no-new-privs, dockerfile, image-scanning, non-root]
versions: "Ubuntu 24.04 (WSL2), Python 3.14; Docker/OCI (концепции / concepts)"
status: draft
updated: 2026-12-15
---

# Container security

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A container is not a virtual machine but a process on a shared kernel, isolated by namespaces, limited by cgroups, trimmed by capabilities and a system-call filter (seccomp). Container security is a secure image (minimal, pinned, without secrets, scanned), running as non-root with minimal rights, and protecting the host itself.

## Key ideas

- Kernel isolation: namespaces (PID, network, user, mount) create a "private" view of the system.
- Privileges are split into capabilities; a container keeps a minimum.
- `no_new_privs` and seccomp prevent gaining extra rights and calling extra system calls.
- Do not run as root: an unprivileged user inside the container.
- Image: a minimal base, pinned by digest, no secrets, checked by a scanner.
- A read-only file system, resource limits, no `--privileged` and no Docker socket.
- Rootless mode: even an escaped process is not root on the host.

## Minimal example

```bash
unshare -U -r grep CapEff /proc/self/status
unshare -U -r capsh --drop=all -- -c 'grep CapEff /proc/self/status'
```

```text
CapEff:	000001ffffffffff
CapEff:	0000000000000000
```

## When to use and when not to

- ✅ Any containers in production, especially network-reachable ones.
- ✅ Image builds in CI: scanning and Dockerfile checks.
- ❌ Treating a container as a reliable boundary for untrusted code: the kernel is shared.
- ❌ `--privileged` and mounting the Docker socket "to make it work".

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | namespaces, capabilities, no_new_privs |
| [2. Advanced](advanced.en.md) | image and Dockerfile, user, scanning |
| [3. Expert](expert.en.md) | seccomp, rootless, escapes, gotchas, checklist |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: secrets management](../04-secrets-management/overview.en.md)
- [Next module: Kubernetes security](../06-kubernetes-security/overview.en.md)
- [Docker: security](../../../docker/overview.en.md)
- [Linux: namespaces and cgroups](../../../linux/overview.en.md)
- [Host hardening](../02-host-hardening/overview.en.md)
- [Track glossary](../../glossary.en.md)
