---
title: "OpenSearch в Kubernetes: базовая теория"
lang: ru
track: opensearch
kind: module
doc: basics
slug: 14-kubernetes
part: 3
tags: [opensearch, kubernetes, statefulset, operator, persistent-volume]
versions: "OpenSearch 3.10.1; opensearch-k8s-operator 3.0.0"
status: draft
updated: 2026-12-24
---

# OpenSearch в Kubernetes: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

В [модуле 07](../07-cluster-and-shards/basics.ru.md) кластер из трёх узлов запускался командами Docker, а в [модуле 12](../12-monitoring-and-snapshots/basics.ru.md) каталог снимков создавался вручную. В компании узлы обычно живут в Kubernetes, где процесс может быть перезапущен в любой момент, а диск должен остаться. Модуль объясняет, чего кластеру OpenSearch нужно от Kubernetes и как его описывает оператор. К концу модуля читатель умеет:

- называть механизмы Kubernetes, на которых держится кластер с состоянием (StatefulSet, PersistentVolumeClaim, PodDisruptionBudget);
- объяснять, зачем нужен оператор и что такое `OpenSearchCluster`;
- читать манифест кластера и понимать, что значат пулы узлов и роли;
- знать про `vm.max_map_count` и самоподписанные демонстрационные сертификаты.

## Модель: управляющий, который помнит порядок

OpenSearch — приложение **с состоянием**: каждому узлу нужны постоянное имя и собственный диск, а перезапускать их нужно по одному. Обычный Deployment для этого не подходит. **StatefulSet** даёт узлам стабильные имена и тома, **оператор** — программа в кластере, которая знает, как правильно создавать и обновлять такой кластер: по описанию в ресурсе `OpenSearchCluster` она создаёт StatefulSet, службы и сертификаты и выполняет плавное обновление. Аналогия: диспетчер, который не просто запускает машины, а следит, чтобы в рейс одновременно не уходило больше одной.

```mermaid
flowchart LR
  YAML["OpenSearchCluster manifest"] --> OP[operator]
  OP --> STS["StatefulSet: search-nodes-0..2"]
  STS --> PVC["PersistentVolumeClaim per node"]
  OP --> PDB[PodDisruptionBudget]
  OP --> SVC[Service search]
  CM[cert-manager] -.->|webhook certificate| OP
```

## Что нужно кластеру от Kubernetes

| Потребность | Механизм |
|---|---|
| Постоянные имена узлов | StatefulSet и headless Service |
| Свой диск у каждого узла | PersistentVolumeClaim из шаблона |
| `vm.max_map_count` не меньше 262144 | настройка узла ОС или init-контейнер с привилегиями |
| Узлы на разных машинах и в разных зонах | pod anti-affinity, topology spread |
| Ограничение одновременных остановок | PodDisruptionBudget |

Оператор по умолчанию сам выставляет `vm.max_map_count` init-контейнером; это отключается полем `general.setVMMaxMapCount: false`, если параметр уже настроен на узлах.

> ⚠️ Проверить: поведение оператора описано по документации версии 3.0.0 и в кластере не проверялось.

## Установка оператора

Чарт версии 3 ставит проверяющий webhook, сертификат для которого выпускает cert-manager, поэтому cert-manager устанавливают первым.

```bash
helm repo add jetstack https://charts.jetstack.io
helm install cert-manager jetstack/cert-manager --namespace cert-manager --create-namespace --set crds.enabled=true

helm repo add opensearch-operator https://opensearch-project.github.io/opensearch-k8s-operator/
helm install opensearch-operator opensearch-operator/opensearch-operator
```

> ⚠️ Проверить: команды взяты из документации и не выполнялись.

## Минимальный кластер

```yaml
apiVersion: opensearch.org/v1
kind: OpenSearchCluster
metadata:
  name: search
  namespace: learn-os
spec:
  general:
    serviceName: search
    version: "3.10.1"
  dashboards:
    enable: true
    version: "3.10.0"
    replicas: 1
  nodePools:
    - component: nodes
      replicas: 3
      diskSize: "30Gi"
      resources:
        requests: {cpu: "1", memory: "4Gi"}
        limits: {memory: "4Gi"}
      roles: ["cluster_manager", "data"]
```

