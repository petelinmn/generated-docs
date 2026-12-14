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
updated: 2026-12-08
---

# OpenSearch в Kubernetes: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Что нужно кластеру и как описать его ресурсом оператора.

## Что нужно кластеру от Kubernetes

| Потребность | Механизм |
|---|---|
| Постоянные имена узлов | StatefulSet и headless Service |
| Свой диск у каждого узла | PersistentVolumeClaim из шаблона |
| `vm.max_map_count` не меньше 262144 | настройка узла ОС или init-контейнер с привилегиями |
| Узлы на разных машинах и в разных зонах | pod anti-affinity, topology spread |
| Ограничение одновременных остановок | PodDisruptionBudget |

Оператор по умолчанию сам выставляет `vm.max_map_count` init-контейнером; это отключается полем `general.setVMMaxMapCount: false`, если параметр уже настроен на узлах.

> ⚠️ Проверить: 

## Установка оператора

Чарт версии 3 ставит проверяющий webhook, сертификат для которого выпускает cert-manager, поэтому cert-manager устанавливают первым.

```bash
helm repo add jetstack https://charts.jetstack.io
helm install cert-manager jetstack/cert-manager --namespace cert-manager --create-namespace --set crds.enabled=true

helm repo add opensearch-operator https://opensearch-project.github.io/opensearch-k8s-operator/
helm install opensearch-operator opensearch-operator/opensearch-operator
```

> ⚠️ Проверить: 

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

> ⚠️ Проверить: 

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
