---
title: "Probes and resources: basics"
lang: en
track: kubernetes
kind: module
doc: basics
slug: 11-probes-and-resources
part: 2
tags: [probes, liveness-probe, readiness-probe, resources, requests, limits, qos]
versions: "Kubernetes 1.37.0 (kind v0.34, cgroup v2), kubectl 1.36.1"
status: draft
updated: 2026-11-23
---

# Probes and resources: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [04 · Pod](../04-pods/overview.en.md) · **Time:** ~3 h

**Practicum:** all the commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md). Here commands are only mentioned.

All examples were run in kind (Kubernetes 1.37.0), namespace `learn-11`.

## What this module is about

A Pod from [module 04](../04-pods/basics.en.md) is considered healthy while its process is alive and takes as much node resources as it wants. That is not enough: an application may hang, not warm up in time or eat all of a node's memory. The module introduces health checks (probes) and resource requests and limits.

By the end of the module the reader can:

- choose between a liveness, a readiness and a startup probe and explain the kubelet's reaction to each;
- configure `requests` and `limits` and predict the QoS class;
- recognise `Pending`, restarts and `OOMKilled` by status and find the cause;
- avoid a typical mistake: a liveness probe that kills a slowly starting application.

## Why it matters

A container can be "running" but not working: the application hung, has not warmed up yet, or lost its connection to a database. Without hints Kubernetes sees only that the process is alive. Probes let the kubelet check the application itself. The second question is resources: without a claim the scheduler does not know how much room a pod needs, and without a ceiling one pod can eat the whole node.

## Probes

### Three kinds

| Probe | Question | Reaction on failure |
|---|---|---|
| `livenessProbe` | is the application alive? | the kubelet **restarts** the container |
| `readinessProbe` | is the application ready to accept traffic? | the pod is removed from the Service endpoints, **without a restart** |
| `startupProbe` | has the application finished starting? | until it passes, liveness and readiness are not run; on failure — a restart |

### Mechanisms

| Mechanism | How it checks | Success |
|---|---|---|
| `httpGet` | an HTTP GET to the pod address | code 200–399 |
| `tcpSocket` | an attempt to open a TCP connection | the port accepts a connection |
| `exec` | a command in the container | exit code 0 |
| `grpc` | a gRPC health request | status `SERVING` |

