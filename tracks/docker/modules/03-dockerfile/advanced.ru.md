---
title: "Dockerfile: продвинутый уровень"
lang: ru
track: docker
kind: module
doc: advanced
slug: 03-dockerfile
part: 1
tags: [docker,dockerfile,build-cache,entrypoint,cmd,dockerignore,pid1]
versions: "Docker Engine 29.6, BuildKit, Dockerfile syntax 1"
status: draft
updated: 2026-12-28
---

# Dockerfile: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [основы](basics.ru.md). Вывод — из реальных запусков.

## .dockerignore

```console
$ docker run --rm learn/ctx ls -A /ctx   # no .dockerignore
Dockerfile
big
keep.txt
$ echo "big/" > .dockerignore; rebuild; ls -A /ctx
.dockerignore
Dockerfile
keep.txt
```

В `Dockerfile` из примера было `COPY . /ctx`. Без `.dockerignore` в образ попала папка `big/`; после строки `big/` она исключена из контекста. Типичное содержимое: `.git`, `node_modules`, `__pycache__`, `.env`, артефакты сборки. Это уменьшает контекст, ускоряет сборку и не пускает секреты в образ.

## Exec-форма и shell-форма, PID 1

```dockerfile
FROM alpine:3.20
CMD sleep 300 && echo done
```

```dockerfile
FROM alpine:3.20
CMD ["sleep", "300"]
```

```console
$ docker exec learn-shell ps -o pid,args   # shell form with &&
PID COMMAND
 1 /bin/sh -c sleep 300 && echo done
 7 sleep 300
 8 ps -o pid,args
$ docker exec learn-exec ps -o pid,args    # exec form
PID COMMAND
 1 sleep 300
 7 ps -o pid,args
$ docker exec learn-init ps -o pid,args    # exec form with --init
PID COMMAND
 1 <init> -- sleep 300
 7 sleep 300
 8 ps -o pid,args
$ docker stop learn-shell: slow (SIGKILL after the 10 s timeout)
$ docker stop learn-exec: slow (SIGKILL after the 10 s timeout)
$ docker stop learn-init: fast (SIGTERM handled)
```

- В shell-форме с `&&` PID 1 — это `/bin/sh -c …`, а `sleep` — дочерний процесс; SIGTERM получает оболочка, а не ваша программа.
- В exec-форме PID 1 — ваша программа.
- Но и тогда `sleep` не обрабатывает SIGTERM как PID 1: у процесса PID 1 нет обработчиков сигналов по умолчанию, поэтому сигнал игнорируется и Docker ждёт 10 секунд до SIGKILL.
- С флагом `--init` PID 1 — это `docker-init` (`<init>` в выводе): он пересылает сигналы дочернему процессу и собирает зомби, остановка быстрая.
- Приложения, сами обрабатывающие SIGTERM (веб-серверы и т. п.), в exec-форме останавливаются корректно и без `--init`.

## Лучшие практики

- Зависимости — отдельным слоем перед кодом; `.dockerignore` — всегда.
- Exec-форма для `ENTRYPOINT` и `CMD`.
- Фиксируйте версии базового образа и пакетов.
- Объединяйте команды установки и очистки в одном `RUN`, иначе мусор останется в предыдущем слое.
- Метки версии и источника — `LABEL`.

## Частые ошибки

- ❌ Shell-форма для основного процесса → ✅ exec-форма, чтобы сигналы дошли до программы.
- ❌ `RUN apt-get update` отдельным слоем от `install` → ✅ одним `RUN`, иначе кэш устаревает.
- ❌ Секреты через `COPY` или `ARG` → ✅ секреты сборки BuildKit и переменные окружения во время запуска.

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)
- Остановка контейнера: [01 · Контейнеры и Docker](../01-containers-and-docker/advanced.ru.md)

## Источники

- [.dockerignore — Docker Docs](https://docs.docker.com/build/concepts/context/#dockerignore-files)
- [ENTRYPOINT and CMD forms — Dockerfile reference](https://docs.docker.com/reference/dockerfile/#entrypoint)
- [docker run --init — Docker Docs](https://docs.docker.com/reference/cli/docker/container/run/#init)
