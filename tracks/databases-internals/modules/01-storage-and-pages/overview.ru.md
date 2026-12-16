---
title: "Хранение и страницы"
lang: ru
track: databases-internals
kind: module
doc: overview
slug: 01-storage-and-pages
part: 1
levels: [1, 2, 3, 4]
tags: [storage-engine, page, slotted-page, heap-file, buffer-pool, tuple, fillfactor, toast, clock-sweep]
versions: "PostgreSQL 17.5, Python 3.14, SQLite 3.50.4"
status: draft
updated: 2026-12-15
---

# Хранение и страницы

🌐 **Русский** · [English](overview.en.md)

## Коротко

База данных читает и пишет данные страницами фиксированного размера (8 КБ в PostgreSQL). Таблица — файл из страниц, строка адресуется парой «страница, слот», а буферный пул держит горячие страницы в памяти. От размера страницы, заполнения и политики вытеснения зависят скорость и размер хранилища.

## Ключевые идеи

- Страница — единица ввода-вывода, кеширования и восстановления.
- Slotted page: слоты в начале, строки с конца, свободное место между ними.
- Адрес строки — страница и слот; при `UPDATE` в PostgreSQL он меняется.
- `DELETE` не освобождает место сразу: его возвращает `VACUUM`.
- Буферный пул кеширует страницы; промах — чтение с диска.
- Полное сканирование вытесняет горячие страницы; clock-sweep и кольцо буферов смягчают это.
- `fillfactor` и TOAST — компромиссы между размером и скоростью обновлений.

## Минимальный пример

```python
page_size = 8192
row = 100 + 4          # data plus a 4-byte slot
print((page_size - 8) // row)
```

```text
78
```

## Когда применять, а когда нет

- ✅ Чтобы понимать, почему таблица занимает столько места и почему `DELETE` не уменьшает файл.
- ✅ При настройке `shared_buffers`, `fillfactor` и анализе числа чтений в планах.
- ❌ Как инструкция по прямой правке файлов баз данных: это только для изучения.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | страницы, heap-файл, slotted page, `ctid` |
| [2. Продвинутая](advanced.ru.md) | `DELETE`, `VACUUM`, `UPDATE` на уровне страницы |
| [3. Экспертная](expert.ru.md) | буферный пул, LRU, clock-sweep, кольцевой буфер, `fillfactor`, TOAST |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Следующий модуль: B-деревья](../02-btree/overview.ru.md)
- [SQL: индексы](../../../sql/modules/10-indexes/overview.ru.md)
- [PostgreSQL](../../../postgresql/overview.ru.md)
- [Операционные системы](../../../operating-systems/overview.ru.md)
- [Алгоритмы](../../../algorithms/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
- [Oracle: архитектура](../../../oracle/modules/01-architecture/overview.ru.md)