> ⚠️ Verify: the code range 200–399 for `httpGet` and the status `SERVING` for `grpc` are given from documentation; by running, the failure of `httpGet` (code 404), `tcpSocket`, `exec` and the failure of `grpc` on a closed port were verified (more in [advanced](advanced.en.md#how-to-design-probes)).

### Parameters and defaults

The values Kubernetes filled in itself (from `kubectl describe pod`):

```text
Liveness:   tcp-socket :80 delay=0s timeout=1s period=10s #success=1 #failure=3
Readiness:  http-get http://:80/ delay=0s timeout=1s period=10s #success=1 #failure=3
```

| Field | Meaning | Default |
|---|---|---|
| `initialDelaySeconds` | the delay before the first check | 0 |
| `periodSeconds` | the interval between checks | 10 |
| `timeoutSeconds` | how long to wait for a response | 1 |
| `successThreshold` | consecutive successes for "success" | 1 |
| `failureThreshold` | consecutive failures for "failure" | 3 |

## Liveness: restarting a hung one

A pod whose liveness probe goes to the non-existent path `/healthz` (nginx answers `404`):

```yaml
apiVersion: v1
kind: Pod
metadata: {name: live-http}
spec:
  containers:
    - name: c
      image: nginx:1.29
      livenessProbe:
        httpGet: {path: /healthz, port: 80}
        periodSeconds: 3
        failureThreshold: 2
```

```text
$ kubectl -n learn-11 get pod live-http
NAME        READY   STATUS    RESTARTS     AGE
live-http   1/1     Running   2 (1s ago)   25s
$ kubectl -n learn-11 describe pod live-http
    Last State:     Terminated
      Reason:       Completed
      Exit Code:    0
    Restart Count:  2
    Liveness:       http-get http://:80/healthz delay=0s timeout=1s period=3s #success=1 #failure=2
  Warning  Unhealthy  1s (x4 over 10s)  kubelet  Liveness probe failed: HTTP probe failed with statuscode: 404
  Normal   Killing    1s (x2 over 7s)   kubelet  Container c failed liveness probe, will be restarted
```

After two failures in a row (`#failure=2`) the kubelet killed the container (`Killing … will be restarted`), the `RESTARTS` counter grew. The container ended with code `0` and the reason `Completed`: nginx handled `SIGTERM` gracefully ([module 04](../04-pods/advanced.en.md#pod-termination)). This is not an application crash but a kubelet decision.

## Readiness: ready to accept traffic

An `exec` probe reads the file `/tmp/ready`; while the file exists, the pod is ready:

```yaml
spec:
  containers:
    - name: c
      image: nginx:1.29
      command: ["sh", "-c", "touch /tmp/ready; exec nginx -g 'daemon off;'"]
      readinessProbe:
        exec: {command: ["cat", "/tmp/ready"]}
        periodSeconds: 2
```

```text
$ kubectl -n learn-11 get pod ready-flip
ready-flip: 1/1
$ kubectl -n learn-11 exec ready-flip -- rm /tmp/ready
$ kubectl -n learn-11 get pod ready-flip          # after ~6 s
after rm: 0/1 Running
$ kubectl -n learn-11 get pod ready-flip -o jsonpath='{range .status.conditions[*]}{.type}={.status} {end}'
PodReadyToStartContainers=True Initialized=True Ready=False ContainersReady=False PodScheduled=True
$ kubectl -n learn-11 exec ready-flip -- touch /tmp/ready
after touch: 1/1 Running
```

The pod stays `Running` but `Ready=False`: the kubelet did not restart the container, and the Service stopped sending traffic to it (the address disappears from the EndpointSlice, [module 06](../06-services/advanced.en.md#pod-readiness-and-endpoints)). When the probe passes again, the pod returns to the Service by itself.

Readiness also works during a rollout: a [Deployment](../05-deployments/advanced.en.md#a-stuck-rollout) considers a new pod ready to replace an old one only after a successful readiness.

## Resources: requests and limits

```yaml
resources:
  requests: {cpu: 100m, memory: 64Mi}
  limits: {cpu: 200m, memory: 128Mi}
```

- **`requests`** — how many resources are guaranteed to be needed: the scheduler looks for a node with at least that free.
- **`limits`** — the ceiling: a container cannot exceed it.
- **Units:** CPU — cores (`1`) or millicores (`100m` = 0.1 core); memory — bytes with the suffixes `Mi`, `Gi` (`64Mi`).

### Scheduling goes by requests

A pod asking for more than the node has is not scheduled:

```text
$ kubectl -n learn-11 get pod huge
0/1 Pending
$ kubectl -n learn-11 describe pod huge
  Warning  FailedScheduling  default-scheduler  0/1 nodes are available: 1 Insufficient cpu. preemption: 0/1 nodes are available: 1 Preemption is not helpful for scheduling.
```

This is a pod with `requests.cpu: "100"` on a node of 12 cores. The event `Insufficient cpu` is the most frequent cause of `Pending` ([module 04](../04-pods/basics.en.md#phases-and-statuses)). How many resources are already taken by claims is visible in `kubectl describe node`:

```text
Allocated resources:
  Resource           Requests     Limits
  cpu                1200m (10%)  100m (0%)
  memory             450Mi (1%)   532Mi (1%)
```

These are the sums of the claims and ceilings of all pods on the node, not actual consumption.

### A limit cannot be below the request

```text
The Pod "badlimits" is invalid: spec.containers[0].resources.requests: Invalid value: "500m": must be less than or equal to cpu limit of 100m
```

## QoS classes

The class is computed from the set requests and limits:

| Class | Condition | Example |
|---|---|---|
| `Guaranteed` | every container has both CPU and memory with requests = limits | `requests` = `limits` = `100m`/`64Mi` |
| `Burstable` | something is set but not as for `Guaranteed` | a limit only on memory, or only requests |
| `BestEffort` | nothing is set | a pod without resources |

```text
$ for p in guaranteed burstable besteffort onlyreq; do printf "%s -> " $p; kubectl -n learn-11 get pod $p -o jsonpath='{.status.qosClass}{"\n"}'; done
guaranteed -> Guaranteed       # requests = limits for CPU and memory
burstable -> Burstable         # requests 50m/32Mi, a limit only on memory 128Mi
besteffort -> BestEffort       # without resources
onlyreq -> Burstable           # only requests
```

QoS matters when a node runs short of resources: `BestEffort` is evicted first, then `Burstable`, `Guaranteed` last (more in the [expert theory](expert.en.md#qos-and-oom_score_adj)).

## Actual consumption: kubectl top

`kubectl top` shows real consumption, but it needs metrics-server. Our kind does not have it:

```text
$ kubectl top pods -n learn-11
error: Metrics API not available
```

Installing metrics-server and monitoring are in modules 15 and 16.

## A scenario: a slow start and a memory leak

An application initialises for 20 seconds (in the example it is `sleep 20` and creating the file `/tmp/up`). The manifest `slow.yaml` starts it twice: the Pod `slow-plain` with a liveness probe only and the Pod `slow-startup` with an additional startup probe that allows up to 15 × 3 = 45 seconds for startup:

```yaml
apiVersion: v1
kind: Pod
metadata: {name: slow-plain}
spec:
  containers:
    - name: app
      image: busybox:1.37
      imagePullPolicy: IfNotPresent
      # the app needs 20 s to start, then serves /tmp/up
      command: ["sh", "-c", "sleep 20; touch /tmp/up; sleep 3600"]
      livenessProbe:
        exec: {command: ["cat", "/tmp/up"]}
        periodSeconds: 3
        failureThreshold: 2
---
apiVersion: v1
kind: Pod
metadata: {name: slow-startup}
spec:
  containers:
    - name: app
      image: busybox:1.37
      imagePullPolicy: IfNotPresent
      command: ["sh", "-c", "sleep 20; touch /tmp/up; sleep 3600"]
      startupProbe:
        exec: {command: ["cat", "/tmp/up"]}
        periodSeconds: 3
        failureThreshold: 15
      livenessProbe:
        exec: {command: ["cat", "/tmp/up"]}
        periodSeconds: 3
        failureThreshold: 2
```

The second experiment is a memory leak: `oom.yaml` runs `tail /dev/zero`, which accumulates an endless line in memory, with a limit of 32 MiB:

```yaml
apiVersion: v1
kind: Pod
metadata: {name: leaky}
spec:
  restartPolicy: Never
  containers:
    - name: app
      image: alpine:3.22
      imagePullPolicy: IfNotPresent
      # tail buffers a line without newline in memory until the limit is hit
      command: ["tail", "/dev/zero"]
      resources:
        limits: {memory: 32Mi}
```

```text
$ kubectl -n learn-s11 apply -f slow.yaml -f oom.yaml
$ kubectl -n learn-s11 get pods              # after ~40 s
NAME           READY   STATUS      RESTARTS     AGE
slow-plain     1/1     Running     1 (4s ago)   41s
slow-startup   1/1     Running     0            41s
$ kubectl -n learn-s11 describe pod slow-plain | grep -E "Liveness probe|Killing"
  Normal   Killing    34s    kubelet  Container app failed liveness probe, will be restarted
  Warning  Unhealthy  1s (x3 over 37s)  kubelet  Liveness probe failed: cat: can't open '/tmp/up': No such file or directory
$ kubectl -n learn-s11 get pod leaky
NAME    READY   STATUS      RESTARTS   AGE
leaky   0/1     OOMKilled   0          12s
$ kubectl -n learn-s11 get pod leaky -o jsonpath='{.status.containerStatuses[0].state.terminated.reason} {.status.containerStatuses[0].state.terminated.exitCode}'
OOMKilled 137
$ kubectl -n learn-s11 get pods              # after ~80 s
NAME           READY   STATUS      RESTARTS     AGE
slow-plain     1/1     Running     2 (6s ago)   79s
slow-startup   1/1     Running     0            79s
$ kubectl -n learn-s11 exec slow-startup -- ls /tmp
up
```

### Walkthrough

- `slow-plain` restarts: the liveness probe starts immediately (`delay=0s`), the file `/tmp/up` does not exist yet, and after two failures in a row (`failureThreshold: 2`, period 3 seconds) the kubelet kills the container (`Killing … will be restarted`). The new container sleeps 20 seconds again, so the loop never ends: the `RESTARTS` counter grows (1, then 2) and the application never manages to start.
- `slow-startup` does not restart: until the startup probe passes, liveness is not run. The file appeared at the 20th second, the startup probe passed, and only then did liveness begin to work. `ls /tmp` shows `up`: the application reached readiness.
- That is why for applications with a long start a startup probe is used instead of a large liveness `initialDelaySeconds`: it gives a time reserve for starting and does not weaken fast hang detection after the start.
- `leaky` ended with the status `OOMKilled` and code 137 (128 + signal 9): the process exceeded the 32 MiB memory limit and the kernel killed it. This is not a kubelet decision, as with liveness, but the cgroup limit firing.
- Because of `restartPolicy: Never` there is no restart (`RESTARTS 0`). For a Pod in a Deployment (`Always`) such a leak would look like `OOMKilled` with a growing restart count and `CrashLoopBackOff`.

## When to use what

| Situation | What to configure | Why |
|---|---|---|
| an application may hang but recovers by restart | liveness | the kubelet restarts the container |
| an application temporarily cannot accept requests (warm-up, lost database) | readiness | the Pod leaves the Service without a restart |
| a long start (JVM, migrations, a big cache) | startup + liveness | liveness does not interfere with starting |
| a Pod must be placed for sure | `requests` | the scheduler reserves resources |
| the node must be protected from leaks | memory `limits` | exceeding gives `OOMKilled` instead of a node failure |
| a critical Pod that must not be evicted | requests equal limits (Guaranteed) | the highest priority under memory pressure |

Comparison: in Docker the analogues are `HEALTHCHECK` and the flags `--memory`, `--cpus` ([Docker](../../../docker/overview.en.md)). The difference is in the reaction: Docker only marks a container `unhealthy`, while Kubernetes itself restarts it (liveness) or removes it from balancing (readiness).

## Try it yourself

1. Reduce `failureThreshold` of the `slow-startup` startup probe to 3. What will happen and why?
2. Raise the `leaky` memory limit to 256Mi. Will the outcome with `tail /dev/zero` change?
3. What will `qosClass` be for a Pod with only memory and CPU `limits` and no `requests`?

<details>
<summary>Answers</summary>

1. The startup probe then gives 3 × 3 = 9 seconds while the start takes 20: after three failures the kubelet kills the container, as in `slow-plain`.
2. No: `tail` accumulates memory without bound, so the process still hits the limit (later) and is killed with `OOMKilled`.
3. `Guaranteed`: if only `limits` are set, Kubernetes takes `requests` equal to them and the Pod gets the highest class (see the "QoS classes" section).

</details>

## Beginner mistakes

- ❌ Not setting readiness and considering a pod ready at once → ✅ without readiness a container is `Ready` right after start, even if the application does not yet listen on the port.
- ❌ Making liveness the same as readiness with a short timeout → ✅ liveness must be softer: an extra restart is worse than an extra delay.
- ❌ Not setting requests → ✅ without a claim the scheduler does not know how much is needed, and the pod gets the `BestEffort` class.
- ❌ Confusing requests with actual consumption → ✅ the scheduler and `describe node` count claims, not load.
- ❌ Setting `limits` below `requests` → ✅ such a pod is rejected.

## Summary

- Liveness restarts a hung container, readiness takes a Pod off traffic without a restart, startup protects a slow start.
- An over-strict liveness probe is harmful: it kills an application that simply has not had time to start.
- `requests` are needed by the scheduler for placement, `limits` cap consumption; exceeding the memory limit gives `OOMKilled` (code 137).
- The QoS class (Guaranteed, Burstable, BestEffort) determines who is evicted first when the node runs short of memory.
- `Pending` with `Insufficient cpu` means the request fits no node.

**Next:** so far all Pods were created through a Deployment, but not every workload is "N identical replicas". [Module 12](../12-workloads/basics.en.md) shows StatefulSet, DaemonSet, Job and CronJob.

## Related materials

- Next: [advanced](advanced.en.md) — the startup probe, cgroups, throttling
- Next module: module 12 · Other workloads (in the roadmap of the [track](../../overview.en.md))
- Previous modules: [06 · Service and networking](../06-services/overview.en.md), [04 · Pod](../04-pods/overview.en.md)
- Quotas and LimitRange: [10 · Namespaces and RBAC](../10-namespaces-and-rbac/advanced.en.md#resourcequota-namespace-limits)
- Foundation: the [Linux track](../../../linux/overview.en.md)

## Sources

- [Configure Liveness, Readiness and Startup Probes](https://kubernetes.io/docs/tasks/configure-pod-container/configure-liveness-readiness-startup-probes/)
- [Liveness, Readiness, and Startup Probes](https://kubernetes.io/docs/concepts/configuration/liveness-readiness-startup-probes/)
- [Resource Management for Pods and Containers](https://kubernetes.io/docs/concepts/configuration/manage-resources-containers/)
- [Pod Quality of Service Classes](https://kubernetes.io/docs/concepts/workloads/pods/pod-qos/)
- [Assign CPU Resources to Containers and Pods](https://kubernetes.io/docs/tasks/configure-pod-container/assign-cpu-resource/)
