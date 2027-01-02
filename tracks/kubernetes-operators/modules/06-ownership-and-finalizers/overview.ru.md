---
title: "06 · Владение и финализаторы"
lang: ru
track: kubernetes-operators
kind: module
doc: overview
slug: 06-ownership-and-finalizers
part: 2
levels: [1, 2, 3, 4]
tags: [kubernetes, operator, owner-references, finalizers, garbage-collection]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2027-01-02
---

# 06 · Владение и финализаторы

🌐 **Русский** · [English](overview.en.md)

> Ссылка на владельца поручает удаление дочерних объектов сборщику мусора кластера. Финализатор задерживает удаление, пока оператор не уберёт то, о чём кластер не знает.

## Коротко

Модуль разбирает `ownerReferences`, финализаторы, удаление внешних ресурсов и застрявшие объекты.

## Ключевые идеи

- Объект с владельцем удаляется вслед за ним.
- У объекта может быть только один владелец-контроллер.
- Объект с финализатором не исчезает, а помечается `deletionTimestamp`.
- Очистка должна переживать повторы.
- Оператор, который не работает, не снимет свой финализатор.

## Минимальный пример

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

## Когда использовать и когда нет

| Что удалять | Средство |
|---|---|
| объекты того же пространства имён | ссылка на владельца |
| ресурс вне кластера, объект в другом пространстве имён | финализатор |
| ничего внешнего | финализатор не нужен |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | ссылки на владельца, финализатор, внешний ресурс |
| [2. Продвинутая теория](advanced.ru.md) | каскадное удаление, застрявшие объекты, принятие чужих |
| [3. Экспертная теория](expert.ru.md) | правила ссылок, подвохи, вопросы, чек-лист |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn kubernetes-operators 06-ownership-and-finalizers level 5` |
| 6. Тесты | пока не создан — `/learn kubernetes-operators 06-ownership-and-finalizers level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [Шаблоны согласования](../05-reconcile-patterns/overview.ru.md)
- [Первый оператор](../04-first-operator/overview.ru.md)
- [Kubernetes](../../../kubernetes/overview.ru.md)
- [08 · Права и безопасность (Kubernetes operators)](../08-rbac-and-security/overview.ru.md)
