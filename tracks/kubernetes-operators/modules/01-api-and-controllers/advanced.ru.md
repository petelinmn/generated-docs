---
title: "01 · API и цикл согласования: продвинутая теория"
lang: ru
track: kubernetes-operators
kind: module
doc: advanced
slug: 01-api-and-controllers
part: 1
tags: [kubernetes, operator, controller, reconciliation, kubernetes-api]
versions: "Kubernetes 1.38, Go 1.27"
status: draft
updated: 2026-12-30
---

# 01 · API и цикл согласования: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1,5 ч

## Конфликт версий

Каждое изменение объекта меняет `resourceVersion`. Обновление со старой версией отклоняется.

```bash
kubectl delete configmap settings --ignore-not-found > /dev/null
kubectl create configmap settings --from-literal=theme=light
kubectl get configmap settings -o yaml > old.yaml
kubectl patch configmap settings -p '{"data":{"theme":"dark"}}'
sed -i 's/theme: light/theme: blue/' old.yaml
kubectl replace -f old.yaml
```

```text
configmap/settings created
configmap/settings patched
Error from server (Conflict): error when replacing "old.yaml": Operation cannot be fulfilled on configmaps "settings": the object has been modified; please apply your changes to the latest version and try again
```

Это **оптимистичная блокировка**: при конфликте объект читают заново, повторяют изменение и пробуют снова. Контроллер обычно просто завершает согласование ошибкой и получает объект в очередь ещё раз.

## generation и observedGeneration

```bash
kubectl get deployment shop -o jsonpath='generation={.metadata.generation}{"\n"}'
kubectl label deployment shop tier=front
kubectl get deployment shop -o jsonpath='after label: {.metadata.generation}{"\n"}'
kubectl scale deployment shop --replicas=4
kubectl get deployment shop -o jsonpath='after scale: {.metadata.generation}{"\n"}'
kubectl patch deployment shop --subresource=status --type=merge -p '{"status":{"replicas":4,"observedGeneration":2}}'
kubectl get deployment shop -o jsonpath='observed={.status.observedGeneration} generation={.metadata.generation}{"\n"}'
```

```text
generation=1
deployment.apps/shop labeled
after label: 1
deployment.apps/shop scaled
after scale: 2
deployment.apps/shop patched
observed=2 generation=2
```

- `generation` растёт при изменении `spec`, но не меток.
- `status` обновляют через отдельный подресурс: обычное обновление его не трогает.
- Контроллер записывает в `status.observedGeneration` версию, которую обработал; если она меньше `generation`, статус устарел. Здесь значение записано вручную вместо контроллера.

## Server-side apply

Сервер запоминает, какой участник (field manager) задал каждое поле.

```bash
kubectl delete configmap owned --ignore-not-found > /dev/null
kubectl create configmap owned --dry-run=client -o yaml --from-literal=color=green > a.yaml
kubectl apply --server-side --field-manager=team-a -f a.yaml
kubectl create configmap owned --dry-run=client -o yaml --from-literal=size=large > b.yaml
kubectl apply --server-side --field-manager=team-b -f b.yaml
kubectl get configmap owned -o jsonpath='{.data}{"\n"}'
kubectl create configmap owned --dry-run=client -o yaml --from-literal=color=red > c.yaml
kubectl apply --server-side --field-manager=team-b -f c.yaml 2>&1 | grep -o 'conflict with .*'
```

```text
configmap/owned serverside-applied
configmap/owned serverside-applied
{"color":"green","size":"large"}
conflict with "team-a": .data.color
```

- Два участника без пересечений мирно делят объект.
- Попытка менять чужое поле — конфликт.
- `--force-conflicts` забирает владение; контроллеры обычно применяют свои объекты принудительно и только со своими полями.

## Финализаторы

**Финализатор** — строка в `metadata.finalizers`, откладывающая удаление до уборки.

```bash
kubectl delete configmap guarded --ignore-not-found > /dev/null
kubectl create configmap guarded
kubectl patch configmap guarded --type=merge -p '{"metadata":{"finalizers":["shop.example.com/cleanup"]}}'
kubectl delete configmap guarded --wait=false
kubectl get configmap guarded -o jsonpath='deletionTimestamp set: {.metadata.deletionTimestamp}{"\n"}' | sed 's/: 2.*/: yes/'
kubectl patch configmap guarded --type=json -p '[{"op":"remove","path":"/metadata/finalizers"}]'
kubectl get configmap guarded --ignore-not-found
```

```text
configmap/guarded created
configmap/guarded patched
configmap "guarded" deleted from default namespace
deletionTimestamp set: yes
configmap/guarded patched
```

- `delete` только проставил `deletionTimestamp`.
- Объект исчез, когда список финализаторов опустел.
- Если контроллер, который должен убрать финализатор, не работает, объект «зависает» в удалении.

## Владение

`ownerReferences` связывает дочерний объект с родителем: сборщик мусора Kubernetes удаляет дочерние объекты после удаления владельца. Сборщик — тоже контроллер, поэтому на сервере envtest этого не происходит. Подробнее — [модуль 06](../06-ownership-and-finalizers/overview.ru.md).

## Связанные материалы

- [CRD и операторы](../../../kubernetes/modules/19-crd-and-operators/overview.ru.md)
- [Архитектура Kubernetes](../../../kubernetes/modules/02-architecture/overview.ru.md)
- [Deployment](../../../kubernetes/modules/05-deployments/overview.ru.md)
- [Синхронизация и context](../../../golang/modules/10-synchronization-and-context/overview.ru.md)

## Источники

- [Concurrency control](https://kubernetes.io/docs/reference/using-api/api-concepts/#efficient-detection-of-changes)
- [Server-Side Apply](https://kubernetes.io/docs/reference/using-api/server-side-apply/)
- [Finalizers](https://kubernetes.io/docs/concepts/overview/working-with-objects/finalizers/)
