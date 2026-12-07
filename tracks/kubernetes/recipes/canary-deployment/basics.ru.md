---
title: "Canary и blue-green: базовая теория"
lang: ru
track: kubernetes
kind: recipe
doc: basics
slug: canary-deployment
part: 2
tags: [canary,blue-green,service,deployment,traffic-splitting,rollback]
versions: "Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# Canary и blue-green: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Проверено: kind, Kubernetes 1.37.0. Каждая версия — nginx со своим `index.html` (`v1` или `v2`) из ConfigMap.

## Стабильная версия

`stable.yaml`:

```yaml
apiVersion: v1
kind: ConfigMap
metadata:
  name: web-stable
data:
  index.html: "v1\n"
---
apiVersion: apps/v1
kind: Deployment
metadata:
  name: web-stable
spec:
  replicas: 4
  selector:
    matchLabels: {app: web, track: stable}
  template:
    metadata:
      labels: {app: web, track: stable}
    spec:
      containers:
        - name: web
          image: nginx:1.29
          volumeMounts:
            - {name: html, mountPath: /usr/share/nginx/html}
          readinessProbe:
            httpGet: {path: /, port: 80}
            periodSeconds: 1
      volumes:
        - name: html
          configMap: {name: web-stable}
```

В селекторе Service только `app: web`:

`service.yaml`:

```yaml
apiVersion: v1
kind: Service
metadata:
  name: web
spec:
  # no "track" here: pods of both Deployments receive traffic
  selector: {app: web}
  ports:
    - port: 80
```

Все 200 запросов (из пода `client`) получает `v1`:

```console
$ kubectl -n learn-rcan apply -f stable.yaml -f service.yaml -f client.yaml > /dev/null
$ kubectl -n learn-rcan rollout status deployment/web-stable --timeout=180s > /dev/null
$ kubectl -n learn-rcan wait --for=condition=ready pod/client --timeout=60s > /dev/null
$ kubectl -n learn-rcan exec client -- sh -c 'for i in $(seq 1 200); do wget -qO- http://web/; done' | sort | uniq -c
    200 v1
```

## Canary

Второй Deployment с той же меткой `app` и одной репликой:

`canary.yaml`:

```yaml
apiVersion: v1
kind: ConfigMap
metadata:
  name: web-canary
data:
  index.html: "v2\n"
---
apiVersion: apps/v1
kind: Deployment
metadata:
  name: web-canary
spec:
  replicas: 1
  selector:
    matchLabels: {app: web, track: canary}
  template:
    metadata:
      labels: {app: web, track: canary}
    spec:
      containers:
        - name: web
          image: nginx:1.29
          volumeMounts:
            - {name: html, mountPath: /usr/share/nginx/html}
          readinessProbe:
            httpGet: {path: /, port: 80}
            periodSeconds: 1
      volumes:
        - name: html
          configMap: {name: web-canary}
```

```console
$ kubectl -n learn-rcan apply -f canary.yaml > /dev/null
$ kubectl -n learn-rcan rollout status deployment/web-canary --timeout=180s > /dev/null
$ sleep 3
$ kubectl -n learn-rcan exec client -- sh -c 'for i in $(seq 1 200); do wget -qO- http://web/; done' | sort | uniq -c
    154 v1
     46 v2
```

Одна реплика из пяти — ожидается около 20% ответов `v2`; точное число каждый раз разное, так как соединения распределяются случайно.

## Увеличение доли

Четыре реплики canary против четырёх стабильных:

```console
$ kubectl -n learn-rcan scale deployment/web-canary --replicas=4
deployment.apps/web-canary scaled
$ kubectl -n learn-rcan rollout status deployment/web-canary --timeout=180s > /dev/null
$ sleep 3
$ kubectl -n learn-rcan exec client -- sh -c 'for i in $(seq 1 200); do wget -qO- http://web/; done' | sort | uniq -c
    102 v1
     98 v2
```

## Отмена

```console
$ kubectl -n learn-rcan scale deployment/web-canary --replicas=0
deployment.apps/web-canary scaled
$ sleep 5
$ kubectl -n learn-rcan exec client -- sh -c 'for i in $(seq 1 200); do wget -qO- http://web/; done' | sort | uniq -c
    200 v1
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [06 · Services](../../modules/06-services/overview.ru.md)

## Источники

- [Kubernetes: Canary deployments](https://kubernetes.io/docs/concepts/workloads/management/#canary-deployments)
- [Kubernetes: Services](https://kubernetes.io/docs/concepts/services-networking/service/)
