---
title: "Observability: basics"
lang: en
track: kubernetes
kind: module
doc: basics
slug: 16-observability
part: 3
tags: [logs, kubectl-logs, events, previous-logs, kubelet, observability]
versions: "Kubernetes 1.37.0 (kind v0.34), kubectl 1.36.1"
status: draft
updated: 2026-11-23
---

# Observability: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [04 · Pod](../04-pods/overview.en.md) · **Time:** ~1.5 h

**Practicum:** all the commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md). Here commands are only mentioned.

All examples were run in kind (Kubernetes 1.37.0, three nodes), namespace `learn-16`. Two pods for the experiments:

- `multi` — two containers: `app` writes `app line N` to stdout once a second, `side` writes `side-log` to stderr once every two seconds;
- `crash` — the container prints `boot-<time>` and exits with code 1.

## What this module is about

In [module 04](../04-pods/basics.en.md) Pods started and crashed, and the cause had to be guessed from the status. To work confidently with a cluster one must be able to answer the question "what is happening inside". The module introduces three sources of information about state: container logs, Kubernetes events and metrics.

By the end of the module the reader can:

- read logs of a Pod, of several Pods by labels and of a crashed container;
- find the causes of a failure in events and in `describe`;
- act in order when diagnosing: status, events, logs;
- know where logs live on a node and what happens to them after a Pod is deleted.

## Why it matters

You cannot "open and look at" an application in a cluster. Three questions come up all the time: what it writes, what is happening to it (restarts, image pull errors) and how it feels over time. `kubectl` is enough for the first two; the third needs metrics (see [advanced theory](advanced.en.md)).

## Logs: `kubectl logs`

A container writes to stdout and stderr, and the kubelet stores this output. If a pod has several containers, `kubectl` picks the first and says so:

```text
$ kubectl -n learn-16 logs multi
Defaulted container "app" out of: app, side
app line 1
app line 2
…
```

The main flags:

```text
$ kubectl -n learn-16 logs multi -c app --tail=2
app line 19
app line 20

$ kubectl -n learn-16 logs multi --all-containers --prefix --tail=2
[pod/multi/app] app line 19
[pod/multi/app] app line 20
[pod/multi/side] side-log
[pod/multi/side] side-log

$ kubectl -n learn-16 logs -l app=logdemo --tail=1 --prefix
[pod/crash/c] boot-1795439802
[pod/multi/app] app line 20

$ kubectl -n learn-16 logs multi -c app --since=5s --timestamps
2026-11-23T13:16:47.040690397Z app line 16
2026-11-23T13:16:48.042243973Z app line 17
```

| Flag | What it does |
|---|---|
| `-c <container>` | choose a container |
| `--all-containers` | output of all containers of the pod |
| `--prefix` | add `[pod/container]` before a line |
| `-l <selector>` | logs of all pods by labels |
| `--tail=N` | the last N lines |
| `--since=5s` | only the last 5 seconds |
| `--timestamps` | the time of every line |
| `-f` | follow the output |
| `-p` (`--previous`) | the previous instance of the container |

The flags `-f` and `--limit-bytes` were not run in the experiments.

### Logs of a crashed container: `--previous`

If a container restarted, `kubectl logs` shows the current instance and `--previous` shows the previous one. Experiment with the pod `crash2` (runs for 8 seconds, prints `start-<time>` and `dying`, exits with code 1):

```text
$ kubectl -n learn-16 get pod crash2 --no-headers
crash2   1/1   Running   1 (0s ago)   9s
$ kubectl -n learn-16 logs crash2
start-1795439848
$ kubectl -n learn-16 logs crash2 --previous
start-1795439840
dying
```

While the container is running again, `--previous` shows the last lines of the previous run. But with the pod `crash`, which crashes instantly and waits in `CrashLoopBackOff`, `--previous` did not work after several restarts:

```text
$ kubectl -n learn-16 get pod crash --no-headers
crash   0/1   Error   2 (36s ago)   37s
$ kubectl -n learn-16 logs crash --previous
unable to retrieve container logs for containerd://46ae9ad0…
```

Only the file of the last run (`2.log`) was left on the node; the kubelet had already removed the earlier instances. So for crashed pods also look at the ordinary `kubectl logs` (in the experiment it returned `boot-1795439802`) and at events.

## Events

Events are records of what happened to an object. They are shown by `kubectl describe` (the `Events` section) and by separate commands:

```text
$ kubectl -n learn-16 events --for pod/crash --types=Warning
LAST SEEN           TYPE      REASON    OBJECT      MESSAGE
48s (x3 over 86s)   Warning   BackOff   Pod/crash   Back-off restarting failed container c in pod crash_learn-16(…)

$ kubectl -n learn-16 get events --field-selector involvedObject.name=crash2,type=Normal \
    --sort-by=.lastTimestamp -o custom-columns=REASON:.reason,COUNT:.count
REASON      COUNT
Scheduled   1
Pulled      3
Created     3
Started     3
```

