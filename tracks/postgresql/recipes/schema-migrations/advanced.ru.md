---
title: "Миграции схемы: для production"
lang: ru
track: postgresql
kind: recipe
doc: advanced
slug: schema-migrations
part: 2
tags: [schema-migrations,ddl,locks,zero-downtime]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Миграции схемы: для production

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Продолжаем [минимальное решение](basics.ru.md).

## Расширить, перенести, сузить

Во время развёртывания работают старая и новая версии приложения, поэтому изменение делят на шаги: добавить новое (expand), перенести данные, удалить старое (contract) — отдельными релизами.

## Заполнение порциями

Один огромный `UPDATE` держит блокировки строк и раздувает таблицу. Обновляйте порциями, каждая — своя транзакция, пока не будет `UPDATE 0`:

```sql
UPDATE users SET email = name || '@example.com'
WHERE id IN (SELECT id FROM users WHERE email IS NULL ORDER BY id LIMIT 400);
```

```text
UPDATE 400
UPDATE 400
UPDATE 200
UPDATE 0
```

## NOT NULL без долгой блокировки

```sql
UPDATE users SET email = name || '@example.com' WHERE email IS NULL;
ALTER TABLE users ADD CONSTRAINT users_email_nn CHECK (email IS NOT NULL) NOT VALID;
ALTER TABLE users VALIDATE CONSTRAINT users_email_nn;
ALTER TABLE users ALTER COLUMN email SET NOT NULL;
ALTER TABLE users DROP CONSTRAINT users_email_nn;
```

`NOT VALID` добавляется быстро и сразу проверяет новые строки; `VALIDATE` проверяет старые под слабой блокировкой; действительный `CHECK` позволяет `SET NOT NULL` не сканировать таблицу.

## Уникальность без блокировки записи

```sql
CREATE UNIQUE INDEX CONCURRENTLY users_email_key ON users (email);
ALTER TABLE users ADD CONSTRAINT users_email_key UNIQUE USING INDEX users_email_key;
```

`CONCURRENTLY` нельзя выполнить внутри транзакции: такую миграцию помечают в инструменте как нетранзакционную.

## Частые ошибки

- ❌ Переименовать столбец одним релизом → ✅ добавить новый, писать в оба, переключить чтение, удалить старый.
- ❌ DDL без `lock_timeout` → ✅ с таймаутом и повтором.
- ❌ Править уже применённую миграцию → ✅ новая миграция.
- ❌ Считать откат бесплатным → ✅ удалённые данные откат не вернёт.

## Источники

- [ALTER TABLE](https://www.postgresql.org/docs/17/sql-altertable.html)
- [CREATE INDEX](https://www.postgresql.org/docs/17/sql-createindex.html)
