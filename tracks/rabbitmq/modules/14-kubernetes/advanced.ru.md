---
title: "RabbitMQ в Kubernetes: продвинутый уровень"
lang: ru
track: rabbitmq
kind: module
doc: advanced
slug: 14-kubernetes
part: 3
tags: [rabbitmq,kubernetes,cluster-operator,statefulset,cert-manager,persistent-volume]
versions: "RabbitMQ 4.3.4 (образ оператора по умолчанию); Cluster Operator 2.23.3; Kubernetes 1.34 (k3s)"
status: draft
updated: 2026-12-01
---

# RabbitMQ в Kubernetes: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Конфигурация

Оператор пишет свои настройки и ваши `additionalConfig` в ConfigMap `demo-server-conf`. Фрагмент из опыта:
```text
# operatorDefaults.conf
disk_free_limit.absolute                 = 2GB
cluster_partition_handling               = pause_minority
cluster_formation.peer_discovery_backend = rabbit_peer_discovery_k8s
# userDefinedConfiguration.conf
total_memory_available_override_value    = 858993460
disk_free_limit.absolute                 = 500MB
```

`total_memory_available_override_value` здесь — 80% от лимита `1Gi`: брокер считает доступной эту величину, а не память узла Kubernetes. Строка `disk_free_limit` переопределяет значение оператора 2GB; при томе 1Gi без этого сработала бы тревога по диску.

## Образ и версия

Без `spec.image` кластер получил `rabbitmq:4.3.4-management`, хотя образ `4-management`, использованный в остальных модулях, на то же время давал 4.4.1. Версию задаёт оператор; фиксируйте её явно, если она важна.

## Остановка и обновление

У пода есть `preStop`: `rabbitmq-upgrade await_online_quorum_plus_one`, затем `drain`. Период `terminationGracePeriodSeconds` — 604800 секунд (7 дней): узел не останавливают, пока очередям грозит потеря кворума. Стратегия StatefulSet — `RollingUpdate`.

## Масштабирование

Уменьшение с 3 до 1 реплики оператор отклонил, оставив все поды:
```text
Warning  UnsupportedOperation  Cluster Scale down not supported; tried to scale cluster from 3 nodes to 1 nodes
ReconcileSuccess=False UnsupportedOperation
```

## Устойчивость и удаление

Удалённый под `demo-server-0` пересоздался с тем же именем и томом; созданный ранее vhost `keep` остался.

`kubectl delete rabbitmqcluster demo` удалил поды **и PVC с данными**. Перед удалением экспортируйте определения и перенесите сообщения.

PodDisruptionBudget оператор в этом опыте не создал — заведите его сами.
