---
title: "stern: logs of several pods"
lang: en
track: kubernetes
kind: library
doc: overview
slug: stern
part: 2
levels: [1, 2, 3, 4]
tags: [stern,logs,kubernetes,observability]
versions: "stern 1.35.0, Kubernetes 1.37"
status: draft
updated: 2026-12-19
---

# stern: logs of several pods

🌐 [Русский](overview.ru.md) · **English**

> Tool: `stern` — tailing the logs of several Kubernetes pods and containers at once, selected by a regular expression or labels.

## In short

`kubectl logs` shows the logs of one pod (or by label, with limits). `stern` takes a **regular expression for the pod name** and follows all matching pods at the same time: every line is prefixed with the pod and container name, and new pods (for example after a Deployment is recreated) are picked up automatically. Version in the examples: stern 1.35.0 (built with `go install`, so `stern --version` prints `dev`), a kind cluster, Kubernetes 1.37.0.

```console
$ stern --version
version: dev
```

## Key ideas

- The argument is a regular expression for the pod name; `.` means all pods of the namespace.
- Selecting by labels: `-l app=api`; by container: `-c` (include) and `-E` (exclude).
- Line filters: `-i` (include) and `-e` (exclude), both regular expressions.
- By default it follows the log; `--no-follow` prints and exits.
- Output formats: `default`, `raw`, `json`, `extjson`, `ppextjson`, and `--template` with Go templates.
- New pods are attached automatically; finished ones are shown with a `-` line.
- The `+`/`-` attach messages go to stderr; the logs go to stdout.

## Minimal example

`app.yaml`:

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: web
  namespace: learn-stern
  labels: {app: web}
spec:
  replicas: 2
  selector:
    matchLabels: {app: web}
  template:
    metadata:
      labels: {app: web}
    spec:
      containers:
        - name: app
          image: alpine:3.22
          command: ["sh", "-c", "i=0; while true; do i=$((i+1)); if [ $((i % 3)) -eq 0 ]; then echo \"ERROR request $i failed\"; else echo \"INFO request $i ok\"; fi; sleep 1; done"]
        - name: sidecar
          image: alpine:3.22
          command: ["sh", "-c", "while true; do echo \"sidecar heartbeat\"; sleep 2; done"]
---
apiVersion: apps/v1
kind: Deployment
metadata:
  name: api
  namespace: learn-stern
  labels: {app: api}
spec:
  replicas: 1
  selector:
    matchLabels: {app: api}
  template:
    metadata:
      labels: {app: api}
    spec:
      containers:
        - name: app
          image: alpine:3.22
          command: ["sh", "-c", "i=0; while true; do i=$((i+1)); echo \"api tick $i\"; sleep 1; done"]
```

```console
$ kubectl create namespace learn-stern
namespace/learn-stern created
$ kubectl apply -f app.yaml
deployment.apps/web created
deployment.apps/api created
$ kubectl -n learn-stern rollout status deploy/web --timeout=180s
deployment "web" successfully rolled out
$ kubectl -n learn-stern rollout status deploy/api --timeout=180s
deployment "api" successfully rolled out
$ sleep 10
```

```console
$ stern -n learn-stern web --no-follow --tail 2 2>&1 | sort
+ web-<hash>-c4qqh › app
+ web-<hash>-c4qqh › sidecar
+ web-<hash>-qzvpr › app
+ web-<hash>-qzvpr › sidecar
- web-<hash>-c4qqh › app
- web-<hash>-c4qqh › sidecar
- web-<hash>-qzvpr › app
- web-<hash>-qzvpr › sidecar
web-<hash>-c4qqh app INFO request 10 ok
web-<hash>-c4qqh app INFO request 11 ok
web-<hash>-c4qqh sidecar sidecar heartbeat
web-<hash>-c4qqh sidecar sidecar heartbeat
web-<hash>-qzvpr app INFO request 10 ok
web-<hash>-qzvpr app INFO request 11 ok
web-<hash>-qzvpr sidecar sidecar heartbeat
web-<hash>-qzvpr sidecar sidecar heartbeat
```

## When to use and when not

| Situation | Tool |
|---|---|
| Logs of several replicas at once | `stern` |
| Logs of one pod | `kubectl logs` |
| Searching logs over a period, dashboards | a logging system (Loki, OpenSearch) |
| Interactive work with the cluster | k9s |

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands in order, with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | running, selecting pods by name and labels, containers |
| [2. Advanced theory](advanced.en.md) | line filters, output formats, templates, several namespaces |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn kubernetes tools/stern level 5` |
| 6. Tests | not created yet — `/learn kubernetes tools/stern level 6` |

## Related materials

- [04 · Pod](../../modules/04-pods/overview.en.md)
- [16 · Observability](../../modules/16-observability/overview.en.md)
- [21 · Troubleshooting](../../modules/21-troubleshooting/overview.en.md)
- [k9s](../k9s/overview.en.md) — a terminal UI with log viewing
