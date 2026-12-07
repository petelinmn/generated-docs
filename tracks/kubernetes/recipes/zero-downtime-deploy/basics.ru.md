---
title: "Деплой без простоя: базовая теория"
lang: ru
track: kubernetes
kind: recipe
doc: basics
slug: zero-downtime-deploy
part: 2
tags: [rolling-update,readiness-probe,pod-disruption-budget,graceful-shutdown,deployment,rollback]
versions: "Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# Деплой без простоя: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Проверено: kind, Kubernetes 1.37.0. Приложение — nginx, который начинает слушать порт только через 5 секунд (так имитируется медленный старт).

## Как измеряем

Под `load` непрерывно шлёт запросы на Service `web` и пишет `ok` или `fail`:

`service.yaml`:

```yaml
apiVersion: v1
kind: Service
metadata:
  name: web
spec:
  selector: {app: web}
  ports:
    - port: 80
```

`load.yaml`:

```yaml
apiVersion: v1
kind: Pod
metadata:
  name: load
spec:
  containers:
    - name: load
      image: alpine:3.22
      command: ["sh", "-c", "while true; do if wget -q -T 1 -O /dev/null http://web/ 2>/dev/null; then echo ok; else echo fail; fi; sleep 0.1; done"]
```

## Наивное обновление

Deployment без readiness probe и с `maxUnavailable: 1`:

`bad.yaml`:

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: web
spec:
  replicas: 3
  strategy:
    rollingUpdate: {maxSurge: 1, maxUnavailable: 1}
  selector:
    matchLabels: {app: web}
  template:
    metadata:
      labels: {app: web}
    spec:
      containers:
        - name: web
          image: nginx:1.28
          # simulate a slow start: the server listens only after 5 seconds
          command: ["sh", "-c", "sleep 5; exec nginx -g 'daemon off;'"]
```

```console
$ kubectl -n learn-rzd apply -f bad.yaml -f service.yaml > /dev/null
$ kubectl -n learn-rzd rollout status deployment/web --timeout=180s > /dev/null
$ kubectl -n learn-rzd apply -f load.yaml > /dev/null && kubectl -n learn-rzd wait --for=condition=ready pod/load --timeout=60s > /dev/null
$ sleep 3
$ kubectl -n learn-rzd set image deployment/web web=nginx:1.29
deployment.apps/web image updated
$ kubectl -n learn-rzd rollout status deployment/web --timeout=180s
deployment "web" successfully rolled out
$ sleep 8
$ kubectl -n learn-rzd logs load | sort | uniq -c
     78 fail
     35 ok
$ kubectl -n learn-rzd delete pod load --wait=true > /dev/null; kubectl -n learn-rzd delete deployment web --wait=true > /dev/null
```

Часть запросов потеряна: новые поды считались готовыми, пока nginx ещё не слушал порт, а старые уже удалялись.

## Правильное обновление

`good.yaml`:

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: web
spec:
  replicas: 3
  minReadySeconds: 3
  strategy:
    rollingUpdate: {maxSurge: 1, maxUnavailable: 0}
  selector:
    matchLabels: {app: web}
  template:
    metadata:
      labels: {app: web}
    spec:
      terminationGracePeriodSeconds: 30
      containers:
        - name: web
          image: nginx:1.28
          command: ["sh", "-c", "sleep 5; exec nginx -g 'daemon off;'"]
          readinessProbe:
            httpGet: {path: /, port: 80}
            periodSeconds: 1
          lifecycle:
            preStop:
              # keep serving while the endpoint is removed from the Service
              exec:
                command: ["sleep", "5"]
```

```console
$ kubectl -n learn-rzd apply -f good.yaml -f service.yaml > /dev/null
$ kubectl -n learn-rzd rollout status deployment/web --timeout=180s > /dev/null
$ kubectl -n learn-rzd apply -f load.yaml > /dev/null && kubectl -n learn-rzd wait --for=condition=ready pod/load --timeout=60s > /dev/null
$ sleep 3
$ kubectl -n learn-rzd set image deployment/web web=nginx:1.29
deployment.apps/web image updated
$ kubectl -n learn-rzd rollout status deployment/web --timeout=180s
deployment "web" successfully rolled out
$ sleep 8
$ kubectl -n learn-rzd logs load | sort | uniq -c
    345 ok
$ kubectl -n learn-rzd delete pod load --wait=true > /dev/null; kubectl -n learn-rzd delete deployment web --wait=true > /dev/null
```

Ни одной строки `fail`. Числа `ok` зависят от длительности прогона.

## Что здесь важно

- `readinessProbe` не пускает трафик на под, пока он не отвечает.
- `maxUnavailable: 0` не даёт удалить старый под раньше готовности нового.
- `minReadySeconds` требует, чтобы под оставался готовым несколько секунд.
- `preStop: sleep` даёт время убрать под из Service до завершения процесса.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [05 · Deployment и ReplicaSet](../../modules/05-deployments/overview.ru.md)

## Источники

- [Kubernetes: Deployments — Rolling update](https://kubernetes.io/docs/concepts/workloads/controllers/deployment/#rolling-update-deployment)
- [Kubernetes: Pod termination](https://kubernetes.io/docs/concepts/workloads/pods/pod-lifecycle/#pod-termination)
