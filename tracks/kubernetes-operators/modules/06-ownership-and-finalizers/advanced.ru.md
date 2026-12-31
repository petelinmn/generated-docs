---
title: "06 · Владение и финализаторы: продвинутая теория"
lang: ru
track: kubernetes-operators
kind: module
doc: advanced
slug: 06-ownership-and-finalizers
part: 2
tags: [kubernetes, operator, owner-references, finalizers, garbage-collection]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 06 · Владение и финализаторы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~30 мин

## Зависший объект

```bash
kubectl delete configmap stuck --ignore-not-found > /dev/null
kubectl create configmap stuck
kubectl patch configmap stuck --type=merge -p '{"metadata":{"finalizers":["shop.example.com/dns"]}}'
kubectl delete configmap stuck --wait=false
kubectl patch configmap stuck --type=merge -p '{"metadata":{"finalizers":["shop.example.com/dns","shop.example.com/more"]}}' 2>&1 | grep -o 'Forbidden.*'
kubectl patch configmap stuck --type=merge -p '{"metadata":{"finalizers":null}}'
kubectl get configmap stuck 2>&1 | grep -o 'configmaps .*'
```

```text
configmap/stuck created
configmap/stuck patched
configmap "stuck" deleted from default namespace
Forbidden: no new finalizers can be added if the object is being deleted, found new finalizers []string{"shop.example.com/more"}
configmap/stuck patched
configmaps "stuck" not found
```

Строка `deleted` в выводе означает лишь, что запрос на удаление принят: с финализатором объект ещё существует. Новый финализатор удаляемому объекту добавить нельзя, а убрать можно. Ручное снятие всех финализаторов пропускает очистку: сначала выясните, чей это финализатор и почему его контроллер не работает.

## Каскадное удаление

| Режим `--cascade` | Поведение |
|---|---|
| `background` (по умолчанию) | владелец удаляется сразу, дочерние — потом |
| `foreground` | владелец ждёт, пока удалятся дочерние с `blockOwnerDeletion` |
| `orphan` | дочерние остаются без владельца |

## Принятие объектов

Объект без владельца, подходящий по имени, оператор может присвоить вызовом `SetControllerReference` при обновлении. Делайте это осознанно: присвоенный объект удалится вместе с владельцем.

## Связанные материалы

- [Шаблоны согласования](../05-reconcile-patterns/overview.ru.md)
- [Первый оператор](../04-first-operator/overview.ru.md)
- [Kubernetes](../../../kubernetes/overview.ru.md)

## Источники

- [Garbage collection](https://kubernetes.io/docs/concepts/architecture/garbage-collection/)
- [Use cascading deletion](https://kubernetes.io/docs/tasks/administer-cluster/use-cascading-deletion/)
