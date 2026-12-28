---
title: "Потоковая обработка"
lang: ru
track: kafka
kind: module
doc: overview
slug: 12-stream-processing
part: 3
levels: [1, 2, 3, 4]
tags: [kafka, stream-processing, kafka-streams, windowing, state-store]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-28
---

# Потоковая обработка

🌐 **Русский** · [English](overview.en.md)

> Непрерывная обработка событий по мере поступления: преобразования, агрегации по окнам, соединения и состояние, переживающее перезапуск.

## Коротко

Простые преобразования — это цикл «прочитать, обработать, записать». Как только появляется состояние (счётчики, окна, соединения), нужны восстановление, масштабирование и учёт опоздавших событий: это берут на себя библиотеки вроде Kafka Streams. Примеры на Python и демонстрационное приложение WordCount выполнены на Kafka 4.3.1; Java-код и ksqlDB не компилировались и не запускались.

## Ключевые идеи

- Обработка без состояния масштабируется тривиально.
- Состояние должно восстанавливаться: его журналируют в changelog-тему.
- Время события и время обработки — разные вещи.
- Опоздавшие события ограничивают grace-периодом.
- Соединять можно только темы с согласованным партиционированием.

## Минимальный пример

```java
builder.<String, String>stream("streams-plaintext-input")
       .flatMapValues(line -> Arrays.asList(line.toLowerCase().split("\\W+")))
       .groupBy((key, word) -> word)
       .count()
       .toStream()
       .to("streams-wordcount-output", Produced.with(Serdes.String(), Serdes.Long()));
```

## Когда использовать и когда нет

| Задача | Инструмент |
|---|---|
| Фильтр, преобразование, маршрутизация | обычный потребитель-продюсер или Kafka Connect SMT |
| Агрегации и соединения в JVM-приложении | Kafka Streams |
| SQL поверх потоков | ksqlDB, Flink SQL |
| Сложное время событий, большие состояния, разные источники | Apache Flink |
| Отчёт раз в сутки | пакетная обработка |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | чтение-обработка-запись, состояние и готовое приложение Kafka Streams |
| [2. Продвинутая теория](advanced.ru.md) | окна, опоздавшие события, соединения, внутренние темы и масштабирование |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn kafka 12-stream-processing level 5` |
| 6. Тесты | пока не создан — `/learn kafka 12-stream-processing level 6` |

## Связанные материалы

- [03 · Потребители и группы](../../modules/03-consumers-and-groups/overview.ru.md)
- [05 · Семантика доставки](../../modules/05-delivery-semantics/overview.ru.md)
- [04 · Темы и хранение](../../modules/04-topics-and-retention/overview.ru.md)
- модуль 13 дорожной карты (Внутреннее устройство)
- [Рецепт: конвейер exactly-once](../../recipes/exactly-once-pipeline/overview.ru.md)
