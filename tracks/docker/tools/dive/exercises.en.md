---
title: "Exercises: dive"
lang: en
track: docker
kind: library
doc: exercises
slug: dive
part: 2
tags: [docker, dive, image-layers, image-size, optimization]
versions: "dive 0.13.1 (docs only), Docker 29.6.1"
status: draft
updated: 2026-12-07
---

# Exercises: dive

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Permissions of a base image file

**Task:** change the permissions of `/bin/busybox` and look at the analysis.

**Expected result:** the file is reported as overwritten: a full copy went into the new layer.

<details><summary>Hint</summary>

`chmod`.

</details>

<details><summary>Solution</summary>

```dockerfile
FROM alpine:3.22
RUN chmod 700 /bin/busybox
```

```console
$ docker build -q -t learn/dive:mode . >/dev/null && docker save learn/dive:mode -o image.tar && python layers.py image.tar
   0.8 MB  bin/busybox  (overwritten in layer 2)
hidden bytes in total: 0.8 MB
```

</details>

## 2. The apk cache

**Task:** install a package without keeping the cache.

**Expected result:** almost no hidden bytes.

<details><summary>Hint</summary>

`--no-cache`.

</details>

<details><summary>Solution</summary>

```dockerfile
FROM alpine:3.22
RUN apk add --no-cache jq
```

```console
$ docker build -q -t learn/dive:apk . >/dev/null && docker save learn/dive:apk -o image.tar && python layers.py image.tar
hidden bytes in total: 0.0 MB
```

</details>

## 3. Permissions while copying

**Task:** set permissions without an extra layer.

**Expected result:** no hidden bytes.

<details><summary>Hint</summary>

`COPY --chmod`.

</details>

<details><summary>Solution</summary>

```dockerfile
FROM alpine:3.22
COPY --chmod=755 layers.py /app/layers.py
```

```console
$ docker build -q -t learn/dive:chmod . >/dev/null && docker save learn/dive:chmod -o image.tar && python layers.py image.tar
hidden bytes in total: 0.0 MB
```

</details>
