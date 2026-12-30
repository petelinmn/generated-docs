---
title: "Кластеризация и высокая доступность"
lang: ru
track: rabbitmq
kind: module
doc: overview
slug: 08-clustering
part: 2
levels: [1, 2, 3, 4]
tags: [rabbitmq, cluster, high-availability, quorum, maintenance-mode, node-failure]
versions: "RabbitMQ 4.4.1; AMQP 0-9-1; Python pika 1.5.0"
status: verified
updated: 2026-12-30
---

# Кластеризация и высокая доступность

🌐 **Русский** · [English](overview.en.md)

## Коротко

Кластер — несколько узлов RabbitMQ с общими метаданными: клиент подключается к любому, а операции над очередью пересылаются на узел, где она живёт. Высокую доступность дают **quorum-очереди**: они реплицируются и работают, пока доступно большинство реплик. Classic-очередь живёт на одном узле и недоступна при его отказе.

## Ключевые идеи

- **Метаданные общие, данные очередей — нет.**
- **Узел присоединяют** командой `rabbitmqctl join_cluster rabbit@первый`; с 4.1 `stop_app` не нужен, данные узла теряются.
- **Отказ узла:** classic-очередь недоступна (`404 … process is stopped by supervisor`), quorum продолжает работать.
- **Большинство:** 3 узла переживают 1 отказ, 5 — 2; двух узлов и чётных чисел избегайте.
- **Без большинства запись не подтверждается** (`timeout`), а не отвергается.
- **Перед обслуживанием:** `check_if_node_is_quorum_critical`, `rabbitmq-upgrade drain`, затем `revive`.
- **Разделение сети:** quorum на стороне большинства работает; `cluster_partition_handling` с 4.3 игнорируется.

## Минимальный пример

```bash
docker exec rmq2 rabbitmqctl join_cluster rabbit@rmq1
```

Всё запускалось на трёх контейнерах RabbitMQ 4.4.1 (см. [базовую теорию](basics.ru.md)).

## Когда применять и когда нет

| Нужно | Решение |
|---|---|
| Пережить отказ узла без потери сообщений | кластер из 3 узлов + quorum + persistent |
| Простая одиночная установка | один узел, осознавая риск |
| Связать независимые брокеры | [Federation/Shovel](../12-federation-and-shovel/overview.ru.md) |

- ❌ Не делайте кластер из двух узлов «для надёжности».
- ❌ Не считайте classic-очередь высокодоступной.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | кластер, где живёт очередь, отказ узла, большинство |
| [2. Продвинутая теория](advanced.ru.md) | сколько узлов, режим обслуживания, критичность, состояние реплик |
| [3. Экспертная теория](expert.ru.md) | справочник команд и матрица отказов, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rabbitmq 08-clustering level 5` |
| 6. Тесты | пока не созданы — `/learn rabbitmq 08-clustering level 6` |
| [Практикум](practice.ru.md) | все команды модуля подряд: от пустого терминала до очистки |

## Связанные материалы

- Пререквизиты: [07 · Типы очередей](../07-queue-types/overview.ru.md)
- Дальше: [09 · Мониторинг и эксплуатация](../09-monitoring/overview.ru.md)
- Аналоги в других треках: [Kubernetes](../../../kubernetes/overview.ru.md)
- [Кластер и шарды в OpenSearch](../../../opensearch/modules/07-cluster-and-shards/overview.ru.md)
- [System design: репликация и шардирование](../../../system-design/modules/06-replication-and-partitioning/overview.ru.md)
- [Репликация PostgreSQL](../../../postgresql/modules/11-replication/overview.ru.md)
- [13 · Внутреннее устройство](../13-internals/overview.ru.md)
- [14 · RabbitMQ в Kubernetes](../14-kubernetes/overview.ru.md)
