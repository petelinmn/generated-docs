---
title: "A minimal image: advanced"
lang: en
track: docker
kind: recipe
doc: advanced
slug: minimal-image
part: 3
tags: [docker,image-size,alpine,slim,multi-stage,scratch,static-binary]
versions: "Docker 29.6, python:3.12-slim, python:3.12-alpine, alpine:3.22, scratch"
status: draft
updated: 2026-12-05
---

# A minimal image: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic level](basics.en.md). Version: Docker 29.6.

## A multi-stage build for Python

The dependencies are installed into a virtual environment in the `build` stage, and only it is copied into the final image:

`Dockerfile.venv`:

```text
FROM python:3.12-slim AS build
ENV PIP_NO_CACHE_DIR=1
RUN python -m venv /opt/venv
ENV PATH=/opt/venv/bin:$PATH
COPY requirements.txt .
RUN pip install -r requirements.txt

FROM python:3.12-slim
COPY --from=build /opt/venv /opt/venv
ENV PATH=/opt/venv/bin:$PATH
WORKDIR /app
COPY app.py .
CMD ["gunicorn", "-b", "0.0.0.0:8000", "app:app"]
```

The size (the `venv` row in the table above) hardly differs from an ordinary build: the final image keeps the same `slim` base and the `pip` cache is already off. A multi-stage build pays off when the build stage needs a compiler and header files (wheels are compiled) and only the result is needed in the end.

> ⚠️ Check: the gain of a multi-stage build for a package with compilation (for example building a C extension) — not run in this recipe.

## The extreme case: a static binary and scratch

A C program is compiled statically in the `build` stage, and only one file goes into the final image. The `scratch` image is empty: it has no shell, no libraries and not even `ls`.

`hello.c`:

```text
#include <stdio.h>

int main(void) {
  puts("hello from scratch");
  return 0;
}
```

`Dockerfile`:

```text
FROM alpine:3.22 AS build
RUN apk add --no-cache gcc musl-dev
COPY hello.c .
RUN gcc -static -Os -o /hello hello.c

FROM scratch
COPY --from=build /hello /hello
CMD ["/hello"]
```

```console
$ docker build -q -f Dockerfile.full -t learn/min:c-full . > /dev/null && echo full
full
$ docker build -q -t learn/min:c-scratch . > /dev/null && echo scratch
scratch
$ docker image ls --format '{{.Repository}}:{{.Tag}}  {{.Size}}' | grep -E '^learn/min:c-' | sort
learn/min:c-full  253MB
learn/min:c-scratch  112kB
$ docker run --rm learn/min:c-scratch
hello from scratch
```

The `scratch` image takes about 112 kB (the binary itself is about 82 kB), while the same program in an image with the compiler (`c-full`) is 253 MB: a difference of three orders of magnitude.

## What is inside

```console
$ docker run --rm learn/min:c-scratch ls / 2>&1 | head -2; true
docker: Error response from daemon: failed to create task for container: failed to create shim task: OCI runtime create failed: runc create failed: unable to start container process: error during container init: exec: "ls": executable file not found in $PATH
$ docker history --format '{{.CreatedBy}}  {{.Size}}' learn/min:c-scratch | head -3
CMD ["/hello"]  0B
COPY /hello /hello # buildkit  81.9kB
```

The image has no `ls` (the command failed to start) and the history consists of a layer with one file.

## Common mistakes

- **Deleting files with a separate `RUN rm`:** the previous layer keeps them, the image does not shrink.
- **A dynamically linked binary on `scratch`:** there are no libraries, the program will not start.
- **`scratch` without CA certificates:** an HTTPS client cannot verify certificates.
- **Time zone and user:** an empty image has no `/etc/passwd` and no time zones.
- **Debugging without a shell:** a separate image or a temporary container with tools is needed.

## Related materials

- [Basic level](basics.en.md)
- [Expert level](expert.en.md)
- [08 · Image optimization and security](../../modules/08-image-optimization-and-security/overview.en.md)

## Sources

- [Docker: Multi-stage builds](https://docs.docker.com/build/building/multi-stage/)
- [Docker: scratch](https://hub.docker.com/_/scratch)
- [Docker: Image layers](https://docs.docker.com/get-started/docker-concepts/building-images/understanding-image-layers/)
