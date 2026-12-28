---
title: "Docker security: deep dive"
lang: en
track: docker
kind: module
doc: overview
slug: 13-security-deep-dive
part: 3
levels: [1, 2, 3, 4]
tags: [docker,security,seccomp,no-new-privileges,pids-limit,least-privilege,docker-socket,threat-model]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2)"
status: draft
updated: 2026-12-28
---

# Docker security: deep dive

🌐 [Русский](overview.ru.md) · **English**

> Container security is several independent barriers; strong protection is built from them, not from a single flag.

## In short

A container shares the kernel with the host, so security is built as **defense in depth**: an unprivileged user, minimal capabilities, a seccomp profile, `no-new-privileges`, process and memory limits, a read-only file system, safe networking and a clean image supply chain. Module [08](../08-image-optimization-and-security/overview.en.md) gave the basics; here — the threat model and the subtle points.

## Key ideas

- **A threat model:** what we protect and from whom (a compromised application, a malicious image, a neighbor container).
- **Seccomp:** a system call filter; in our run the mode is `2` (the filter is on).
- **`no-new-privileges`:** the kernel flag `NoNewPrivs` changes from `0` to `1`.
- **A process limit:** `--pids-limit` stops a "fork bomb".
- **Ports < 1024:** in containers the sysctl `ip_unprivileged_port_start` is `0`, so a non-root user can take port 80.
- **`docker.sock` and `--privileged`:** practically hand over the host.

## Minimal example

```console
$ docker run --rm alpine:3.20 grep NoNewPrivs /proc/self/status
NoNewPrivs:	0
$ docker run --rm --security-opt no-new-privileges alpine:3.20 grep NoNewPrivs /proc/self/status
NoNewPrivs:	1
$ docker run --rm alpine:3.20 grep Seccomp: /proc/self/status
Seccomp:	2
```

Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Situation | What to do |
|---|---|
| Any service reachable from outside | everything in the module |
| Running someone else's code | a sandbox runtime (gVisor, Kata) or a VM |
| Local development | not-root and no `--privileged` are enough |

- ❌ Do not treat a container as a VM-grade security boundary.

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | the threat model, `no-new-privileges`, seccomp, the process limit |
| [2. Advanced theory](advanced.en.md) | ports and users, `docker.sock`, secrets, the supply chain |
| [3. Expert theory](expert.en.md) | reference, internal mechanisms, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn docker 13-security-deep-dive level 5` |
| 6. Tests | not created yet — `/learn docker 13-security-deep-dive level 6` |

## Related materials

- Before: [08 · Image optimization and security](../08-image-optimization-and-security/overview.en.md), [12 · Internals](../12-internals/overview.en.md)
- Next: [14 · Troubleshooting](../14-troubleshooting/overview.en.md)
- In Kubernetes: [Security](../../../kubernetes/modules/17-security/overview.en.md)
- Next: [14](../14-troubleshooting/overview.en.md), [15](../15-multi-platform-and-supply-chain/overview.en.md)
- Foundation: [Linux: users and groups](../../../linux/modules/08-users-and-groups/overview.en.md)
- CI security: [CI/CD: pipeline security](../../../cicd/modules/14-pipeline-security/overview.en.md)
- How image signing works: [digital signatures](../../../cryptography/modules/06-digital-signatures/overview.en.md)
