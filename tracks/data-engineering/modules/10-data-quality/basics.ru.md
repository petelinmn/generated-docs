---
title: "Качество данных: базовая теория"
lang: ru
track: data-engineering
kind: module
doc: basics
slug: 10-data-quality
part: 3
tags: [data-engineering, data-quality, data-contracts, data-observability, data-testing]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Качество данных: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [SQL](../../../sql/overview.ru.md), [модуль 01](../01-data-pipelines/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

Дашборд «Лавки чая» три дня показывал рост выручки на 30%. Маркетолог увеличил бюджет. Потом выяснилось: платежи загрузились дважды. Конвейер всё это время был зелёным.

К концу модуля читатель может написать проверки, заметить их слепые места и решить, что делать при провале.

## Модель

Приёмка товара на складе: пересчитать коробки, посмотреть сроки, сверить с накладной. Брак не выбрасывают молча и не выставляют на полку — его откладывают и сообщают поставщику.

```mermaid
flowchart LR
  D["new batch"] --> C{"checks"}
  C -->|pass| P["publish"]
  C -->|critical fail| S["stop and alert"]
  C -->|minor fail| Q["quarantine rows, warn"]
```

## Основные понятия

| Измерение | Вопрос |
|---|---|
| уникальность | нет ли дублей? |
| полнота | нет ли пропусков и все ли строки дошли? |
| корректность | допустимы ли значения? |
| согласованность | сходятся ли связи и суммы? |
| свежесть | насколько данные новы? |

**Проверка** (check, test) — запрос, считающий нарушения.

**Карантин** — место для отложенных плохих строк.

**Контракт данных** — договорённость между поставщиком и потребителем о схеме, смысле и гарантиях.

## Пять проверок

```python
import duckdb

con = duckdb.connect()
con.execute("""
CREATE TABLE orders (id INTEGER, customer_id INTEGER, total DOUBLE, created DATE);
CREATE TABLE customers (id INTEGER);
INSERT INTO customers VALUES (1), (2);
INSERT INTO orders VALUES (1,1,20,'2026-03-01'), (2,2,15,'2026-03-01'),
  (2,2,15,'2026-03-01'), (3,9,-4,'2026-03-01'), (4,1,NULL,'2026-03-01');
""")

# each check is a query that counts the bad rows
checks = {
    "id is unique": "SELECT count(*) FROM (SELECT id FROM orders GROUP BY id HAVING count(*) > 1)",
    "total is present": "SELECT count(*) FROM orders WHERE total IS NULL",
    "total is not negative": "SELECT count(*) FROM orders WHERE total < 0",
    "customer exists": "SELECT count(*) FROM orders o ANTI JOIN customers c ON o.customer_id = c.id",
    "data is fresh": "SELECT CAST(max(created) < DATE '2026-03-02' - 1 AS INTEGER) FROM orders",
}
for name, sql in checks.items():
    bad = con.execute(sql).fetchone()[0]
    print(f"{'FAIL' if bad else 'ok':4} {name:22} {bad}")

print("sum over the dirty table:", con.execute("SELECT sum(total) FROM orders").fetchone()[0])
con.execute("DELETE FROM orders")
bad = sum(con.execute(sql).fetchone()[0] or 0 for name, sql in checks.items())
print("empty table, failed checks:", bad)
print("row count check:", con.execute("SELECT count(*) > 0 FROM orders").fetchone()[0])
```

```text
FAIL id is unique           1
FAIL total is present       1
FAIL total is not negative  1
FAIL customer exists        1
ok   data is fresh          0
sum over the dirty table: 46.0
empty table, failed checks: 0
row count check: False
```

Разбор:

- Найдены дубль, пропущенная сумма, отрицательная сумма и заказ несуществующего клиента.
- Свежесть в порядке: это не говорит о правильности значений.
- Сумма по грязной таблице — 46 — выглядит правдоподобно. Без проверок её некому заподозрить.
- На пустой таблице провалов ноль: нарушающих строк нет, потому что строк нет вовсе. Нужна отдельная проверка объёма.

Последний случай — типичная авария: источник отдал пустой ответ, все тесты зелёные, дашборд показывает ноль.

## Что делать при провале

| Важность | Действие | Пример |
|---|---|---|
| критично | не публиковать, разбудить ответственного | дубли платежей |
| важно | опубликовать с пометкой, задача на сегодня | 2% заказов без города |
| наблюдать | записать метрику | длинные имена |

Оставить вчерашние верные данные обычно лучше, чем показать сегодняшние неверные.

## Где проверять

- **На входе** — поймать проблему источника сразу.
- **После преобразований** — поймать свою ошибку: размножение строк при соединении.
- **Перед публикацией** — сверить итоги с источником.

## Когда что использовать

| Инструмент | Подходит |
|---|---|
| SQL-проверки в задаче | начало, несколько таблиц |
| [тесты dbt](../06-transformations-with-dbt/basics.ru.md) | преобразования уже в dbt |
| Great Expectations, Soda | много источников, отчёты о качестве |
| мониторинг аномалий | пороги трудно задать вручную |

## Попробуйте сами

<details>
<summary>Добавьте проверку «строк не меньше половины вчерашних».</summary>

Пустая и наполовину загруженная таблица будут пойманы; в праздник возможна ложная тревога.

</details>

<details>
<summary>Вставьте заказ с суммой 1 000 000.</summary>

Все пять проверок пройдут: верхней границы нет.

</details>

<details>
<summary>Уберите <code>WHERE total IS NULL</code>-проверку.</summary>

Пропуск останется незамеченным: `total < 0` для `NULL` не выполняется.

</details>

## Ошибки новичка

- ❌ Проверять только схему.
- ❌ Забыть про объём и свежесть.
- ❌ Тревоги, которые все отключили.
- ❌ Чинить данные руками в витрине.

## Итоги

- Зелёный конвейер не гарантирует верные данные.
- Проверки строк дополняются объёмом и свежестью.
- У каждой есть действие и владелец.

**Дальше:** кто имеет право видеть эти данные и сколько стоит их хранить — [модуль 11](../11-governance-and-cost/overview.ru.md). Контракты — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [ML: дрейф данных](../../../machine-learning/modules/12-ml-in-production/overview.ru.md)

## Источники

- [dbt: Data tests](https://docs.getdbt.com/docs/build/data-tests)
- [Great Expectations: Docs](https://docs.greatexpectations.io/docs/core/introduction/)
- [DuckDB: FROM and JOIN clauses](https://duckdb.org/docs/stable/sql/query_syntax/from)
