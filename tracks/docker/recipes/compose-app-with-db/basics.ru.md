---
title: "Приложение с базой данных в Compose: базовая теория"
lang: ru
track: docker
kind: recipe
doc: basics
slug: compose-app-with-db
part: 2
tags: [docker,docker-compose,postgresql,healthcheck,depends-on,volumes,flask]
versions: "Docker 29.6 and Compose v5, postgres:17-alpine, python:3.12-slim, Flask 3, psycopg 3"
status: draft
updated: 2026-12-05
---

# Приложение с базой данных в Compose: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Проверено на Docker 29.6 с Compose v5, образах `postgres:17-alpine` и `python:3.12-slim`. Проект называется `learn-rdb`, порт — 18111.

## Файлы

Приложение считает обращения в таблице `hits`; `compose.yaml` описывает базу, приложение и том:

`app.py`:

```python
import os

import psycopg
from flask import Flask

app = Flask(__name__)


def conn():
    return psycopg.connect(os.environ["DATABASE_URL"], autocommit=True)


with conn() as c:
    c.execute("CREATE TABLE IF NOT EXISTS hits (id int PRIMARY KEY, n int NOT NULL)")
    c.execute("INSERT INTO hits VALUES (1, 0) ON CONFLICT DO NOTHING")


@app.get("/")
def index():
    with conn() as c:
        row = c.execute("UPDATE hits SET n = n + 1 WHERE id = 1 RETURNING n").fetchone()
    return {"hits": row[0]}
```

`requirements.txt`:

```text
flask==3.1.*
gunicorn==23.*
psycopg[binary]==3.*
```

`Dockerfile`:

```text
FROM python:3.12-slim
ENV PYTHONUNBUFFERED=1 PIP_NO_CACHE_DIR=1
RUN useradd --uid 10001 --create-home app
WORKDIR /app
COPY requirements.txt .
RUN pip install -r requirements.txt
COPY app.py .
USER app
CMD ["gunicorn", "-b", "0.0.0.0:8000", "app:app"]
```

`compose.yaml`:

```yaml
services:
  db:
    image: postgres:17-alpine
    environment:
      POSTGRES_PASSWORD: dev-only-password  # a throw-away value for local use; never commit real secrets
      POSTGRES_DB: app
    volumes:
      - pgdata:/var/lib/postgresql/data
    healthcheck:
      test: ["CMD-SHELL", "pg_isready -U postgres -d app"]
      interval: 2s
      timeout: 3s
      retries: 15

  app:
    build: .
    environment:
      DATABASE_URL: postgresql://postgres:dev-only-password@db:5432/app
    depends_on:
      db:
        condition: service_healthy
    ports:
      - "18111:8000"

volumes:
  pgdata:
```

## Запуск

`up -d --build --wait` собирает образ приложения, запускает сервисы и ждёт состояния `healthy` у сервиса с проверкой. Приложение стартует только после того, как база прошла проверку:

```console
$ docker compose -p learn-rdb up -d --build --wait 2>&1 | tail -0; true
$ docker compose -p learn-rdb ps --format '{{.Service}}  {{.Status}}' | sort
app  Up
db  Up (healthy)
```

Каждый запрос увеличивает счётчик в базе:

```console
$ curl -s localhost:18111/
{"hits":1}
$ curl -s localhost:18111/
{"hits":2}
$ curl -s localhost:18111/
{"hits":3}
```

## Что происходит с данными

Команда `down` удаляет контейнеры и сеть, но не том `pgdata`:

```console
$ docker compose -p learn-rdb down 2>&1 | tail -0; true
$ docker volume ls --format '{{.Name}}' | grep learn-rdb
learn-rdb_pgdata
```

После повторного запуска счётчик продолжается с сохранённого значения:

```console
$ docker compose -p learn-rdb up -d --wait 2>&1 | tail -0; true
$ curl -s localhost:18111/
{"hits":4}
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Продвинутый уровень](advanced.ru.md)
- [06 · Docker Compose](../../modules/06-compose/overview.ru.md)

## Источники

- [Docker Compose: services](https://docs.docker.com/reference/compose-file/services/)
- [Docker Compose: depends_on](https://docs.docker.com/reference/compose-file/services/#depends_on)
- [Docker Hub: postgres](https://hub.docker.com/_/postgres)
