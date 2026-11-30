---
title: "pgAdmin: basics"
lang: en
track: postgresql
kind: library
doc: basics
slug: pgadmin
part: 1
tags: [pgadmin,gui,administration]
versions: "pgAdmin 4 9.19, PostgreSQL 17"
status: draft
updated: 2026-11-30
---

# pgAdmin: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](../../modules/01-postgresql-basics/basics.en.md) · **Time:** ~1 h

pgAdmin 4 is a graphical client and administration tool for PostgreSQL. It runs as a desktop application or a web server. The description follows the 9.19 documentation; menu names may differ in other versions.

> ⚠️ Проверить: the interface scenarios and the pgAdmin container start come from the 9.19 documentation and were not run.

## Running in a container

```bash
docker run -d --name pgadmin -p 8080:80 \
  -e PGADMIN_DEFAULT_EMAIL=admin@example.com \
  -e PGADMIN_DEFAULT_PASSWORD=learn \
  -v pgadmin-data:/var/lib/pgadmin \
  dpage/pgadmin4
```

Both variables are required. The container runs in server mode and listens on port 80; the `/var/lib/pgadmin` volume keeps settings. Open `http://localhost:8080`. The password is for a local lab only; do not expose the port.

## Connecting to a server

Register a server (Register → Server): on the connection tab give host, port, database and user. From the container, `localhost` is pgAdmin itself: use a shared Docker network and the database container name.

## First actions

- The object tree on the left: servers, databases, schemas, tables.
- The Query Tool opens from the Tools menu or a node's context menu: write SQL and watch the Data Output and Messages panels.

## Beginner mistakes

- ❌ Host `localhost` from the pgAdmin container → ✅ the container name on a shared network.
- ❌ Exposing pgAdmin to the internet → ✅ keep it local or behind protected access.

## Related materials

- [psql](../psql/overview.en.md)

## Sources

- [Container Deployment](https://www.pgadmin.org/docs/pgadmin4/latest/container_deployment.html)
- [Query Tool](https://www.pgadmin.org/docs/pgadmin4/latest/query_tool.html)
