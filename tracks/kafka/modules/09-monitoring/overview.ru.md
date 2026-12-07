---
title: "Мониторинг и эксплуатация Kafka"
lang: ru
track: kafka
kind: module
doc: overview
slug: 09-monitoring
part: 2
levels: [1, 2, 3, 4]
tags: [kafka,monitoring,consumer-lag,jmx,metrics,operations]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-04
---

# Мониторинг и эксплуатация Kafka

🌐 **Русский** · [English](overview.en.md)

> Что смотреть, чтобы знать, что кластер здоров, а потребители успевают: отставание групп, состояние реплик и контроллера, нагрузка на брокеры.

## Коротко

Главный показатель Kafka — **отставание потребителя** (lag): на сколько записей он отстаёт от конца партиции. Остальное — здоровье брокеров: недореплицированные партиции, число активных контроллеров, простаивание потоков запросов и задержки. Метрики брокера и клиентов отдаются через JMX; для быстрых проверок хватает консольных утилит.

## Ключевые идеи

- **Lag = конец журнала − зафиксированное смещение** (`LOG-END-OFFSET − CURRENT-OFFSET`); растущий lag при живом потребителе — он не успевает или завис.
- **`kafka-consumer-groups.sh`** показывает lag, состояние группы и участников; тот же lag считается на клиенте через `get_watermark_offsets` и `committed`.
- **Состояние группы**: `Stable`, `PreparingRebalance`, `Empty` и другие; частые перебалансировки — тревога.
- **Метрики брокера** — по JMX (`kafka.server`, `kafka.controller`, `kafka.network`); JMX по умолчанию выключен, включается переменной `JMX_PORT`.
- **Тревожить надо** по недореплицированным партициям, числу активных контроллеров ≠ 1, простаиванию потоков запросов ниже ~0,3, росту lag.
- **Клиент сам публикует статистику** (`statistics.interval.ms` в librdkafka) — без JMX.
- **`kafka-metadata-quorum.sh`** показывает лидера KRaft, эпоху и отставание фолловеров.

## Минимальный пример

```python
print(kafka("kafka-consumer-groups.sh", "--describe", "--group", "mon-group"))
```

Всё запускалось на настоящем Apache Kafka 4.3.1 в Docker (см. [базовую теорию](basics.ru.md)).

## Когда применять и когда нет

| Нужно | Инструмент |
|---|---|
| Быстро посмотреть lag группы | `kafka-consumer-groups.sh --describe` |
| Lag в коде приложения | `get_watermark_offsets` + `committed` |
| Здоровье кластера и история | метрики JMX в системе мониторинга |
| Состояние контроллеров | `kafka-metadata-quorum.sh describe --status` |

- ❌ Не оценивайте здоровье только по глубине записей: смотрите lag и состояние реплик.
- ❌ Не включайте JMX без аутентификации за пределами одноразового стенда.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | lag, состояние группы, смещения |
| [2. Продвинутая теория](advanced.ru.md) | JMX, метрики брокера, статистика клиента, кворум |
| [3. Экспертная теория](expert.ru.md) | справочник метрик и утилит, тревоги, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn kafka 09-monitoring level 5` |
| 6. Тесты | пока не созданы — `/learn kafka 09-monitoring level 6` |

## Связанные материалы

- Пререквизиты: [03 · Потребители и группы](../03-consumers-and-groups/overview.ru.md), [07 · Репликация и доступность](../07-replication-and-availability/overview.ru.md)
- Дальше: [10 · Производительность](../10-performance/overview.ru.md)
- Аналог в RabbitMQ: [09 · Мониторинг и эксплуатация](../../../rabbitmq/modules/09-monitoring/overview.ru.md)
- [Linux](../../../linux/overview.ru.md) — диагностика узла
- [Инструмент Kafka CLI](../../tools/kafka-cli/overview.ru.md)
