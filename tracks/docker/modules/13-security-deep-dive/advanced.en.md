---
title: "Docker security: advanced"
lang: en
track: docker
kind: module
doc: advanced
slug: 13-security-deep-dive
part: 3
tags: [docker,security,seccomp,no-new-privileges,pids-limit,least-privilege,docker-socket,threat-model]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2)"
status: draft
updated: 2026-12-28
---

# Docker security: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basics](basics.en.md). Output is from real runs.

## Not-root and privileged ports

```console
$ docker run --rm --user 10001 alpine:3.20 cat /proc/sys/net/ipv4/ip_unprivileged_port_start
0
$ docker run --rm --user 10001 --cap-drop ALL alpine:3.20 sh -c 'nc -l -p 80 -w 1; echo exit=$?'
nc: timeout
exit=1
$ docker run --rm --user 10001 alpine:3.20 sh -c 'id -u; touch /etc/x'
10001
touch: /etc/x: Permission denied
```

- In containers Docker sets the sysctl `net.ipv4.ip_unprivileged_port_start=0`, so a process with UID 10001 could listen on port 80 even without capabilities (`nc` waited for a connection and ended by timeout, not by a refusal). You do not have to give `NET_BIND_SERVICE` for port 80, but you should not rely on a prohibition either.
- A non-root process cannot change system files: `touch /etc/x` returned `Permission denied`.

## What does not switch seccomp off in this environment

```console
$ docker run --rm --security-opt seccomp=unconfined alpine:3.20 grep Seccomp: /proc/self/status
Seccomp:	2
$ docker run --rm --security-opt seccomp=unconfined alpine:3.20 unshare --pid --fork ps
unshare: unshare(0x20000000): Operation not permitted
```

> ⚠️ Проверить: in our Docker Desktop (WSL2) the `Seccomp:` value stayed `2` even with `seccomp=unconfined`; on a plain Linux host `0` is expected. An observation, not a conclusion about Docker's behavior: check on the target platform.

`unshare` is rejected even without a profile: the `CAP_SYS_ADMIN` capability is also needed. The layers of protection are independent: switching one off does not remove the others.

## The Docker socket and privileged mode

A container with access to `/var/run/docker.sock` can control the daemon: start a privileged container mounting the host root — equivalent to root on the host. The same is true for `--privileged`. Do not mount the socket; if you need the API (CI), use an isolated daemon (Docker-in-Docker, rootless, a remote builder) and limit access.

## Secrets and the supply chain

- Secrets — through build secrets ([module 07](../07-multi-stage-and-buildkit/advanced.en.md#build-secrets)) and files/stores at run time ([module 10](../10-runtime-configuration/overview.en.md)).
- Base images — from trusted sources, pinned by digest ([module 02](../02-images-and-registries/advanced.en.md#pinning-by-digest)); regular rebuilds.
- Signatures and attestations (SBOM, provenance) — see [module 15](../15-multi-platform-and-supply-chain/overview.en.md).

## Best practices

- Start from "nothing is allowed" and add only what is needed.
- Limits on memory, processes, CPU.
- Do not mount `docker.sock`, do not use `--privileged`.
- Update the kernel and Docker.

## Common mistakes

- ❌ `--privileged` "for debugging", forgotten in production → ✅ narrow rights.
- ❌ The Docker socket inside a CI container without isolation → ✅ a separate daemon or rootless.
- ❌ A secret in an image layer → ✅ build secrets.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)

## Sources

- [Docker security — Docker Docs](https://docs.docker.com/engine/security/)
- [Protect the Docker daemon socket — Docker Docs](https://docs.docker.com/engine/security/protect-access/)
- [Rootless mode — Docker Docs](https://docs.docker.com/engine/security/rootless/)
