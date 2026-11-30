---
title: "Упражнения: pgAdmin"
lang: ru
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

# Упражнения: pgAdmin

🌐 **Русский** · [English](exercises.en.md)

## 1. 🟢 Подключиться из контейнера

**Задача:** запустите сервер и pgAdmin в одной сети и зарегистрируйте сервер.

<details><summary>Решение</summary>

```bash
docker network create lab
docker run -d --name db --network lab -e POSTGRES_PASSWORD=learn postgres:17-alpine
docker run -d --name pgadmin --network lab -p 8080:80 \
  -e PGADMIN_DEFAULT_EMAIL=admin@example.com -e PGADMIN_DEFAULT_PASSWORD=learn dpage/pgadmin4
```

В диалоге регистрации: хост `db`, порт `5432`, пользователь `postgres`, пароль `learn`.

</details>

## 2. 🟡 Сравнить планы

**Задача:** создайте большую таблицу, посмотрите план поиска до и после индекса.

<details><summary>Решение</summary>

```sql
CREATE TABLE big AS SELECT g AS id FROM generate_series(1, 100000) g;
ANALYZE big;
SELECT * FROM big WHERE id = 42;   -- press Explain Analyze
CREATE INDEX ON big (id);
```

До индекса в графическом плане — последовательное сканирование, после — обращение к индексу.

</details>

## 3. 🟡 Копия и восстановление

**Задача:** сделайте копию базы диалогом Backup и восстановите в новую базу.

<details><summary>Решение</summary>

Backup: формат Custom, имя файла. Создайте пустую базу, в её контекстном меню — Restore с тем же файлом и опцией Single transaction. Проверьте вкладку Processes и число строк.

</details>
