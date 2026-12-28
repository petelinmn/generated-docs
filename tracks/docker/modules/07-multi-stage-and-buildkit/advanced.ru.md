---
title: "Многоэтапная сборка: продвинутый уровень"
lang: ru
track: docker
kind: module
doc: advanced
slug: 07-multi-stage-and-buildkit
part: 2
tags: [docker,multi-stage,buildkit,build-secrets,cache-mount,scratch]
versions: "Docker Engine 29.6, BuildKit, Dockerfile syntax 1"
status: draft
updated: 2026-12-28
---

# Многоэтапная сборка: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [основы](basics.ru.md). Вывод — из реальной сборки.

## Секреты сборки

```dockerfile
FROM alpine:3.20
RUN --mount=type=secret,id=tok sh -c 'wc -c < /run/secrets/tok > /size.txt'
```

```console
$ docker build --secret id=tok,src=tok.txt -t learn/sec:1 -f Dockerfile.secret .
built
$ docker run --rm learn/sec:1 cat /size.txt   # the build step read the secret (18 bytes)
18
$ docker run --rm learn/sec:1 ls /run/secrets   # but the secret is not in the image
ls: /run/secrets: No such file or directory
$ docker save learn/sec:1 | tar -xO | grep -c SECRET-TOKEN   # not in any layer
0
```

`RUN --mount=type=secret,id=tok` монтирует секрет как файл `/run/secrets/tok` только на время этого шага. Сборка читала секрет (записала его размер, 18 байт), но в образе его нет: ни в файловой системе, ни в слоях (поиск строки по выводу `docker save` дал 0 совпадений — проверка ориентировочная). Секрет передают флагом `--secret id=tok,src=файл`. Не используйте для секретов `ARG`, `ENV` и `COPY`: они остаются в образе или его истории.

## Кэш-тома

```dockerfile
FROM alpine:3.20
RUN --mount=type=cache,target=/var/cache/apk apk add gcc musl-dev && echo done
```

Каталог `target` сохраняется между сборками отдельно от слоёв: менеджер пакетов не скачивает пакеты заново. Сам каталог в образ не попадает. Типичные цели: `/root/.cache/pip`, `/root/.npm`, `/root/.cache/go-build`.

## Параллельность и неиспользуемые этапы

BuildKit строит граф зависимостей: независимые этапы собираются параллельно, а этапы, от которых итоговый образ не зависит, пропускаются. Поэтому в одном Dockerfile можно держать этапы `test`, `lint`, `build` и вызывать их через `--target`.

## Лучшие практики

- Финальный этап — минимальный (`scratch`, `distroless`, `alpine`).
- Зависимости собирайте в отдельном этапе перед копированием кода.
- Секреты — только через `--mount=type=secret`.
- Кэш менеджеров пакетов — через `--mount=type=cache`.

## Частые ошибки

- ❌ Токен через `ARG` → ✅ секрет сборки.
- ❌ `COPY . .` в финальном этапе → ✅ копируйте только артефакты.
- ❌ Ожидать кэш-том в итоговом образе → ✅ он существует только при сборке.

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md), [08 · Оптимизация и безопасность образов](../08-image-optimization-and-security/overview.ru.md)

## Источники

- [Build secrets — Docker Docs](https://docs.docker.com/build/building/secrets/)
- [Optimize cache usage in builds — Docker Docs](https://docs.docker.com/build/cache/optimize/)
- [RUN --mount — Dockerfile reference](https://docs.docker.com/reference/dockerfile/#run---mount)
