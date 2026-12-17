---
title: "05 · A cache cluster: a StatefulSet and storage"
lang: en
track: kubernetes
kind: code-review
doc: task
slug: 05-cache-store-statefulset
part: 2
tags: [code-review]
versions: "Kubernetes 1.34 manifests (kubeconform, PyYAML); nothing is applied to a cluster"
status: draft
updated: 2026-12-16
---


# 05 · A cache cluster: a StatefulSet and storage 🟡

🌐 [Русский](05-cache-store-statefulset.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A cache `cache-store` that persists to disk: three pods, each with its own volume, and the data survives pod re-creation.

Requirements:

- Three replicas, each with its own `5Gi` volume with `ReadWriteOnce` access, mounted at `/data`.
- The pods are told apart by stable DNS names like `cache-store-0.cache-store`: this needs a headless Service with the same name.
- When the image is updated, pods are replaced one by one, starting with the last, with no manual steps.
- When a pod stops, the cache has time to flush its data to disk (up to 30 seconds).

## Code

`manifest.yaml`:

```yaml
apiVersion: v1
kind: Service
metadata:
  name: cache-store
spec:
  selector:
    app: cache-store
  ports:
    - name: redis
      port: 6379
---
apiVersion: apps/v1
kind: StatefulSet
metadata:
  name: cache-store
spec:
  serviceName: cache-store-svc
  replicas: 3
  selector:
    matchLabels:
      app: cache-store
  updateStrategy:
    type: OnDelete
  template:
    metadata:
      labels:
        app: cache-store
    spec:
      terminationGracePeriodSeconds: 0
      containers:
        - name: cache
          image: registry.example.com/cache:7.4.1
          ports:
            - containerPort: 6379
          volumeMounts:
            - name: data
              mountPath: /data
  volumeClaimTemplates:
    - metadata:
        name: data
      spec:
        accessModes: ["ReadWriteMany"]
        resources:
          requests:
            storage: 5Gi
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**5 problems:** 2 blockers and 3 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 2 · blocker · the Service is not headless**

Without `clusterIP: None` the Service gets a virtual IP and balances requests randomly, and the per-pod DNS records `cache-store-0.cache-store` do not appear: the cache nodes cannot address each other by name. The manifest is still valid and the error is visible only through `nslookup` from a pod. The governing Service of a StatefulSet must be headless.

**PR comment:** "Blocker: make the Service headless (`clusterIP: None`)"

</details>

<details><summary>Problem 2</summary>

**Line 17 · blocker · `serviceName` refers to a Service that does not exist**

A StatefulSet builds pod DNS names from `serviceName`, but there is no Service named `cache-store-svc`. The API does not check the reference, the pods start, but names like `cache-store-0.cache-store-svc` do not exist in DNS. The value must equal the name of the headless Service, that is `cache-store`.

**PR comment:** "Set `serviceName: cache-store`"

</details>

<details><summary>Problem 3</summary>

**Line 23 · important · the `OnDelete` update does not roll out by itself**

With `OnDelete` changing the image in the manifest does nothing: old pods keep running until someone deletes them by hand. That contradicts the requirement of automatic one-by-one replacement starting with the last pod. The strategy must be `RollingUpdate` (also the default); the controller itself goes from the highest ordinal to the lowest.

**PR comment:** "Use `RollingUpdate`"

</details>

<details><summary>Problem 4</summary>

**Line 29 · important · a zero grace period**

With `terminationGracePeriodSeconds: 0` the container is killed at once, without `SIGTERM` and time to save: the latest cache writes are lost and broken files may remain on disk. The requirement is up to 30 seconds to flush data; that is also the default, so the field could be omitted.

**PR comment:** "Set `terminationGracePeriodSeconds: 30`"

</details>

<details><summary>Problem 5</summary>

**Line 42 · important · a `ReadWriteMany` volume instead of `ReadWriteOnce`**

The requirement is a volume of its own for each pod with `ReadWriteOnce` access. Most block storage classes do not support `ReadWriteMany`, so the PVC stays `Pending` together with the pod; where it is supported, one volume can be mounted on several nodes, which a cache node's own data does not need and which is risky.

**PR comment:** "It needs `ReadWriteOnce`"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 38.** The volume template has no `storageClassName`, which looks like an omission. But then the cluster's default class is used, which is exactly what this requirement needs: the class depends on the environment and should not be hard-coded in a shared manifest.

</details>

<details><summary>Comments that do not count</summary>

Probes and a `PodDisruptionBudget` are worth adding, and when a StatefulSet is deleted its volumes remain: `persistentVolumeClaimRetentionPolicy` controls that (by default the volumes are kept).

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/cache-store-statefulset/manifest.yaml](code/fixed/cache-store-statefulset/manifest.yaml), [code/tests/cache-store-statefulset.bats](code/tests/cache-store-statefulset.bats).

```bash
cd tracks/kubernetes/code-review/code
bats tests/cache-store-statefulset.bats
```

</details>

<details><summary>Related materials</summary>

- [Storage](../modules/08-storage/overview.en.md)
- [Other workloads: StatefulSet, DaemonSet, Job, CronJob](../modules/12-workloads/overview.en.md)
- [Service and networking](../modules/06-services/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Kubernetes: StatefulSets](https://kubernetes.io/docs/concepts/workloads/controllers/statefulset/)
- [Kubernetes: Headless Services](https://kubernetes.io/docs/concepts/services-networking/service/#headless-services)
- [Kubernetes: Persistent Volumes (access modes)](https://kubernetes.io/docs/concepts/storage/persistent-volumes/#access-modes)
- [Kubernetes: Pod lifecycle (termination)](https://kubernetes.io/docs/concepts/workloads/pods/pod-lifecycle/#pod-termination)

</details>
