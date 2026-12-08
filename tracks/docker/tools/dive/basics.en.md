---
title: "dive: basics"
lang: en
track: docker
kind: library
doc: basics
slug: dive
part: 2
tags: [docker, dive, image-layers, image-size, optimization]
versions: "dive 0.13.1 (docs only), Docker 29.6.1"
status: draft
updated: 2026-12-08
---

# dive: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Install from a package manager (`winget install --id wagoodman.dive`, `brew install dive`), a release, or the `wagoodman/dive` image with the Docker socket mounted. `dive build -t tag .` builds an image and opens the analysis right away.

## A wasteful image

```dockerfile
FROM alpine:3.22
RUN dd if=/dev/urandom of=/tmp/build.bin bs=1M count=20 status=none
RUN cp /tmp/build.bin /usr/local/bin/app.bin
RUN rm /tmp/build.bin
RUN chmod 755 /usr/local/bin/app.bin
```

```console
$ docker build -q -t learn/dive:bad . >/dev/null
$ docker history --format 'table {{.Size}}\t{{.CreatedBy}}' learn/dive:bad | head -7 | cut -c1-90
SIZE      CREATED BY
21MB      RUN /bin/sh -c chmod 755 /usr/local/bin/app.…
8.19kB    RUN /bin/sh -c rm /tmp/build.bin # buildkit
21MB      RUN /bin/sh -c cp /tmp/build.bin /usr/local/…
21MB      RUN /bin/sh -c dd if=/dev/urandom of=/tmp/bu…
0B        CMD ["/bin/sh"]
8.97MB    ADD alpine-minirootfs-3.22.8-x86_64.tar.gz /…
```

The file took 20 MB three times — creation, copy and permission change — and `rm` gave nothing back.

## The dive interface

Layers and the image score are on the left, the file tree of the selected layer on the right.

| Key | Action |
|---|---|
| `Tab` | switch panes |
| `Ctrl+L` / `Ctrl+A` | layer changes / aggregated changes (layer pane) |
| `Space` | collapse or expand a directory |
| `Ctrl+A`, `Ctrl+R`, `Ctrl+N`, `Ctrl+U` | toggle added, removed, modified, unmodified files (tree) |
| `Ctrl+F` | filter files |
| `Ctrl+C` | exit |

## The fix

```dockerfile
FROM alpine:3.22 AS build
RUN dd if=/dev/urandom of=/tmp/build.bin bs=1M count=20 status=none

FROM alpine:3.22
COPY --from=build --chmod=755 /tmp/build.bin /usr/local/bin/app.bin
```

```console
$ docker build -q -t learn/dive:good . >/dev/null
$ docker history --format 'table {{.Size}}\t{{.CreatedBy}}' learn/dive:good | head -7 | cut -c1-90
SIZE      CREATED BY
21MB      COPY --chmod=755 /tmp/build.bin /usr/local/b…
0B        CMD ["/bin/sh"]
8.97MB    ADD alpine-minirootfs-3.22.8-x86_64.tar.gz /…
```

Only the result reached the final image.

## Related materials

- [Advanced theory](advanced.en.md)
- [07 · Multi-stage builds and BuildKit](../../modules/07-multi-stage-and-buildkit/overview.en.md)
- [08 · Image optimization and security](../../modules/08-image-optimization-and-security/overview.en.md)
- [12 · Internals](../../modules/12-internals/overview.en.md)
- [hadolint](../../tools/hadolint/overview.en.md)
- [Image to GHCR](../../../cicd/recipes/docker-image-to-ghcr/overview.en.md)

## Sources

- [dive README](https://github.com/wagoodman/dive/blob/v0.13.1/README.md)
- [Image layers](https://docs.docker.com/get-started/docker-concepts/building-images/understanding-image-layers/)
- [OCI image layer changesets](https://github.com/opencontainers/image-spec/blob/main/layer.md)
