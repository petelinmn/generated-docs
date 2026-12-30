---
title: "Администрирование кластера"
lang: ru
track: kubernetes
kind: module
doc: overview
slug: 21a-cluster-administration
part: 3
levels: [1, 2, 3, 4]
tags: [kubeadm, etcd, backup, cluster-upgrade, certificates]
versions: "Kubernetes 1.34–1.37, kubeadm 1.34.0, etcd 3.6.4"
status: draft
updated: 2026-12-29
---

# Администрирование кластера

🌐 **Русский** · [English](overview.en.md)

## Коротко

Управляемые кластеры прячут control plane, но на своих серверах его ставят, обновляют и чинят сами. Стандартный инструмент — `kubeadm`, а всё состояние кластера хранится в etcd.

## Ключевые идеи

- Компоненты control plane в `kubeadm` — статические поды из `/etc/kubernetes/manifests`.
- Состояние кластера — в etcd; без его резервной копии кластер не восстановить.
- Обновляют по одной минорной версии: сначала control plane, потом ноды.
- Перед работами на ноде делают `drain`, после — `uncordon`.
- Сертификаты `kubeadm` живут год.

## Минимальный пример

```bash
kubeadm certs check-expiration   # on a control plane node
```

## Когда это нужно

- ✅ Свой кластер на виртуальных машинах или железе, подготовка к CKA.
- ❌ EKS, AKS, GKE: control plane и etcd обслуживает провайдер.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | устройство control plane, установка, сертификаты, бэкап etcd |
| [2. Продвинутая теория](advanced.ru.md) | обновление версий, обслуживание нод, восстановление |
| [3. Экспертная теория](expert.ru.md) | HA и кворум, version skew, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn kubernetes 21a-cluster-administration level 5` |
| 6. Тесты | ещё не создан — `/learn kubernetes 21a-cluster-administration level 6` |
| [Практикум](practice.ru.md) | все команды подряд с комментариями: от пустого терминала до очистки |

## Связанные материалы

- Пререквизиты: [02 · Архитектура](../02-architecture/overview.ru.md), [18 · Планирование](../18-scheduling/overview.ru.md)
- Рядом: [21 · Диагностика](../21-troubleshooting/overview.ru.md)
