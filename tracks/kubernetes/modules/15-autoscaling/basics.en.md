---
title: "Autoscaling: basic theory"
lang: en
track: kubernetes
kind: module
doc: basics
slug: 15-autoscaling
part: 3
tags: [hpa, autoscaling, metrics-server, kubectl-top, requests]
versions: "Kubernetes 1.37.0 (kind v0.34), metrics-server v0.9.1, kubectl 1.36.1"
status: draft
updated: 2026-11-23
---

# Autoscaling: basic theory

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [05 · Deployment](../05-deployments/overview.en.md), [11 · Probes and resources](../11-probes-and-resources/overview.en.md) · **Time:** ~2 h

**Practicum:** all the commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md). Here commands are only mentioned.

All examples were run in kind (Kubernetes 1.37.0), namespace `learn-15`. The load is created by a pod that sends requests to the application in a loop.

## What this module is about

In [module 05](../05-deployments/basics.en.md) the replica count was set by hand, and in [module 11](../11-probes-and-resources/basics.en.md) every Pod got `requests`. The load on a service changes during the day, and keeping the maximum number of replicas all the time is expensive. This module shows how Kubernetes changes the replica count itself.

By the end of the module the reader can:

- explain the role of metrics-server and where the data for `kubectl top` and HPA comes from;
- create a HorizontalPodAutoscaler (HPA) on CPU load and compute the expected replica count with the formula;
- recognise why an HPA shows `<unknown>`;
- tell horizontal scaling from vertical scaling and from adding nodes.

## Why this is needed

Load changes: more requests by day, fewer at night. Keeping the maximum replicas all the time is expensive, keeping the minimum is risky. HPA watches the metrics and picks the replica count between `minReplicas` and `maxReplicas` itself.

## metrics-server and `kubectl top`

