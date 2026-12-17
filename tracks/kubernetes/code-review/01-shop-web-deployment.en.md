---
title: "01 · A Deployment and a Service for a web application"
lang: en
track: kubernetes
kind: code-review
doc: task
slug: 01-shop-web-deployment
part: 1
tags: [code-review]
versions: "Kubernetes 1.34 manifests (kubeconform, PyYAML); nothing is applied to a cluster"
status: draft
updated: 2026-12-16
---


# 01 · A Deployment and a Service for a web application 🟢

🌐 [Русский](01-shop-web-deployment.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

The manifest of the `shop-web` web application: the container listens on port `8080` and must be reachable inside the cluster on port `80` through a Service. The application version is `1.8.2`.

Requirements:

- The Service sends traffic to the application pods.
- The image is pinned to a version, not `latest`.
- The container has resource requests and limits: the scheduler knows what is needed and a memory leak does not eat the node.
- A pod receives traffic only when it is ready and is restarted if it hangs.
- The process does not run as root, has no extra privileges and a read-only root filesystem.

## Code

`manifest.yaml`:

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: shop-web
spec:
  replicas: 2
  selector:
    matchLabels:
      app: shop-web
  template:
    metadata:
      labels:
        app: shop-web
    spec:
      containers:
        - name: web
          image: ghcr.io/example/shop-web:latest
          ports:
            - containerPort: 8080
---
apiVersion: v1
kind: Service
metadata:
  name: shop-web
spec:
  selector:
    app: shop
  ports:
    - port: 80
      targetPort: 8080
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**5 problems:** 1 blocker and 4 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 16 · important · no `resources`**

Without `requests` the scheduler assumes the container needs "nothing" and packs nodes full; without a memory limit one pod's leak starves the node and evicts neighbours. The QoS class becomes `BestEffort`: such pods are evicted first. It needs `requests` (cpu and memory) and a memory limit; a CPU limit is debatable because it causes throttling.

**PR comment:** "Set `requests` and a memory limit"

</details>

<details><summary>Problem 2</summary>

**Line 17 · important · an image with the `latest` tag**

With `latest` Kubernetes defaults to `imagePullPolicy: Always` and every new pod may get a different version: the release is not repeatable, a rollback is impossible and some pods may run an old version. The requirement is version `1.8.2`; for strict immutability add a digest too.

**PR comment:** "Use the image version `1.8.2`"

</details>

<details><summary>Problem 3</summary>

**Line 18 · important · no `securityContext`**

By default a container may run as root, escalate privileges and write to the root filesystem. The requirement is the opposite. It needs `runAsNonRoot: true`, `allowPrivilegeEscalation: false`, `readOnlyRootFilesystem: true` and `capabilities.drop: ["ALL"]`. If the application needs to write temporary files, mount an `emptyDir`.

**PR comment:** "Add a `securityContext`"

</details>

<details><summary>Problem 4</summary>

**Line 19 · important · no readiness and liveness probes**

Without a `readinessProbe` a pod joins the Service right after the container starts, while the application is still warming up, and the first requests fail; during an update old pods leave before the new ones are ready. Without a `livenessProbe` a hung application is not restarted. The probes should differ: readiness may depend on external systems while liveness depends only on the process itself.

**PR comment:** "Add a `readinessProbe` and a `livenessProbe`"

</details>

<details><summary>Problem 5</summary>

**Line 27 · blocker · the Service selector does not match the pod labels**

A Service picks pods by labels: `app: shop`, while the pods have `app: shop-web`. There is no match, the Service has no endpoints and requests to `shop-web:80` fail with connection refused, even though `kubectl get pods` shows healthy pods and the manifest passes validation. After applying, check `kubectl get endpointslices`: an empty list is the sign of this mistake.

**PR comment:** "Blocker: the Service selector must match the pod labels"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 30.** `port: 80` and `targetPort: 8080` are not a typo: the Service listens on `80` and forwards to the pod on `8080`, where the container listens. That is intended by the requirements.

</details>

<details><summary>Comments that do not count</summary>

For two replicas a `PodDisruptionBudget` and `topologySpreadConstraints` are worth adding; that is outside this PR.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/shop-web-deployment/manifest.yaml](code/fixed/shop-web-deployment/manifest.yaml), [code/tests/shop-web-deployment.bats](code/tests/shop-web-deployment.bats).

```bash
cd tracks/kubernetes/code-review/code
bats tests/shop-web-deployment.bats
```

</details>

<details><summary>Related materials</summary>

- [Deployment and ReplicaSet](../modules/05-deployments/overview.en.md)
- [Service and networking](../modules/06-services/overview.en.md)
- [Probes and resources](../modules/11-probes-and-resources/overview.en.md)
- [Pod and network security](../modules/17-security/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Kubernetes: Service](https://kubernetes.io/docs/concepts/services-networking/service/)
- [Kubernetes: Resource management for pods and containers](https://kubernetes.io/docs/concepts/configuration/manage-resources-containers/)
- [Kubernetes: Probes](https://kubernetes.io/docs/tasks/configure-pod-container/configure-liveness-readiness-startup-probes/)
- [Kubernetes: Security context](https://kubernetes.io/docs/tasks/configure-pod-container/security-context/)
- [Kubernetes: Images (imagePullPolicy)](https://kubernetes.io/docs/concepts/containers/images/)

</details>
