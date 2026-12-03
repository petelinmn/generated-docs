---
title: "Docker security: basics of the deep dive"
lang: en
track: docker
kind: module
doc: basics
slug: 13-security-deep-dive
part: 3
tags: [docker,security,seccomp,no-new-privileges,pids-limit,least-privilege,docker-socket,threat-model]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2)"
status: draft
updated: 2026-12-03
---

# Docker security: basics of the deep dive

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [module 08](../08-image-optimization-and-security/advanced.en.md). Output is from real runs (Docker Desktop, WSL2).

## The threat model

| Threat | Main measures |
|---|---|
| A compromised application inside the container | not root, `--cap-drop ALL`, `--read-only`, `no-new-privileges` |
| Escaping the container through the kernel | an up-to-date kernel, seccomp, a sandbox runtime |
| A malicious or vulnerable image | trusted sources, pinning by digest, scanning |
| Resource exhaustion by a neighbor | `--memory`, `--cpus`, `--pids-limit` |
| Leaking secrets | build and run secrets, not `ENV` |

## no-new-privileges and seccomp

```console
$ docker run --rm alpine:3.20 grep NoNewPrivs /proc/self/status
NoNewPrivs:	0
$ docker run --rm --security-opt no-new-privileges alpine:3.20 grep NoNewPrivs /proc/self/status
NoNewPrivs:	1
$ docker run --rm alpine:3.20 grep Seccomp: /proc/self/status
Seccomp:	2
```

- `NoNewPrivs` is `0` until `--security-opt no-new-privileges` is enabled; after that the process and its descendants cannot gain more rights (for example through setuid programs).
- `Seccomp: 2` means a system call filter is applied to the process: Docker has a default profile that blocks dangerous calls.

## The process limit

```console
$ docker run --rm --pids-limit 20 alpine:3.20 sh -c 'for i in $(seq 1 40); do sleep 2 & done; wait' 2>&1 | grep -c -i "resource temporarily"
1
```

With `--pids-limit 20` the shell could not spawn 40 processes: `Resource temporarily unavailable` messages appeared. The limit protects the host from a "fork bomb" in a container.

## Common beginner mistakes

- ❌ Thinking a single flag is enough → ✅ several barriers together.
- ❌ Switching default security profiles off because of a minor problem → ✅ find the specific call and allow only it.
- ❌ Not setting limits → ✅ memory, CPU, processes.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [08 · Image optimization and security](../08-image-optimization-and-security/basics.en.md)

## Sources

- [Docker security — Docker Docs](https://docs.docker.com/engine/security/)
- [Seccomp security profiles — Docker Docs](https://docs.docker.com/engine/security/seccomp/)
- [no_new_privs — Linux kernel documentation](https://docs.kernel.org/userspace-api/no_new_privs.html)
