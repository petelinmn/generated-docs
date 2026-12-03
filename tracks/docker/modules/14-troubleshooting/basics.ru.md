---
title: "Диагностика проблем Docker: основы"
lang: ru
track: docker
kind: module
doc: basics
slug: 14-troubleshooting
part: 3
tags: [docker,troubleshooting,debugging,docker-logs,docker-inspect,oom,exit-codes,docker-events]
versions: "Docker Engine 29.6"
status: draft
updated: 2026-12-03
---

# Диагностика проблем Docker: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [модуль 01](../01-containers-and-docker/advanced.ru.md#коды-выхода). Вывод — из реальных запусков.

## Контейнер упал: статус, логи, код выхода

```console
$ docker run -d --name learn-crash alpine:3.20 sh -c 'echo starting; echo "fatal: config missing" >&2; exit 2'
$ docker ps -a --filter name=learn-crash --format '{{.Status}}'
Exited (2) <t> ago
$ docker logs learn-crash
fatal: config missing
starting
$ docker exec learn-crash true   # container is not running
Error response from daemon: container <id> …
```

- `docker ps -a` показывает и остановленные контейнеры: `Exited (2)` — код выхода 2.
- `docker logs` вывел обе строки: сначала stderr-строку приложения (`fatal: config missing`), затем stdout (`starting`) — `docker logs` печатает потоки раздельно; причина падения видна в логе.
- `docker exec` в остановленный контейнер даёт ошибку: «container is not running». Чтобы заглянуть внутрь образа, запустите его заново с другой командой, например `docker run --rm -it --entrypoint sh образ`.

## Алгоритм

1. `docker ps -a` — состояние и код.
2. `docker logs [--tail N] [-f]` — что сказало приложение.
3. `docker inspect` — `State`, `Config`, `HostConfig`.
4. Воспроизвести с интерактивной оболочкой.
5. Проверить окружение: сеть, тома, переменные.

## Типичные ошибки новичков

- ❌ Перезапускать, не читая логи → ✅ сначала `logs` и код выхода.
- ❌ `docker exec` в упавший контейнер → ✅ запуск образа с оболочкой.
- ❌ Искать причину в Docker, хотя падает приложение → ✅ код выхода и лог приложения.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [01 · Контейнеры и Docker](../01-containers-and-docker/basics.ru.md)

## Источники

- [docker container logs — Docker Docs](https://docs.docker.com/reference/cli/docker/container/logs/)
- [docker container inspect — Docker Docs](https://docs.docker.com/reference/cli/docker/container/inspect/)
- [docker container ls — Docker Docs](https://docs.docker.com/reference/cli/docker/container/ls/)
