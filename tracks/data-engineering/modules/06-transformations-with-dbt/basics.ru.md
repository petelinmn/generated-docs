---
title: "Преобразования в dbt: базовая теория"
lang: ru
track: data-engineering
kind: module
doc: basics
slug: 06-transformations-with-dbt
part: 2
tags: [data-engineering, dbt, elt, data-testing, lineage]
versions: "Python 3.13; dbt-core 1.12; dbt-duckdb 1.12"
status: draft
updated: 2026-12-30
---

# Преобразования в dbt: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [SQL](../../../sql/overview.ru.md), [модуль 03](../03-data-warehouse-modeling/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

В хранилище «Лавки чая» накопилось сорок SQL-скриптов. Никто не знает, в каком порядке их запускать, что сломается после переименования столбца и почему в выручке клиента появился минус.

К концу модуля читатель может описать преобразования как модели dbt, связать их и проверить тестами.

## Модель

Вместо тетради с инструкциями «сначала это, потом то» — рецепты, в каждом из которых названы ингредиенты. Порядок приготовления следует из самих рецептов.

```mermaid
flowchart LR
  S["stg_orders"] --> M["customer_revenue"]
  S -. tests .-> T["unique, not_null, no negative totals"]
```

## Основные понятия

**Модель** — файл `.sql` с одним `SELECT`. dbt создаёт из него представление или таблицу.

**`ref('имя')`** — ссылка на другую модель. По ссылкам строится граф.

**Материализация** — чем станет модель: `view`, `table`, `incremental`.

**Тест данных** — запрос, который должен вернуть пустой результат. Встроенные: `unique`, `not_null`, `accepted_values`, `relationships`.

**Профиль** — куда подключаться: тип базы и параметры.

**Lineage** — происхождение данных: из чего получена каждая таблица.

## Проект целиком

Пример создаёт проект из пяти файлов во временной папке и запускает `dbt build`. База — файл DuckDB, сервер не нужен. Требуется пакет `dbt-duckdb`. В данных заложена отрицательная сумма.

```python
import os, pathlib, re, subprocess, sys, tempfile

os.chdir(tempfile.mkdtemp())
files = {
    "dbt_project.yml": "name: tea\nprofile: tea\nversion: '1.0'\nmodel-paths: [models]\n",
    "profiles.yml": "tea:\n  target: dev\n  outputs:\n    dev: {type: duckdb, path: tea.duckdb}\n",
    "models/stg_orders.sql": "select * from (values (1, 'anna', 12.5), (2, 'boris', 7.0), (3, 'anna', -5.0))\n  as t(order_id, customer, total)\n",
    "models/customer_revenue.sql": "select customer, sum(total) as revenue\nfrom {{ ref('stg_orders') }}\ngroup by customer\n",
    "models/schema.yml": """version: 2
models:
  - name: stg_orders
    columns:
      - name: order_id
        data_tests: [unique, not_null]
      - name: total
        data_tests:
          - dbt_utils_is_not_needed
""",
}
files["models/schema.yml"] = files["models/schema.yml"].replace("""      - name: total
        data_tests:
          - dbt_utils_is_not_needed
""", "")
files["tests/no_negative_totals.sql"] = "select * from {{ ref('stg_orders') }} where total < 0\n"
for name, text in files.items():
    path = pathlib.Path(name)
    path.parent.mkdir(exist_ok=True)
    path.write_text(text)

dbt = pathlib.Path(sys.executable).with_name("dbt")
result = subprocess.run([str(dbt), "build", "--profiles-dir", ".", "--no-use-colors"], capture_output=True, text=True)
for line in result.stdout.splitlines():
    if re.search(r"(OK|PASS|FAIL|SKIP|ERROR) |Done\.", line):
        print(re.sub(r"^\d\d:\d\d:\d\d +| in \d+\.\d+s| *\[|\]$", " ", line).strip())
print("exit code:", result.returncode)
```

```text
1 of 5 OK created sql view model main.stg_orders ............................... OK
2 of 5 FAIL 1 no_negative_totals ............................................... FAIL 1
3 of 5 PASS not_null_stg_orders_order_id ....................................... PASS
4 of 5 PASS unique_stg_orders_order_id ......................................... PASS
5 of 5 SKIP relation main.customer_revenue ..................................... SKIP
Done. PASS=3 WARN=0 ERROR=1 SKIP=1 NO-OP=0 REUSED=0 TOTAL=5
exit code: 1
```

Разбор:

- dbt сам понял порядок: сначала `stg_orders`, затем тесты на неё.
- Два теста из `schema.yml` прошли.
- Тест `no_negative_totals` — обычный запрос в папке `tests/`; он вернул одну строку и упал.
- `customer_revenue` пропущена (`SKIP`): строить витрину на плохих данных dbt не стал.
- Код возврата 1: оркестратор или CI увидит сбой.

## Что дают файлы проекта

| Файл | Роль |
|---|---|
| `dbt_project.yml` | имя проекта, где модели |
| `profiles.yml` | подключение; хранит секреты и не коммитится |
| `models/*.sql` | преобразования |
| `models/schema.yml` | описания и тесты |
| `tests/*.sql` | свои проверки |

Преобразования лежат в git: их ревьюят и запускают в CI на тестовой схеме.

## Когда что использовать

| Способ | Подходит | Не подходит |
|---|---|---|
| dbt | много SQL-моделей, команда аналитиков | загрузка из источников, обработка потока |
| представления вручную | несколько объектов | тесты и порядок |
| хранимые процедуры | сложная процедурная логика | прозрачный граф и ревью |
| Spark | объёмы вне возможностей базы | обычные преобразования в хранилище |

dbt вычислений не выполняет: он отправляет SQL в базу.

## Попробуйте сами

<details>
<summary>Замените <code>-5.0</code> на <code>5.0</code>.</summary>

Все тесты пройдут, `customer_revenue` будет построена, код возврата 0.

</details>

<details>
<summary>Замените <code>ref('stg_orders')</code> на <code>main.stg_orders</code>.</summary>

dbt не увидит зависимости: в проверочном запуске витрина стала строиться раньше, чем появилась `stg_orders`, и упала с ошибкой.

</details>

<details>
<summary>Сделайте два заказа с <code>order_id = 1</code>.</summary>

Упадёт тест `unique`, и зависимая модель будет пропущена.

</details>

## Ошибки новичка

- ❌ Писать имена таблиц вместо `ref`.
- ❌ Модели без тестов.
- ❌ Одна модель на 500 строк.
- ❌ Профиль с паролем в репозитории.
- ❌ Всё делать инкрементальным с первого дня.

## Итоги

- Модель — `SELECT` в файле.
- `ref` строит граф.
- Тесты не пускают плохие данные дальше.
- Проект живёт в git.

**Дальше:** что делать, когда одной машины мало — [модуль 07](../07-distributed-processing/overview.ru.md). Инкрементальные модели — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [ClickHouse](../../../clickhouse/overview.ru.md), [PostgreSQL](../../../postgresql/overview.ru.md)

## Источники

- [dbt: SQL models](https://docs.getdbt.com/docs/build/sql-models)
- [dbt: Data tests](https://docs.getdbt.com/docs/build/data-tests)
- [dbt-duckdb](https://github.com/duckdb/dbt-duckdb)
