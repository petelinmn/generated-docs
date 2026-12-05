---
title: "Минимальный образ: базовая теория"
lang: ru
track: docker
kind: recipe
doc: basics
slug: minimal-image
part: 3
tags: [docker,image-size,alpine,slim,multi-stage,scratch,static-binary]
versions: "Docker 29.6, python:3.12-slim, python:3.12-alpine, alpine:3.22, scratch"
status: draft
updated: 2026-12-05
---

# Минимальный образ: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Проверено на Docker 29.6; размеры — на момент запуска и зависят от версий образов.

## Один и тот же сервис на разных базах

Flask-приложение собрано на `python:3.12-slim` и `python:3.12-alpine`. `Dockerfile` отличается только базой:

`Dockerfile`:

```text
FROM python:3.12-slim
ENV PIP_NO_CACHE_DIR=1
WORKDIR /app
COPY requirements.txt .
RUN pip install -r requirements.txt
COPY app.py .
CMD ["gunicorn", "-b", "0.0.0.0:8000", "app:app"]
```

Размеры собранных образов (третий — вариант с многоэтапной сборкой, он разобран ниже):

```console
$ docker build -q -t learn/min:slim . > /dev/null && echo slim
slim
$ docker build -q -f Dockerfile.alpine -t learn/min:alpine . > /dev/null && echo alpine
alpine
$ docker build -q -f Dockerfile.venv -t learn/min:venv . > /dev/null && echo venv
venv
$ docker image ls --format '{{.Repository}}:{{.Tag}}  {{.Size}}' | grep -E '^learn/min:(slim|alpine|venv) ' | sort
learn/min:alpine  97.1MB
learn/min:slim  200MB
learn/min:venv  205MB
```

Образ на alpine работает так же:

```console
$ docker run -d --name learn-min -p 18121:8000 learn/min:alpine > /dev/null
$ for i in $(seq 1 30); do curl -sf localhost:18121/ >/dev/null && break; sleep 0.5; done; curl -s localhost:18121/
{"message":"hello"}
```

## Что дал alpine

Размер упал примерно вдвое (97 МБ против 200 МБ), но цена — другая стандартная библиотека C (musl) и менее знакомая среда: пакеты с бинарными расширениями для glibc могут не устанавливаться или требовать компиляции.

## Связанные материалы

- [Обзор](overview.ru.md)
- [Продвинутый уровень](advanced.ru.md)
- [07 · Многоэтапная сборка и BuildKit](../../modules/07-multi-stage-and-buildkit/overview.ru.md)

## Источники

- [Docker: Multi-stage builds](https://docs.docker.com/build/building/multi-stage/)
- [Docker Hub: python](https://hub.docker.com/_/python)
- [Docker: Building best practices](https://docs.docker.com/build/building/best-practices/)
