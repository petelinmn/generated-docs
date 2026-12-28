---
title: "Репликация и доступность"
lang: ru
track: kafka
kind: module
doc: overview
slug: 07-replication-and-availability
part: 2
levels: [1, 2, 3, 4]
tags: [kafka, replication, isr, min-insync-replicas, leader-election, kraft]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-28
---

# Репликация и доступность

🌐 **Русский** · [English](overview.en.md)

## Коротко

У каждой партиции есть **лидер** и **фолловеры** (копии на других брокерах); число копий — коэффициент репликации (RF). Синхронные реплики образуют **ISR**; при отказе лидера новым становится реплика из ISR. Надёжность записи определяют `acks=all` и `min.insync.replicas`: при RF=3 и `min.insync.replicas=2` кластер переживает потерю одного брокера без остановки записи. Метаданные ведёт кворум контроллеров KRaft.

## Ключевые идеи

- **Запись и чтение идут через лидера;** фолловеры копируют.
- **Отказ лидера:** новый лидер из ISR за секунды (в тесте брокер 1 из ISR `[1, 2]`).
- **`acks=all` + `min.insync.replicas=2`:** при двух отказах запись не принимается (`_MSG_TIMED_OUT`); `acks=1` проходит, но не защищена.
- **ISR восстанавливается** после запуска брокеров; **лидеры не обязательно возвращаются** к предпочтительным.
- **Без большинства контроллеров** метаданные не меняются (создание темы — таймаут).
- **RF=3** для важных тем; контроллеры в рабочей системе — отдельные.
- **Здоровье:** `--under-replicated-partitions` пуст.

## Минимальный пример

```bash
kafka-topics.sh --bootstrap-server kafka1:19092 --create --topic rep --partitions 3 --replication-factor 3 --config min.insync.replicas=2
```

Всё запускалось на настоящем кластере из трёх брокеров Apache Kafka 4.3.1 в Docker (см. [базовую теорию](basics.ru.md)).

## Когда применять и когда нет

| Задача | Настройка |
|---|---|
| Важные данные | RF=3, `min.insync.replicas=2`, `acks=all` |
| Максимальная скорость, допустима потеря | `acks=1` |
| Единственный брокер для разработки | RF=1 |

- ❌ Не считайте RF=3 защитой от потери двух брокеров.
- ❌ Не перезапускайте несколько брокеров сразу.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | репликация, ISR, отказ лидера, `acks` и `min.insync.replicas`, восстановление |
| [2. Продвинутая теория](advanced.ru.md) | кворум контроллеров, выбор лидера, предпочтительный лидер, наблюдение |
| [3. Экспертная теория](expert.ru.md) | справочник полей и настроек, таблица опытов, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn kafka 07-replication-and-availability level 5` |
| 6. Тесты | пока не созданы — `/learn kafka 07-replication-and-availability level 6` |

## Связанные материалы

- Пререквизиты: [01 · Основы Kafka](../01-kafka-basics/overview.ru.md), [02 · Производители](../02-producers/overview.ru.md)
- Дальше: [08 · Kafka Connect](../08-kafka-connect/overview.ru.md)
- Аналоги в других треках: [RabbitMQ: кластеризация](../../../rabbitmq/modules/08-clustering/overview.ru.md)
- [Кластер и шарды в OpenSearch](../../../opensearch/modules/07-cluster-and-shards/overview.ru.md)
- [System design: репликация и шардирование](../../../system-design/modules/06-replication-and-partitioning/overview.ru.md)
- [System design: консенсус и координация](../../../system-design/modules/12-consensus-and-coordination/overview.ru.md)
- [Репликация PostgreSQL](../../../postgresql/modules/11-replication/overview.ru.md)
- [09 · Мониторинг и эксплуатация](../09-monitoring/overview.ru.md) — недореплицированные партиции в метриках
- [Модуль 13: внутреннее устройство](../../modules/13-internals/overview.ru.md)
- [Модуль 14: Kafka в Kubernetes](../../modules/14-kubernetes/overview.ru.md)
- Репликация в ClickHouse: [Репликация и шардирование](../../../clickhouse/modules/11-replication-and-sharding/overview.ru.md)