Pod CPU and memory are collected by **metrics-server**: it polls the kubelet on every node and serves the data through the Metrics API (`metrics.k8s.io`). It is not installed in kind ([module 11](../11-probes-and-resources/basics.en.md#actual-consumption-kubectl-top) shows `Metrics API not available`). Installation with the manifest from a release:

```text
$ kubectl apply -f https://github.com/kubernetes-sigs/metrics-server/releases/latest/download/components.yaml
```

The experiment used metrics-server v0.9.1; in kind the container argument `--kubelet-insecure-tls` was added so that it accepts the kubelet's self-signed certificate (you should not do this in production).

```text
$ kubectl -n kube-system rollout status deploy/metrics-server
deployment "metrics-server" successfully rolled out
$ kubectl get apiservice v1beta1.metrics.k8s.io
NAME                     SERVICE                      AVAILABLE   AGE
v1beta1.metrics.k8s.io   kube-system/metrics-server   True        59s
$ kubectl top nodes
NAME                  CPU(cores)   CPU(%)   MEMORY(bytes)   MEMORY(%)
learn-control-plane   127m         1%       713Mi           2%
$ kubectl -n learn-15 top pod --containers
POD                           NAME         CPU(cores)   MEMORY(bytes)
php-apache-5899f79df5-f9jkx   php-apache   1m           11Mi
```

Metrics do not appear at once: after the start it takes about a minute. The data itself is a `PodMetrics` object:

```text
$ kubectl get --raw /apis/metrics.k8s.io/v1beta1/namespaces/learn-15/pods
PodMetricsList d2-76fb4597fc-n22fg 15.903s {'cpu': '0', 'memory': '10560Ki'}
```

(`15.903s` is the measurement window.)

> ⚠️ Verify: the work of metrics-server in kind without `--kubelet-insecure-tls` was not tested.

## The application for the experiment

The Deployment `php-apache` with mandatory `requests` (without them HPA cannot compute a percentage):

```yaml
spec:
  template:
    spec:
      containers:
        - name: php-apache
          image: registry.k8s.io/hpa-example
          resources:
            limits: {cpu: 500m}
            requests: {cpu: 200m}
```

And a Service `php-apache` on port 80.

## The first HPA

```yaml
apiVersion: autoscaling/v2
kind: HorizontalPodAutoscaler
metadata: {name: php-apache, namespace: learn-15}
spec:
  scaleTargetRef: {apiVersion: apps/v1, kind: Deployment, name: php-apache}
  minReplicas: 1
  maxReplicas: 5
  metrics:
    - type: Resource
      resource:
        name: cpu
        target: {type: Utilization, averageUtilization: 50}
```

The quick form: `kubectl autoscale deploy d2 --min=1 --max=3 --cpu=60%` creates the same object (`averageUtilization: 60`).

Without load HPA shows:

```text
$ kubectl -n learn-15 get hpa php-apache
NAME         REFERENCE               TARGETS       MINPODS   MAXPODS   REPLICAS   AGE
php-apache   Deployment/php-apache   cpu: 0%/50%   1         5         1          40s
```

`TARGETS` is the current value against the target: CPU utilization is computed from `requests` (200m), so 100m is 50%.

## Load and scaling

Start the load:

```text
$ kubectl -n learn-15 run load --image=busybox:1.37 --restart=Never -- sh -c "while sleep 0.01; do wget -q -O- http://php-apache >/dev/null; done"
```

Observation every 15 seconds:

```text
t=15  cpu 28%/50%   replicas=1
t=45  cpu 250%/50%  replicas=1
t=60  cpu 250%/50%  replicas=5
t=75  cpu 76%/50%   replicas=5
t=90  cpu 57%/50%   replicas=5
t=105 cpu 67%/50%   replicas=5
```

When HPA saw 250% against a target of 50% it raised the replicas from 1 to 5 (the maximum) in one step. The formula: `desired = ceil(current replicas × current metric / target)`. For one pod this is `ceil(1 × 250 / 50) = 5`. Once the load was spread over five pods utilization dropped to 57–76%; it is still above 50%, but the replica count had already hit `maxReplicas`:

```text
$ kubectl -n learn-15 describe hpa php-apache
Metrics:                                               ( current / target )
  resource cpu on pods  (as a percentage of request):  71% (143m) / 50%
Min replicas:                                          1
Max replicas:                                          5
Deployment pods:       5 current / 5 desired
Conditions:
  ScalingLimited  True    TooManyReplicas  the desired replica count is more than the maximum replica count
Events:
  Normal   SuccessfulRescale   New size: 5; reason: cpu resource utilization (percentage of request) above target
```

At `71%` and 5 pods the formula would give `ceil(5 × 71 / 50) = 8`, but the ceiling is 5 (`TooManyReplicas`).

Remove the load (`kubectl delete pod load`):

```text
t=45 replicas=5
t=60 replicas=2
t=75 replicas=1
```

The replicas returned to 1 in about a minute (in this experiment the stabilization window was shortened to 30 seconds — more in [advanced theory](advanced.en.md#speed-behavior)). By default scaling down is noticeably slower.

## A scenario: an HPA without a metrics source

The most frequent problem of a first HPA is `<unknown>` in the `TARGETS` column. The manifest `hpa.yaml` creates a Deployment `web` (without `requests`) and an HPA at 50% CPU in a kind cluster where metrics-server is not installed:

```yaml
apiVersion: apps/v1
kind: Deployment
metadata: {name: web}
spec:
  replicas: 1
  selector: {matchLabels: {app: web}}
  template:
    metadata: {labels: {app: web}}
    spec:
      containers:
        - name: web
          image: nginx:1.29
          imagePullPolicy: IfNotPresent
---
apiVersion: autoscaling/v2
kind: HorizontalPodAutoscaler
metadata: {name: web}
spec:
  scaleTargetRef: {apiVersion: apps/v1, kind: Deployment, name: web}
  minReplicas: 1
  maxReplicas: 5
  metrics:
    - type: Resource
      resource:
        name: cpu
        target: {type: Utilization, averageUtilization: 50}
```

```text
$ kubectl -n learn-15 apply -f hpa.yaml
deployment.apps/web created
horizontalpodautoscaler.autoscaling/web created
$ kubectl -n learn-15 get hpa             # after 40 s
NAME   REFERENCE        TARGETS              MINPODS   MAXPODS   REPLICAS   AGE
web    Deployment/web   cpu: <unknown>/50%   1         5         1          40s
$ kubectl -n learn-15 describe hpa web
Conditions:
  Type           Status  Reason                   Message
  ----           ------  ------                   -------
  AbleToScale    True    SucceededGetScale        the HPA controller was able to get the target's current scale
  ScalingActive  False   FailedGetResourceMetric  the HPA was unable to compute the replica count: failed to get cpu utilization: unable to get metrics for resource cpu: unable to fetch metrics from resource metrics API: the server could not find the requested resource (get pods.metrics.k8s.io)
Events:
  Warning  FailedGetResourceMetric  10s (x2 over 25s)  horizontal-pod-autoscaler  failed to get cpu utilization: ...
```

### Walkthrough

- The HPA object was accepted without errors and shows `cpu: <unknown>/50%`: the API server checks only the shape, as with an [Ingress without a controller](../09-ingress-and-gateway-api/basics.en.md). The value `<unknown>` means the HPA could not get the current load.
- The condition `AbleToScale=True`: the HPA found the scale target (the Deployment `web`). The condition `ScalingActive=False` with the reason `FailedGetResourceMetric`: there are no metrics. The message names the source: `pods.metrics.k8s.io` is the Metrics API provided by metrics-server, and the cluster has none.
- The replica count stays 1. When metrics are unavailable the HPA changes nothing, so a failure of the metrics source does not lead to scaling to zero or to the maximum.
- The second cause of `<unknown>` concerns the Deployment itself: if a container has no `requests.cpu`, there is nothing to compute percentages from. Here both causes are present, and both must be fixed: install metrics-server and add `requests` ([module 11](../11-probes-and-resources/basics.en.md)).
- Diagnosis goes top to bottom: `kubectl top pods` (are there metrics), `kubectl get apiservice v1beta1.metrics.k8s.io` (is the Metrics API available), `describe hpa` (which condition is violated).

## Which scaling to choose

Horizontal scaling (HPA) adds replicas and fits stateless applications that share load between copies. Vertical scaling (VPA) tunes `requests` and `limits` of a single Pod and fits applications that cannot run in several copies, but it usually requires restarting the Pod to apply new values. A cluster autoscaler (Cluster Autoscaler, Karpenter) adds nodes when Pods stay `Pending` for lack of resources: without it HPA runs into node capacity. Scaling by a message queue or an external metric is provided by KEDA. These mechanisms complement each other: a typical chain is HPA adding replicas and, when there is no room, the cluster autoscaler adding a node.

## How an HPA makes decisions

An HPA is a controller that by default polls metrics every 15 seconds, compares them with the target and computes the desired replica count with the formula from the previous section. If the deviation from the target is small (about 10% by default), the replica count does not change: this way the HPA does not jerk the Deployment because of noise. When load grows it reacts quickly, when it drops it is careful: the maximum of the recommendations over the stabilization window is taken, so that a short dip in load does not reduce replicas that will be needed again a minute later.

A practical conclusion for choosing the target: the `averageUtilization` value is counted from `requests`, not from `limits` and not from the node's capacity. If `requests.cpu` is understated, the percentages will be huge and the HPA will hold the maximum of replicas; if overstated, it will not fire in time. So `requests` are chosen from measurements of real load (`kubectl top`), and the target is set with a margin, usually around 50–70%, so that replicas manage to start before saturation. New replicas are not ready instantly: the image, the start and the readiness probe ([module 11](../11-probes-and-resources/basics.en.md)) take time during which the other Pods carry extra load.

## When to use what

| Situation | Solution | Why |
|---|---|---|
| a web service with smoothly changing load | HPA on CPU | replicas adjust themselves |
| a queue consumer | HPA on an external metric or KEDA | CPU reflects queue length poorly |
| an application in a single instance | VPA or manual tuning of `requests` | replicas cannot be added |
| Pods `Pending` for lack of room | node autoscaling | HPA does not create nodes |
| load is known in advance | a manual replica count or CronJob scaling | simpler and more predictable |
| a one-shot task | Job ([module 12](../12-workloads/basics.en.md)) | autoscaling is not needed |

Comparison: in clouds the analogues are virtual-machine autoscaling groups (AWS Auto Scaling Group, Azure VM Scale Sets). They add machines by metrics and work more slowly because they start a whole OS, while an HPA starts containers within seconds if the nodes have room.

## Try it yourself

1. Apply `hpa.yaml` in a cluster without metrics-server. What will `TARGETS` show and what will `ScalingActive` be?
2. An HPA at 50% CPU sees 150% on two replicas. How many replicas will it request?
3. What happens to the replica count if metrics-server stops responding?

<details>
<summary>Answers</summary>

1. `cpu: <unknown>/50%`, `ScalingActive=False` with the reason `FailedGetResourceMetric`.
2. `ceil(2 × 150 / 50) = 6`, but not more than `maxReplicas`: with `maxReplicas: 5` it is 5.
3. It stays as is: without metrics the HPA makes no decisions (see the scenario walkthrough).

</details>

## Beginner mistakes

- ❌ An HPA on a Deployment without `requests`:

```text
$ kubectl -n learn-15 get hpa nor
NAME   REFERENCE        TARGETS              MINPODS   MAXPODS   REPLICAS
nor    Deployment/nor   cpu: <unknown>/50%   1         3         1
  ScalingActive  False   FailedGetResourceMetric  … missing request for cpu in container nginx of Pod nor-b475dd579-hwg4c
```

  ✅ Always set `requests` on the containers you scale by.
- ❌ An HPA without metrics-server → ✅ install it first and check `kubectl top`.
- ❌ Expecting an instant reaction: in the first minutes the events `FailedGetResourceMetric … no metrics returned` are normal until metrics-server has gathered data.
- ❌ Setting `minReplicas: 0` → ✅ it is rejected (see [advanced theory](advanced.en.md#errors-and-limitations)).

## Summary

- HPA changes the replica count by a metric: `desired = ceil(current count × current value / target)`, within `minReplicas` and `maxReplicas`.
- CPU and memory metrics are provided by metrics-server; without it and without `requests` an HPA shows `<unknown>` and changes nothing.
- A load decrease reduces replicas more slowly than a rise increases them: a stabilization window applies.
- HPA adds replicas but not nodes: for lack of room a cluster autoscaler is needed.
- The reason for an HPA's inaction is read in `describe hpa`, in the conditions and events.

**Next:** the cluster scales and must be observed. [Module 16](../16-observability/basics.en.md) shows metrics, logs and events.

## Related materials

- Next: [advanced theory](advanced.en.md) — `behavior`, several metrics, custom metrics, VPA and Cluster Autoscaler
- Previous module: [14 · Kustomize](../14-kustomize/overview.en.md)
- Requests and limits: [11 · Probes and resources](../11-probes-and-resources/overview.en.md)
- Deployment and manual scaling: [05 · Deployment](../05-deployments/basics.en.md#scaling)

## Sources

- [Horizontal Pod Autoscaling](https://kubernetes.io/docs/tasks/run-application/horizontal-pod-autoscale/)
- [HorizontalPodAutoscaler Walkthrough](https://kubernetes.io/docs/tasks/run-application/horizontal-pod-autoscale-walkthrough/)
- [Resource metrics pipeline](https://kubernetes.io/docs/tasks/debug/debug-cluster/resource-metrics-pipeline/)
- [metrics-server](https://github.com/kubernetes-sigs/metrics-server#readme)
- [kubectl autoscale](https://kubernetes.io/docs/reference/kubectl/generated/kubectl_autoscale/)
