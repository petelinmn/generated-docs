---
title: "Форматы файлов: продвинутая теория"
lang: ru
track: data-engineering
kind: module
doc: advanced
slug: 02-file-formats
part: 1
tags: [data-engineering, file-formats, parquet, avro, schema-evolution, compression]
versions: "Python 3.13; pyarrow 27; fastavro 1.15"
status: draft
updated: 2026-12-30
---

# Форматы файлов: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Эволюция схем

| Изменение в Avro | Читает новый код старые данные | Читает старый код новые |
|---|---|---|
| добавить поле с default | да | да |
| добавить поле без default | нет | да |
| удалить поле с default | да | да |

Avro сопоставляет схему писателя и читателя по именам. В Parquet новые столбцы в старых файлах отсутствуют: читающий должен подставить пропуски.

## Реестр схем

В потоках схему хранят в реестре, а в сообщении — её идентификатор. Реестр отклоняет несовместимое изменение.

## Партиционирование

```text
orders/year=2026/month=03/day=01/part-0.parquet
```

Условие по дате отсекает каталоги целиком. Не партиционируют по полю с огромным числом значений.

## Размер файлов

Ориентир — сотни мегабайт; мелкие файлы объединяют (компакция).

> ⚠️ Проверить: оптимальный размер зависит от движка и хранилища.

## Лучшие практики

- `decimal` для денег.
- Время в UTC с явным типом.
- Сортировать по частому фильтру.

## Частые ошибки

- ❌ Переименовать поле и считать это совместимым.
- ❌ Разные типы одного столбца в разных файлах.

## Связанные материалы

- [Kafka](../../../kafka/overview.ru.md)

## Источники

- [Avro: Schema resolution](https://avro.apache.org/docs/current/specification/#schema-resolution)
- [Confluent: Schema evolution](https://docs.confluent.io/platform/current/schema-registry/fundamentals/schema-evolution.html)
