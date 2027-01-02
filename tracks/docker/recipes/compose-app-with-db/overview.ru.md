---
title: "Приложение с базой данных в Compose"
lang: ru
track: docker
kind: recipe
doc: overview
slug: compose-app-with-db
part: 2
levels: [1, 2, 3, 4]
tags: [docker,docker-compose,postgresql,healthcheck,depends-on,volumes,flask]
versions: "Docker 29.6 and Compose v5, postgres:17-alpine, python:3.12-slim, Flask 3, psycopg 3"
status: draft
updated: 2027-01-02
---

# Приложение с базой данных в Compose

🌐 **Русский** · [English](overview.en.md)

> Рецепт: запустить приложение и базу данных PostgreSQL одним файлом `compose.yaml` — с томом для данных, проверкой готовности базы и правильным порядком запуска.

## Коротко

Приложению нужна база, и «запустить контейнеры» недостаточно: база готова к соединениям позже, чем стартует её процесс, а данные не должны пропадать с контейнером. Compose описывает оба сервиса, именованный том `pgdata` хранит данные, `healthcheck` базы (`pg_isready`) и `depends_on: condition: service_healthy` заставляют приложение ждать готовности базы. Рецепт собирает такой стенд и проверяет, что данные переживают `docker compose down`, а `down -v` их удаляет.

## Ключевые идеи

- Два сервиса в одной сети: приложение обращается к базе по имени сервиса `db`.
- Данные базы — в именованном томе: контейнер можно пересоздать без потери данных.
- `healthcheck` с `pg_isready` определяет готовность базы.
- `depends_on` с `condition: service_healthy` задаёт порядок запуска.
- `up --wait` дожидается состояния `healthy`.
- `down` сохраняет тома, `down -v` удаляет их.
- Пароль в файле — только для локальной разработки; настоящие секреты передают иначе.

## Минимальный пример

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

```console
$ docker compose -p learn-rdb up -d --build --wait 2>&1 | tail -0; true
$ docker compose -p learn-rdb ps --format '{{.Service}}  {{.Status}}' | sort
app  Up
db  Up (healthy)
```

```console
$ curl -s localhost:18111/
{"hits":1}
$ curl -s localhost:18111/
{"hits":2}
$ curl -s localhost:18111/
{"hits":3}
```

## Когда использовать и когда нет

| Ситуация | Подход |
|---|---|
| Локальная разработка с базой | этот рецепт |
| Тесты с настоящей базой | тот же `compose.yaml`, отдельное имя проекта |
| Продакшен | управляемая база или оркестратор ([Kubernetes](../../../kubernetes/overview.ru.md)) |
| Нужна горячая перезагрузка | рецепт |

- ❌ Не публикуйте порт базы наружу без необходимости: приложению хватает внутренней сети.
- ❌ Не храните реальные пароли в `compose.yaml`.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `compose.yaml`, запуск, данные и тома |
| [2. Продвинутая теория](advanced.ru.md) | сброс состояния, частые ошибки |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn docker compose-app-with-db level 5` |
| 6. Тесты | пока не создан — `/learn docker compose-app-with-db level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [06 · Docker Compose](../../modules/06-compose/overview.ru.md)
- [09 · Compose на практике](../../modules/09-compose-in-practice/overview.ru.md)
- [04 · Тома и данные](../../modules/04-volumes-and-data/overview.ru.md)
- [Контейнеризация Python-приложения](../containerize-python-app/overview.ru.md)