Три узла совмещают роли управления и данных. Одноузловые кластеры оператор не поддерживает. Если в манифесте не настроен TLS, используются демонстрационные сертификаты — годится только для обучения. Версии OpenSearch и Dashboards берите из списка опубликованных образов.

> ⚠️ Проверить: манифест проверен только как корректный YAML и в кластер не применялся.

## Когда что использовать

| Ситуация | Подходит | Не подходит, лучше |
|---|---|---|
| разработка и обучение | один узел в Docker ([обзор трека](../../overview.ru.md#окружение)) | оператор: одноузловые кластеры он не поддерживает |
| рабочий кластер в Kubernetes | оператор и `OpenSearchCluster` | самописный StatefulSet |
| управляемый сервис, не нужно обслуживать узлы | облачный OpenSearch Service ([cloud](../../../cloud/overview.ru.md)) | оператор: обновления и диски на вас |
| нужен общий каталог для снимков | объектное хранилище | локальный каталог пода |
| узлы в разных зонах | topology spread и pod anti-affinity | все узлы на одной машине |

Сравнение с аналогами: для [Kafka](../../../kafka/overview.ru.md) и [PostgreSQL](../../../postgresql/overview.ru.md) в Kubernetes тоже применяют операторы с таким же кругом задач (диски, плавные обновления, сертификаты); общие понятия — в треке [Kubernetes](../../../kubernetes/modules/19-crd-and-operators/overview.ru.md).

## Попробуйте сами

1. Почему манифест из примера требует минимум три узла?
2. Что произойдёт с данными узла, если под будет пересоздан?
3. Зачем нужен cert-manager перед установкой оператора версии 3?

<details>
<summary>Ответы</summary>

1. Три узла с ролью `cluster_manager` образуют кворум: кластер продолжает выбирать управляющий узел, когда один из трёх недоступен; одноузловые кластеры оператор не поддерживает (см. текст выше и [модуль 07](../07-cluster-and-shards/basics.ru.md)).
2. Данные лежат на `PersistentVolumeClaim`, созданном из шаблона StatefulSet: пересозданный под получает то же имя и тот же том.
3. Чарт версии 3 ставит проверяющий webhook, сертификат для которого выпускает cert-manager.

</details>

> ⚠️ Проверить: оператор, cert-manager и манифест в этом модуле не запускались; описание построено на руководстве оператора 3.0.0, а ответы выше выведены из него и из текста модуля.

## Итоги

- Кластеру нужны постоянные имена узлов, свой диск у каждого, настроенный `vm.max_map_count` и ограничение одновременных остановок.
- StatefulSet даёт имена и тома, PodDisruptionBudget не позволяет остановить лишнее, оператор собирает всё по одному описанию `OpenSearchCluster`.
- Минимальный кластер оператора — три узла; демонстрационные сертификаты годятся только для обучения.
- Версии образов берут из списка опубликованных; перед рабочим применением манифест проверяют в тестовом кластере.

**Дальше:** OpenSearch — ответвление Elasticsearch, и документация одного часто применяется к другому. Чем продукты различаются и как переносить знания и данные, — в [модуле 15](../15-elasticsearch/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [07 · Кластер и шарды](../../modules/07-cluster-and-shards/overview.ru.md)
- [12 · Мониторинг и снимки](../../modules/12-monitoring-and-snapshots/overview.ru.md)
- [11 · Безопасность](../../modules/11-security/overview.ru.md)
- [Kubernetes: хранилище](../../../kubernetes/modules/08-storage/overview.ru.md)
- [Kubernetes: нагрузки](../../../kubernetes/modules/12-workloads/overview.ru.md)
- [Kubernetes: CRD и операторы](../../../kubernetes/modules/19-crd-and-operators/overview.ru.md)

## Источники

- [OpenSearch operator user guide 3.0.0](https://github.com/opensearch-project/opensearch-k8s-operator/blob/v3.0.0/docs/userguide/main.md)
- [OpenSearch Kubernetes Operator 3.0 GA](https://opensearch.org/blog/opensearch-kubernetes-operator-3-0-is-now-generally-available/)
- [Cluster formation: voting and quorums](https://docs.opensearch.org/latest/tuning-your-cluster/index/)
- [Rolling upgrade](https://docs.opensearch.org/latest/install-and-configure/upgrade-opensearch/rolling-upgrade/)
