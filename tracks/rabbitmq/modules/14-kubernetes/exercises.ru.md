---
title: "Упражнения: RabbitMQ в Kubernetes"
lang: ru
track: rabbitmq
kind: module
doc: exercises
slug: 14-kubernetes
part: 3
tags: [rabbitmq,kubernetes,cluster-operator,statefulset,cert-manager,persistent-volume]
versions: "RabbitMQ 4.3.4 (образ оператора по умолчанию); Cluster Operator 2.23.3; Kubernetes 1.34 (k3s)"
status: draft
updated: 2026-12-01
---

# Упражнения: RabbitMQ в Kubernetes

🌐 **Русский** · [English](exercises.en.md)

> Только одноразовый кластер (kind, k3s). Оператор ставит CRD и кластерные права.

## 1. 🟢 Разверните кластер

**Задача:** поднимите три узла.

<details><summary>Решение</summary>

Шаги из [основ](basics.ru.md). Проверка: `kubectl exec demo-server-0 -c rabbitmq -- rabbitmqctl cluster_status` — три узла.

</details>

## 2. 🟡 Удалите под

**Задача:** убедитесь, что объекты брокера переживают пересоздание пода.

<details><summary>Решение</summary>

Создайте vhost, выполните `kubectl delete pod demo-server-0`, дождитесь `Ready` и проверьте `rabbitmqctl list_vhosts`.

</details>

## 3. 🟡 Попробуйте уменьшить кластер

**Задача:** найдите, где видна причина отказа.

<details><summary>Решение</summary>

`kubectl patch rabbitmqcluster demo --type=merge -p '{"spec":{"replicas":1}}'`, затем `kubectl get events`. Верните `3`.

</details>

## 4. 🔴 Защитите от одновременной остановки

**Задача:** напишите PodDisruptionBudget для подов кластера.

<details><summary>Решение</summary>

```yaml
apiVersion: policy/v1
kind: PodDisruptionBudget
metadata:
  name: demo
spec:
  maxUnavailable: 1
  selector:
    matchLabels:
      app.kubernetes.io/name: demo
```

</details>
