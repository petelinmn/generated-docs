---
title: "Container security: advanced"
lang: en
track: infrastructure-security
kind: module
doc: advanced
slug: 05-container-security
part: 1
tags: [container-security, linux-capabilities, seccomp, namespaces, rootless, no-new-privs, dockerfile, image-scanning, non-root]
versions: "Ubuntu 24.04 (WSL2), Python 3.14; Docker/OCI (концепции / concepts)"
status: draft
updated: 2026-12-15
---

# Container security: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Profiles and running

A recommended run (a description, not run): `--user 10001`, `--cap-drop=ALL`, `--security-opt no-new-privileges`, `--read-only`, memory and CPU limits, your own seccomp profile. Forbidden: `--privileged`, `--pid=host`, `--network=host` and mounting `/var/run/docker.sock`: the socket gives full control of the host.

## Images

- A minimal base reduces the attack surface and the number of vulnerabilities.
- Multi-stage build: the compiler and tools do not reach the final image.
- Pinning by digest protects from tag substitution ([supply chain](../09-supply-chain-and-artifacts/overview.en.md)).
- Scanning images for known vulnerabilities at build and regularly afterwards ([vulnerability management](../10-vulnerability-management/overview.en.md)).
- Secrets are passed at run time, not baked into image layers ([secrets](../04-secrets-management/basics.en.md)).

## Rootless and user namespaces

In rootless mode the daemon and containers run as an ordinary user; root inside the container maps to an unprivileged host UID (as shown by `unshare -U -r`). An escape gives ordinary user rights, not root.

## When a container is not enough

Containers share the kernel: a kernel vulnerability is a common risk. For untrusted code, sandboxes with a separate kernel or lightweight virtualization are used (gVisor, Kata Containers). For ordinary services a container with trimmed rights is enough.

## Mistakes

- Running as root "by default".
- The `latest` tag and non-updated images.
- Mounting host directories with write access.
- No limits — one container eats the host.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- [Docker: Security](https://docs.docker.com/engine/security/)
- [Docker: Dockerfile best practices](https://docs.docker.com/build/building/best-practices/)
- [capabilities(7)](https://man7.org/linux/man-pages/man7/capabilities.7.html)
- [namespaces(7)](https://man7.org/linux/man-pages/man7/namespaces.7.html)
- [seccomp(2)](https://man7.org/linux/man-pages/man2/seccomp.2.html)
- [CIS Docker Benchmark](https://www.cisecurity.org/benchmark/docker)
