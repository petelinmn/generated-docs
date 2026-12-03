---
title: "Image optimization and security: basics"
lang: en
track: docker
kind: module
doc: basics
slug: 08-image-optimization-and-security
part: 2
tags: [docker,image-size,non-root,read-only,capabilities,hardening,least-privilege]
versions: "Docker Engine 29.6"
status: draft
updated: 2026-12-03
---

# Image optimization and security: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [module 03](../03-dockerfile/basics.en.md). Output is from real runs.

## Base image size

```console
# base image sizes (docker image inspect .Size)
alpine:3.20: 4 MB
python:3.12-alpine: 18 MB
python:3.12-slim: 43 MB
```

The size sets the lower bound of the final image. `alpine` (musl libc) is the smallest, `slim` is a trimmed Debian (glibc). The choice is a trade-off between size and compatibility: binary packages built for glibc may not work on Alpine.

## Running as non-root

```dockerfile
FROM alpine:3.20
RUN adduser -D -u 10001 appuser
USER appuser
CMD ["id"]
```

```console
$ docker run --rm alpine:3.20 id   # default: root
uid=0(root) gid=0(root) groups=0(root),0(root),1(bin),2(daemon),3(sys),4(adm),6(disk),10(wheel),11(floppy),20(dialout),26(tape),27(video)
$ docker run --rm learn/nonroot:1  # USER appuser
uid=10001(appuser) gid=10001(appuser) groups=10001(appuser)
```

By default the process is root. The `USER` instruction switches the next steps and the run to the user `appuser`; a numeric UID (`10001`) is more reliable than a name. Then a compromise of the application does not give root rights inside the container.

## A read-only file system

```console
$ docker run --rm --read-only alpine:3.20 sh -c "echo x > /f"
sh: can't create /f: Read-only file system
$ docker run --rm --read-only --tmpfs /tmp alpine:3.20 sh -c "echo x > /tmp/f && echo ok"
ok
```

`--read-only` forbids writing to the root file system; for temporary files add `--tmpfs` or a volume ([module 04](../04-volumes-and-data/basics.en.md)). An attacker cannot replace the application's files.

## Common beginner mistakes

- ❌ Leaving root in the image → ✅ `USER` with a numeric UID.
- ❌ `--privileged` "to make it work" → ✅ find the needed right (capability) or path.
- ❌ Taking `python:3.12` where `slim`/`alpine` is enough → ✅ measure the size.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [07 · Multi-stage builds and BuildKit](../07-multi-stage-and-buildkit/basics.en.md)

## Sources

- [Best practices — Docker Docs](https://docs.docker.com/build/building/best-practices/)
- [USER — Dockerfile reference](https://docs.docker.com/reference/dockerfile/#user)
- [docker run --read-only](https://docs.docker.com/reference/cli/docker/container/run/#read-only)
