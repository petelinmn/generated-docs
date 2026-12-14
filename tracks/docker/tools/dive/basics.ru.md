---
title: "dive: базовая теория"
lang: ru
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

# dive: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Ставится из пакетного менеджера (`winget install --id wagoodman.dive`, `brew install dive`), из релиза или запускается образом `wagoodman/dive` с подключённым сокетом Docker. `dive build -t tag .` собирает образ и сразу открывает анализ.

## Образ с потерями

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

Файл занял 20 МБ трижды: создание, копия и изменение прав — а `rm` ничего не вернул.

## Интерфейс dive

Слева список слоёв и оценка образа, справа дерево файлов выбранного слоя.

| Клавиша | Действие |
|---|---|
| `Tab` | переключить панели |
| `Ctrl+L` / `Ctrl+A` | изменения слоя / накопленные изменения (панель слоёв) |
| `Space` | свернуть или раскрыть папку |
| `Ctrl+A`, `Ctrl+R`, `Ctrl+N`, `Ctrl+U` | показать добавленные, удалённые, изменённые, неизменные (дерево) |
| `Ctrl+F` | фильтр файлов |
| `Ctrl+C` | выход |

## Исправление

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

В итоговый образ попал только результат.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [07 · Multi-stage и BuildKit](../../modules/07-multi-stage-and-buildkit/overview.ru.md)
- [08 · Оптимизация и безопасность образов](../../modules/08-image-optimization-and-security/overview.ru.md)
- [12 · Внутреннее устройство](../../modules/12-internals/overview.ru.md)
- [hadolint](../../tools/hadolint/overview.ru.md)
- [Образ в GHCR](../../../cicd/recipes/docker-image-to-ghcr/overview.ru.md)

## Источники

- [dive README](https://github.com/wagoodman/dive/blob/v0.13.1/README.md)
- [Image layers](https://docs.docker.com/get-started/docker-concepts/building-images/understanding-image-layers/)
- [OCI image layer changesets](https://github.com/opencontainers/image-spec/blob/main/layer.md)
