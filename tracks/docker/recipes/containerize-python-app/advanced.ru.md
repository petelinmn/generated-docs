---
title: "Контейнеризация Python-приложения: продвинутая теория"
lang: ru
track: docker
kind: recipe
doc: advanced
slug: containerize-python-app
part: 2
tags: [docker,dockerfile,python,flask,gunicorn,non-root,healthcheck,layer-cache]
versions: "Docker 29.6, python:3.12-slim, Flask 3, gunicorn 23"
status: draft
updated: 2026-12-05
---

# Контейнеризация Python-приложения: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовый уровень](basics.ru.md). Версия: Docker 29.6, `python:3.12-slim`.

## Кэш слоёв при правке кода

После правки одного `app.py` повторная сборка использует кэш для слоёв зависимостей: пересобирается только `COPY app.py`:

```console
$ echo '# edited' >> app.py
$ docker build --progress=plain -t learn/rpy:3 . 2>&1
[2/6] RUN useradd --uid 10001 --create-home app      CACHED
[4/6] COPY requirements.txt .                        CACHED
[5/6] RUN pip install -r requirements.txt            CACHED
[6/6] COPY app.py .                                  CACHED
```

## Размер образов

```console
$ docker image ls --format '{{.Repository}}:{{.Tag}}  {{.Size}}' | grep -E '^learn/rpy:(1|2) ' | sort
learn/rpy:1  203MB
learn/rpy:2  200MB
```

Размеры почти одинаковы: улучшенный вариант нужен для безопасности и быстрой пересборки, а не для экономии места. Уменьшать размер — задача минимального образа.

## Частые ошибки

- **`USER` перед установкой зависимостей:** `pip install` без прав записи в системные каталоги падает.
- **`CMD` в shell-форме (`CMD gunicorn ...`):** процесс — дочерний у `/bin/sh` и может не получить `SIGTERM`.
- **`latest` вместо версии базового образа:** воспроизводимость теряется.
- **Секреты в `ENV` или `COPY .env`:** остаются в слоях и истории образа.
- **`HEALTHCHECK` без `start-period`:** контейнер помечается нездоровым, пока приложение стартует.

## Связанные материалы

- [Базовый уровень](basics.ru.md)
- [Экспертный уровень](expert.ru.md)
- [03 · Dockerfile](../../modules/03-dockerfile/overview.ru.md)

## Источники

- [Docker: Build cache](https://docs.docker.com/build/cache/)
- [Docker: HEALTHCHECK](https://docs.docker.com/reference/dockerfile/#healthcheck)
- [Docker: USER](https://docs.docker.com/reference/dockerfile/#user)