The usual order of pod events: `Scheduled` → `Pulled` → `Created` → `Started`; with problems — `BackOff`, `Failed`, `FailedScheduling` (see [module 18](../18-scheduling/basics.en.md#how-the-scheduler-chooses-a-node)).

Events are kept in the API for a limited time. In the experiment the API server has no `--event-ttl` flag; according to the documentation the default lifetime of an event is one hour.

> ⚠️ Verify: the default event retention (1 hour) is taken from the documentation; the experiment only confirmed that the kube-apiserver manifest has no `--event-ttl` flag.

## Where logs are on a node

The kubelet writes container output to files on the node. In kind you can look at them through `docker exec`:

```text
$ docker exec learn-worker ls -l /var/log/pods/learn-16_multi_<uid>/app/
-rw-r----- 1 root root 1445 Nov 23 13:16 0.log
$ docker exec learn-worker tail -2 /var/log/pods/learn-16_multi_<uid>/app/0.log
2026-11-23T13:16:58.055797529Z stdout F app line 27
2026-11-23T13:16:59.056976392Z stdout F app line 28
$ docker exec learn-worker ls -l /var/log/containers | grep multi
multi_learn-16_app-a8dc….log -> /var/log/pods/learn-16_multi_<uid>/app/0.log
```

- The directory `/var/log/pods/<namespace>_<pod>_<uid>/<container>/` holds files by restart number (`0.log`, `1.log`, …).
- The directory `/var/log/containers/` holds symbolic links to them, convenient for log collection agents.
- The line format is CRI: time, stream (`stdout` or `stderr`), a tag (`F` — a full line, `P` — a partial one), text.

The file size and the number of files are limited by kubelet settings:

```text
$ kubectl get --raw /api/v1/nodes/learn-worker/proxy/configz   # kubeletconfig fields
{'containerLogMaxSize': '10Mi', 'containerLogMaxFiles': 5, 'containerLogMaxWorkers': 1, 'containerLogMonitorInterval': '10s'}
```

After a pod is deleted, its files are removed from the node: log history needs external storage (see [advanced theory](advanced.en.md#log-collection-with-a-node-daemon)).

## A scenario: the orders service does not start

The deployment of the `orders` service ends with an error: it needs the variable `DB_URL`, which is missing from the manifest. The application writes a startup message to stdout and, if the variable is missing, a fatal error to stderr and exits with code 1 (`orders.yaml`):

```yaml
apiVersion: apps/v1
kind: Deployment
metadata: {name: orders}
spec:
  replicas: 1
  selector: {matchLabels: {app: orders}}
  template:
    metadata: {labels: {app: orders}}
    spec:
      containers:
        - name: api
          image: busybox:1.37
          imagePullPolicy: IfNotPresent
          command:
            - sh
            - -c
            - |
              echo "orders: starting"
              if [ -z "$DB_URL" ]; then echo "orders: fatal: DB_URL is not set" >&2; exit 1; fi
              echo "orders: connected to $DB_URL"
              sleep 3600
```

Diagnosis goes top to bottom: status, details, events, then logs. After the fix `kubectl set env` is run, which changes the Pod template and starts a rollout:

```text
$ kubectl -n learn-16 apply -f orders.yaml
$ kubectl -n learn-16 get pods                # after ~20 s
NAME                     READY   STATUS   RESTARTS      AGE
orders-c6fb59459-jvhc5   0/1     Error    2 (19s ago)   21s
$ kubectl -n learn-16 describe pod -l app=orders | grep -A4 "Last State"
    Last State:     Terminated
      Reason:       Error
      Exit Code:    1
$ kubectl -n learn-16 get events --field-selector type=Warning -o custom-columns=REASON:.reason,COUNT:.count,OBJECT:.involvedObject.kind
REASON    COUNT   OBJECT
BackOff   5       Pod
$ kubectl -n learn-16 logs orders-c6fb59459-jvhc5
orders: starting
orders: fatal: DB_URL is not set
$ kubectl -n learn-16 logs orders-c6fb59459-jvhc5 --previous
unable to retrieve container logs for containerd://0d42279b…
$ kubectl -n learn-16 set env deploy/orders DB_URL=postgres://db:5432/shop
deployment.apps/orders env updated
$ kubectl -n learn-16 rollout status deploy/orders
deployment "orders" successfully rolled out
$ kubectl -n learn-16 get pods
NAME                     READY   STATUS    RESTARTS   AGE
orders-c6fb59459-56xdn   0/1     Error     2          29s
orders-d78548b4c-thcnn   1/1     Running   0          2s
$ kubectl -n learn-16 logs orders-d78548b4c-thcnn
orders: starting
orders: connected to postgres://db:5432/shop
```

### Walkthrough

- The `Error` status with a growing `RESTARTS` and `Exit Code: 1` in `describe` says the container exits by itself and is not killed (for example `OOMKilled`, [module 11](../11-probes-and-resources/basics.en.md)). Exit code 1 is a generic sign of an application error; it does not tell the cause.
- Events show `BackOff` for the Pod: the kubelet increases pauses between restarts. The event confirms the restart loop but is silent on the cause, because the cause is inside the application.
- The cause is named by the logs: `DB_URL is not set`. A plain `kubectl logs` returned the output of the last attempt, both lines: `orders: starting` from stdout and `fatal` from stderr, because `logs` shows both streams.
- The `--previous` flag returned the error `unable to retrieve container logs` in this run although `RESTARTS` was 2 and more. So on a failure a plain `logs` is tried first, and `--previous` is a fallback to repeat after a few seconds. The section on `--previous` below describes the case when it worked.
- After `set env` a new ReplicaSet (`orders-d78548b4c`) was created, and its Pod became `Running` without restarts, while the old Pod stayed in `Error` until the rollout deleted it ([module 05](../05-deployments/basics.en.md)). The new Pod's logs confirm the fix: `connected to postgres://db:5432/shop`.
- The order "status → events → logs" saves time: the status narrows the hypotheses, events show the cluster's decisions (scheduling, image pull, restarts), and logs show the application's own decisions.

## When to use what

| Question | Source | Command |
|---|---|---|
| what state an object is in | status | `kubectl get`, `describe` |
| why a Pod does not start or restarts | events | `kubectl get events`, `describe` |
| what the application is doing | logs | `kubectl logs`, `-l`, `--since` |
| how many resources are consumed | metrics | `kubectl top` ([module 15](../15-autoscaling/basics.en.md)) |
| what happened yesterday, on a deleted Pod | centralised logs | Loki, Elasticsearch, a cloud service |
| trends and alerts | Prometheus and Alertmanager | ([the observability track](../../../observability/overview.en.md)) |

Comparison: on an ordinary server logs are written to files or to `journald` and persist until deleted ([Linux](../../../linux/overview.en.md)). In Kubernetes a Pod's logs live on the node with the container and disappear after its deletion, so for "after the fact" investigations logs are collected into a separate system.

## Try it yourself

1. Fix `DB_URL`, but deliberately skip `set env` and delete the Pod. Will the outcome change and why?
2. Run `kubectl logs deploy/orders` with two Pods. Which Pod is chosen and what does the command report?
3. How to get only Warning events?

<details>
<summary>Answers</summary>

1. No: the Deployment will recreate the Pod from the same template where `DB_URL` is absent, and the loop continues. The template must be fixed.
2. The command chooses one of the Pods and prints `Found 2 pods, using pod/<name>`; for the logs of all Pods the selector `-l app=orders` is used.
3. `kubectl get events --field-selector type=Warning`.

</details>

## Beginner mistakes

- ❌ Forgetting `-c` in a multi-container pod and not noticing `Defaulted container` → ✅ name the container or use `--all-containers`.
- ❌ Expecting `--previous` to always work → ✅ complement it with events and ordinary logs; keep important logs in external storage.
- ❌ Looking for the cause of a failure only in logs → ✅ start with `kubectl describe pod` and events.
- ❌ Relying on events as an archive → ✅ they are short-lived.
- ❌ Writing logs to files inside the container → ✅ to stdout/stderr.

## Summary

- Diagnosis goes in order: status (`get`), details and events (`describe`, `get events`), logs (`logs`).
- `kubectl logs` reads stdout and stderr; for several Pods there are `-l`, `--prefix`, `--since`, for several containers `-c` or `--all-containers`.
- Events explain the cluster's decisions, logs the application's decisions.
- A Pod's logs disappear with it: history needs centralised collection.
- `--previous` helps to see the previous attempt but does not always work; a plain `logs` is tried first.

**Next:** the cluster can now be observed, and the next question is how to protect it. [Module 17](../17-security/basics.en.md) introduces Pod security policies, NetworkPolicy and container restrictions.

## Related materials

- Next: [advanced theory](advanced.en.md) — log collection, Prometheus, Grafana
- Pod and lifecycle: [04 · Pod](../04-pods/overview.en.md)
- Probes and restarts: [11 · Probes and resources](../11-probes-and-resources/overview.en.md)
- `kubectl top`: [11 · Probes and resources](../11-probes-and-resources/basics.en.md#actual-consumption-kubectl-top)

## Sources

- [Logging Architecture](https://kubernetes.io/docs/concepts/cluster-administration/logging/)
- [kubectl logs](https://kubernetes.io/docs/reference/kubectl/generated/kubectl_logs/)
- [kubectl events](https://kubernetes.io/docs/reference/kubectl/generated/kubectl_events/)
- [Debug Running Pods](https://kubernetes.io/docs/tasks/debug/debug-application/debug-running-pod/)
