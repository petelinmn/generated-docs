---
title: "Стратегии загрузки: базовая теория"
lang: ru
track: data-engineering
kind: module
doc: basics
slug: 04-loading-strategies
part: 1
tags: [data-engineering, incremental-load, cdc, idempotency, backfill, upsert]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Стратегии загрузки: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 01](../01-data-pipelines/overview.ru.md): идемпотентность · **Время:** ~3 ч

## О чём этот модуль

Таблица заказов «Лавки чая» выросла. Копировать её целиком каждый час стало долго и заметно для базы магазина. Напрашивается «брать только новое» — и через месяц сумма в хранилище не сходится с суммой в магазине.

К концу модуля читатель может выбрать стратегию загрузки и знает, какие изменения каждая из них теряет.

## Модель

Следить за чужой тетрадью можно тремя способами: переписывать её заново; переписывать страницы с пометкой новее вчерашней; или получать копию каждой правки в момент, когда её делают.

```mermaid
flowchart LR
  S["source table"] -->|full| T["copy everything"]
  S -->|incremental| W["rows with updated_at > watermark"]
  S -->|CDC| L["read the database change log"]
```

## Основные понятия

**Полная загрузка** (full load) — всё заново, обычно в новую таблицу с подменой.

**Инкрементальная** — только изменения с прошлого раза.

**Водяной знак** (watermark) — отметка, докуда уже загружено: максимальный `updated_at` или `id`.

**Upsert** — вставить, а если ключ уже есть, обновить.

**CDC** (change data capture) — получение каждого изменения из журнала базы: вставок, обновлений и удалений.

**Backfill** — загрузка или пересчёт прошлых периодов.

**Жёсткое и мягкое удаление** — строка исчезает или получает отметку `deleted_at`.

## Что ломается в «брать только новое»

```python
import duckdb

con = duckdb.connect()
con.execute("CREATE TABLE source (id INTEGER, status VARCHAR, updated_at TIMESTAMP)")
con.execute("CREATE TABLE target (id INTEGER PRIMARY KEY, status VARCHAR, updated_at TIMESTAMP)")
con.execute("""INSERT INTO source VALUES
 (1,'new','2026-03-01 10:00'), (2,'new','2026-03-01 10:05'), (3,'new','2026-03-01 10:10')""")

def incremental(overlap_minutes=0):
    mark = con.execute("SELECT coalesce(max(updated_at), '1970-01-01') FROM target").fetchone()[0]
    rows = con.execute("""SELECT * FROM source WHERE updated_at > ? - to_minutes(?)""",
                       [mark, overlap_minutes]).fetchall()
    for row in rows:
        con.execute("""INSERT INTO target VALUES (?, ?, ?)
            ON CONFLICT (id) DO UPDATE SET status = excluded.status, updated_at = excluded.updated_at""", row)
    return len(rows)

def state():
    return con.execute("SELECT id, status FROM target ORDER BY id").fetchall()

print("first load:", incremental(), state())

con.execute("UPDATE source SET status='paid', updated_at='2026-03-01 11:00' WHERE id=1")
# committed late: the timestamp is older than what we have already loaded
con.execute("INSERT INTO source VALUES (4,'new','2026-03-01 10:08')")
con.execute("DELETE FROM source WHERE id=2")

print("watermark:", incremental(), state())
print("with overlap:", incremental(overlap_minutes=60), state())
```

```text
first load: 3 [(1, 'new'), (2, 'new'), (3, 'new')]
watermark: 1 [(1, 'paid'), (2, 'new'), (3, 'new')]
with overlap: 3 [(1, 'paid'), (2, 'new'), (3, 'new'), (4, 'new')]
```

Разбор:

- Первая загрузка взяла всё.
- Обновление заказа 1 замечено: его `updated_at` новее отметки.
- Заказ 4 потерян. Транзакция получила время 10:08, а зафиксировалась позже, когда отметка уже стояла на 10:10.
- Удалённый заказ 2 остался в приёмнике: запрос не может выбрать то, чего нет.
- Загрузка с перекрытием в час вернула заказ 4. Повторно прочитанные строки не задвоились, потому что запись — upsert по ключу.
- Заказ 2 всё ещё на месте: перекрытие удалений не находит.

Ни одна из этих потерь не выглядит как ошибка: конвейер «зелёный», данные неверны.

## Как поймать удаления

| Способ | Что нужно | Цена |
|---|---|---|
| мягкое удаление | изменить приложение | строки копятся |
| сравнение ключей | изредка читать все `id` | нагрузка |
| периодическая полная загрузка | окно времени | долго |
| CDC | доступ к журналу | отдельная инфраструктура |

## Когда что использовать

| Стратегия | Подходит | Не подходит |
|---|---|---|
| полная | малые таблицы, справочники | сотни миллионов строк |
| добавление по `id` | неизменяемые события | строки, которые правят |
| `updated_at` + upsert | есть надёжная колонка времени | важны все удаления |
| замена партиции | данные по дням | правки далёкого прошлого |
| CDC | нужны все изменения и малая задержка | нет доступа к журналу |

Начинают с полной загрузки и усложняют, когда она перестаёт укладываться в окно.

## Backfill

Если загрузка принимает период параметром, прошлое загружается тем же кодом в цикле по периодам. Идут порциями, чтобы не перегрузить источник, и сверяют итоги: число строк и сумму за период.

## Попробуйте сами

<details>
<summary>Задайте перекрытие 1 минуту.</summary>

Отметка равна 11:00, граница станет 10:59, и заказ 4 со временем 10:08 снова не попадёт.

</details>

<details>
<summary>Замените upsert на обычный <code>INSERT</code> без первичного ключа.</summary>

Перекрытие задвоит уже загруженные строки.

</details>

<details>
<summary>Загрузите всё заново в пустую таблицу.</summary>

Появится заказ 4 и не будет заказа 2: полная загрузка верна по построению.

</details>

## Ошибки новичка

- ❌ Водяной знак по времени загрузчика, а не источника.
- ❌ `>` без перекрытия.
- ❌ `updated_at`, который приложение иногда не обновляет.
- ❌ Забыть про удаления.
- ❌ Не сверять с источником.

## Итоги

- Инкремент экономит, но теряет изменения незаметно.
- Перекрытие и upsert закрывают опоздания.
- Удаления требуют отдельного решения.
- Сверка с источником обязательна.

**Дальше:** кто запускает эти загрузки по расписанию и повторяет при сбое — [модуль 05](../05-orchestration/overview.ru.md). CDC подробнее — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [SQL: транзакции и изоляция](../../../sql/overview.ru.md)

## Источники

- [DuckDB: INSERT ON CONFLICT](https://duckdb.org/docs/stable/sql/statements/insert)
- [PostgreSQL: Logical decoding](https://www.postgresql.org/docs/current/logicaldecoding.html)
- [Debezium: Features](https://debezium.io/documentation/reference/stable/features.html)
