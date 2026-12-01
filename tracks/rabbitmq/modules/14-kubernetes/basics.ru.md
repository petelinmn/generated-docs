---
title: "RabbitMQ в Kubernetes: основы"
lang: ru
track: rabbitmq
kind: module
doc: basics
slug: 14-kubernetes
part: 3
tags: [rabbitmq,kubernetes,cluster-operator,statefulset,cert-manager,persistent-volume]
versions: "RabbitMQ 4.3.4 (образ оператора по умолчанию); Cluster Operator 2.23.3; Kubernetes 1.34 (k3s)"
status: draft
updated: 2026-12-01
---

# RabbitMQ в Kubernetes: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Команды выполнялись на одноразовом k3s (Kubernetes 1.34.1) в контейнере. Не пробуйте их впервые на общем кластере: оператор ставит CRD и кластерные права.

## Установка

Сначала cert-manager, затем оператор:
```bash
kubectl apply -f https://github.com/cert-manager/cert-manager/releases/latest/download/cert-manager.yaml
kubectl -n cert-manager rollout status deploy/cert-manager-webhook
kubectl apply -f "https://github.com/rabbitmq/cluster-operator/releases/latest/download/cluster-operator.yml"
kubectl -n rabbitmq-system rollout status deploy/rabbitmq-cluster-operator
```

Без cert-manager манифест оператора применяется лишь частично (`no matches for kind "Certificate"`), а под оператора остаётся в `ContainerCreating`.

> Ссылки `latest` удобны для опыта; в рабочей системе фиксируйте версии.

## Первый кластер
```yaml
apiVersion: rabbitmq.com/v1beta1
kind: RabbitmqCluster
metadata:
  name: demo
spec:
  replicas: 3
  resources:
    requests: {cpu: 200m, memory: 1Gi}
    limits: {cpu: "1", memory: 1Gi}
  persistence:
    storage: 1Gi
  rabbitmq:
    additionalPlugins: [rabbitmq_shovel]
    additionalConfig: |
      disk_free_limit.absolute = 500MB
```

```bash
kubectl apply -f cluster.yaml
kubectl wait rabbitmqcluster/demo --for=condition=AllReplicasReady --timeout=420s
```

Оператор создал: StatefulSet `demo-server` с тремя подами, сервис `demo` (порты 5672, 15672, 15692), headless-сервис `demo-nodes`, ConfigMap с конфигурацией и плагинами, секреты `demo-default-user` и `demo-erlang-cookie`, по тому `persistence-demo-server-N` на под.

## Доступ

Учётные данные — в секрете `demo-default-user` (ключи `username`, `password`, `host`, `port`, `connection_string` и другие):
```bash
kubectl get secret demo-default-user -o jsonpath='{.data.username}' | base64 -d
kubectl port-forward svc/demo 15672:15672
```

## Связанные материалы

- [Кластеризация](../08-clustering/basics.ru.md)
