---
title: "Упражнения: Конвейеры данных"
lang: ru
track: data-engineering
kind: module
doc: exercises
slug: 01-data-pipelines
part: 1
tags: [data-engineering, etl, elt, batch-processing, stream-processing, idempotency]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Упражнения: Конвейеры данных

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Пересчёт трёх дней

**Задача:** загрузить 1–3 марта циклом, используя `load_replace`.

**Ожидаемый результат:** строки за дни, где есть заказы; повтор цикла ничего не меняет.

<details><summary>Подсказка</summary>

Период — параметр.

</details>

<details><summary>Решение</summary>

```python
for day in ("2026-03-01", "2026-03-02", "2026-03-03"):
    load_replace(day)
show("three days:")
```

За 3 марта строки нет: заказов не было.

</details>

## 2. 🟡 Плохие строки

**Задача:** отделить заказы с отрицательной суммой в таблицу `rejected`.

**Ожидаемый результат:** в витрину они не попадают, но не теряются.

<details><summary>Подсказка</summary>

Два `INSERT` с противоположными условиями.

</details>

<details><summary>Решение</summary>

```sql
CREATE TABLE rejected AS SELECT * FROM source_orders WHERE total < 0;
CREATE VIEW good_orders AS SELECT * FROM source_orders WHERE total >= 0;
```

Витрину строить по `good_orders`, а число строк в `rejected` проверять и сообщать.

</details>

## 3. 🔴 Проверка перед публикацией

**Задача:** не заменять день, если источник за него пуст, а в витрине строка уже есть.

**Ожидаемый результат:** исключение, витрина не изменилась.

<details><summary>Подсказка</summary>

Посчитать строки источника до удаления.

</details>

<details><summary>Решение</summary>

```python
def load_checked(day):
    new = con.execute("SELECT count(*) FROM source_orders WHERE created = ?", [day]).fetchone()[0]
    old = con.execute("SELECT count(*) FROM daily_sales WHERE day = ?", [day]).fetchone()[0]
    if new == 0 and old > 0:
        raise ValueError(f"source is empty for {day}, keeping the old result")
    load_replace(day)
```

</details>
