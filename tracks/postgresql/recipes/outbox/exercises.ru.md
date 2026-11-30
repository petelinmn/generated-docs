---
title: "Упражнения: outbox"
lang: ru
track: postgresql
kind: recipe
doc: exercises
slug: outbox
part: 3
tags: [transactional-outbox,messaging,idempotency,skip-locked]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Упражнения: outbox

🌐 **Русский** · [English](exercises.en.md)

> Создайте в пустой базе таблицы из [минимального решения](basics.ru.md) и выполните вставку заказа.

## 1. 🟢 Возраст очереди

**Задача:** число неотправленных событий и возраст старейшего.

<details><summary>Подсказка</summary>

`count(*)`, `min(created_at)`.

</details>

<details><summary>Решение</summary>

```sql
SELECT count(*) AS pending, now() - min(created_at) AS oldest_age
FROM outbox WHERE published_at IS NULL;
```

Это главная метрика для алерта.

</details>

## 2. 🟡 Забрать и отметить одним оператором

**Задача:** отметьте до 10 событий отправленными и верните их данные.

<details><summary>Подсказка</summary>

`UPDATE ... WHERE id IN (SELECT ... FOR UPDATE SKIP LOCKED) RETURNING`.

</details>

<details><summary>Решение</summary>

```sql
BEGIN;
UPDATE outbox SET published_at = now()
WHERE id IN (SELECT id FROM outbox WHERE published_at IS NULL
             ORDER BY id LIMIT 10 FOR UPDATE SKIP LOCKED)
RETURNING id, topic, payload;
-- publish, then COMMIT; on failure ROLLBACK keeps the rows pending
COMMIT;
```

`RETURNING` не гарантирует порядок строк: отсортируйте в приложении.

</details>

## 3. 🔴 Очистка отправленных

**Задача:** удаляйте отправленные старше семи дней порциями по 1000.

<details><summary>Подсказка</summary>

`DELETE` с подзапросом и `LIMIT`.

</details>

<details><summary>Решение</summary>

```sql
DELETE FROM outbox WHERE id IN (
    SELECT id FROM outbox
    WHERE published_at < now() - interval '7 days'
    ORDER BY id LIMIT 1000
);
```

Повторяйте, пока не вернётся `DELETE 0`; на больших объёмах выгоднее секции по дате.

</details>
