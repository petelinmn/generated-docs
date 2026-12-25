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
status: draft
updated: 2026-12-25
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

## Внешний ключ без долгой блокировки

Как и `CHECK`, внешний ключ добавляют в два шага. `NOT VALID` сразу проверяет новые строки, а старые — позже:

```sql
ALTER TABLE o ADD CONSTRAINT o_c_fk FOREIGN KEY (c_id) REFERENCES c NOT VALID;
INSERT INTO o VALUES (3, 98);            -- ERROR: Key (c_id)=(98) is not present
ALTER TABLE o VALIDATE CONSTRAINT o_c_fk; -- ERROR: Key (c_id)=(99) is not present
DELETE FROM o WHERE id = 2;               -- fix the old bad row
ALTER TABLE o VALIDATE CONSTRAINT o_c_fk; -- ALTER TABLE
```

Провал `VALIDATE` не удаляет ограничение: новые строки по-прежнему защищены, и проверку повторяют после исправления данных.

## Повтор по lock_timeout

`lock_timeout` прерывает миграцию, а не ждёт замок. Без повтора развёртывание упадёт из-за одного долгого запроса:

```bash
for i in 1 2 3 4 5; do
  psql -X -q -v ON_ERROR_STOP=1 -f migration.sql && break
  sleep 0.5
done
```

```text
ERROR:  canceling statement due to lock timeout
ERROR:  canceling statement due to lock timeout
(the third attempt succeeded)
```

В начале `migration.sql` стоит `SET lock_timeout = '200ms';`. Повторять можно только миграцию из одной транзакции или идемпотентную. После последней неудачной попытки скрипт должен завершиться с ошибкой.

## Частые ошибки

- ❌ Переименовать столбец одним релизом → ✅ добавить новый, писать в оба, переключить чтение, удалить старый.
- ❌ DDL без `lock_timeout` → ✅ с таймаутом и повтором.
- ❌ Править уже применённую миграцию → ✅ новая миграция.
- ❌ Считать откат бесплатным → ✅ удалённые данные откат не вернёт.

## Источники

- [ALTER TABLE](https://www.postgresql.org/docs/17/sql-altertable.html)
- [CREATE INDEX](https://www.postgresql.org/docs/17/sql-createindex.html)
