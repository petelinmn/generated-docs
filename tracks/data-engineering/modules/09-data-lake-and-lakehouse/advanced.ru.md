---
title: "Data lake и lakehouse: продвинутая теория"
lang: ru
track: data-engineering
kind: module
doc: advanced
slug: 09-data-lake-and-lakehouse
part: 3
tags: [data-engineering, data-lake, lakehouse, delta-lake, iceberg, compaction]
versions: "Python 3.13; deltalake 1.7"
status: draft
updated: 2026-12-30
---

# Data lake и lakehouse: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Слияние

```python
(dt.merge(source=updates, predicate="t.id = s.id", source_alias="s", target_alias="t")
   .when_matched_update_all()
   .when_not_matched_insert_all()
   .execute())
```

## Изменение при чтении и при записи

Copy-on-write переписывает файлы; merge-on-read пишет отдельные пометки об удалении и совмещает при чтении.

## Очистка

`vacuum` удаляет файлы старше срока хранения; после этого прошлые версии с ними не читаются.

## Расположение данных

Партиционирование и кластеризация (Z-order) уменьшают число читаемых файлов.

## Каталог

Хранит имена таблиц, расположение и права; без него пути разбросаны по коду.

## Лучшие практики

- Компакция по расписанию.
- Срок хранения согласован с требованиями восстановления и удаления.

## Частые ошибки

- ❌ Много параллельных писателей в одни партиции — конфликты.

## Связанные материалы

- [Управление данными](../11-governance-and-cost/overview.ru.md)

## Источники

- [delta-rs: Merging tables](https://delta-io.github.io/delta-rs/usage/merging-tables/)
- [Delta Lake: VACUUM](https://docs.delta.io/latest/delta-utility.html)
