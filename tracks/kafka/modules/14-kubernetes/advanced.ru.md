---
title: "Kafka в Kubernetes: продвинутая теория"
lang: ru
track: kafka
kind: module
doc: advanced
slug: 14-kubernetes
part: 3
tags: [kafka, kubernetes, strimzi, operator, statefulset]
versions: "Apache Kafka 4.3.1; Strimzi 1.3.1"
status: draft
updated: 2026-12-28
---

# Kafka в Kubernetes: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [базовую теорию](basics.ru.md).

## Типы listeners

| `type` | Доступ | Замечание |
|---|---|---|
| `internal` | только из кластера | вариант по умолчанию для приложений рядом |
| `loadbalancer` | отдельный балансировщик на каждый брокер | просто, но дорого |
| `nodeport` | порты на узлах | клиенту нужны адреса узлов |
| `ingress` | через Ingress с TLS passthrough | нужен контроллер с passthrough |
| `route` | маршруты OpenShift | только OpenShift |
| `cluster-ip` | отдельные сервисы без публикации | для своего прокси |

Для внешних типов оператор заводит bootstrap-сервис и по сервису на брокер и сам подставляет объявленные адреса.

> ⚠️ Проверить: 

## Хранилище

- `jbod` позволяет добавить тома позже; перемещение партиций между томами — отдельная операция.
- `deleteClaim: false` сохраняет данные при удалении кластера.
- Расширение тома требует StorageClass с `allowVolumeExpansion`; уменьшить том нельзя.
- Локальные NVMe быстры, но потеря машины означает восстановление реплики по сети.
- Следите за заполнением: при полном диске брокер останавливает работу с этим каталогом.

## Зоны

Настройка `rack.topologyKey` передаёт брокеру зону узла (`broker.rack`), и Kafka раскладывает реплики по разным зонам. Сами поды по зонам нужно развести правилами topology spread или anti-affinity. Репликация между зонами увеличивает задержку `acks=all` и счёт за трафик; `replica.selector.class` позволяет потребителям читать с ближайшей реплики.

## Безопасный перезапуск

```python
from confluent_kafka.admin import AdminClient, ConfigResource

admin = AdminClient({"bootstrap.servers": "localhost:9092"})
topic = admin.list_topics("orders", timeout=10).topics["orders"]
config = list(admin.describe_configs([ConfigResource("topic", "orders")]).values())[0].result()
min_isr = int(config["min.insync.replicas"].value)


def blocks_writes(partition, broker_id):
    remaining = [r for r in partition.isrs if r != broker_id]
    return len(remaining) < min_isr


for partition in topic.partitions.values():
    print(f"partition {partition.id}: isr={partition.isrs} min.isr={min_isr} "
          f"restart of broker 1 blocks writes: {blocks_writes(partition, 1)}")
```

```text
partition 0: isr=[1] min.isr=1 restart of broker 1 blocks writes: True
partition 1: isr=[1] min.isr=1 restart of broker 1 blocks writes: True
partition 2: isr=[1] min.isr=1 restart of broker 1 blocks writes: True
```

Здесь реплика одна, поэтому перезапуск брокера останавливает запись. При трёх репликах и `min.insync.replicas=2` один брокер можно перезапустить, второй одновременно — уже нет. Strimzi проверяет это перед каждым перезапуском; обычный `kubectl delete pod` не проверяет. Состояние кластера смотрят так:

```console
$ kafka-topics.sh --bootstrap-server localhost:9092 --describe --under-replicated-partitions
```

```console
$ kafka-topics.sh --bootstrap-server localhost:9092 --describe --under-min-isr-partitions
```

Пустой вывод означает, что все реплики синхронны.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [07 · Репликация и доступность](../../modules/07-replication-and-availability/overview.ru.md)
- [11 · Безопасность](../../modules/11-security/overview.ru.md)
- [13 · Внутреннее устройство](../../modules/13-internals/overview.ru.md)
- [Kubernetes: хранилище](../../../kubernetes/modules/08-storage/overview.ru.md)
- [Kubernetes: CRD и операторы](../../../kubernetes/modules/19-crd-and-operators/overview.ru.md)
- [OpenSearch в Kubernetes](../../../opensearch/modules/14-kubernetes/overview.ru.md)

## Источники

- [Strimzi supported versions](https://strimzi.io/downloads/)
- [Strimzi quickstart](https://strimzi.io/quickstarts/)
- [Persistent cluster example 1.3.1](https://github.com/strimzi/strimzi-kafka-operator/blob/1.3.1/examples/kafka/kafka-persistent.yaml)
- [Deploying and managing Strimzi](https://strimzi.io/docs/operators/latest/deploying)
