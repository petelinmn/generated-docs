---
title: "Zero-downtime deployment: basic theory"
lang: en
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

# Zero-downtime deployment: basic theory

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Verified: kind, Kubernetes 1.37.0. The application is nginx that starts listening only after 5 seconds (simulating a slow start).

## How we measure

The pod `load` continuously sends requests to the Service `web` and writes `ok` or `fail`:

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

## A naive update

A Deployment without a readiness probe and with `maxUnavailable: 1`:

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

Some requests were lost: the new pods were considered ready while nginx was not yet listening, and the old ones were already being removed.

## A correct update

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

Not a single `fail` line. The `ok` count depends on the length of the run.

## What matters here

- `readinessProbe` keeps traffic away from a pod until it answers.
- `maxUnavailable: 0` does not allow removing an old pod before the new one is ready.
- `minReadySeconds` requires a pod to stay ready for a few seconds.
- `preStop: sleep` gives time to remove the pod from the Service before the process exits.

## Related materials

- [Advanced theory](advanced.en.md)
- [05 · Deployment and ReplicaSet](../../modules/05-deployments/overview.en.md)

## Sources

- [Kubernetes: Deployments — Rolling update](https://kubernetes.io/docs/concepts/workloads/controllers/deployment/#rolling-update-deployment)
- [Kubernetes: Pod termination](https://kubernetes.io/docs/concepts/workloads/pods/pod-lifecycle/#pod-termination)
