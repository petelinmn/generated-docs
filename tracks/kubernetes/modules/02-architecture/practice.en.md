---
title: "Practicum: Kubernetes architecture"
lang: en
track: kubernetes
kind: module
doc: practice
slug: 02-architecture
part: 1
tags: [kubernetes, architecture, control-plane, kubectl, practice]
versions: "Kubernetes 1.37.0 (kind v0.34), kubectl 1.36.1"
status: draft
updated: 2026-12-17
---

# Practicum: Kubernetes architecture

🌐 [Русский](practice.ru.md) · **English**

All commands of the module are here, in order, from an empty terminal to cleaning up. You do not need to look in other files. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the exercises are in [exercises](exercises.en.md).

> How to read: run the blocks from top to bottom in one terminal. Lines after `#` are comments, do not type them. Output is trimmed. Pod names like `web-689b9bdbdd-24sgv` will differ on your machine: where you see `<pod-name>`, use your own.

## Part 0. Preparation

**Terminal.** Ubuntu in WSL (the most convenient) or Git Bash. In PowerShell the `NAME=value` prefix before a command does not work, so the commands below will not run there. You need a running Docker Desktop, `kubectl` and the kind cluster `learn`.

```bash
docker version --format '{{.Server.Version}}'   # Docker answers (Docker Desktop is running)
kubectl version --client                        # kubectl is installed
kind get clusters                               # expect the line: learn
```

If the `learn` cluster does not exist, create it (a few minutes the first time): `kind create cluster --name learn`. Then select its context and check the node:

```bash
kubectl config use-context kind-learn   # all commands below go to this cluster
kubectl get nodes                       # learn-control-plane must be Ready
```

> ⚠️ Parts 4 and 5 stop control plane components. Do them only in a disposable kind cluster: before each, check that `kubectl config current-context` shows `kind-learn`.

Create the namespace of the module and the Deployment `web` with two replicas:

```bash
kubectl create namespace learn-02                                       # a folder for our objects
kubectl -n learn-02 create deployment web --image=nginx:1.29 --replicas=2
kubectl -n learn-02 rollout status deploy/web                           # wait until it is ready
kubectl -n learn-02 get pods
```

```text
deployment "web" successfully rolled out
NAME                   READY   STATUS    RESTARTS   AGE
web-689b9bdbdd-24sgv   1/1     Running   0          21s
web-689b9bdbdd-7hpbd   1/1     Running   0          21s
```

**Check:** two pods in the `Running` status. If `ContainerCreating` lasts long, wait: the image `nginx:1.29` is downloaded the first time.

## Part 1. What runs in the cluster

The control plane components are ordinary pods in `kube-system`. Print them in a short form and see where the kubelet takes them from:

```bash
kubectl -n kube-system get pods -o custom-columns=NAME:.metadata.name,STATUS:.status.phase,NODE:.spec.nodeName
MSYS_NO_PATHCONV=1 docker exec learn-control-plane ls /etc/kubernetes/manifests   # static pod manifests on the node
MSYS_NO_PATHCONV=1 kubectl get --raw '/readyz?verbose' | head -4                      # API server health checks
MSYS_NO_PATHCONV=1 kubectl get --raw /version | grep -o '"gitVersion": *"[^"]*"'      # server version
```

```text
NAME                                          STATUS    NODE
coredns-559f6c778d-fcg82                      Running   learn-control-plane
etcd-learn-control-plane                      Running   learn-control-plane
kube-apiserver-learn-control-plane            Running   learn-control-plane
kube-controller-manager-learn-control-plane   Running   learn-control-plane
kube-scheduler-learn-control-plane            Running   learn-control-plane
...
etcd.yaml
kube-apiserver.yaml
kube-controller-manager.yaml
kube-scheduler.yaml
[+]ping ok
[+]log ok
[+]etcd ok
[+]etcd-readiness ok
"gitVersion": "v1.37.0"
```

