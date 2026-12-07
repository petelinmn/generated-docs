---
title: "Упражнения: dive"
lang: ru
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

# Упражнения: dive

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Права файла базового образа

**Задача:** измените права `/bin/busybox` и посмотрите на анализ.

**Ожидаемый результат:** файл числится перезаписанным: вся копия легла в новый слой.

<details><summary>Подсказка</summary>

`chmod`.

</details>

<details><summary>Решение</summary>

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

## 2. Кэш apk

**Задача:** установите пакет без сохранения кэша.

**Ожидаемый результат:** почти нет скрытых байт.

<details><summary>Подсказка</summary>

`--no-cache`.

</details>

<details><summary>Решение</summary>

```dockerfile
FROM alpine:3.22
RUN apk add --no-cache jq
```

```console
$ docker build -q -t learn/dive:apk . >/dev/null && docker save learn/dive:apk -o image.tar && python layers.py image.tar
hidden bytes in total: 0.0 MB
```

</details>

## 3. Права при копировании

**Задача:** задайте права без лишнего слоя.

**Ожидаемый результат:** скрытых байт нет.

<details><summary>Подсказка</summary>

`COPY --chmod`.

</details>

<details><summary>Решение</summary>

```dockerfile
FROM alpine:3.22
COPY --chmod=755 layers.py /app/layers.py
```

```console
$ docker build -q -t learn/dive:chmod . >/dev/null && docker save learn/dive:chmod -o image.tar && python layers.py image.tar
hidden bytes in total: 0.0 MB
```

</details>
