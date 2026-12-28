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
updated: 2026-12-28
---

# Многоэтапная сборка: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [модуль 03](../03-dockerfile/basics.ru.md). Вывод — из реальных сборок (Docker Engine 29.6, BuildKit). Исходник `hello.c`:

```c
#include <stdio.h>
int main(void) { puts("hello from a static binary"); return 0; }
```

## О чём этот модуль

В [модуле 03](../03-dockerfile/basics.ru.md) образ собирался из одного `Dockerfile` по шагам. Если для сборки нужны компилятор и заголовочные файлы, они остаются в образе, хотя в работе нужен один готовый файл. К концу модуля читатель умеет:

- объяснить, чем многоэтапная сборка отличается от одноэтапной;
- разделить `Dockerfile` на этап сборки и этап запуска;
- остановить сборку на нужном этапе флагом `--target`;
- понимать, зачем нужен статический бинарник и образ `scratch`.

## Модель: мастерская и витрина

**Этап (stage)** — часть `Dockerfile`, начинающаяся с `FROM`; у каждого этапа своя файловая система. Файлы между этапами передаются только командой `COPY --from=<этап>`, а в итоговый образ попадает последний этап. Поэтому компилятор живёт в «мастерской» (этап сборки), а в «витрину» (этап запуска) переносится только готовое изделие. **`scratch`** — пустой образ без файлов, оболочки и утилит; в него можно положить только **статический бинарник** — программу, в которую уже встроены все нужные библиотеки.

Аналогия: мастерская с инструментами остаётся в цехе, а покупателю отправляют готовую вещь в коробке.

```mermaid
flowchart LR
  subgraph B[stage build: alpine + gcc]
    S[hello.c] --> X[gcc -static]
    X --> BIN["/hello"]
  end
  BIN -->|COPY --from=build| R[stage final: scratch]
  R --> IMG[image: one file]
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

## Сценарий: размер образа магазина

Одна и та же программа (`hello.c`, заглушка сервиса магазина) собирается двумя способами. Скрипт сравнивает размеры образов, проверяет запуск и число слоёв, а также запускает оболочку в итоговом образе. Одноэтапный `single.Dockerfile`:

```dockerfile
FROM alpine:3.20
RUN apk add --no-cache gcc musl-dev
COPY hello.c .
RUN gcc -static -o /hello hello.c
CMD ["/hello"]
```

Двухэтапный `multi.Dockerfile`:

```dockerfile
FROM alpine:3.20 AS build
RUN apk add --no-cache gcc musl-dev
COPY hello.c .
RUN gcc -static -o /hello hello.c

FROM scratch
COPY --from=build /hello /hello
CMD ["/hello"]
```

`sizes.sh`:

```bash
#!/usr/bin/env bash
# Compare a single-stage and a two-stage build of the same program.
set -u
export MSYS_NO_PATHCONV=1
cd ctx
docker build -q -f single.Dockerfile -t learn/shop-single:1 . >/dev/null
docker build -q -f multi.Dockerfile -t learn/shop-multi:1 . >/dev/null
docker build -q -f multi.Dockerfile --target build -t learn/shop-build:1 . >/dev/null
kb() { echo "$(( $(docker image inspect "$1" --format '{{.Size}}') / 1024 )) KiB"; }
echo "single-stage:  $(kb learn/shop-single:1)"
echo "multi-stage:   $(kb learn/shop-multi:1)"
echo "build target:  $(kb learn/shop-build:1)"
echo "run multi:     $(docker run --rm learn/shop-multi:1)"
echo "run build:     $(docker run --rm learn/shop-build:1 /hello)"
echo "layers multi:  $(docker image inspect learn/shop-multi:1 --format '{{len .RootFS.Layers}}')"
docker run --rm --entrypoint sh learn/shop-multi:1 -c true >/dev/null 2>&1; echo "shell in multi: exit code $? (no shell in scratch)"
docker rmi learn/shop-single:1 learn/shop-multi:1 learn/shop-build:1 >/dev/null
```

```text
single-stage:  61112 KiB
multi-stage:   28 KiB
build target:  61112 KiB
run multi:     hello from a static binary
run build:     hello from a static binary
layers multi:  1
shell in multi: exit code 127 (no shell in scratch)
```

### Разбор

- Одноэтапный образ весит около 61 МиБ (`61112 KiB`): в нём остались компилятор и заголовки, нужные только при сборке.
- Двухэтапный образ — 28 КиБ: один слой с одним файлом `/hello`.
- `--target build` останавливает сборку на первом этапе: образ равен одноэтапному по размеру, а `/hello` в нём запускается. Так отлаживают сборку и запускают тесты, не доходя до итогового этапа.
- Оболочки в `scratch` нет: `sh` не запускается (код 127). Поэтому `CMD` пишут в форме списка (`["/hello"]`), без оболочки.

## Когда что использовать

| Ситуация | Подходит | Не подходит, лучше |
|---|---|---|
| компилируемый язык (Go, Rust, C) | многоэтапная сборка, итог — `scratch` или минимальный образ | один этап с компилятором |
| интерпретируемый язык с зависимостями | многоэтапная сборка: собрать зависимости, перенести окружение | `scratch`: нужен интерпретатор |
| нужна отладка в контейнере | итоговый образ с оболочкой (например, `alpine`) | `scratch`: нет утилит |
| тесты в сборке | `--target` на этапе тестов | запуск тестов в итоговом образе |

Сравнение с аналогами: можно собрать программу на хосте и скопировать бинарник в образ, но тогда сборка зависит от машины; многоэтапная сборка делает её повторяемой. Уменьшение образа и безопасность — в [модуле 08](../08-image-optimization-and-security/basics.ru.md).

## Попробуйте сами

1. Уберите `-static` из команды `gcc` двухэтапного файла и запустите образ. Что произойдёт?
2. Что покажет `docker run --rm learn/shop-multi:1 ls`?
3. Как собрать только первый этап и запустить в нём оболочку?

<details>
<summary>Ответы</summary>

1. `exec /hello: no such file or directory` (проверено запуском): динамически собранной программе нужны системные библиотеки, а в `scratch` их нет; сообщение вводит в заблуждение — отсутствует загрузчик, а не файл `/hello`.
2. Ошибка запуска: в образе нет утилиты `ls`, как и оболочки.
3. `docker build --target build -t x .`, затем `docker run --rm -it x sh`: на первом этапе есть Alpine и оболочка.

</details>

## Типичные ошибки новичков

- ❌ Динамически скомпонованный бинарник в `scratch` → ✅ статическая сборка или базовый образ с нужными библиотеками.
- ❌ Копировать из этапа весь каталог → ✅ только нужные артефакты.
- ❌ Забыть, что в `scratch` нет оболочки и утилит → ✅ `CMD` в exec-форме.

## Итоги

- Каждый `FROM` начинает новый этап; в итоговый образ попадает последний.
- Файлы между этапами переносит только `COPY --from`.
- Компилятор и зависимости сборки остаются на этапе сборки: образ магазина вместо 61 МиБ занимает 28 КиБ.
- В `scratch` кладут статический бинарник; оболочки и утилит там нет.
- `--target` останавливает сборку на нужном этапе для отладки и тестов.

**Дальше:** как ещё уменьшить образ и запустить его безопаснее — в [модуле 08](../08-image-optimization-and-security/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [03 · Dockerfile](../03-dockerfile/basics.ru.md)

## Источники

- [Multi-stage builds — Docker Docs](https://docs.docker.com/build/building/multi-stage/)
- [Dockerfile reference — FROM](https://docs.docker.com/reference/dockerfile/#from)
