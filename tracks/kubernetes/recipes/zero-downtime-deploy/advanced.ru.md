---
title: "Деплой без простоя: продвинутая теория"
lang: ru
track: kubernetes
kind: recipe
doc: advanced
slug: zero-downtime-deploy
part: 2
tags: [rolling-update,readiness-probe,pod-disruption-budget,graceful-shutdown,deployment,rollback]
versions: "Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# Деплой без простоя: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Завершение пода

При удалении пода одновременно происходят два процесса: контроллер убирает адрес из EndpointSlice, а kubelet выполняет `preStop` и затем посылает SIGTERM. Пока правила маршрутизации не обновились на всех узлах, запросы ещё приходят в завершающийся под. Поэтому нужны: пауза `preStop`, обработка SIGTERM (дождаться текущих запросов) и `terminationGracePeriodSeconds`, который больше суммы паузы и самого долгого запроса. По истечении срока посылается SIGKILL.

> ⚠️ Проверить: порядок обновления правил на нескольких узлах — по документации; кластер из одного узла это не показывает.

## PodDisruptionBudget

PDB ограничивает, сколько подов можно выселить добровольно (например при `kubectl drain`):

```console
$ kubectl -n learn-rzd create poddisruptionbudget web --selector=app=web --min-available=3
poddisruptionbudget.policy/web created
$ sleep 3
$ kubectl -n learn-rzd get pdb web
NAME   MIN AVAILABLE   MAX UNAVAILABLE   ALLOWED DISRUPTIONS   AGE
web    3               N/A               0                     <age>
```

С `min-available=3` при трёх репликах выселить нельзя ни одного. Прямой запрос eviction отклоняется:

```console
$ POD=$(kubectl -n learn-rzd get pod -l app=web -o jsonpath='{.items[0].metadata.name}'); echo '{"apiVersion":"policy/v1","kind":"Eviction","metadata":{"name":"'$POD'","namespace":"learn-rzd"}}' | kubectl create --raw /api/v1/namespaces/learn-rzd/pods/$POD/eviction -f -
Error from server (TooManyRequests): Cannot evict pod as it would violate the pod's disruption budget.
```

С `min-available=2` то же выселение проходит:

```console
$ kubectl -n learn-rzd delete pdb web
poddisruptionbudget.policy "web" deleted from learn-rzd namespace
$ kubectl -n learn-rzd create poddisruptionbudget web --selector=app=web --min-available=2
poddisruptionbudget.policy/web created
$ sleep 3
$ POD=$(kubectl -n learn-rzd get pod -l app=web -o jsonpath='{.items[0].metadata.name}'); echo '{"apiVersion":"policy/v1","kind":"Eviction","metadata":{"name":"'$POD'","namespace":"learn-rzd"}}' | kubectl create --raw /api/v1/namespaces/learn-rzd/pods/$POD/eviction -f -
{"kind":"Status","apiVersion":"v1","metadata":{},"status":"Success","code":201}
```

PDB не защищает от сбоя узла и не влияет на `kubectl delete pod`.

## Неудачное обновление и откат

Образа не существует: новый под не станет готовым, старые остаются благодаря `maxUnavailable: 0`:

```console
$ kubectl -n learn-rzd rollout status deployment/web --timeout=180s > /dev/null
$ kubectl -n learn-rzd set image deployment/web web=nginx:does-not-exist
deployment.apps/web image updated
$ kubectl -n learn-rzd rollout status deployment/web --timeout=30s
error: timed out waiting for the condition
$ kubectl -n learn-rzd get deployment web
NAME   READY   UP-TO-DATE   AVAILABLE   AGE
web    3/3     1            3           <age>
$ kubectl -n learn-rzd rollout undo deployment/web
deployment.apps/web rolled back
Warning: resource deployments/web was previously managed with 'kubectl apply'. Rolling back will not update the kubectl.kubernetes.io/last-applied-configuration annotation, which may cause unexpected behavior on future 'kubectl apply' operations. Consider using 'kubectl apply' with your previous configuration file instead.
$ kubectl -n learn-rzd rollout status deployment/web --timeout=180s
deployment "web" successfully rolled out
```

```console
$ kubectl -n learn-rzd rollout history deployment/web
deployment.apps/web 
REVISION  CHANGE-CAUSE
2         <none>
3         <none>
```

## Частые ошибки

- **Нет readiness probe** — главная причина ошибок при обновлении.
- **`maxUnavailable` по умолчанию (25%):** мощность временно падает.
- **Приложение не обрабатывает SIGTERM** (или запущено через `sh -c` без `exec`, и сигнал не доходит).
- **PDB, запрещающий любое выселение:** блокирует обслуживание узлов.
- **Миграции схемы, несовместимые со старой версией:** во время обновления работают обе.

## Связанные материалы

- [Основы](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [18 · Планирование](../../modules/18-scheduling/overview.ru.md)
- [11 · Probes и ресурсы](../../modules/11-probes-and-resources/overview.ru.md)

## Источники

- [Kubernetes: Pod termination](https://kubernetes.io/docs/concepts/workloads/pods/pod-lifecycle/#pod-termination)
- [Kubernetes: Disruptions](https://kubernetes.io/docs/concepts/workloads/pods/disruptions/)
- [Kubernetes: API-initiated eviction](https://kubernetes.io/docs/concepts/scheduling-eviction/api-eviction/)
