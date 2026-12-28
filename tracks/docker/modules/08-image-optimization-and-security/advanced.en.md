---
title: "Image optimization and security: advanced"
lang: en
track: docker
kind: module
doc: advanced
slug: 08-image-optimization-and-security
part: 2
tags: [docker,image-size,non-root,read-only,capabilities,hardening,least-privilege]
versions: "Docker Engine 29.6"
status: draft
updated: 2026-12-28
---

# Image optimization and security: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basics](basics.en.md). Output is from real runs.

## Kernel capabilities

```console
$ docker run --rm --cap-drop ALL alpine:3.20 sh -c "chown 1:1 /etc/passwd"
chown: /etc/passwd: Operation not permitted
$ docker run --rm alpine:3.20 sh -c "chown 1:1 /tmp && echo allowed"
allowed
$ docker run --rm alpine:3.20 grep CapEff /proc/self/status
CapEff:	00000000a80425fb
$ docker run --rm --cap-drop ALL alpine:3.20 grep CapEff /proc/self/status
CapEff:	0000000000000000
```

By default root in a container has a trimmed set of capabilities (`CapEff` is non-zero): for example `chown` is allowed. `--cap-drop ALL` zeroes the set, and such a `chown` is refused. The practice: drop all, add the needed ones (`--cap-add NET_BIND_SERVICE`).

## Extra protections

- `--security-opt no-new-privileges` — the process cannot gain new rights through setuid programs.
- `--pids-limit`, `--memory`, `--cpus` — resource limits ([module 01](../01-containers-and-docker/advanced.en.md)).
- seccomp and AppArmor/SELinux profiles restrict system calls; Docker has a default profile.
- Do not mount `/var/run/docker.sock` into containers: it is equivalent to root on the host.

## Making an image smaller

- A multi-stage build ([module 07](../07-multi-stage-and-buildkit/basics.en.md)).
- `apk add --no-cache`, removing the package manager cache in the same `RUN`.
- `.dockerignore`, `COPY` only what is needed.
- `distroless` and `scratch` for minimal images.

## Scanning and updates

Vulnerability scanners (for example Docker Scout, Trivy) compare the image's packages with vulnerability databases. Base images must be rebuilt regularly with pinned versions ([module 02](../02-images-and-registries/advanced.en.md#pinning-by-digest)).

## Best practices

- Not root + `--cap-drop ALL` + `--read-only` as the starting point.
- Pinned versions and regular rebuilds.
- Secrets through build secrets and external stores.
- Resource limits.

## Common mistakes

- ❌ `--privileged` and `docker.sock` inside a container → ✅ narrow rights.
- ❌ An image with a shell and a package manager "just in case" → ✅ a minimal final stage.
- ❌ An image built once and kept for years → ✅ regular updates.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)

## Sources

- [Runtime privilege and Linux capabilities — Docker Docs](https://docs.docker.com/engine/containers/run/#runtime-privilege-and-linux-capabilities)
- [Docker security — Docker Docs](https://docs.docker.com/engine/security/)
- [capabilities(7) — Linux man page](https://man7.org/linux/man-pages/man7/capabilities.7.html)
