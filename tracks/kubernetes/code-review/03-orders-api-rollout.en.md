---
title: "03 · Rolling out orders-api: HPA, PDB and probes"
lang: en
track: kubernetes
kind: code-review
doc: task
slug: 03-orders-api-rollout
part: 3
tags: [code-review]
versions: "Kubernetes 1.34 manifests (kubeconform, PyYAML); nothing is applied to a cluster"
status: draft
updated: 2026-12-16
---


# 03 · Rolling out orders-api: HPA, PDB and probes 🔴

🌐 [Русский](03-orders-api-rollout.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

The production manifest of the `orders-api` service: a Deployment, a HorizontalPodAutoscaler and a PodDisruptionBudget. The service needs at least 3 pods and up to 10 under load.

Requirements:

- The autoscaler scales the service by CPU load (the target is 70% of the request).
- Every `kubectl apply` must not reset the number of replicas chosen by the autoscaler.
- An update does not reduce availability: no pod is removed until a new one is ready.
- An administrator can free a node (`kubectl drain`): at least two pods remain.
- If the database is unavailable, the pods leave the Service but are **not restarted** (a restart does not cure the database).

## Code

`manifest.yaml`:

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: orders-api
spec:
  replicas: 3
  strategy:
    type: RollingUpdate
    rollingUpdate:
      maxUnavailable: 100%
      maxSurge: 0
  selector:
    matchLabels:
      app: orders-api
  template:
    metadata:
      labels:
        app: orders-api
    spec:
      containers:
        - name: api
          image: registry.example.com/orders-api:2.4.0
          ports:
            - containerPort: 8080
          readinessProbe:
            httpGet:
              path: /ready
              port: 8080
          livenessProbe:
            httpGet:
              path: /ready
              port: 8080
            periodSeconds: 5
            failureThreshold: 1
---
apiVersion: autoscaling/v2
kind: HorizontalPodAutoscaler
metadata:
  name: orders-api
spec:
  scaleTargetRef:
    apiVersion: apps/v1
    kind: Deployment
    name: orders-api
  minReplicas: 3
  maxReplicas: 10
  metrics:
    - type: Resource
      resource:
        name: cpu
        target:
          type: Utilization
          averageUtilization: 70
---
apiVersion: policy/v1
kind: PodDisruptionBudget
metadata:
  name: orders-api
spec:
  minAvailable: 3
  selector:
    matchLabels:
      app: orders-api
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**5 problems:** 1 blocker and 4 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 6 · important · `replicas` in a Deployment managed by an HPA**

Every `kubectl apply` returns the replica count to `3`, even if the autoscaler raised it to `9` under load: the service loses two thirds of its capacity in the middle of a peak. When an HPA owns the replica count, the `spec.replicas` field is removed from the manifest; then `apply` leaves it alone.

**PR comment:** "Remove `replicas` from the manifest"

</details>

<details><summary>Problem 2</summary>

**Line 10 · important · the update removes every pod at once**

With `maxUnavailable: 100%` and `maxSurge: 0` the Deployment stops all old pods before the new ones start: the service is down during every release. The requirement is to remove nothing until a new pod is ready: `maxUnavailable: 0` and `maxSurge: 1`.

**PR comment:** "Use `maxUnavailable: 0` and `maxSurge: 1`"

</details>

<details><summary>Problem 3</summary>

**Line 33 · important · the liveness probe depends on the database and fires on the first miss**

The liveness probe calls `/ready`, which checks the database. When the database is down, all pods stop answering at once and are all restarted, while the restart does not revive the database, and after it returns the service warms up for a long time. Liveness should call a light endpoint that does not depend on external systems (`/healthz`), and `failureThreshold: 1` with a 5-second period kills a pod on any one-second delay: set the threshold to at least 3.

**PR comment:** "Liveness: `/healthz` and `failureThreshold: 3`"

</details>

<details><summary>Problem 4</summary>

**Line 52 · blocker · an HPA on CPU utilization, but the pods have no CPU request**

Utilization is usage divided by `requests.cpu`. Without a request the HPA cannot compute a percentage: the status shows `<unknown>`, the event `failed to get cpu utilization: missing request for cpu` appears and scaling does not work at all, although the manifest is valid. The container needs `resources.requests.cpu` (and memory for the scheduler).

**PR comment:** "Blocker: add `requests.cpu`, otherwise the HPA does not work"

</details>

<details><summary>Problem 5</summary>

**Line 60 · important · `minAvailable` equals the number of replicas**

With three replicas and `minAvailable: 3` no pod can be evicted: `kubectl drain` hangs forever, node upgrades and the cluster autoscaler are blocked. The requirement is that at least two pods remain after freeing a node: `minAvailable: 2` (or `maxUnavailable: 1`).

**PR comment:** "Set `minAvailable: 2`"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 45.** `minReplicas: 3` equals the replica count in the Deployment, but it is not a mistake: the autoscaler's minimum is set here and this is exactly the value in the requirements. The mistake is only the `replicas` field of the Deployment.

</details>

<details><summary>Comments that do not count</summary>

For three replicas `topologySpreadConstraints` are worth adding so the pods do not end up on one node, while `terminationGracePeriodSeconds` and a `preStop` hook would help close connections gracefully.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/orders-api-rollout/manifest.yaml](code/fixed/orders-api-rollout/manifest.yaml), [code/tests/orders-api-rollout.bats](code/tests/orders-api-rollout.bats).

```bash
cd tracks/kubernetes/code-review/code
bats tests/orders-api-rollout.bats
```

</details>

<details><summary>Related materials</summary>

- [Deployment and ReplicaSet](../modules/05-deployments/overview.en.md)
- [Probes and resources](../modules/11-probes-and-resources/overview.en.md)
- [Autoscaling](../modules/15-autoscaling/overview.en.md)
- [Pod scheduling](../modules/18-scheduling/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Kubernetes: Horizontal Pod Autoscaling](https://kubernetes.io/docs/tasks/run-application/horizontal-pod-autoscale/)
- [Kubernetes: Specifying a Disruption Budget](https://kubernetes.io/docs/tasks/run-application/configure-pdb/)
- [Kubernetes: Deployment (rolling update)](https://kubernetes.io/docs/concepts/workloads/controllers/deployment/#rolling-update-deployment)
- [Kubernetes: Probes](https://kubernetes.io/docs/tasks/configure-pod-container/configure-liveness-readiness-startup-probes/)

</details>
