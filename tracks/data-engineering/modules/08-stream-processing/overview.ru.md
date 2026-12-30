---
title: "Потоковая обработка"
lang: ru
track: data-engineering
kind: module
doc: overview
slug: 08-stream-processing
part: 2
levels: [1, 2, 3, 4]
tags: [data-engineering, stream-processing, windowing, watermark, exactly-once]
versions: "Python 3.13; Apache Flink и Spark Structured Streaming (по документации)"
status: draft
updated: 2026-12-30
---

# Потоковая обработка

🌐 **Русский** · [English](overview.en.md)

## Коротко

Поток не имеет конца, поэтому итоги считают по окнам. События приходят с опозданием и не по порядку, и приходится решать, сколько их ждать.

## Ключевые идеи

- Время события и время прихода различаются.
- Окно ограничивает бесконечный поток.
- Водяной знак говорит: более ранних событий больше не ждём.
- Дольше ждём — точнее, но позже.

## Минимальный пример

```python
start = event_time // SIZE * SIZE
```

## Когда это нужно

- ✅ Реакция за секунды: антифрод, мониторинг, живые счётчики.
- ❌ Отчёт раз в сутки — пакет проще.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | окна, время события, водяной знак, опоздания |
| [2. Продвинутая теория](advanced.ru.md) | типы окон, состояние, соединения потоков |
| [3. Экспертная теория](expert.ru.md) | контрольные точки, гарантии, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn data-engineering 08-stream-processing level 5` |
| 6. Тесты | ещё не создан — `/learn data-engineering 08-stream-processing level 6` |

## Связанные материалы

- Раньше: [01 · Конвейеры данных](../01-data-pipelines/overview.ru.md), [07 · Распределённая обработка](../07-distributed-processing/overview.ru.md)
- [Kafka](../../../kafka/overview.ru.md)
