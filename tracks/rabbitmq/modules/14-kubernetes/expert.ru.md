---
title: "RabbitMQ в Kubernetes: экспертный уровень"
lang: ru
track: rabbitmq
kind: module
doc: expert
slug: 14-kubernetes
part: 3
tags: [rabbitmq,kubernetes,cluster-operator,statefulset,cert-manager,persistent-volume]
versions: "RabbitMQ 4.3.4 (образ оператора по умолчанию); Cluster Operator 2.23.3; Kubernetes 1.34 (k3s)"
status: draft
updated: 2026-12-01
---

# RabbitMQ в Kubernetes: экспертный уровень

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Поля `RabbitmqCluster`

| Поле | Назначение | По умолчанию (по документации) |
|---|---|---|
| `spec.replicas` | число узлов | 1; можно в 0 и обратно, уменьшать нельзя; чётные числа не рекомендуются |
| `spec.image` | образ | community-образ с management |
| `spec.resources` | CPU и память | requests 1 CPU и 2Gi, limits 2 CPU и 2Gi |
| `spec.persistence.storage` | размер тома | 10Gi; `0` отключает |
| `spec.persistence.storageClassName` | класс хранилища | класс кластера по умолчанию |
| `spec.rabbitmq.additionalConfig` | строки `rabbitmq.conf` | нет |
| `spec.rabbitmq.additionalPlugins` | плагины | нет сверх включённых оператором |

Операторы разные: **Cluster Operator** отвечает за кластер, **Messaging Topology Operator** — за очереди, обменники и пользователей как ресурсы Kubernetes (в этом модуле не проверялся).

## Состояние ресурса

Условия `AllReplicasReady`, `ClusterAvailable`, `NoWarnings`, `ReconcileSuccess` в `status.conditions`; причины отказа видны там же и в событиях.

## Подвохи

1. **Нет cert-manager** — оператор не поднимется.
2. **Уменьшение реплик** принимается API, но не выполняется: смотрите `ReconcileSuccess`.
3. **Удаление ресурса удаляет данные.**
4. **Том меньше `disk_free_limit`** (2GB у оператора) — следует ожидать тревоги по диску и блокировки публикаций.
5. **Образ по умолчанию может отставать** от свежего релиза брокера.
6. **`podManagementPolicy: Parallel`** — поды стартуют одновременно, не полагайтесь на порядок.
7. **Реплики не защищают classic-очередь**: она живёт на одном узле; нужны quorum или streams ([модуль 07](../07-queue-types/overview.ru.md)).

## Вопросы с собеседований

<details><summary>1. Зачем оператор, если есть StatefulSet?</summary>

Он знает порядок безопасной остановки, формирует конфигурацию, секреты и обнаружение узлов.

</details>
<details><summary>2. Зачем нужен headless-сервис?</summary>

Даёт стабильные DNS-имена подов, из которых складываются имена узлов.

</details>
<details><summary>3. Почему важны стабильный том и имя пода?</summary>

Каталог данных привязан к имени узла.

</details>
<details><summary>4. Как ограничить память брокера?</summary>

Лимитом контейнера; в проверенной конфигурации оператор задал брокеру 80% от него.

</details>
<details><summary>5. Что будет при уменьшении replicas?</summary>

Отказ `UnsupportedOperation`.

</details>
<details><summary>6. Как сделать копию топологии?</summary>

`rabbitmqctl export_definitions` или HTTP API; сообщения в копию не входят.

</details>
<details><summary>7. Зачем такой большой grace period?</summary>

Чтобы не остановить узел, пока это нарушит кворум.

</details>
<details><summary>8. Почему нечётное число реплик?</summary>

Из-за большинства в Raft.

</details>
<details><summary>9. Откуда приложению взять пароль?</summary>

Из секрета `<имя>-default-user`; лучше завести отдельного пользователя с узкими правами.

</details>
<details><summary>10. Вопрос с подвохом: три реплики — значит все сообщения в трёх копиях?</summary>

Нет, только в реплицируемых типах очередей.

</details>

## Связанные материалы

- [Эксплуатация и мониторинг](../09-monitoring/overview.ru.md)

## Источники

- [Installing the Cluster Operator](https://www.rabbitmq.com/kubernetes/operator/install-operator)
- [Using the Cluster Operator](https://www.rabbitmq.com/kubernetes/operator/using-operator)
