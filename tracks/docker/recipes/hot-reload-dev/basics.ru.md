---
title: "Разработка с горячей перезагрузкой: базовая теория"
lang: ru
track: docker
kind: recipe
doc: basics
slug: hot-reload-dev
part: 2
tags: [docker,docker-compose,compose-watch,bind-mount,hot-reload,flask,development]
versions: "Docker 29.6 and Compose v5, python:3.12-slim, Flask 3"
status: draft
updated: 2026-12-05
---

# Разработка с горячей перезагрузкой: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Проверено на Docker 29.6 с Compose v5, `python:3.12-slim` и Flask 3.

## Bind mount

Образ собран один раз; `command` включает отладочный режим Flask с перезагрузкой, а `compose.yaml` монтирует `app.py` с хоста:

`compose.yaml`:

```yaml
services:
  web:
    build: .
    command: flask --app app run --host 0.0.0.0 --port 8000 --debug
    volumes:
      - ./app.py:/app/app.py
    ports:
      - "18131:8000"
```

После правки файла на хосте (`sed` заменяет `v1` на `v2`) приложение отвечает новой версией без пересборки:

```console
$ docker compose -p learn-rhr1 up -d --build --wait 2>&1 | tail -0; true
$ for i in $(seq 1 30); do curl -sf localhost:18131/ >/dev/null && break; sleep 0.5; done; curl -s localhost:18131/
{
  "version": "v1"
}
$ sed -i 's/v1/v2/' app.py
$ sleep 4; curl -s localhost:18131/
{
  "version": "v2"
}
```

## Что здесь важно

- Образ не пересобирался: изменился только файл, видимый в контейнере.
- Перезагрузку выполняет сам Flask (отладочный режим наблюдает за файлами).
- Монтируется файл `app.py`, а не весь каталог: меньше лишних событий и риск затенить файлы образа.

## Связанные материалы

- [Обзор](overview.ru.md)
- [Продвинутый уровень](advanced.ru.md)
- [04 · Тома и данные](../../modules/04-volumes-and-data/overview.ru.md)

## Источники

- [Docker: Bind mounts](https://docs.docker.com/engine/storage/bind-mounts/)
- [Flask: Debug mode](https://flask.palletsprojects.com/en/stable/debugging/)
- [Docker Compose: Use Compose Watch](https://docs.docker.com/compose/how-tos/file-watch/)
