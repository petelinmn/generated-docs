---
title: "Practicum: multi-stage builds and BuildKit"
lang: en
track: docker
kind: module
doc: practice
slug: 07-multi-stage-and-buildkit
part: 2
tags: [docker,multi-stage,buildkit,build-secrets,cache-mount,scratch]
versions: "Docker Engine 29.6, BuildKit, Dockerfile syntax 1"
status: draft
updated: 2026-12-28
---

# Practicum: multi-stage builds and BuildKit

🌐 [Русский](practice.ru.md) · **English**

Single-stage and multi-stage builds of one program, `--target`, build secrets and cache mounts. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

```bash
docker pull -q alpine:3.20
mkdir -p /tmp/docker07 && cd /tmp/docker07
cat > hello.c <<'EOT'
#include <stdio.h>
int main(void) { puts("hello from a static binary"); return 0; }
EOT
```

```text
docker.io/library/alpine:3.20
```

## Part 1. A single-stage build

```bash
cat > single.Dockerfile <<'EOT'
FROM alpine:3.20
RUN apk add --no-cache gcc musl-dev
COPY hello.c .
RUN gcc -static -o /hello hello.c
CMD ["/hello"]
EOT
docker build -q -f single.Dockerfile -t learn/single:1 .
docker run --rm learn/single:1
```

```text
sha256:<id>
hello from a static binary
```

## Part 2. A multi-stage build

The compiler stays in the `build` stage, only the program is copied into the result.

```bash
cat > multi.Dockerfile <<'EOT'
FROM alpine:3.20 AS build
RUN apk add --no-cache gcc musl-dev
COPY hello.c .
RUN gcc -static -o /hello hello.c

FROM scratch
COPY --from=build /hello /hello
CMD ["/hello"]
EOT
docker build -q -f multi.Dockerfile -t learn/multi:1 .
docker run --rm learn/multi:1
for t in single multi; do echo "$t: $(( $(docker image inspect learn/$t:1 --format '{{.Size}}') / 1024 )) KiB"; done
docker image inspect learn/multi:1 --format 'layers={{len .RootFS.Layers}}'
```

```text
sha256:<id>
hello from a static binary
single: 61112 KiB
multi: 28 KiB
layers=1
```

**Check:** the multi-stage image is orders of magnitude smaller and has one layer.

## Part 3. Stopping at a stage

```bash
docker build -q -f multi.Dockerfile --target build -t learn/multi-build:1 .
MSYS_NO_PATHCONV=1 docker run --rm learn/multi-build:1 /hello
MSYS_NO_PATHCONV=1 docker run --rm learn/multi-build:1 gcc --version | head -1       # the tools are here
```

```text
sha256:<id>
hello from a static binary
gcc (Alpine 13.2.1_git20240309) 13.2.1 20240309
```

## Part 4. A build secret

```bash
echo "s3cr3t-token" > token.txt
cat > secret.Dockerfile <<'EOT'
FROM alpine:3.20
RUN --mount=type=secret,id=token echo "token length: $(wc -c < /run/secrets/token)"
EOT
docker build --no-cache --progress=plain -f secret.Dockerfile --secret id=token,src=token.txt -t learn/secret:1 . 2>&1 | grep -E 'token length: [0-9]'
docker history --no-trunc learn/secret:1 | grep -c 's3cr3t' || true                   # the value is not in the image
```

```text
#5 0.320 token length: 13
0
```

**Check:** the length of the secret is printed during the build and its value is not in the image history (0 matches).

## Part 5. A cache mount

```bash
cat > cache.Dockerfile <<'EOT'
FROM alpine:3.20
ARG STEP
RUN --mount=type=cache,target=/cache echo "$STEP" >> /cache/log && echo "runs recorded: $(wc -l < /cache/log)"
EOT
for s in one two; do docker build --progress=plain -f cache.Dockerfile --build-arg STEP=$s-$RANDOM -t learn/cache:1 . 2>&1 | grep -E '^#[0-9]+ [0-9.]+ runs recorded'; done
```

```text
#5 0.356 runs recorded: 1
#5 0.292 runs recorded: 2
```

**Check:** the second run sees one more record: the cache directory survived the build.

## Cleaning up

```bash
docker rmi learn/single:1 learn/multi:1 learn/multi-build:1 learn/secret:1 learn/cache:1 >/dev/null && echo removed
cd ~ && rm -rf /tmp/docker07
```

```text
removed
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
