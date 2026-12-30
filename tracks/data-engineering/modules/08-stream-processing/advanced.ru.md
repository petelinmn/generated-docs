---
title: "Потоковая обработка: продвинутая теория"
lang: ru
track: data-engineering
kind: module
doc: advanced
slug: 08-stream-processing
part: 2
tags: [data-engineering, stream-processing, windowing, watermark, exactly-once]
versions: "Python 3.13; Apache Flink и Spark Structured Streaming (по документации)"
status: draft
updated: 2026-12-30
---

# Потоковая обработка: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Виды окон

| Окно | Свойство |
|---|---|
| tumbling | без пересечений |
| hopping (sliding) | фиксированный размер, шаг меньше размера |
| session | закрывается после паузы в активности |

## Соединения потоков

Поток со справочником (обогащение) и поток с потоком в пределах временного окна; без окна состояние растёт без конца.

## Пример в Spark

```python
(events.withWatermark("event_time", "10 minutes")
       .groupBy(F.window("event_time", "5 minutes"))
       .agg(F.sum("amount")))
```

> ⚠️ Проверить: фрагмент не запускался.

## Простаивающие источники

Если одна партиция молчит, общий водяной знак не движется; нужна настройка простоя.

## Лучшие практики

- Идентификатор события для дедупликации.
- TTL состояния.
- Метрика отставания потребителя.

## Частые ошибки

- ❌ Ожидать окончательный результат без движения водяного знака.

## Связанные материалы

- [Kafka](../../../kafka/overview.ru.md)

## Источники

- [Flink: Windows](https://nightlies.apache.org/flink/flink-docs-stable/docs/dev/datastream/operators/windows/)
- [Flink: Watermark strategies](https://nightlies.apache.org/flink/flink-docs-stable/docs/dev/datastream/event-time/generating_watermarks/)
