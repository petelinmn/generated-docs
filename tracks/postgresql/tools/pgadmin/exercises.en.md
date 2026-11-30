---
title: "Exercises: pgAdmin"
lang: en
track: postgresql
kind: library
doc: exercises
slug: pgadmin
part: 1
tags: [pgadmin,gui,administration]
versions: "pgAdmin 4 9.19, PostgreSQL 17"
status: verified
updated: 2026-11-30
---

# Exercises: pgAdmin

🌐 [Русский](exercises.ru.md) · **English**

## 1. 🟢 Connect from a container

**Task:** run the server and pgAdmin on one network and register the server.

<details><summary>Solution</summary>

```bash
docker network create lab
docker run -d --name db --network lab -e POSTGRES_PASSWORD=learn postgres:17-alpine
docker run -d --name pgadmin --network lab -p 8080:80 \
  -e PGADMIN_DEFAULT_EMAIL=admin@example.com -e PGADMIN_DEFAULT_PASSWORD=learn dpage/pgadmin4
```

In the registration dialog: host `db`, port `5432`, user `postgres`, password `learn`.

</details>

## 2. 🟡 Compare plans

**Task:** create a large table and look at a lookup plan before and after an index.

<details><summary>Solution</summary>

```sql
CREATE TABLE big AS SELECT g AS id FROM generate_series(1, 100000) g;
ANALYZE big;
SELECT * FROM big WHERE id = 42;   -- press Explain Analyze
CREATE INDEX ON big (id);
```

Before the index the graphical plan shows a sequential scan, after it index access.

</details>

## 3. 🟡 Back up and restore

**Task:** back up a database with the Backup dialog and restore it into a new one.

<details><summary>Solution</summary>

Backup: Custom format and a file name. Create an empty database, choose Restore from its context menu with the same file and the Single transaction option. Check the Processes tab and the row counts.

</details>
