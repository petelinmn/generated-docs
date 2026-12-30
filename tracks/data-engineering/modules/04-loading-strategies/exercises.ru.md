---
title: "Упражнения: Стратегии загрузки"
lang: ru
track: data-engineering
kind: module
doc: exercises
slug: 04-loading-strategies
part: 1
tags: [data-engineering, incremental-load, cdc, idempotency, backfill, upsert]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Упражнения: Стратегии загрузки

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Сверка

**Задача:** найти `id`, различающиеся между `source` и `target`.

**Ожидаемый результат:** заказ 2 лишний в приёмнике.

<details><summary>Подсказка</summary>

`EXCEPT`.

</details>

<details><summary>Решение</summary>

```python
print("extra:", con.execute("SELECT id FROM target EXCEPT SELECT id FROM source").fetchall())
print("missing:", con.execute("SELECT id FROM source EXCEPT SELECT id FROM target").fetchall())
```

</details>

## 2. 🟡 Мягкое удаление

**Задача:** добавить `deleted_at` и пропустить удаление через инкремент.

**Ожидаемый результат:** в приёмнике у заказа 3 статус `deleted`.

<details><summary>Подсказка</summary>

Удаление как обновление.

</details>

<details><summary>Решение</summary>

```python
con.execute("UPDATE source SET status='deleted', updated_at='2026-03-01 12:00' WHERE id=3")
incremental(overlap_minutes=60)
print(state())
```

</details>

## 3. 🔴 Отметка в той же транзакции

**Задача:** хранить водяной знак в таблице и обновлять вместе с данными.

**Ожидаемый результат:** при исключении не меняются ни данные, ни отметка.

<details><summary>Подсказка</summary>

`BEGIN`, `ROLLBACK`.

</details>

<details><summary>Решение</summary>

```python
con.execute("CREATE TABLE marks (name VARCHAR PRIMARY KEY, value TIMESTAMP)")
con.execute("INSERT INTO marks VALUES ('orders', '1970-01-01')")

def load(fail=False):
    con.execute("BEGIN")
    try:
        mark = con.execute("SELECT value FROM marks WHERE name='orders'").fetchone()[0]
        con.execute("""INSERT INTO target SELECT * FROM source WHERE updated_at > ? - INTERVAL 1 HOUR
            ON CONFLICT (id) DO UPDATE SET status = excluded.status, updated_at = excluded.updated_at""", [mark])
        if fail:
            raise RuntimeError("crash")
        con.execute("UPDATE marks SET value = (SELECT max(updated_at) FROM target) WHERE name='orders'")
        con.execute("COMMIT")
    except Exception:
        con.execute("ROLLBACK")
        raise
```

</details>