**Check:** the list has `etcd`, `kube-apiserver`, `kube-controller-manager`, `kube-scheduler`; the manifests folder has four files. Details are in the [basics](basics.en.md#what-is-visible-in-kind).

## Part 2. The chain of events

Creating the Deployment left events: they show which component did what.

```bash
kubectl -n learn-02 get events -o custom-columns=REASON:.reason,SOURCE:.reportingComponent,MSG:.message
```

```text
REASON              SOURCE                  MSG
ScalingReplicaSet   deployment-controller   Scaled up replica set web-689b9bdbdd from 0 to 2
SuccessfulCreate    replicaset-controller   Created pod: web-689b9bdbdd-24sgv
Scheduled           default-scheduler       Successfully assigned learn-02/web-689b9bdbdd-24sgv to learn-control-plane
Pulling             kubelet                 Pulling image "nginx:1.29"
Started             kubelet                 Container started
```

The order of lines may differ on your machine: the event timestamp stores only seconds ([gotcha](expert.en.md#gotcha-event-order-is-imprecise)).

## Part 3. Self-healing

```bash
kubectl -n learn-02 get pods                    # take the name of any pod
kubectl -n learn-02 delete pod <pod-name>       # delete it
kubectl -n learn-02 get pods                    # a new pod with age of a few seconds appears
```

**Check:** there are two pods again, one of them brand new (`AGE` a few seconds): the ReplicaSet noticed the difference and created the missing one.

## Part 4. Experiment: the scheduler is stopped

> ⚠️ A disposable kind cluster only. If the experiment is interrupted, run step 4 (putting the manifest back) again: while the file is not in place, the scheduler does not work.

**Step 1.** Remove the scheduler manifest from the node: the kubelet sees the file is gone and stops the pod.

```bash
MSYS_NO_PATHCONV=1 docker exec learn-control-plane mv /etc/kubernetes/manifests/kube-scheduler.yaml /tmp/ks.yaml
```

**Step 2.** Wait a few seconds and check the scheduler pod is gone (the answer is `NotFound`). Repeat until you get it.

```bash
kubectl -n kube-system get pod kube-scheduler-learn-control-plane
```

**Step 3.** Raise the number of replicas from 2 to 3 and look at the pods and events:

```bash
kubectl -n learn-02 scale deploy/web --replicas=3
kubectl -n learn-02 get pods
kubectl -n learn-02 get events --field-selector reason=FailedScheduling
```

```text
web-689b9bdbdd-7hpbd   1/1   Running
web-689b9bdbdd-jcc7k   0/1   Pending
web-689b9bdbdd-r4tkv   1/1   Running
No resources found in learn-02 namespace.
```

The pod is created (the controllers work) but stays `Pending`: without a scheduler it has no node. There are no `FailedScheduling` events because the scheduler itself emits them.

**Step 4.** Put the manifest back and wait until the pod gets a node. Keep 3 replicas: the next experiment uses them.

```bash
MSYS_NO_PATHCONV=1 docker exec learn-control-plane mv /tmp/ks.yaml /etc/kubernetes/manifests/kube-scheduler.yaml
kubectl -n learn-02 rollout status deploy/web     # waits until all 3 pods are Running
```

## Part 5. Experiment: the controller-manager is stopped

> ⚠️ A disposable kind cluster only. If interrupted, run step 3 again.

**Step 1.** Remove the manifest and wait until the pod disappears (repeat the second command until `NotFound`).

```bash
MSYS_NO_PATHCONV=1 docker exec learn-control-plane mv /etc/kubernetes/manifests/kube-controller-manager.yaml /tmp/kcm.yaml
kubectl -n kube-system get pod kube-controller-manager-learn-control-plane
```

**Step 2.** Delete one pod and look at the pods and at the Deployment:

```bash
kubectl -n learn-02 get pods                       # take the name of any pod
kubectl -n learn-02 delete pod <pod-name> --now
kubectl -n learn-02 get pods
kubectl -n learn-02 get deploy web
```

```text
web-689b9bdbdd-jcc7k   1/1   Running
web-689b9bdbdd-r4tkv   1/1   Running
NAME   READY   UP-TO-DATE   AVAILABLE   AGE
web    3/3     3            3           13m
```

There are two pods, but the Deployment shows `3/3`: the status is written by a controller that is not running, and there is no self-healing.

**Step 3.** Put the manifest back and wait for three pods (`rollout status` does not fit: it reads the same stale status). Then return to two replicas.

```bash
MSYS_NO_PATHCONV=1 docker exec learn-control-plane mv /tmp/kcm.yaml /etc/kubernetes/manifests/kube-controller-manager.yaml
kubectl -n learn-02 get pods                       # repeat until there are 3 Running
kubectl -n learn-02 scale deploy/web --replicas=2
```

## Part 6. Watch and pagination

Open a second terminal. In the first, start a watch and leave it running:

```bash
kubectl -n learn-02 get pods -w --no-headers
```

In the second, run `scale`, watch new lines appear in the first, and stop the watch with Ctrl+C. Then return to two replicas:

```bash
kubectl -n learn-02 scale deploy/web --replicas=3
kubectl -n learn-02 rollout status deploy/web      # wait for the third pod
kubectl -n learn-02 scale deploy/web --replicas=2
kubectl -n learn-02 get pods                       # repeat until only 2 pods remain (the third is Terminating for a while)
```

An ordinary `get` is an HTTP request. The `-v=6` flag shows it and `limit=1` shows reading by pages:

```bash
kubectl -n learn-02 get pods -v=6 2>&1 >/dev/null | grep -o 'verb="GET" url="[^"]*pods[^"]*"'
MSYS_NO_PATHCONV=1 kubectl get --raw "/api/v1/namespaces/learn-02/pods?limit=1" | grep -o '"remainingItemCount":[0-9]*'
```

```text
verb="GET" url="https://127.0.0.1:PORT/api/v1/namespaces/learn-02/pods?limit=500"
"remainingItemCount":1
```

## Part 7. Owners of objects

```bash
kubectl -n learn-02 get pods -o custom-columns=NAME:.metadata.name,OWNER:.metadata.ownerReferences[0].kind
kubectl -n learn-02 get rs -o custom-columns=NAME:.metadata.name,OWNER:.metadata.ownerReferences[0].kind
```

```text
NAME                   OWNER
web-689b9bdbdd-24sgv   ReplicaSet
web-689b9bdbdd-7hpbd   ReplicaSet
NAME             OWNER
web-689b9bdbdd   Deployment
```

The chain is Deployment → ReplicaSet → Pod. Deleting an owner deletes the dependent objects too (we check it in the cleanup).

## Part 8. Version conflict

Read the record version, then send the object with the stale version `"1"`: the server must refuse.

```bash
kubectl -n learn-02 get deploy web -o jsonpath='{.metadata.resourceVersion}{"\n"}'
kubectl -n learn-02 get deploy web -o json | sed 's/"resourceVersion": "[0-9]*"/"resourceVersion": "1"/' | kubectl replace -f -
```

```text
Error from server (Conflict): error when replacing "STDIN": Operation cannot be fulfilled on deployments.apps "web": the object has been modified; please apply your changes to the latest version and try again
```

## Part 9. Permissions, API groups, leader election

```bash
kubectl auth can-i create pods -n learn-02                                       # yes
kubectl auth can-i get nodes --as=system:serviceaccount:learn-02:default         # no
MSYS_NO_PATHCONV=1 kubectl get --raw /apis | grep -o '"name":"[a-z.0-9-]*"' | head -4               # API groups
kubectl -n kube-system get lease                                                 # who holds the leader locks
```

## Part 10. How the data lies in etcd

etcd is reachable through `etcdctl` inside the `etcd-…` pod; client certificates are required. The keys of the Deployment and the pods:

```bash
MSYS_NO_PATHCONV=1 kubectl -n kube-system exec etcd-learn-control-plane -- etcdctl --cacert=/etc/kubernetes/pki/etcd/ca.crt --cert=/etc/kubernetes/pki/etcd/server.crt --key=/etc/kubernetes/pki/etcd/server.key get /registry/deployments/learn-02 --prefix --keys-only
MSYS_NO_PATHCONV=1 kubectl -n kube-system exec etcd-learn-control-plane -- etcdctl --cacert=/etc/kubernetes/pki/etcd/ca.crt --cert=/etc/kubernetes/pki/etcd/server.crt --key=/etc/kubernetes/pki/etcd/server.key get /registry/pods/learn-02 --prefix --keys-only
```

The value is not YAML: the first bytes show the `k8s\0` prefix and binary protobuf.

```bash
MSYS_NO_PATHCONV=1 kubectl -n kube-system exec etcd-learn-control-plane -- etcdctl --cacert=/etc/kubernetes/pki/etcd/ca.crt --cert=/etc/kubernetes/pki/etcd/server.crt --key=/etc/kubernetes/pki/etcd/server.key get /registry/deployments/learn-02/web --print-value-only | head -c 32 | od -c | head -2
```

```text
0000000   k   8   s  \0  \n 025  \n  \a   a   p   p   s   /   v   1 022
0000020  \n   D   e   p   l   o   y   m   e   n   t 022 ...
```

## Part 11. A finalizer and a stuck Terminating

```bash
kubectl -n learn-02 create configmap fin --from-literal=a=b
kubectl -n learn-02 patch configmap fin -p '{"metadata":{"finalizers":["example.com/block"]}}'
kubectl -n learn-02 delete configmap fin --wait=false          # returns at once, the object stays
kubectl -n learn-02 get configmap fin -o jsonpath='{.metadata.deletionTimestamp} {.metadata.finalizers}{"\n"}'
kubectl -n learn-02 patch configmap fin -p '{"metadata":{"finalizers":null}}'   # remove the finalizer by hand
kubectl -n learn-02 get configmap fin
```

```text
2026-11-22T16:02:41Z ["example.com/block"]
Error from server (NotFound): configmaps "fin" not found
```

The time will differ. A finalizer is removed by hand only when cleaning up external resources is not needed.

## Part 12. A pod bypassing the scheduler

```bash
kubectl -n learn-02 apply -f - <<'EOF'
apiVersion: v1
kind: Pod
metadata: {name: manual}
spec:
  nodeName: learn-control-plane
  containers: [{name: c, image: "nginx:1.29"}]
EOF
kubectl -n learn-02 wait --for=condition=Ready pod/manual --timeout=60s
kubectl -n learn-02 get events --field-selector involvedObject.name=manual -o custom-columns=REASON:.reason,SOURCE:.reportingComponent
```

```text
REASON    SOURCE
Pulled    kubelet
Created   kubelet
Started   kubelet
```

There is no `Scheduled` event: the pod went straight to the node, bypassing the scheduler.

## Cleaning up

Deleting the Deployment removes the ReplicaSet and pods (the garbage collector), deleting the namespace removes the rest. Check that both control plane manifests are in place:

```bash
kubectl -n learn-02 delete pod manual --now
kubectl -n learn-02 delete deployment web
kubectl -n learn-02 get rs,pods                  # No resources found (may take a few seconds)
kubectl delete namespace learn-02
MSYS_NO_PATHCONV=1 docker exec learn-control-plane ls /etc/kubernetes/manifests   # must list all four files
```

Next: the theory in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, then the [exercises](exercises.en.md) and the [quiz](quiz.en.md).
