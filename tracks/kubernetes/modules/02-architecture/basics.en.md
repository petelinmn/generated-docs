---
title: "Kubernetes architecture: basics"
lang: en
track: kubernetes
kind: module
doc: basics
slug: 02-architecture
part: 1
tags: [kubernetes, architecture, control-plane, api-server, etcd, scheduler, kubelet, controller]
versions: "Kubernetes 1.37.0 (kind v0.34, containerd 2.3.4), kubectl 1.36.1"
status: draft
updated: 2026-12-24
---

# Kubernetes architecture: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/examples/) · [6. Tests](code/tests/)

**Prerequisites:** [01 · Containers and Docker](../01-containers/overview.en.md) · **Time:** ~2 h

All output examples were obtained on a kind cluster (one node, `learn-control-plane`) with Kubernetes 1.37.0. How to create such a cluster is in [module 03](../03-local-cluster-and-kubectl/overview.en.md).

## Setting up the lab

The commands of the module are repeated on the kind cluster `learn` in the namespace `learn-02`. A step-by-step guide from an empty terminal to cleaning up, with a comment on every command, is in the [practicum](practice.en.md#part-0-preparation): it prepares the cluster, the namespace and the Deployment `web`. In this file the commands are only mentioned, and the outputs show the result.

## What this module is about

After the [containers module](../01-containers/overview.en.md) it is known how to run one container. The module answers how a Kubernetes cluster differs from dozens of containers started by hand: which components work in it, who makes decisions and how the system returns the desired state by itself after a failure.

By the end of the module the reader can:

- name the cluster components and their roles;
- find the control plane components in a running kind cluster;
- trace by events the path from `kubectl create deployment` to a running container;
- explain self-healing through the chain of owners Pod → ReplicaSet → Deployment.

## Why it matters

Docker runs one container. When there are hundreds of containers on dozens of machines, questions arise: on which machine to run, what to do when it fails, how to distribute traffic, how to update without downtime. Kubernetes answers them by accepting a **description of the desired state** ("I want 3 copies of this image") from you and continuously maintaining it.

## What a cluster consists of

```mermaid
flowchart TB
    U[kubectl and other clients] --> A
    subgraph CP[Control plane]
        A[kube-apiserver] <--> E[(etcd)]
        S[kube-scheduler] --> A
        C[kube-controller-manager] --> A
    end
    subgraph N[Node]
        K[kubelet] --> A
        P[kube-proxy] --> A
        R[containerd] --- K
        K --> PODS[Pods]
    end
```

The cluster is divided into two parts:

- The **control plane** is the "brain": it stores the state and makes decisions.
- **Nodes** are the machines (physical or virtual) on which pods run.

In a small cluster (including kind) the control plane and the nodes can sit on one machine.

| Component | Where | What it does | Port (in our kind) |
|---|---|---|---|
| `kube-apiserver` | control plane | the single entry point of the REST API: validates requests, reads and writes etcd | 6443 |
| `etcd` | control plane | the cluster state storage | 2379 (clients), 2380 (between etcd members) |
| `kube-scheduler` | control plane | picks a node for a new pod | 10259 |
| `kube-controller-manager` | control plane | runs controllers (Deployment, ReplicaSet, Node and others) | 10257 |
| `kubelet` | every node | starts and supervises the pods of its node | 10250 |
| `kube-proxy` | every node | implements Service: network routing rules | 10256 |
| container runtime (`containerd`) | every node | starts containers at the kubelet's request | — |

The ports were obtained with `ss -ltnp` inside the node. In kind the scheduler and controller-manager listen only on `127.0.0.1`, the kubelet on all interfaces.

## What is visible in kind

**Code:** [`examples/02-control-plane.sh`](code/examples/02-control-plane.sh)

The control plane components are ordinary pods in the `kube-system` namespace:

```bash
kubectl get pods -n kube-system
```

The output below is trimmed to the columns `NAME`, `READY`, `STATUS` and `NODE` (the real output also has `RESTARTS` and `AGE`):

```text
$ kubectl get pods -n kube-system
NAME                                          READY  STATUS   NODE
coredns-559f6c778d-fcg82                      1/1    Running  learn-control-plane
coredns-559f6c778d-x7s57                      1/1    Running  learn-control-plane
etcd-learn-control-plane                      1/1    Running  learn-control-plane
kindnet-mvczw                                 1/1    Running  learn-control-plane
kube-apiserver-learn-control-plane            1/1    Running  learn-control-plane
kube-controller-manager-learn-control-plane   1/1    Running  learn-control-plane
kube-proxy-nxs9n                              1/1    Running  learn-control-plane
kube-scheduler-learn-control-plane            1/1    Running  learn-control-plane
```

Besides the cluster's own components there are **CoreDNS** (DNS inside the cluster) and **kindnet** (a network plugin; in other clusters it is Calico, Cilium and so on).

The kubelet starts these four control plane components as "static pods" from manifests in a folder on the node:

```text
$ MSYS_NO_PATHCONV=1 docker exec learn-control-plane ls /etc/kubernetes/manifests
etcd.yaml
kube-apiserver.yaml
kube-controller-manager.yaml
kube-scheduler.yaml
```

On the node itself the `kubelet` and `containerd` processes run, while `kube-apiserver`, `etcd`, `kube-scheduler` and `kube-controller-manager` are visible as ordinary processes of the node host.

The API server state can be checked with a `readyz` request:

```text
$ kubectl get --raw '/readyz?verbose' | head -4
[+]ping ok
[+]log ok
[+]etcd ok
[+]etcd-readiness ok
```

And the version:

```text
$ kubectl get --raw /version
{ "major": "1", "minor": "37", "gitVersion": "v1.37.0", "goVersion": "go1.26.6", "platform": "linux/amd64", ... }
```

## What happens when a Deployment is created

**Code:** [`examples/01-web-deployment.yaml`](code/examples/01-web-deployment.yaml)

The command `kubectl create deployment web --image=nginx:1.29 --replicas=2` (step 3 of the setup) starts a chain that can be read in the events. The events are already in your namespace, print them:

```bash
kubectl -n learn-02 get events -o custom-columns=REASON:.reason,SOURCE:.reportingComponent,MSG:.message
```

Here are the relevant lines of such output:

```text
REASON              SOURCE                  MSG
ScalingReplicaSet   deployment-controller   Scaled up replica set web-689b9bdbdd from 0 to 2
SuccessfulCreate    replicaset-controller   Created pod: web-689b9bdbdd-24sgv
SuccessfulCreate    replicaset-controller   Created pod: web-689b9bdbdd-7hpbd
Scheduled           default-scheduler       Successfully assigned learn-02/web-689b9bdbdd-24sgv to learn-control-plane
Pulling             kubelet                 Pulling image "nginx:1.29"
Pulled              kubelet                 Successfully pulled image "nginx:1.29" in 15.768s (15.768s including waiting). Image size: 62964090 bytes.
Created             kubelet                 Container created
Started             kubelet                 Container started
```

(the lines were picked from the real output and rearranged in logical order: in the actual output of `kubectl get events --sort-by=.metadata.creationTimestamp` the order within one second is arbitrary, see the [gotchas](expert.en.md#gotcha-event-order-is-imprecise))

Step by step:

1. **kubectl** sends a request to the API server; it validates it and writes the Deployment object to etcd.
2. The **deployment-controller** sees the new Deployment and creates a ReplicaSet.
3. The **replicaset-controller** sees a ReplicaSet with 2 replicas and creates two Pod objects (still without a node).
4. The **scheduler** sees pods without a node and writes the chosen node for each.
5. The **kubelet** of that node sees a pod assigned to it, pulls the image and starts the container through containerd.
6. The kubelet reports the pod status to the API server.

Each component does only its own part and talks through the API server.

## Self-healing

**Code:** [`examples/03-self-healing.sh`](code/examples/03-self-healing.sh)

Controllers maintain the desired state. Take the name of any pod from `kubectl -n learn-02 get pods` (below are the names from our run, yours will differ) and delete it:

```text
$ kubectl -n learn-02 delete pod web-689b9bdbdd-24sgv
$ kubectl -n learn-02 get pods
NAME                  READY  STATUS   AGE
web-689b9bdbdd-7hpbd  1/1    Running  21s
web-689b9bdbdd-r4tkv  1/1    Running  3s
```

A new pod `r4tkv` appeared (age 3 s): the ReplicaSet noticed there were fewer replicas than the desired two and created the missing one.

## A scenario: who is responsible for each replica

An online shop runs two instances of the `shop` service. To understand how the cluster maintains their number, it is enough to create a Deployment in a temporary namespace `learn-s02` and look at three things: the chain of object owners, the node the Pod is assigned to and the events.

```bash
kubectl create namespace learn-s02
kubectl -n learn-s02 create deployment shop --image=nginx:1.29 --replicas=2
kubectl -n learn-s02 rollout status deploy/shop --timeout=120s
POD=$(kubectl -n learn-s02 get pod -o name | head -1)
kubectl -n learn-s02 get $POD -o jsonpath='{.metadata.ownerReferences[0].kind}/{.metadata.ownerReferences[0].name}{"\n"}'
RS=$(kubectl -n learn-s02 get rs -o name)
kubectl -n learn-s02 get $RS -o jsonpath='{.metadata.ownerReferences[0].kind}/{.metadata.ownerReferences[0].name}{"\n"}'
kubectl -n learn-s02 get $POD -o jsonpath='{.spec.nodeName}{"\n"}'
kubectl -n learn-s02 get events --sort-by=.metadata.creationTimestamp -o custom-columns=REASON:.reason,SOURCE:.reportingComponent,MSG:.message
```

```text
deployment "shop" successfully rolled out
ReplicaSet/shop-bb79654b4
Deployment/shop
learn-control-plane
REASON              SOURCE                  MSG
Scheduled           default-scheduler       Successfully assigned learn-s02/shop-bb79654b4-mvrt6 to learn-control-plane
Scheduled           default-scheduler       Successfully assigned learn-s02/shop-bb79654b4-n586s to learn-control-plane
SuccessfulCreate    replicaset-controller   Created pod: shop-bb79654b4-n586s
SuccessfulCreate    replicaset-controller   Created pod: shop-bb79654b4-mvrt6
ScalingReplicaSet   deployment-controller   Scaled up replica set shop-bb79654b4 from 0 to 2
Pulled              kubelet                 Container image "nginx:1.29" already present on machine
Created             kubelet                 Created container: nginx
Started             kubelet                 Started container nginx
(Pulled/Created/Started repeated for the second pod)
```

### Walkthrough

- The Pod `shop-bb79654b4-mvrt6` belongs to the ReplicaSet `shop-bb79654b4`, and that one to the Deployment `shop`. This `ownerReferences` chain is the basis of self-healing: the ReplicaSet controller is responsible for its Pods, the Deployment for its ReplicaSets.
- The `SOURCE` column shows different components: `deployment-controller` created the ReplicaSet, `replicaset-controller` two Pods, `default-scheduler` assigned the node, `kubelet` started the containers. Each is busy only with its own part and talks through the API server.
- The order of lines within one second in the output is conventional (events are sorted by creation time with one-second precision), so `Scheduled` may appear above `SuccessfulCreate`; the logical sequence is creation, assignment, start.
- The image was not pulled (`already present on machine`): it stayed on the node from earlier modules, so the start took seconds.
- There is a single node (`learn-control-plane`): in kind the control plane and the worker node are combined.

## The controller restores the state: two experiments

What happens if the chain is broken? Deleting the ReplicaSet (`kubectl -n learn-s02 delete rs -l app=shop`) and then `kubectl -n learn-s02 get rs,pods`:

```text
replicaset.apps/shop-bb79654b4 2 2
pod/shop-bb79654b4-qk79x 1/1 Running
pod/shop-bb79654b4-rn7sz 1/1 Running
```

The ReplicaSet is created again with the same name, and the Pods are new (suffixes `qk79x`, `rn7sz`, not the former ones): the Deployment noticed that the subordinate object was missing and recreated it. This is the same loop "compare desired with actual and remove the difference", repeated at every level.

The second experiment: `kubectl -n learn-s02 scale deploy/shop --replicas=0`. After a few seconds `kubectl get pods` answers `No resources found in learn-s02 namespace.` and `kubectl get deploy shop` shows `0/0`. The cluster does not "break" at zero replicas: the desired state changed and the controller brought the fact in line. Cleanup: `kubectl delete namespace learn-s02`.

## When to use what

| Situation | Solution | Why |
|---|---|---|
| one container on one machine, a separate service | Docker or Compose ([Docker track](../../../docker/overview.en.md)) | a cluster is excessive |
| several services on one host | Docker Compose | simpler, enough for development |
| dozens of services, self-healing and zero-downtime updates needed | Kubernetes | controllers maintain the desired state |
| learning and checking manifests | kind ([module 03](../03-local-cluster-and-kubectl/overview.en.md)) | a cluster in containers in a minute |
| you do not want to manage the control plane | a cloud's managed Kubernetes | the provider runs the API server and etcd |
| a simple scheduled task | a systemd timer or cron | no cluster needed |

Comparison with similar systems: Docker Swarm is simpler but less widespread; Nomad is flexible and does not require containers; for virtual machines the analogue is cloud orchestrators. In Kubernetes the gain comes from the common model "an object with a desired state and a controller", extensible with your own resources ([module 19](../19-crd-and-operators/overview.en.md)).

## Try it yourself

1. Delete one Pod of the `shop` deployment and see what happens to the Pod names. Why did a new one appear instead of the former returning?
2. Where does the `Scheduled` line in the events come from? Which component writes it?
3. Delete the Deployment: `kubectl -n learn-s02 delete deploy shop`. What becomes of the ReplicaSet and Pods?
4. What is the owner chain of a Pod created with `kubectl run solo --image=nginx:1.29`?

<details>
<summary>Answers</summary>

1. A Pod with a new suffix appears: a Pod is a disposable object, the ReplicaSet creates a new one rather than resurrecting the deleted (see "Self-healing" above).
2. `default-scheduler`: it chooses the node and records the assignment (the `SOURCE` column shows the component's name).
3. Both the ReplicaSet and the Pods are deleted: objects are subordinate to an owner, and garbage collection removes "orphaned" dependents (cascading deletion by default).
4. There is no owner: the Pod is created directly, and if it is deleted nobody creates a new one. This is why in production Pods are not created by hand but run through a Deployment.

</details>

## Beginner mistakes

- ❌ Treating a pod as a virtual machine to "repair" → ✅ a pod is disposable: it is replaced, not healed; persistent data is stored outside the pod.
- ❌ Deleting a pod hoping to stop the application → ✅ the controller creates it again; reduce `replicas` or delete the Deployment.
- ❌ Expecting an instant result → ✅ changes are asynchronous: after `kubectl apply` the cluster brings the state to the desired one within seconds; watch `kubectl get events`.
- ❌ Looking for running containers with `docker ps` on your machine → ✅ in kind nodes are Docker containers and the pods inside them go through containerd; use `kubectl`.

## Summary

- A cluster consists of the control plane (the API server, etcd, the scheduler, the controller manager) and nodes (kubelet, kube-proxy, a container runtime).
- All components talk only through the API server, and etcd stores the state.
- Work follows the loop "desired state → comparison → correction"; the owner chain Deployment → ReplicaSet → Pod makes it self-healing.
- A Pod is disposable: it is replaced, not repaired.
- Changes are asynchronous, the course of events is visible in `kubectl get events`.

**Next:** to try all this on your own machine, a local cluster and the ability to work with `kubectl` are needed. [Module 03](../03-local-cluster-and-kubectl/basics.en.md) creates a kind cluster and covers the main commands.

## Related materials

- Next: [advanced](advanced.en.md) — the reconciliation loop, watch, the request path
- Next module: [03 · Local cluster and kubectl](../03-local-cluster-and-kubectl/overview.en.md)
- Previous module: [01 · Containers and Docker](../01-containers/overview.en.md)
- Foundation: the [Linux track](../../../linux/overview.en.md)

## Sources

- [Kubernetes Components](https://kubernetes.io/docs/concepts/overview/components/)
- [Cluster Architecture](https://kubernetes.io/docs/concepts/architecture/)
- [Nodes](https://kubernetes.io/docs/concepts/architecture/nodes/)
- [Ports and Protocols](https://kubernetes.io/docs/reference/networking/ports-and-protocols/)
- [kind: quick start](https://kind.sigs.k8s.io/docs/user/quick-start/)
