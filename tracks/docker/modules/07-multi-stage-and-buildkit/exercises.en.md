---
title: "Exercises: Multi-stage builds and BuildKit"
lang: en
track: docker
kind: module
doc: exercises
slug: 07-multi-stage-and-buildkit
part: 2
tags: [docker,multi-stage,buildkit,build-secrets,cache-mount,scratch]
versions: "Docker Engine 29.6, BuildKit, Dockerfile syntax 1"
status: draft
updated: 2026-12-03
---

# Exercises: Multi-stage builds and BuildKit

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Use names with the `learn-` prefix and free ports; do not touch other containers.

## 1. 🟢 Two builds

**Task:** build `hello.c` in one stage and in two and compare the image sizes.

**Expected result:** 62579132 bytes against 29004 (in our run).

<details><summary>Hint</summary>

Size: `docker image inspect --format '{{.Size}}'`.

</details>

<details><summary>Solution</summary>

```bash
mkdir learn-m && cd learn-m
cat > hello.c <<'E'
#include <stdio.h>
int main(void) { puts("hello from a static binary"); return 0; }
E
printf 'FROM alpine:3.20\nRUN apk add --no-cache gcc musl-dev\nCOPY hello.c .\nRUN gcc -static -o /hello hello.c\nCMD ["/hello"]\n' > Dockerfile.single
printf 'FROM alpine:3.20 AS build\nRUN apk add --no-cache gcc musl-dev\nCOPY hello.c .\nRUN gcc -static -o /hello hello.c\n\nFROM scratch\nCOPY --from=build /hello /hello\nCMD ["/hello"]\n' > Dockerfile.multi
docker build -q -t learn/single:1 -f Dockerfile.single . >/dev/null
docker build -q -t learn/multi:1 -f Dockerfile.multi . >/dev/null
docker image inspect learn/single:1 learn/multi:1 --format '{{.Size}}'
docker run --rm learn/multi:1
docker rmi learn/single:1 learn/multi:1
```

</details>

## 2. 🟡 Stopping at a stage

**Task:** build only the `build` stage and run `/hello` in it.

**Expected result:** `hello from a static binary`.

<details><summary>Hint</summary>

`--target build`.

</details>

<details><summary>Solution</summary>

```bash
docker build -q --target build -t learn/multi-build:1 -f Dockerfile.multi . >/dev/null
docker run --rm learn/multi-build:1 /hello
docker rmi learn/multi-build:1
```

</details>

## 3. 🔴 A build secret

**Task:** pass a secret through `--secret`, read its size in a build step and check that `/run/secrets` is absent from the image.

**Expected result:** `18` and `No such file or directory`.

<details><summary>Hint</summary>

Create the secret file with `printf`; work in the folder from exercise 1.

</details>

<details><summary>Solution</summary>

```bash
printf 'SECRET-TOKEN-12345' > tok.txt
printf 'FROM alpine:3.20\nRUN --mount=type=secret,id=tok sh -c "wc -c < /run/secrets/tok > /size.txt"\n' > Dockerfile.secret
docker build -q --secret id=tok,src=tok.txt -t learn/sec:1 -f Dockerfile.secret . >/dev/null
docker run --rm learn/sec:1 cat /size.txt        # 18
docker run --rm learn/sec:1 ls /run/secrets      # No such file or directory
cd .. && rm -rf learn-m; docker rmi learn/sec:1
```

</details>
