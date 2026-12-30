---
title: "Распределённая обработка"
lang: ru
track: data-engineering
kind: module
doc: overview
slug: 07-distributed-processing
part: 2
levels: [1, 2, 3, 4]
tags: [data-engineering, spark, distributed-processing, partitioning, shuffle, data-skew]
versions: "Python 3.13; Apache Spark 4 (по документации)"
status: draft
updated: 2026-12-30
---

# Распределённая обработка

🌐 **Русский** · [English](overview.en.md)

## Коротко

Когда данные не помещаются на одну машину или обрабатываются слишком долго, их делят на части и считают параллельно. Стоимость такой обработки определяется в основном пересылкой данных между машинами и неравномерностью частей.

## Ключевые идеи

- Данные делятся на партиции, задача на партицию.
- Группировка и соединение требуют shuffle.
- Один «горячий» ключ задерживает всех.
- Сначала проверьте, не хватит ли одной машины.

## Минимальный пример

```python
df.groupBy("customer").sum("total")
```

## Когда это нужно

- ✅ Сотни гигабайт и больше, тяжёлые преобразования.
- ❌ Данные помещаются в базу или в DuckDB на одном сервере.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | партиции, shuffle, перекос, соль |
| [2. Продвинутая теория](advanced.ru.md) | стадии, broadcast join, кэш, настройки |
| [3. Экспертная теория](expert.ru.md) | план выполнения, адаптивное выполнение, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn data-engineering 07-distributed-processing level 5` |
| 6. Тесты | ещё не создан — `/learn data-engineering 07-distributed-processing level 6` |

## Связанные материалы

- Раньше: [02 · Форматы файлов](../02-file-formats/overview.ru.md)
- Дальше: [08 · Потоковая обработка](../08-stream-processing/overview.ru.md)
- [Распределённые системы](../../../distributed-systems/overview.ru.md)
