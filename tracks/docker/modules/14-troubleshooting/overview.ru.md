---
title: "Диагностика проблем Docker"
lang: ru
track: docker
kind: module
doc: overview
slug: 14-troubleshooting
part: 3
levels: [1, 2, 3, 4]
tags: [docker,troubleshooting,debugging,docker-logs,docker-inspect,oom,exit-codes,docker-events]
versions: "Docker Engine 29.6"
status: draft
updated: 2026-12-28
---

# Диагностика проблем Docker

🌐 **Русский** · [English](overview.en.md)

> Большинство проблем с контейнерами решается тремя вопросами: что говорят логи, каков код выхода и что показывает `inspect`.

## Коротко

Порядок диагностики: **статус** (`docker ps -a`), **логи** (`docker logs`), **код выхода и причина** (`docker inspect`: `ExitCode`, `OOMKilled`), **состояние изнутри** (`docker exec`, `docker top`), **события** (`docker events`) и **ресурсы** (`docker system df`, `docker stats`). Типичные причины: падение приложения, нехватка памяти (OOM), конфликты портов и имён, неверная конфигурация.

## Ключевые идеи

- **Код выхода** подсказывает причину: 1/2 — ошибка приложения, 126/127 — команда, 137 — SIGKILL или OOM.
- **`OOMKilled`:** `docker inspect` показывает, убило ли процесс из-за памяти.
- **Логи остаются после выхода:** `docker logs` читает их и у остановленного контейнера.
- **`exec` работает только в запущенном контейнере:** для упавшего — смотрите логи и запускайте образ с другой командой.
- **Конфликты:** занятый порт хоста, занятое имя.
- **События:** `docker events` показывает, что происходило.

## Минимальный пример

```console
$ docker run -d --name learn-oom --memory 20m --memory-swap 20m python:3.12-alpine \
    python -c "x = bytearray(200*1024*1024); print(len(x))"
$ docker inspect -f 'status={{.State.Status}} exit={{.State.ExitCode}} oom={{.State.OOMKilled}}' learn-oom
status=exited exit=137 oom=true
```

Подробности — в [базовой теории](basics.ru.md).

## Когда нужно и когда нет

| Симптом | Куда смотреть |
|---|---|
| Контейнер сразу `Exited` | `docker logs`, `ExitCode` |
| Код 137 | `OOMKilled`, `docker stop` по таймауту |
| `port is already allocated` | `docker ps`, другой порт |
| Нет сети между контейнерами | сеть и DNS ([модуль 05](../05-networking/overview.ru.md)) |
| Диск заполнен | `docker system df` |

- ❌ Не перезапускайте контейнер вслепую: сначала логи и код выхода.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | статус, логи, код выхода, `exec` |
| [2. Продвинутая теория](advanced.ru.md) | OOM, конфликты, события, место на диске |
| [3. Экспертная теория](expert.ru.md) | справочник команд, чек-лист, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn docker 14-troubleshooting level 5` |
| 6. Тесты | пока не создан — `/learn docker 14-troubleshooting level 6` |

## Связанные материалы

- Раньше: [01 · Контейнеры и Docker](../01-containers-and-docker/overview.ru.md), [10 · Конфигурация во время выполнения](../10-runtime-configuration/overview.ru.md)
- Дальше: [15 · Мультиплатформенность и цепочка поставки](../15-multi-platform-and-supply-chain/overview.ru.md)
- В Kubernetes: [Диагностика](../../../kubernetes/modules/21-troubleshooting/overview.ru.md)
- [lazydocker](../../tools/lazydocker/overview.ru.md)
