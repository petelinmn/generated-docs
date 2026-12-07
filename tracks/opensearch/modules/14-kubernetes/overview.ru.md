---
title: "OpenSearch в Kubernetes"
lang: ru
track: opensearch
kind: module
doc: overview
slug: 14-kubernetes
part: 3
levels: [1, 2, 3, 4]
tags: [opensearch, kubernetes, statefulset, operator, persistent-volume]
versions: "OpenSearch 3.10.1; opensearch-k8s-operator 3.0.0"
status: draft
updated: 2026-12-07
---

# OpenSearch в Kubernetes

🌐 **Русский** · [English](overview.en.md)

> Как развернуть поисковый кластер в Kubernetes: оператор, постоянные тома, память, перезапуски без потери доступности.

## Коротко

OpenSearch — stateful-приложение: узлам нужны постоянные имена, свои диски и согласованные перезапуски. Это берут на себя StatefulSet и оператор opensearch-k8s-operator, который по ресурсу `OpenSearchCluster` создаёт узлы, сертификаты и Dashboards. Поведение кластерного API проверено на одном узле OpenSearch 3.10.1; **оператор и манифесты в Kubernetes не запускались** и описаны по документации версии 3.0.0.

## Ключевые идеи

- Данные живут на постоянных томах, а не в поде.
- Трёх узлов с ролью cluster manager достаточно, чтобы пережить потерю одного.
- Куча JVM — около половины памяти контейнера.
- Перезапуски идут по одному узлу с ожиданием `green`.
- Реплики и снимки защищают от разных бед; нужны оба механизма.

## Минимальный пример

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

## Когда использовать и когда нет

| Вариант | Когда подходит |
|---|---|
| Управляемый сервис | нет команды, готовой эксплуатировать кластер |
| Оператор | свой Kubernetes, несколько кластеров, регулярные обновления |
| Helm-чарт без оператора | простая установка, операции выполняются вручную |
| Виртуальные машины | нет опыта с Kubernetes или с его хранилищем |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | что нужно поисковому кластеру и манифест оператора |
| [2. Продвинутая теория](advanced.ru.md) | пулы узлов, память, диски, перезапуск и drain |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn opensearch 14-kubernetes level 5` |
| 6. Тесты | пока не создан — `/learn opensearch 14-kubernetes level 6` |

## Связанные материалы

- [07 · Кластер и шарды](../../modules/07-cluster-and-shards/overview.ru.md)
- [12 · Мониторинг и снимки](../../modules/12-monitoring-and-snapshots/overview.ru.md)
- [11 · Безопасность](../../modules/11-security/overview.ru.md)
- [Kubernetes: хранилище](../../../kubernetes/modules/08-storage/overview.ru.md)
- [Kubernetes: нагрузки](../../../kubernetes/modules/12-workloads/overview.ru.md)
- [Kubernetes: CRD и операторы](../../../kubernetes/modules/19-crd-and-operators/overview.ru.md)
