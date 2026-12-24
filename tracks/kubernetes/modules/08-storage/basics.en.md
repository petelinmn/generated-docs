---
title: "Storage: basics"
lang: en
track: kubernetes
kind: module
doc: basics
slug: 08-storage
part: 1
tags: [volume, persistentvolume, persistentvolumeclaim, storageclass, dynamic-provisioning, waitforfirstconsumer, pvc-protection]
versions: "Kubernetes 1.37.0 (kind v0.34, local-path-provisioner), kubectl 1.36.1"
status: draft
updated: 2026-11-22
---

# Storage: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [04 · Pod](../04-pods/overview.en.md) · **Time:** ~2 h

**Practicum:** all the commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md). Here commands are only mentioned.

All examples were run in kind (Kubernetes 1.37.0), namespace `learn-08`: `kubectl create namespace learn-08`. kind has a default StorageClass `standard` with the provisioner `rancher.io/local-path`: disks are created as directories on the node.

## What this module is about

A Pod is disposable: on recreation the container's filesystem returns to the image state ([module 04](../04-pods/basics.en.md)). An orders database and user uploads need a place that outlives a Pod. This module explains how Kubernetes separates a "request for a disk" from the disk itself.

By the end of the module the reader can:

- tell temporary volumes (`emptyDir`) from persistent ones;
- describe the chain PersistentVolumeClaim → PersistentVolume → StorageClass;
- create a PVC, attach it to a Pod and confirm that data survives deleting the Pod;
- explain why a PVC can be `Pending` and what happens to the data when a PVC is deleted.

## Why it matters

