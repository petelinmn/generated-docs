---
title: "Multi-stage builds: advanced"
lang: en
track: docker
kind: module
doc: advanced
slug: 07-multi-stage-and-buildkit
part: 2
tags: [docker,multi-stage,buildkit,build-secrets,cache-mount,scratch]
versions: "Docker Engine 29.6, BuildKit, Dockerfile syntax 1"
status: draft
updated: 2026-12-28
---

# Multi-stage builds: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basics](basics.en.md). Output is from a real build.

## Build secrets

```dockerfile
FROM alpine:3.20
RUN --mount=type=secret,id=tok sh -c 'wc -c < /run/secrets/tok > /size.txt'
```

```console
$ docker build --secret id=tok,src=tok.txt -t learn/sec:1 -f Dockerfile.secret .
built
$ docker run --rm learn/sec:1 cat /size.txt   # the build step read the secret (18 bytes)
18
$ docker run --rm learn/sec:1 ls /run/secrets   # but the secret is not in the image
ls: /run/secrets: No such file or directory
$ docker save learn/sec:1 | tar -xO | grep -c SECRET-TOKEN   # not in any layer
0
```

`RUN --mount=type=secret,id=tok` mounts the secret as the file `/run/secrets/tok` only for the duration of this step. The build read the secret (it wrote its size, 18 bytes), but the image does not contain it: neither in the file system nor in the layers (a string search over the `docker save` output found 0 matches — an indicative check). The secret is passed with `--secret id=tok,src=file`. Do not use `ARG`, `ENV` or `COPY` for secrets: they stay in the image or its history.

## Cache mounts

```dockerfile
FROM alpine:3.20
RUN --mount=type=cache,target=/var/cache/apk apk add gcc musl-dev && echo done
```

The `target` directory persists between builds separately from the layers: the package manager does not download packages again. The directory itself does not enter the image. Typical targets: `/root/.cache/pip`, `/root/.npm`, `/root/.cache/go-build`.

## Parallelism and unused stages

BuildKit builds a dependency graph: independent stages build in parallel, and stages the final image does not depend on are skipped. So one Dockerfile can hold `test`, `lint` and `build` stages and call them through `--target`.

## Best practices

- The final stage is minimal (`scratch`, `distroless`, `alpine`).
- Build dependencies in a separate stage before copying the code.
- Secrets only through `--mount=type=secret`.
- Package manager caches through `--mount=type=cache`.

## Common mistakes

- ❌ A token through `ARG` → ✅ a build secret.
- ❌ `COPY . .` in the final stage → ✅ copy only artifacts.
- ❌ Expecting a cache mount in the final image → ✅ it exists only at build time.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md), [08 · Image optimization and security](../08-image-optimization-and-security/overview.en.md)

## Sources

- [Build secrets — Docker Docs](https://docs.docker.com/build/building/secrets/)
- [Optimize cache usage in builds — Docker Docs](https://docs.docker.com/build/cache/optimize/)
- [RUN --mount — Dockerfile reference](https://docs.docker.com/reference/dockerfile/#run---mount)
