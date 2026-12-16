---
title: "MVCC"
lang: ru
track: databases-internals
kind: module
doc: overview
slug: 07-mvcc
part: 2
levels: [1, 2, 3, 4]
tags: [mvcc, row-versions, snapshot, vacuum, dead-tuples, hot-update, bloat, xid-wraparound, visibility]
versions: "PostgreSQL 17.5, Python 3.14, SQLite 3.50.4"
status: draft
updated: 2026-12-15
---

# MVCC

🌐 **Русский** · [English](overview.en.md)

## Коротко

MVCC хранит несколько версий строки: обновление закрывает старую версию (`xmax`) и создаёт новую (`xmin`), а транзакция видит версии по своему снимку, поэтому читатели и писатели не блокируют друг друга. Цена — мёртвые версии: их убирает `VACUUM`, а долгие транзакции этому мешают. В PostgreSQL версии лежат в таблице, и это порождает раздувание, HOT-обновления и заморозку идентификаторов транзакций.

## Ключевые идеи

- Версия строки: `(xmin, xmax, значение)`; обновление не меняет строку на месте.
- Снимок решает, какие версии видны; читатели не ждут писателей (проверено).
- Два писателя одной строки: `READ COMMITTED` — ждёт и применяет к новой версии (85); `REPEATABLE READ` — ошибка сериализации.
- Мёртвые версии занимают место: обновление всех строк удвоило таблицу.
- `VACUUM` не возвращает место ОС, `VACUUM FULL` возвращает, но блокирует.
- Долгая транзакция держит горизонт очистки: все мёртвые версии остались.
- HOT-обновление не трогает индексы, если столбец не индексирован и есть место на странице.

## Минимальный пример

```python
db = Store()
t = db.begin(); db.write(t, "x", 100); db.commit(t)
reader, writer = db.begin(), db.begin()
db.write(writer, "x", 90); db.commit(writer)
print(db.read(reader, "x"), db.read(db.begin(), "x"))   # old snapshot vs new one
```

```text
100 90
```

## Когда применять, а когда нет

- ✅ Чтобы понять, почему таблицы раздуваются, и настроить `VACUUM` и autovacuum.
- ✅ При разборе блокировок и ошибок сериализации: что ждёт, а что падает.
- ❌ Как точное описание всех СУБД: реализации InnoDB, Oracle, SQL Server даны по документации и помечены.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | версии строк, снимки, правило видимости, конфликт писателей, `xmin`/`xmax`/`ctid`, hint bits |
| [2. Продвинутая](advanced.ru.md) | мёртвые кортежи, `VACUUM`, раздувание, горизонт очистки, HOT, заморозка, WAL в SQLite |
| [3. Экспертная](expert.ru.md) | сравнение реализаций (PostgreSQL, InnoDB, Oracle, SQL Server), код-ревью, вопросы с собеседований |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: транзакции и ACID](../06-transactions-and-acid/overview.ru.md)
- [Следующий модуль: блокировки и изоляция](../08-locking-and-isolation/overview.ru.md)
- [Хранение и страницы](../01-storage-and-pages/overview.ru.md)
- [SQL: транзакции и изоляция](../../../sql/modules/12-transactions-and-isolation/overview.ru.md)
- [PostgreSQL](../../../postgresql/overview.ru.md)
- [MS SQL Server](../../../mssql/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
- [Spanner и NewSQL (чтение снимка)](../../../distributed-systems/modules/14-spanner-and-newsql/overview.ru.md)
- [Oracle: транзакции и undo](../../../oracle/modules/03-transactions-and-undo/overview.ru.md)
