---
title: "Многоэтапная сборка: основы"
lang: ru
track: docker
kind: module
doc: basics
slug: 07-multi-stage-and-buildkit
part: 2
tags: [docker,multi-stage,buildkit,build-secrets,cache-mount,scratch]
versions: "Docker Engine 29.6, BuildKit, Dockerfile syntax 1"
status: draft
updated: 2026-12-03
---

# Многоэтапная сборка: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [модуль 03](../03-dockerfile/basics.ru.md). Вывод — из реальных сборок (Docker Engine 29.6, BuildKit). Исходник `hello.c`:

```c
#include <stdio.h>
int main(void) { puts("hello from a static binary"); return 0; }
```

## Один этап

```dockerfile
FROM alpine:3.20
RUN apk add --no-cache gcc musl-dev
COPY hello.c .
RUN gcc -static -o /hello hello.c
CMD ["/hello"]
```

Компилятор `gcc` и заголовки остаются в образе: он весит 62.6 МБ ради программы, которой нужен один бинарник.

## Два этапа

```dockerfile
FROM alpine:3.20 AS build
RUN apk add --no-cache gcc musl-dev
COPY hello.c .
RUN gcc -static -o /hello hello.c

FROM scratch
COPY --from=build /hello /hello
CMD ["/hello"]
```

```console
$ docker run --rm learn/multi:1
hello from a static binary
# image sizes (docker image inspect .Size):
single-stage: 62.6 MB
multi-stage (scratch): 0.0 MB
layers in multi-stage image: 1
$ docker run --rm learn/multi-build:1 /hello   # --target build stops at the first stage
hello from a static binary
```

- Первый этап (`build`) устанавливает компилятор и собирает **статический** бинарник (`-static`, без зависимости от системных библиотек).
- Второй этап начинается с `scratch` — пустого образа — и копирует только `/hello`.
- В итоговом образе один слой с одним файлом; размер — десятки килобайт (в МБ округляется до 0.0).
- `docker build --target build` останавливает сборку на этапе `build`: полезно для отладки и тестов.

## Правила

- Каждый `FROM` начинает новый этап; файлы между этапами передаются только через `COPY --from`.
- Финальный образ — последний этап, если не указан `--target`.
- Этапам дают имена (`AS build`), чтобы ссылаться на них.

## Типичные ошибки новичков

- ❌ Динамически скомпонованный бинарник в `scratch` → ✅ статическая сборка или базовый образ с нужными библиотеками.
- ❌ Копировать из этапа весь каталог → ✅ только нужные артефакты.
- ❌ Забыть, что в `scratch` нет оболочки и утилит → ✅ `CMD` в exec-форме.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [03 · Dockerfile](../03-dockerfile/basics.ru.md)

## Источники

- [Multi-stage builds — Docker Docs](https://docs.docker.com/build/building/multi-stage/)
- [Dockerfile reference — FROM](https://docs.docker.com/reference/dockerfile/#from)
