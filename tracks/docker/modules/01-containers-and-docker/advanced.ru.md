---
title: "Контейнеры и Docker: продвинутый уровень"
lang: ru
track: docker
kind: module
doc: advanced
slug: 01-containers-and-docker
part: 1
tags: [docker,containers,namespaces,cgroups,docker-run,container-lifecycle]
versions: "Docker Engine 29.6 (checked on Docker Desktop, WSL2)"
status: draft
updated: 2026-12-28
---

# Контейнеры и Docker: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [основы](basics.ru.md). Вывод — из реальных запусков на Docker Engine 29.6 (cgroup v2).

## Лимиты ресурсов

```console
$ docker run --rm --memory=64m alpine:3.20 cat /sys/fs/cgroup/memory.max
67108864
$ docker run --rm --cpus=0.5 alpine:3.20 cat /sys/fs/cgroup/cpu.max
50000 100000
```

`--memory=64m` превращается в `memory.max = 67108864` (64 × 1024 × 1024). `--cpus=0.5` — квота 50 000 мкс на период 100 000 мкс. Без лимитов контейнер может занять всю память хоста; при превышении лимита памяти ядро убивает процесс (OOM kill, код 137).

## Коды выхода

```console
$ docker run --rm alpine:3.20 nosuchcmd; echo "exit code: $?"
docker: <runtime error>
exit code: 127
```

| Код | Значение |
|---|---|
| 0 | успех |
| 125 | ошибка самого `docker run` (например, неверный флаг) |
| 126 | команда найдена, но не исполняется |
| 127 | команда не найдена |
| 137 | SIGKILL (128 + 9): `docker kill`, таймаут `stop` или OOM |
| 143 | SIGTERM (128 + 15) |

## Политики перезапуска

```console
$ docker run -d --name learn-r --restart on-failure:2 alpine:3.20 sh -c 'exit 1'
$ docker inspect -f 'restarts={{.RestartCount}} status={{.State.Status}}' learn-r
restarts=2 status=exited
```

| Политика | Поведение |
|---|---|
| `no` (по умолчанию) | не перезапускать |
| `on-failure[:N]` | перезапускать при ненулевом коде, не больше N раз |
| `always` | перезапускать всегда, в том числе после старта демона |
| `unless-stopped` | как `always`, но не после ручной остановки |

## Эфемерность и чистка

```console
$ docker run --rm alpine:3.20 sh -c 'echo a > /tmp/x; cat /tmp/x'
a
$ docker run --rm alpine:3.20 cat /tmp/x   # a new container starts clean
cat: can't open '/tmp/x': No such file or directory
```

Каждый контейнер получает собственный записываемый слой поверх образа. Он удаляется вместе с контейнером. Работающий контейнер так просто не удалить: `docker rm` выдаёт `Error response from daemon: cannot remove container "learn-x": container is running: stop …` — нужен `stop` или `rm -f`.

Чистка: `docker container prune` (остановленные контейнеры), `docker ps -aq --filter name=learn-` (список ваших). Не используйте широкие `prune` на общей машине.

## Лучшие практики

- Одна задача на контейнер; конфигурация — через переменные окружения и тома.
- Задавайте `--name`, `--rm` в экспериментах и лимиты ресурсов в production.
- Логи пишите в stdout/stderr — `docker logs` их соберёт.
- Читайте код выхода: он говорит, как завершился процесс.

## Частые ошибки

- ❌ `docker rm` работающего контейнера → ✅ `docker stop` и затем `docker rm`.
- ❌ Ждать, что `docker stop` мгновенно остановит процесс без обработчика SIGTERM → ✅ задержка до таймаута, см. [модуль 03](../03-dockerfile/advanced.ru.md).
- ❌ Публиковать порт на все интерфейсы без нужды → ✅ `-p 127.0.0.1:18081:80`.

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)
- Аналог: [Kubernetes · Контейнеры](../../../kubernetes/modules/01-containers/overview.ru.md)

## Источники

- [Resource constraints — Docker Docs](https://docs.docker.com/engine/containers/resource_constraints/)
- [Start containers automatically — Docker Docs](https://docs.docker.com/engine/containers/start-containers-automatically/)
- [docker container run — exit status](https://docs.docker.com/reference/cli/docker/container/run/#exit-status)
