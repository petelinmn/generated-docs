---
title: "Многоэтапная сборка и BuildKit"
lang: ru
track: docker
kind: module
doc: overview
slug: 07-multi-stage-and-buildkit
part: 2
levels: [1, 2, 3, 4]
tags: [docker,multi-stage,buildkit,build-secrets,cache-mount,scratch]
versions: "Docker Engine 29.6, BuildKit, Dockerfile syntax 1"
status: draft
updated: 2026-12-28
---

# Многоэтапная сборка и BuildKit

🌐 **Русский** · [English](overview.en.md)

> Многоэтапная сборка собирает приложение в одном образе, а в итоговый берёт только результат: компилятор и исходники в продакшен не попадают.

## Коротко

В одном Dockerfile можно несколько `FROM`: каждый начинает **этап** (stage). Тяжёлые инструменты сборки остаются в первых этапах, а в финальный образ копируют только готовые артефакты через `COPY --from`. **BuildKit** — современный сборщик Docker: он строит граф шагов, параллелит независимые этапы и умеет кэш-тома и секреты сборки (`RUN --mount`).

## Ключевые идеи

- **Этап:** `FROM … AS имя`; финальный образ — последний этап.
- **`COPY --from=имя`:** берёт файлы из другого этапа.
- **`FROM scratch`:** пустой базовый образ для статических бинарников.
- **`--target`:** сборка до указанного этапа.
- **Секреты сборки:** `RUN --mount=type=secret` — секрет доступен только на время шага и не попадает в слои.
- **Кэш-тома:** `RUN --mount=type=cache` сохраняют кэш менеджера пакетов между сборками.

## Минимальный пример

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
```

Образ из двух этапов весит доли мегабайта против 62.6 МБ у одноэтапного. Подробности — в [базовой теории](basics.ru.md).

## Когда нужно и когда нет

| Ситуация | Что делать |
|---|---|
| Компилируемый язык (C, Go, Rust, .NET) | многоэтапная сборка |
| Сборка фронтенда (Node) и раздача статикой | этап сборки + лёгкий веб-сервер |
| Интерпретируемый язык без шага сборки | достаточно одного этапа |

- ❌ Не оставляйте компиляторы и исходники в финальном образе.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | этапы, `COPY --from`, `scratch`, `--target` |
| [2. Продвинутая теория](advanced.ru.md) | секреты сборки, кэш-тома, параллельность |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство BuildKit, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn docker 07-multi-stage-and-buildkit level 5` |
| 6. Тесты | пока не создан — `/learn docker 07-multi-stage-and-buildkit level 6` |

## Связанные материалы

- Раньше: [03 · Dockerfile](../03-dockerfile/overview.ru.md)
- Дальше: [08 · Оптимизация и безопасность образов](../08-image-optimization-and-security/overview.ru.md)
- Сборка образов в CI: [CI/CD · 08 Контейнеры в CI](../../../cicd/modules/08-containers-in-ci/overview.ru.md)
- [Минимальный образ](../../recipes/minimal-image/overview.ru.md) — рецепт: slim, alpine, scratch
- [dive](../../tools/dive/overview.ru.md)
- [Логи и конфигурация в Go](../../../golang/modules/14-logging-and-configuration/overview.ru.md)
