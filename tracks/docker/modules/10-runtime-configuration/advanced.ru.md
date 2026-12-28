---
title: "Конфигурация во время выполнения: продвинутый уровень"
lang: ru
track: docker
kind: module
doc: advanced
slug: 10-runtime-configuration
part: 2
tags: [docker,env-file,healthcheck,logging,ulimit,docker-update,labels]
versions: "Docker Engine 29.6"
status: draft
updated: 2026-12-28
---

# Конфигурация во время выполнения: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [основы](basics.ru.md). Вывод — из реальных запусков.

## Логи и их ротация

```console
$ docker run -d --name learn-l --log-opt max-size=10k --log-opt max-file=2 alpine:3.20 echo hi
$ docker inspect -f '{{.HostConfig.LogConfig.Type}} {{.HostConfig.LogConfig.Config}}' learn-l
json-file map[max-file:2 max-size:10k]
```

Драйвер по умолчанию — `json-file`: логи пишутся в файлы на хосте и читаются через `docker logs`. Без `max-size` файл растёт без ограничения и может заполнить диск; `max-size` и `max-file` включают ротацию. Значения по умолчанию можно задать для всего демона в `daemon.json`.

## Лимиты и изменение «на лету»

```console
$ docker run --rm --ulimit nofile=256:256 alpine:3.20 sh -c "ulimit -n"
256
$ docker run -d --name learn-u --memory 64m alpine:3.20 sleep 300
$ docker update --memory 128m --memory-swap 128m learn-u
learn-u
$ docker inspect -f '{{.HostConfig.Memory}}' learn-u
134217728
$ docker stats --no-stream --format '{{.Name}} {{.MemUsage}}' learn-u   # "used / limit"
learn-u … / 128MiB
```

- `--ulimit nofile=256:256` ограничил число открытых файлов процесса.
- `docker update` изменил лимит памяти уже работающего контейнера (`134217728` = 128 МиБ); `--memory-swap` нужно менять вместе с `--memory`.
- `docker stats` показывает «использовано / лимит».

## Метки

```console
$ docker run -d --name learn-lab --label tier=web alpine:3.20 sleep 5
$ docker ps --filter label=tier=web --format '{{.Names}} {{.Label "tier"}}'
learn-lab web
```

Метки (`--label`) — произвольные пары для поиска (`--filter label=…`), мониторинга и инструментов (так Compose помечает свои ресурсы).

## Лучшие практики

- Один образ, конфигурация при запуске.
- Ротация логов включена всегда.
- Лимиты памяти и процессов в production.
- Метки с именем сервиса, версией, владельцем.

## Частые ошибки

- ❌ Не ограничить логи → ✅ `max-size`/`max-file`.
- ❌ Менять `--memory` без `--memory-swap` → ✅ задавайте вместе.
- ❌ Считать, что `docker update` меняет всё: часть параметров неизменяема → ✅ см. документацию.

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)

## Источники

- [Configure logging drivers — Docker Docs](https://docs.docker.com/engine/logging/configure/)
- [JSON File logging driver — Docker Docs](https://docs.docker.com/engine/logging/drivers/json-file/)
- [docker container update — Docker Docs](https://docs.docker.com/reference/cli/docker/container/update/)
