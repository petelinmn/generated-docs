---
title: "Practicum: An application with a database in Compose"
lang: en
track: docker
kind: recipe
doc: practice
slug: compose-app-with-db
part: 2
tags: [docker,docker-compose,postgresql,healthcheck,depends-on,volumes,flask]
versions: "Docker 29.6 and Compose v5, postgres:17-alpine, python:3.12-slim, Flask 3, psycopg 3"
status: draft
updated: 2027-01-02
---

# Practicum: An application with a database in Compose

🌐 [Русский](practice.ru.md) · **English**

An application with a counter and PostgreSQL start with one command. Then come the checks: what survives recreating the containers, what happens when the database goes down, and how to save the data before a reset.

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments: do not type them. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

Docker and Compose v2 or later are needed. Port 18111 must be free.

```bash
docker compose version
mkdir -p /tmp/dr-compose && cd /tmp/dr-compose
cat > app.py <<'EOT'
import os

import psycopg
from flask import Flask

app = Flask(__name__)


def conn():
    return psycopg.connect(os.environ["DATABASE_URL"], autocommit=True, connect_timeout=3)


with conn() as c:
    c.execute("CREATE TABLE IF NOT EXISTS hits (id int PRIMARY KEY, n int NOT NULL)")
    c.execute("INSERT INTO hits VALUES (1, 0) ON CONFLICT DO NOTHING")


@app.get("/")
def index():
    with conn() as c:
        row = c.execute("UPDATE hits SET n = n + 1 WHERE id = 1 RETURNING n").fetchone()
    return {"hits": row[0]}
EOT
printf 'flask==3.1.*\ngunicorn==23.*\npsycopg[binary]==3.*\n' > requirements.txt
cat > Dockerfile <<'EOT'
FROM python:3.12-slim
ENV PYTHONUNBUFFERED=1 PIP_NO_CACHE_DIR=1
RUN useradd --uid 10001 --create-home app
WORKDIR /app
COPY requirements.txt .
RUN pip install -r requirements.txt
COPY app.py .
USER app
CMD ["gunicorn", "-b", "0.0.0.0:8000", "app:app"]
EOT
ls
```

```text
Docker Compose version v2.40.3-desktop.1
Dockerfile
app.py
requirements.txt
```

## Part 1. The project description

The password is in the `.env` file, which Compose reads by itself; `compose.yaml` holds only the variable name.

```bash
echo 'DB_PASSWORD=dev-only-password' > .env                  # local value; keep .env out of git
cat > compose.yaml <<'EOT'
name: learn-rdb
services:
  db:
    image: postgres:17-alpine
    environment:
      POSTGRES_PASSWORD: ${DB_PASSWORD:?set DB_PASSWORD in .env}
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
      DATABASE_URL: postgresql://postgres:${DB_PASSWORD}@db:5432/app
    depends_on:
      db:
        condition: service_healthy
    ports:
      - "18111:8000"

volumes:
  pgdata:
EOT
docker compose config --services                             # the file is valid
docker compose config | grep DATABASE_URL                    # variables are substituted
```

```text
db
app
      DATABASE_URL: postgresql://postgres:dev-only-password@db:5432/app
```

## Part 2. Starting

```bash
docker compose --progress quiet up -d --build --wait
docker compose ps --format 'table {{.Service}}\t{{.Status}}'
hit() { curl -sf --retry 20 --retry-all-errors --retry-delay 1 localhost:18111/; }
hit; hit; hit
```

```text
SERVICE   STATUS
app       Up 1 second
db        Up N seconds (healthy)
{"hits":1}
{"hits":2}
{"hits":3}
```

**Check:** the database is `healthy`, and the counter grows with each request. The application waited for the database thanks to `condition: service_healthy`.

## Part 3. The project network

A service name is its address inside the network. The database publishes no port, so it cannot be reached from outside.

```bash
docker compose exec -T app python -c "import socket; print('db resolves to', socket.gethostbyname('db'))"
docker compose port app 8000
docker compose ps db --format '{{.Ports}}'                   # no 0.0.0.0:... -> only the internal port
```

```text
db resolves to 172.22.0.2
0.0.0.0:18111
5432/tcp
```

## Part 4. Data outlives the containers

```bash
docker compose --progress quiet down                         # containers and the network are gone
docker volume ls -q | grep learn-rdb                         # the volume is not
docker compose --progress quiet up -d --wait
hit
```

```text
learn-rdb_pgdata
{"hits":4}
```

**Check:** the counter went on from 4 and did not start from 1.

## Part 5. The database goes down

```bash
docker compose --progress quiet stop db
curl -s -o /dev/null -w 'without the database: HTTP %{http_code}\n' localhost:18111/
docker compose --progress quiet up -d --wait db
hit
```

```text
without the database: HTTP 500
{"hits":5}
```

**Check:** without the database the application answers 500 but does not crash; once it is back, work goes on with no restart, because a connection is opened for every request.

## Part 6. A backup and a reset

`down -v` deletes the volume with its data. A logical backup is taken before that and restored after.

```bash
docker compose exec -T db pg_dump -U postgres --clean --if-exists app > backup.sql
grep -A2 '^COPY' backup.sql
docker compose --progress quiet down -v                      # DANGER: the data is gone
docker compose --progress quiet up -d --wait
hit                                                          # an empty database: counting from 1
docker compose exec -T db psql -q -U postgres -d app < backup.sql >/dev/null
hit                                                          # the saved value + 1
```

```text
COPY public.hits (id, n) FROM stdin;
1	5
\.
{"hits":1}
{"hits":6}
```

**Check:** after the reset the counter is 1, after the restore it goes on from the saved value.

## Cleaning up

```bash
docker compose --progress quiet down -v --rmi local
docker volume ls -q | grep -c learn-rdb
cd ~ && rm -rf /tmp/dr-compose
```

```text
0
```

## Related materials

- [Overview](overview.en.md)
- [Basic theory](basics.en.md)
- [Advanced theory](advanced.en.md)
- [Expert theory](expert.en.md)
- [Exercises](exercises.en.md)