Data inside a container disappears when it is recreated: the image is immutable, and the writable layer is deleted with the container ([module 01](../01-containers/basics.en.md#data-the-writable-layer-and-volumes)). Applications with state (databases, user uploads) need a place that outlives the pod.

## Simple volumes

A volume is declared in the pod's `spec.volumes` and mounted into a container through `volumeMounts`. The simplest types:

| Type | What it is | Lifetime |
|---|---|---|
| `emptyDir` | an empty directory, created with the pod | until the pod is deleted |
| `hostPath` | a directory on the node | while the node and directory exist |
| `configMap`, `secret` | configuration ([module 07](../07-config-and-secrets/overview.en.md)) | while the object exists |
| `persistentVolumeClaim` | durable storage | independent of the pod |

`emptyDir` was already seen in [module 04](../04-pods/advanced.en.md#several-containers-in-a-pod) as a shared directory of a pod's containers. It survives a container restart but not a pod replacement.

## PersistentVolumeClaim

A request for space is described by a PVC object:

```yaml
apiVersion: v1
kind: PersistentVolumeClaim
metadata: {name: data}
spec:
  accessModes: [ReadWriteOnce]
  resources: {requests: {storage: 1Gi}}
```

- `accessModes` — how the volume will be used (`ReadWriteOnce` — read and write from one node).
- `resources.requests.storage` — the needed size.
- `storageClassName` is not set: the default StorageClass (`standard`) is used.

### The PVC waits for the first pod

Right after creation the PVC stays `Pending`:

```text
$ kubectl -n learn-08 get pvc
NAME   STATUS    VOLUME   CAPACITY   ACCESS MODES   STORAGECLASS   VOLUMEATTRIBUTESCLASS   AGE
data   Pending                                      standard       <unset>                 3s
$ kubectl -n learn-08 describe pvc data
Status:        Pending
Events:
  Normal  WaitForFirstConsumer  0s (x2 over 3s)  persistentvolume-controller  waiting for first consumer to be created before binding
```

This is normal: the `standard` StorageClass has `volumeBindingMode: WaitForFirstConsumer`. The cluster does not create the storage until a pod uses it, because the place must be chosen with the node the pod will land on in mind. There is no PV yet either (`No resources found`).

## A pod that uses a PVC

```yaml
apiVersion: v1
kind: Pod
metadata: {name: writer}
spec:
  containers:
    - name: c
      image: alpine:3.22
      command: ["sh", "-c", "echo persisted-$(date +%s) > /data/file.txt; sleep 3600"]
      volumeMounts: [{name: d, mountPath: /data}]
  volumes:
    - name: d
      persistentVolumeClaim: {claimName: data}
```

After the pod starts, the cluster creates a PV and binds it to the PVC:

```text
$ kubectl -n learn-08 get pvc
NAME   STATUS   VOLUME                                     CAPACITY   ACCESS MODES   STORAGECLASS
data   Bound    pvc-eac81e8c-2cc1-4f1c-b4ef-888b1005a130   1Gi        RWO            standard
$ kubectl get pv -o custom-columns=NAME:.metadata.name,CAP:.spec.capacity.storage,MODE:.spec.accessModes,RECLAIM:.spec.persistentVolumeReclaimPolicy,SC:.spec.storageClassName,STATUS:.status.phase,CLAIM:.spec.claimRef.name
NAME                                       CAP   MODE              RECLAIM   SC         STATUS   CLAIM
pvc-eac81e8c-2cc1-4f1c-b4ef-888b1005a130   1Gi   [ReadWriteOnce]   Delete    standard   Bound    data
```

The PVC is `Bound`, and it got a PV with an automatically generated name `pvc-<uid>`. A PV is a cluster-level object (no namespace), while a PVC belongs to a namespace.

Where the data lives in kind is visible from the PV:

```text
path=/var/local-path-provisioner/pvc-eac81e8c-2cc1-4f1c-b4ef-888b1005a130_learn-08_data
affinity=kubernetes.io/hostname
```

This is a directory on the node; the PV has a `nodeAffinity` by node name: a pod with this volume will run only on it.

## Data survives the pod

Let us delete the pod and start another with the same PVC (`reader` reads the file):

```text
$ kubectl -n learn-08 exec writer -- cat /data/file.txt
persisted-1795372305
$ kubectl -n learn-08 delete pod writer --now
$ kubectl -n learn-08 apply -f reader.yaml
$ kubectl -n learn-08 exec reader -- cat /data/file.txt
persisted-1795372305
```

The file is in place. It can also be seen on the node:

```text
$ docker exec learn-control-plane sh -c "ls /var/local-path-provisioner/*/; cat /var/local-path-provisioner/*/file.txt"
file.txt
persisted-1795372305
```

## Deleting a PVC

What happens if you delete a PVC while a pod uses it?

```text
$ kubectl -n learn-08 delete pvc data --wait=false
$ kubectl -n learn-08 get pvc data
NAME   STATUS        VOLUME                                     CAPACITY   ACCESS MODES   STORAGECLASS
data   Terminating   pvc-eac81e8c-…                             1Gi        RWO            standard
$ kubectl -n learn-08 get pvc data -o jsonpath='{.metadata.finalizers}'
["kubernetes.io/pvc-protection"]
```

The PVC stays `Terminating`: the finalizer `kubernetes.io/pvc-protection` does not let it be deleted while a pod uses it. After the pod is deleted the PVC disappears, and with it, under the `Delete` policy, the PV and data disappear:

```text
$ kubectl -n learn-08 delete pod reader --now
$ kubectl -n learn-08 get pvc
No resources found in learn-08 namespace.
$ kubectl get pv
No resources found
$ docker exec learn-control-plane sh -c "ls /var/local-path-provisioner/"
                                     # empty: the data directory is deleted
```

> ⚠️ The `Delete` policy (the default for dynamically provisioned volumes) wipes the data together with the PVC. For important data use `Retain` ([advanced](advanced.en.md#reclaim-policy-reclaimpolicy)).

## A scenario: the order log survives the Pod

The orders service needs a file `/data/orders.log` that is not lost when the Pod is replaced. The manifest `pvc.yaml` declares a request for 100 MiB (PVC `orders-data`) and a Pod `db-1` that appends a line to the log on the mounted volume at startup:

```yaml
apiVersion: v1
kind: PersistentVolumeClaim
metadata: {name: orders-data}
spec:
  accessModes: [ReadWriteOnce]
  resources: {requests: {storage: 100Mi}}
---
apiVersion: v1
kind: Pod
metadata: {name: db-1}
spec:
  containers:
    - name: db
      image: busybox:1.37
      imagePullPolicy: IfNotPresent
      command: ["sh", "-c", "echo order-1001 >> /data/orders.log; sleep 3600"]
      volumeMounts: [{name: data, mountPath: /data}]
  volumes:
    - name: data
      persistentVolumeClaim: {claimName: orders-data}
```

Applying, checking the binding, deleting the Pod and starting a second Pod (`db-2`, the same manifest with another name and another line) with the same PVC:

```text
$ kubectl get sc
NAME                 PROVISIONER             RECLAIMPOLICY   VOLUMEBINDINGMODE      ALLOWVOLUMEEXPANSION
standard (default)   rancher.io/local-path   Delete          WaitForFirstConsumer   false
$ kubectl -n learn-s08 apply -f pvc.yaml
persistentvolumeclaim/orders-data created
pod/db-1 created
$ kubectl -n learn-s08 get pvc
NAME          STATUS   VOLUME                                     CAPACITY   ACCESS MODES   STORAGECLASS
orders-data   Bound    pvc-1c3a8b98-09eb-473f-81fa-5c0b5e402bf3   100Mi      RWO            standard
$ kubectl -n learn-s08 delete pod db-1 --wait
$ kubectl -n learn-s08 apply -f pvc.yaml        # db-2 + the same PVC
persistentvolumeclaim/orders-data unchanged
pod/db-2 created
$ kubectl -n learn-s08 exec db-2 -- cat /data/orders.log
order-1001
order-1002
```

### Walkthrough

- The PVC did not require creating a disk by hand: the cluster has a default StorageClass `standard` (`(default)`), and its provisioner `rancher.io/local-path` created a PV `pvc-1c3a…` of the requested size. This is dynamic provisioning.
- The `WaitForFirstConsumer` mode postponed creating the disk until a Pod appeared: the PVC became `Bound` only after `db-1` started, when the scheduler had already chosen a node.
- `ACCESS MODES RWO` (ReadWriteOnce) means the volume is mounted for writing by one node. This is a node-level limit, not a Pod-level one, so Deployment replicas sharing an RWO volume often do not fit (databases use a StatefulSet, [module 12](../12-workloads/basics.en.md)).
- The line `order-1001` was written by the first Pod, `order-1002` by the second: the file survived deleting `db-1` because the data's life is tied to the PVC, not to the Pod.
- `apply` reported `unchanged` for the PVC: the object already exists and did not change, so the new Pod attached to the same disk.
- After `delete pvc` the PV disappeared (`kubectl get pv` is empty): the `Delete` policy of the `standard` StorageClass removes the disk together with the claim.

### When a PVC hangs

A frequent cause of `Pending` is a reference to a non-existent class. A PVC with `storageClassName: fast-ssd` in this cluster:

```text
$ kubectl -n learn-s08 get pvc bad
NAME   STATUS    VOLUME   CAPACITY   ACCESS MODES   STORAGECLASS
bad    Pending                                      fast-ssd
$ kubectl -n learn-s08 describe pvc bad | tail -2
  Warning  ProvisioningFailed  3s  persistentvolume-controller  storageclass.storage.k8s.io "fast-ssd" not found
```

The reason is in the `Events` of `describe`. This differs from the "normal" `Pending` under `WaitForFirstConsumer`, where the event only says it is waiting for the first consumer. The cure: create the class or name an existing one (`kubectl get sc`).

## When to use what

| Task | Solution | Why |
|---|---|---|
| a cache or a working directory, losing it is fine | `emptyDir` | lives with the Pod, nothing to configure |
| a database, uploads, any data that outlives a Pod | a PVC with a dynamic class | data is tied to the PVC |
| configuration and secrets | ConfigMap and Secret ([module 07](../07-config-and-secrets/basics.en.md)) | not a data store |
| a shared directory for many replicas | an RWX volume (NFS, cloud file systems) | RWO is not shared between nodes |
| database state with replicas | a StatefulSet with `volumeClaimTemplates` | each replica gets its own PVC |
| important data when a PVC is deleted | a StorageClass with `Retain` and backups | `Delete` wipes the disk |

Comparison: in Docker the analogue is a named volume ([the Docker module](../../../docker/modules/04-volumes-and-data/basics.en.md)), but it is tied to one host. In Kubernetes a volume is described independently of the node, and the cluster itself chooses where to create it and where to attach it. The price is extra objects and access-mode restrictions.

## Try it yourself

1. Delete the Pod `db-1` and create it again with the same PVC. Will `/data/orders.log` survive?
2. Create a PVC with `storageClassName: fast-ssd`. What state will it be in and where to look for the reason?
3. Delete the PVC after deleting all Pods. What happens to the PV and the data?
4. Why does a PVC without a Pod stay `Pending` in kind although there is no error?

<details>
<summary>Answers</summary>

1. Yes: after the second Pod is created the file contains both lines, `order-1001` and `order-1002`.
2. `Pending`; `kubectl describe pvc` shows the event `ProvisioningFailed`: `storageclass.storage.k8s.io "fast-ssd" not found`.
3. The PV disappears (`kubectl get pv` — `No resources found`), the data is deleted: the `standard` StorageClass has the `Delete` policy.
4. The `WaitForFirstConsumer` mode: the disk is created only when a Pod that needs it appears.

</details>

## Beginner mistakes

- ❌ Keeping data in `emptyDir` and expecting it to outlive the pod → ✅ a PVC.
- ❌ Being surprised that a PVC is `Pending` while there is no pod → ✅ it is `WaitForFirstConsumer`; create a pod.
- ❌ Deleting the PVC of important data under the `Delete` policy → ✅ check `reclaimPolicy` and take a backup before deleting.
- ❌ Looking for a PV in a namespace → ✅ a PV is a cluster-level object, it has no namespace.
- ❌ Running a stateful application as a Deployment of several replicas with one PVC → ✅ a StatefulSet (module 12).

## Summary

- Data in a container disappears with it; persistent data is kept on a volume tied to a PVC.
- A PVC is a request for a disk, a PV is the disk itself, a StorageClass describes how to create it; in most clusters the disk is created automatically.
- Data survives a Pod but not a PVC: with the `Delete` policy deleting the PVC wipes the disk.
- A PVC `Pending` is either waiting for the first Pod (`WaitForFirstConsumer`) or an error; the reason is in `describe`.
- An RWO volume attaches to one node, so databases with replicas need a StatefulSet.

**Next:** the application now stores data and has an address inside the cluster, but cannot be reached from outside. [Module 09](../09-ingress-and-gateway-api/basics.en.md) shows how to open HTTP access from the outside world.

## Related materials

- Next: [advanced](advanced.en.md) — static PVs, `Retain`, StorageClass, access modes
- Previous module: [07 · ConfigMap and Secret](../07-config-and-secrets/overview.en.md)
- Pod volumes: [04 · Pod](../04-pods/overview.en.md)
- Foundation: the [Linux track](../../../linux/overview.en.md)

## Sources

- [Volumes](https://kubernetes.io/docs/concepts/storage/volumes/)
- [Persistent Volumes](https://kubernetes.io/docs/concepts/storage/persistent-volumes/)
- [Storage Classes](https://kubernetes.io/docs/concepts/storage/storage-classes/)
- [Dynamic Volume Provisioning](https://kubernetes.io/docs/concepts/storage/dynamic-provisioning/)
- [Configure a Pod to Use a PersistentVolume for Storage](https://kubernetes.io/docs/tasks/configure-pod-container/configure-persistent-volume-storage/)
