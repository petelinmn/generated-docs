---
title: "Мультиплатформенность: основы"
lang: ru
track: docker
kind: module
doc: basics
slug: 15-multi-platform-and-supply-chain
part: 3
tags: [docker,multi-platform,buildx,qemu,sbom,provenance,attestation,supply-chain,manifest-list]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2), buildx"
status: draft
updated: 2026-12-03
---

# Мультиплатформенность: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [модуль 02](../02-images-and-registries/basics.ru.md). Вывод — из реальных запусков (Docker Desktop, образ платформы `linux/amd64` на хосте).

## Платформы и эмуляция

```console
$ docker run --rm --platform linux/arm64 alpine:3.20 uname -m   # emulated (QEMU)
aarch64
$ docker run --rm --platform linux/amd64 alpine:3.20 uname -m
x86_64
```

- `--platform` выбирает вариант образа из индекса; если хост другой архитектуры, процесс идёт под эмуляцией (QEMU), поэтому `uname -m` показывает `aarch64` на amd64-хосте.
- Эмуляция удобна для проверки, но медленнее нативного запуска.

## Зачем это нужно

- Разработчики на ARM (Apple Silicon) и серверы на amd64 используют один тег.
- Один образ для разных облачных узлов.

## Типичные ошибки новичков

- ❌ Собрать образ на ARM-ноутбуке и запустить на amd64-сервере (`exec format error`) → ✅ собирайте под нужную платформу.
- ❌ Считать эмуляцию бесплатной → ✅ она медленнее.
- ❌ Забыть `--platform` при подтягивании образа другой архитектуры → ✅ указывайте явно.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [02 · Образы и реестры](../02-images-and-registries/basics.ru.md)

## Источники

- [Multi-platform builds — Docker Docs](https://docs.docker.com/build/building/multi-platform/)
- [docker buildx build — Docker Docs](https://docs.docker.com/reference/cli/docker/buildx/build/)
