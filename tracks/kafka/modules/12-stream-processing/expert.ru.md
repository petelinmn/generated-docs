---
title: "Потоковая обработка: экспертная теория"
lang: ru
track: kafka
kind: module
doc: expert
slug: 12-stream-processing
part: 3
tags: [kafka, stream-processing, kafka-streams, windowing, state-store]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-08
---

# Потоковая обработка: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Задачи и масштабирование

- Топология делится на подтопологии на границах repartition-тем; каждая даёт по задаче на партицию.
- Задачи распределяются по потокам (`num.stream.threads`) и экземплярам. Экземпляры сверх числа задач простаивают.
- Локальное состояние по умолчанию хранится в RocksDB на диске узла.
- `num.standby.replicas` держит тёплые копии состояния и сокращает восстановление.

> ⚠️ Проверить: 

## Гарантии обработки

`processing.guarantee` по умолчанию `at_least_once`. Значение `exactly_once_v2` объединяет запись результатов, changelog и смещений в транзакции — так же, как [транзакции вручную](../05-delivery-semantics/overview.ru.md). Гарантия действует только внутри Kafka: письмо или HTTP-вызов из топологии всё равно могут повториться. Читатели выходной темы должны использовать `isolation.level=read_committed`.

## Окончательные результаты окон

По умолчанию агрегат публикует обновления по мере поступления событий, поэтому потребитель видит промежуточные значения. Оператор `suppress(untilWindowCloses(...))` задерживает результат до конца окна и grace-периода. Закрытие определяется временем потока: пока новых событий нет, последнее окно не закроется.

> ⚠️ Проверить: 

## Сопровождение

- Изменение топологии может изменить имена внутренних тем: задавайте имена операторам и хранилищам явно.
- Переобработка с начала: остановить все экземпляры, сбросить приложение и удалить локальное состояние (команда ниже).
- Следите за отставанием группы, скоростью восстановления и размером диска состояния.
- `application.id` задаёт группу, префикс внутренних тем и каталог состояния: его смена — это новое приложение.

```console
$ kafka-streams-application-reset.sh --bootstrap-server localhost:9092 --application-id streams-wordcount --input-topics streams-plaintext-input --force
Force deleting all active members in the group: streams-wordcount
Reset-offsets for input topics [streams-plaintext-input]
Following input topics offsets will be reset to (for consumer group streams-wordcount)
Topic: streams-plaintext-input Partition: 0 Offset: 0
Done.
Deleting inferred internal topics [streams-wordcount-KSTREAM-AGGREGATE-STATE-STORE-0000000003-changelog, streams-wordcount-KSTREAM-AGGREGATE-STATE-STORE-0000000003-repartition]
Done.
```

Инструмент перематывает смещения входных тем на начало и удаляет внутренние темы. Выходную тему он не трогает: очистите её сами или будьте готовы к повторам. `--force` удаляет ещё не истёкших членов группы.

## ksqlDB, Flink и Python

```sql
CREATE TABLE order_totals AS
  SELECT customer, SUM(total) AS amount
  FROM orders
  WINDOW TUMBLING (SIZE 1 HOUR)
  GROUP BY customer
  EMIT CHANGES;
```

ksqlDB выполняет SQL поверх Kafka Streams на отдельных серверах; он распространяется под лицензией Confluent Community. Flink — самостоятельный движок с контрольными точками и богатой моделью времени. Для Python есть PyFlink и библиотеки вроде Quix Streams; писать состояние и восстановление вручную стоит только в простейших случаях.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. До скольких экземпляров масштабируется группа?</summary>

По числу партиций.

→ [основы](basics.ru.md#обработка-без-состояния)

</details>

<details><summary>2. Почему счётчик сбросился после перезапуска?</summary>

Состояние было в памяти, смещения зафиксированы.

→ [основы](basics.ru.md#состояние)

</details>

<details><summary>3. Нужен ли кластер для Kafka Streams?</summary>

Нет, это библиотека.

→ [основы](basics.ru.md#kafka-streams)

</details>

<details><summary>4. Что такое grace-период?</summary>

Сколько ждать опоздавших после конца окна.

→ [продвинутая](advanced.ru.md#окна-и-опоздавшие-события)

</details>

<details><summary>5. Чем hopping отличается от tumbling?</summary>

Окна пересекаются.

→ [продвинутая](advanced.ru.md#виды-окон)

</details>

<details><summary>6. Что требуется для соединения потоков?</summary>

Согласованное партиционирование.

→ [продвинутая](advanced.ru.md#поток-и-таблица)

</details>

<details><summary>7. Зачем changelog-тема?</summary>

Восстановить состояние.

→ [продвинутая](advanced.ru.md#внутренние-темы)

</details>

<details><summary>8. Что делают standby-реплики?</summary>

Держат копию состояния наготове.

→ [эксперт](expert.ru.md#задачи-и-масштабирование)

</details>

<details><summary>9. Покрывает ли `exactly_once_v2` HTTP-вызовы?</summary>

Нет.

→ [эксперт](expert.ru.md#гарантии-обработки)

</details>

<details><summary>10. Почему последнее окно не закрывается?</summary>

Время потока не двигается без событий.

→ [эксперт](expert.ru.md#окончательные-результаты-окон)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [03 · Потребители и группы](../../modules/03-consumers-and-groups/overview.ru.md)
- [05 · Семантика доставки](../../modules/05-delivery-semantics/overview.ru.md)
- [04 · Темы и хранение](../../modules/04-topics-and-retention/overview.ru.md)
- модуль 13 дорожной карты (Внутреннее устройство)
- [Конвейер exactly-once](../../recipes/exactly-once-pipeline/overview.ru.md)

## Источники

- [Kafka Streams core concepts](https://kafka.apache.org/43/documentation/streams/core-concepts)
- [Kafka Streams DSL](https://kafka.apache.org/43/documentation/streams/developer-guide/dsl-api.html)
- [Kafka Streams quickstart](https://kafka.apache.org/43/documentation/streams/quickstart)
- [ksqlDB documentation](https://docs.confluent.io/platform/current/ksqldb/overview.html)
