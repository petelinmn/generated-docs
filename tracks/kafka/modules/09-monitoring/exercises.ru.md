---
title: "Упражнения: мониторинг Kafka"
lang: ru
track: kafka
kind: module
doc: exercises
slug: 09-monitoring
part: 2
tags: [kafka,monitoring,consumer-lag,jmx,metrics,operations]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-02
---

# Упражнения: мониторинг Kafka

🌐 **Русский** · [English](exercises.en.md)

> Работайте на одноразовом брокере (`docker run -d --name kafka -p 9092:9092 apache/kafka:4.3.1`); заготовка с помощниками — в [основах](basics.ru.md#подготовка).

## 1. 🟢 Lag по партициям

**Задача:** запишите 900 записей в тему из трёх партиций, равномерно по партициям, прочитайте группой `shipping` 100 записей из партиции 0 и по 300 из остальных с фиксацией смещений и выведите lag через `kafka-consumer-groups.sh`.

**Ожидаемый результат:** lag есть только там, где остались непрочитанные записи (200 в партиции 0).

<details><summary>Подсказка</summary>

`enable.auto.commit=False` и `commit(asynchronous=False)` после чтения.

</details>

<details><summary>Решение</summary>

См. код в [основах](basics.ru.md#что-такое-lag).

</details>

## 2. 🟢 Состояние группы

**Задача:** выведите состояние и участников группы, затем закройте потребителя и снова посмотрите состояние.

**Ожидаемый результат:** `Stable` с одним участником; после закрытия утилита печатает `Consumer group 'shipping' has no active members.` (группа в состоянии `Empty`).

<details><summary>Подсказка</summary>

`--state` и `--members`; после `consumer.close()` подождите несколько секунд.

</details>

<details><summary>Решение</summary>

Команды — в [основах](basics.ru.md#состояние-группы-и-участники).

</details>

## 3. 🟡 Lag в коде

**Задача:** напишите функцию, возвращающую lag по партициям без `kafka-consumer-groups.sh`, и проверьте её на группе из упражнения 1.

**Ожидаемый результат:** то же распределение lag, что показала утилита.

<details><summary>Подсказка</summary>

`get_watermark_offsets` для конца журнала, `committed` для смещений; без смещения считайте от начала.

</details>

<details><summary>Решение</summary>

См. функцию `lag` в [основах](basics.ru.md#lag-в-коде-приложения).

</details>

## 4. 🟡 Статистика клиента

**Задача:** включите `statistics.interval.ms=1000` и `stats_cb` у потребителя, прочитайте часть записей, поставьте чтение на паузу и выведите `committed_offset`, `hi_offset` и `consumer_lag` по партициям.

**Ожидаемый результат:** lag у партиции с зафиксированным смещением и значения −1001 и −1 у партиций без него.

<details><summary>Подсказка</summary>

`pause(assignment())`, но продолжайте вызывать `poll`: колбэк срабатывает только в нём.

</details>

<details><summary>Решение</summary>

См. код в [продвинутой теории](advanced.ru.md#статистика-клиента).

</details>

## 5. 🔴 JMX

**Задача:** запустите второй брокер с `-e JMX_PORT=9999`, прочитайте утилитой `kafka-jmx.sh` метрики `ActiveControllerCount`, `LeaderCount` и `UnderReplicatedPartitions`. Выясните, что будет, если запустить в нём `kafka-topics.sh` без `env -u JMX_PORT`.

**Ожидаемый результат:** `1, 0, 0`; утилита без `env -u JMX_PORT` завершается ошибкой.

<details><summary>Подсказка</summary>

URL: `service:jmx:rmi:///jndi/rmi://localhost:9999/jmxrmi`.

</details>

<details><summary>Решение</summary>

Команда — в [продвинутой теории](advanced.ru.md#метрики-брокера-по-jmx). По окончании удалите контейнер: `docker rm -f kafkaj`.

</details>
