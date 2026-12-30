---
title: "MVCC и VACUUM"
lang: ru
track: postgresql
kind: module
doc: overview
slug: 06a-mvcc-and-vacuum
part: 2
levels: [1, 2, 3, 4]
tags: [postgresql, mvcc, vacuum, autovacuum, bloat]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# MVCC и VACUUM

🌐 **Русский** · [English](overview.en.md)

## Коротко

`UPDATE` в PostgreSQL не переписывает строку, а создаёт новую версию. Так читатели не блокируют писателей, но старые версии накапливаются, и убирает их `VACUUM`. Этот модуль — о том, как это работает и почему таблица «распухает».

## Ключевые идеи

- Каждая версия строки помнит, какая транзакция её создала (`xmin`) и удалила (`xmax`).
- Транзакция видит только версии, видимые в её снимке.
- Мёртвые версии занимают место, пока их не уберёт `VACUUM`.
- `VACUUM` освобождает место для повторного использования, но обычно не уменьшает файл.
- Долгая транзакция не даёт убрать версии, которые она ещё может увидеть.
- Заморозка защищает от переполнения 32-битного счётчика транзакций.

## Минимальный пример

```sql
SELECT n_live_tup, n_dead_tup, last_autovacuum
FROM pg_stat_user_tables
WHERE relname = 'stock';
```

## Когда это нужно

- ✅ Таблицы с частыми `UPDATE` и `DELETE`, очереди, счётчики.
- ✅ Разбор роста диска и замедления запросов.
- ❌ Ручной `VACUUM FULL` «для профилактики» — он блокирует таблицу.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | версии строк, мёртвые строки, VACUUM |
| [2. Продвинутая теория](advanced.ru.md) | autovacuum, горизонт, HOT, карта видимости |
| [3. Экспертная теория](expert.ru.md) | устройство кортежа, заморозка, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn postgresql 06a-mvcc-and-vacuum level 5` |
| 6. Тесты | ещё не создан — `/learn postgresql 06a-mvcc-and-vacuum level 6` |
| [Практикум](practice.ru.md) | все команды модуля подряд: от пустого терминала до очистки |

## Связанные материалы

- Пререквизиты: [06 · Транзакции](../06-transactions/overview.ru.md)
- Дальше: [09 · EXPLAIN](../09-performance-explain/overview.ru.md), [14 · Эксплуатация](../14-operations/overview.ru.md)
- Изнутри: [MVCC в устройстве баз данных](../../../databases-internals/modules/07-mvcc/overview.ru.md)
