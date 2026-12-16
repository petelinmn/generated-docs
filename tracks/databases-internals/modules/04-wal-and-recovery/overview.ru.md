---
title: "WAL и восстановление"
lang: ru
track: databases-internals
kind: module
doc: overview
slug: 04-wal-and-recovery
part: 1
levels: [1, 2, 3, 4]
tags: [wal, write-ahead-log, crash-recovery, checkpoint, aries, fsync, full-page-writes, group-commit, lsn, steal-no-force]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# WAL и восстановление

🌐 **Русский** · [English](overview.en.md)

## Коротко

Журнал предзаписи (WAL) гарантирует, что зафиксированные транзакции переживут сбой: изменение сначала записывается в журнал, и только затем страницы попадают на диск. При запуске после аварии база повторяет журнал (redo) и откатывает незавершённое (undo, в PostgreSQL не нужен). Контрольные точки ограничивают объём повтора, а `fsync` определяет цену коммита.

## Ключевые идеи

- Журнал пишется раньше данных; `COMMIT` долговечен после `fsync` записи коммита.
- Steal и no-force требуют и redo, и undo при восстановлении.
- `page_lsn` делает восстановление идемпотентным.
- Контрольная точка ограничивает, с какой позиции повторять журнал.
- Первое изменение страницы после контрольной точки пишет полный образ страницы.
- Групповой коммит делит цену `fsync` между транзакциями.
- PostgreSQL восстанавливается только повтором: откат не нужен благодаря версиям строк.

## Минимальный пример

```python
log = []
log.append(("update", "A", 100))   # 1. the log record first
log.append(("commit",))              # 2. the commit record; fsync here makes it durable
print(len(log), "records before any data page is written")
```

```text
2 records before any data page is written
```

## Когда применять, а когда нет

- ✅ Чтобы понять, что именно гарантирует `COMMIT`, и настраивать `synchronous_commit`, контрольные точки и объём журнала.
- ✅ При расследовании «диск забит журналом» и задержек коммита.
- ❌ Как совет отключить `fsync` или `full_page_writes` ради скорости: это ведёт к потере данных.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | правило журнала, steal/no-force, redo и undo на модели, идемпотентность |
| [2. Продвинутая](advanced.ru.md) | `fsync`, групповой коммит, записи WAL PostgreSQL, восстановление после аварии |
| [3. Экспертная](expert.ru.md) | контрольные точки, полные образы страниц, асинхронный коммит, ARIES, PITR |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: LSM-деревья](../03-lsm/overview.ru.md)
- [Следующий модуль: выполнение запросов](../05-query-execution/overview.ru.md)
- [Транзакции и ACID](../06-transactions-and-acid/overview.ru.md)
- [Репликация](../11-replication/overview.ru.md)
- [SQL: транзакции и изоляция](../../../sql/modules/12-transactions-and-isolation/overview.ru.md)
- [Kafka: журнал как структура данных](../../../kafka/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
- [Oracle: redo и восстановление](../../../oracle/modules/09-redo-and-recovery/overview.ru.md)
