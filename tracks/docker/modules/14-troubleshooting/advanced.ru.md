---
title: "Диагностика проблем Docker: продвинутый уровень"
lang: ru
track: docker
kind: module
doc: advanced
slug: 14-troubleshooting
part: 3
tags: [docker,troubleshooting,debugging,docker-logs,docker-inspect,oom,exit-codes,docker-events]
versions: "Docker Engine 29.6"
status: draft
updated: 2026-12-28
---

# Диагностика проблем Docker: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [основы](basics.ru.md). Вывод — из реальных запусков.

## Нехватка памяти (OOM)

```console
$ docker run -d --name learn-oom --memory 20m --memory-swap 20m python:3.12-alpine \
    python -c "x = bytearray(200*1024*1024); print(len(x))"
$ docker inspect -f 'status={{.State.Status}} exit={{.State.ExitCode}} oom={{.State.OOMKilled}}' learn-oom
status=exited exit=137 oom=true
```

Процесс пытался выделить 200 МиБ при лимите 20 МиБ: ядро убило его, код выхода `137`, `OOMKilled=true`. Код 137 бывает и после `docker kill`/таймаута `stop`, поэтому смотрите на `OOMKilled`. Решения: увеличить лимит, уменьшить потребление приложения, проверить утечки.

## Конфликты портов и имён

```console
$ docker run -d --name learn-p1 -p 18095:80 nginx:1.27-alpine
$ docker run -d --name learn-p2 -p 18095:80 nginx:1.27-alpine   # same host port
docker: Error response from daemon: failed to set up container networking: driver failed programming external connectivity on endpoint learn-p2 (<id>): Bind for 0.0.0.0:18095 failed: port is already allocated
$ docker ps -a --filter name=learn-p --format '{{.Names}} {{.Status}}'
learn-p2 Created
learn-p1 Up 2 seconds
$ docker run -d --name learn-p1 alpine:3.20 sleep 1   # same name
docker: Error response from daemon: Conflict. The container name "/learn-p1" is already in use by container "<id>". You have to remove (or rename) that container to be able to reuse that name.
```

- При занятом порту хоста `docker run` завершился ошибкой `port is already allocated`; второй контейнер остался в состоянии `Created`, его нужно удалить.
- Имя контейнера уникально: повторное использование даёт `Conflict`; удалите старый контейнер (`docker rm`) или выберите другое имя.

## События и место на диске

- `docker events --since 2m --filter type=container --filter event=die` показывает завершения контейнеров за интервал (формат — `--format`).
- `docker system df` показывает использование диска по категориям: `Images`, `Containers`, `Local Volumes`, `Build Cache`.
- Очистка — по именам и префиксам; не используйте широкие `prune` на общей машине.

## Лучшие практики

- Логи в stdout/stderr, понятные сообщения об ошибках конфигурации.
- Лимиты ресурсов и мониторинг `OOMKilled`.
- Уникальные имена и свободные порты (в тестах — случайные порты).
- Скрипт диагностики: `ps -a` → `logs` → `inspect`.

## Частые ошибки

- ❌ Считать 137 всегда OOM → ✅ проверьте `OOMKilled`.
- ❌ Оставлять `Created`-контейнеры после ошибки → ✅ `docker rm`.
- ❌ Не следить за диском → ✅ `docker system df`.

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)

## Источники

- [docker system df — Docker Docs](https://docs.docker.com/reference/cli/docker/system/df/)
- [docker events — Docker Docs](https://docs.docker.com/reference/cli/docker/system/events/)
- [Resource constraints — Docker Docs](https://docs.docker.com/engine/containers/resource_constraints/)
