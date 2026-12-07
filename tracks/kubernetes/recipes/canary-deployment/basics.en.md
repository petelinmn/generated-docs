---
title: "Canary and blue-green: basic theory"
lang: en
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

# Canary and blue-green: basic theory

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Verified: kind, Kubernetes 1.37.0. Each version is nginx with its own `index.html` (`v1` or `v2`) from a ConfigMap.

## The stable version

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

The Service selector contains only `app: web`:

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

All 200 requests (from the pod `client`) get `v1`:

```console
$ kubectl -n learn-rcan apply -f stable.yaml -f service.yaml -f client.yaml > /dev/null
$ kubectl -n learn-rcan rollout status deployment/web-stable --timeout=180s > /dev/null
$ kubectl -n learn-rcan wait --for=condition=ready pod/client --timeout=60s > /dev/null
$ kubectl -n learn-rcan exec client -- sh -c 'for i in $(seq 1 200); do wget -qO- http://web/; done' | sort | uniq -c
    200 v1
```

## The canary

A second Deployment with the same `app` label and one replica:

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

One replica out of five — about 20% of answers are expected to be `v2`; the exact number differs each time because connections are distributed randomly.

## Increasing the share

Four canary replicas against four stable ones:

```console
$ kubectl -n learn-rcan scale deployment/web-canary --replicas=4
deployment.apps/web-canary scaled
$ kubectl -n learn-rcan rollout status deployment/web-canary --timeout=180s > /dev/null
$ sleep 3
$ kubectl -n learn-rcan exec client -- sh -c 'for i in $(seq 1 200); do wget -qO- http://web/; done' | sort | uniq -c
    102 v1
     98 v2
```

## Aborting

```console
$ kubectl -n learn-rcan scale deployment/web-canary --replicas=0
deployment.apps/web-canary scaled
$ sleep 5
$ kubectl -n learn-rcan exec client -- sh -c 'for i in $(seq 1 200); do wget -qO- http://web/; done' | sort | uniq -c
    200 v1
```

## Related materials

- [Advanced theory](advanced.en.md)
- [06 · Services](../../modules/06-services/overview.en.md)

## Sources

- [Kubernetes: Canary deployments](https://kubernetes.io/docs/concepts/workloads/management/#canary-deployments)
- [Kubernetes: Services](https://kubernetes.io/docs/concepts/services-networking/service/)
