---
title: "An application with a database in Compose: advanced"
lang: en
track: docker
kind: recipe
doc: advanced
slug: compose-app-with-db
part: 2
tags: [docker,docker-compose,postgresql,healthcheck,depends-on,volumes,flask]
versions: "Docker 29.6 and Compose v5, postgres:17-alpine, python:3.12-slim, Flask 3, psycopg 3"
status: draft
updated: 2026-12-05
---

# An application with a database in Compose: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic level](basics.en.md). Version: Docker 29.6, Compose v5, `postgres:17-alpine`.

## Resetting the state

`down -v` removes the volume too: the next start begins with an empty database, and the counter is 1 again:

```console
$ docker compose -p learn-rdb down -v 2>&1 | tail -0; true
$ docker volume ls --format '{{.Name}}' | grep -c learn-rdb || true
0
$ docker compose -p learn-rdb up -d --wait 2>&1 | tail -0; true
$ curl -s localhost:18111/
{"hits":1}
```

## State inside the database

The data can be inspected with a client inside the database container:

```console
$ docker compose -p learn-rdb exec -T db psql -U postgres -d app -c 'SELECT * FROM hits'
 id | n 
----+---
  1 | 1
(1 row)
```

## Common mistakes

- **`depends_on` without `condition: service_healthy`:** the database container is running but the database does not accept connections yet; the application fails at start.
- **Data without a volume:** it vanishes together with the container.
- **Publishing port `5432` outside:** the database becomes reachable from outside for no reason.
- **A password in the repository:** the value in the file is for a local stand only.
- **Changing the database image version on an existing volume:** a major PostgreSQL version is incompatible with the data of the previous one.
- **Creating tables on application import without repeatability:** use `IF NOT EXISTS` or migrations.

## Related materials

- [Basic level](basics.en.md)
- [Expert level](expert.en.md)
- [09 · Compose in practice](../../modules/09-compose-in-practice/overview.en.md)

## Sources

- [Docker Compose: healthcheck](https://docs.docker.com/reference/compose-file/services/#healthcheck)
- [Docker: Volumes](https://docs.docker.com/engine/storage/volumes/)
- [PostgreSQL: pg_isready](https://www.postgresql.org/docs/current/app-pg-isready.html)
