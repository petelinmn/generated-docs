---
title: "RabbitMQ в Kubernetes"
lang: ru
track: rabbitmq
kind: module
doc: overview
slug: 14-kubernetes
part: 3
levels: [1, 2, 3, 4]
tags: [rabbitmq,kubernetes,cluster-operator,statefulset,cert-manager,persistent-volume]
versions: "RabbitMQ 4.3.4 (образ оператора по умолчанию); Cluster Operator 2.23.3; Kubernetes 1.34 (k3s)"
status: draft
updated: 2026-12-01
---

# RabbitMQ в Kubernetes

🌐 **Русский** · [English](overview.en.md)

> Cluster Operator разворачивает и сопровождает кластер RabbitMQ по ресурсу `RabbitmqCluster`.

## Ключевые идеи

- Вы описываете желаемый кластер, оператор создаёт StatefulSet, сервисы, секреты, конфигурацию и тома.
- Для текущих версий оператора нужен cert-manager.
- Уменьшить число реплик нельзя.
- Удаление ресурса кластера удаляет и тома с данными.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | установка, первый кластер, доступ |
| [2. Продвинутая теория](advanced.ru.md) | настройка, обновления, масштабирование, удаление |
| [3. Экспертная теория](expert.ru.md) | поля ресурса, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rabbitmq 14-kubernetes level 5` |
| 6. Тесты | пока не созданы — `/learn rabbitmq 14-kubernetes level 6` |

## Связанные материалы

- Пререквизиты: [08 · Кластеризация](../08-clustering/overview.ru.md), [13 · Внутреннее устройство](../13-internals/overview.ru.md)
- [Kubernetes](../../../kubernetes/overview.ru.md)
