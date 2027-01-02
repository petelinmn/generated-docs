---
title: "An application with a database in Compose"
lang: en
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

# An application with a database in Compose

🌐 [Русский](overview.ru.md) · **English**

> Recipe: run an application and a PostgreSQL database with one `compose.yaml` file — with a volume for the data, a readiness check of the database and the right start order.

## In short

An application needs a database, and "start the containers" is not enough: the database is ready for connections later than its process starts, and the data must not vanish with the container. Compose describes both services, the named volume `pgdata` keeps the data, the database `healthcheck` (`pg_isready`) and `depends_on: condition: service_healthy` make the application wait for the database. The recipe builds such a stand and checks that the data survives `docker compose down` and that `down -v` removes it.

## Key ideas

- Two services on one network: the application reaches the database by the service name `db`.
- The database data is in a named volume: the container can be recreated without losing data.
- A `healthcheck` with `pg_isready` determines database readiness.
- `depends_on` with `condition: service_healthy` sets the start order.
- `up --wait` waits for the `healthy` state.
- `down` keeps volumes, `down -v` removes them.
- A password in a file is for local development only; real secrets are delivered differently.

## Minimal example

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

## When to use and when not

| Situation | Approach |
|---|---|
| Local development with a database | this recipe |
| Tests with a real database | the same `compose.yaml`, a separate project name |
| Production | a managed database or an orchestrator ([Kubernetes](../../../kubernetes/overview.en.md)) |
| Hot reload is needed | the recipe |

- ❌ Do not publish the database port outside without need: the application is fine with the internal network.
- ❌ Do not keep real passwords in `compose.yaml`.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | `compose.yaml`, starting, data and volumes |
| [2. Advanced theory](advanced.en.md) | resetting state, common mistakes |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn docker compose-app-with-db level 5` |
| 6. Tests | not created yet — `/learn docker compose-app-with-db level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [06 · Docker Compose](../../modules/06-compose/overview.en.md)
- [09 · Compose in practice](../../modules/09-compose-in-practice/overview.en.md)
- [04 · Volumes and data](../../modules/04-volumes-and-data/overview.en.md)
- [Containerizing a Python application](../containerize-python-app/overview.en.md)
