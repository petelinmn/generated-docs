---
title: "Local cluster and kubectl: basics"
lang: en
track: kubernetes
kind: module
doc: basics
slug: 03-local-cluster-and-kubectl
part: 1
tags: [kind, kubectl, kubeconfig, context, namespace, manifest, pod, port-forward]
versions: "kind v0.34 (node image kindest/node:v1.37.0), kubectl 1.36.1, Kubernetes 1.37.0"
status: draft
updated: 2026-12-24
---

# Local cluster and kubectl: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/examples/) · [6. Tests](code/tests/)

**Prerequisites:** [01 · Containers and Docker](../01-containers/overview.en.md), [02 · Kubernetes architecture](../02-architecture/overview.en.md) · **Time:** ~2 h

**Practicum:** all commands of the module step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md). Here the commands are only mentioned.

## What this module is about

[Module 02](../02-architecture/basics.en.md) described what a cluster consists of. To work with it by hand, one needs a cluster of one's own that is not scary to break, and the command-line tool `kubectl`. The module solves a practical task: bring up a local kind cluster, understand how `kubectl` chooses a cluster and a namespace, and master the everyday cycle "describe an object in a manifest → apply → look → delete".

By the end of the module the reader can:

- create and delete a kind cluster and load a local image into it;
- switch safely between kubeconfig contexts;
- describe an object with a manifest and apply it repeatably through `apply`;
- look at state (`get`, `describe`, `logs`, `port-forward`) and select objects by labels.

## Why it matters

To try Kubernetes you need a cluster that you do not mind breaking. kind starts it on your machine: each node is a Docker container with a kubelet and containerd inside. You interact through `kubectl`.

## Installation

You need Docker, `kind` and `kubectl` (in the track, inside WSL2, see the [environment](../../overview.en.md#environment)).

```text
$ docker version --format 'client {{.Client.Version}} server {{.Server.Version}}'
client 29.6.1 server 29.6.1
$ kubectl version --client
Client Version: v1.36.1
$ kind version
kind v0.34.0-alpha+4530a2a5af91cd go1.27.4 windows/amd64
```

The binaries and installation methods are on the [kind](https://kind.sigs.k8s.io/docs/user/quick-start/#installation) and [kubectl](https://kubernetes.io/docs/tasks/tools/) pages. The kubectl version must differ from the cluster version by at most one minor version (see the [expert theory](expert.en.md#versions-and-compatibility)).

## Create a cluster

```text
$ kind create cluster --name learn
 ✓ Starting control-plane 🕹️
 ✓ Installing CNI 🔌
 ✓ Installing StorageClass 💾
 ✓ Waiting ≤ 3m0s for control-plane = Ready ⏳
 • Ready after 16s 💚
Set kubectl context to "kind-learn"
$ kubectl get nodes -o wide
NAME                  STATUS   ROLES           AGE   VERSION   INTERNAL-IP   OS-IMAGE                       CONTAINER-RUNTIME
learn-control-plane   Ready    control-plane   22s   v1.37.0   172.18.0.9    Debian GNU/Linux 13 (trixie)   containerd://2.3.4
```

The cluster name is `learn`, the node name is `learn-control-plane`. The node is a Docker container: `docker ps` shows `learn-control-plane`.

Listing and deleting clusters:

```bash
kind get clusters
kind delete cluster --name learn
```

## kubeconfig and contexts

**Code:** [`examples/05-kubeconfig.sh`](code/examples/05-kubeconfig.sh)

`kubectl` takes the API server address and credentials from a kubeconfig file (`~/.kube/config` by default). It has three lists:

| Section | What it stores |
|---|---|
| `clusters` | the API server address and the certificate authority certificate |
| `users` | credentials (a certificate, a token) |
| `contexts` | a binding "cluster + user + default namespace" |

A context is where and as whom kubectl acts right now:

```text
$ kubectl config get-contexts
CURRENT   NAME             CLUSTER          AUTHINFO         NAMESPACE
          docker-desktop   docker-desktop   docker-desktop
*         kind-learn       kind-learn       kind-learn
$ kubectl config use-context docker-desktop
Switched to context "docker-desktop".
```

> ⚠️ `kind create cluster` switches the current context to the new cluster. Before running a dangerous command (`delete`, `apply`), check `kubectl config current-context`.

To run one command in another context without switching, use the `--context` flag: `kubectl --context kind-learn get nodes`.

## Namespace

A namespace is a "folder" for cluster objects. We create one per module:

```bash
kubectl create namespace learn-03
kubectl -n learn-03 get pods            # -n selects the namespace for one command
```

If typing `-n` every time is tedious, the default namespace can be written into the context:

```text
$ kubectl config set-context kind-learn --namespace=learn-03
Context "kind-learn" modified.
$ kubectl get pods
```

Restore the default: `kubectl config set-context kind-learn --namespace=`. Clean up: `kubectl delete namespace learn-03` — deletes everything inside.

## The first manifest

**Code:** [`examples/01-pod.yaml`](code/examples/01-pod.yaml), [`examples/02-first-pod.sh`](code/examples/02-first-pod.sh)

A manifest is a YAML description of an object. A minimal Pod:

```yaml
apiVersion: v1
kind: Pod
metadata:
  name: hello
  labels:
    app: hello
spec:
  containers:
    - name: app
      image: hello:multi
      imagePullPolicy: IfNotPresent
      ports:
        - containerPort: 8080
```

Required fields of any object: `apiVersion`, `kind`, `metadata` (with `name`), and for most also `spec`. The `hello:multi` image is from [module 01](../01-containers/basics.en.md) (it lies locally in Docker). The cluster does not see it until we load it:

```text
$ kubectl -n learn-03 apply -f pod.yaml
pod/hello created
$ kubectl -n learn-03 get pod hello
NAME    READY   STATUS         RESTARTS   AGE
hello   0/1     ErrImagePull   0          12s
$ kubectl -n learn-03 describe pod hello
 …
 Warning  Failed  kubelet  Failed to pull image "hello:multi": failed to resolve reference "docker.io/library/hello:multi": pull access denied, repository does not exist or may require authorization
```

The kubelet went to Docker Hub for the image, where there is none. Let us load the image onto the node and recreate the pod:

```text
$ kind load docker-image hello:multi --name learn
$ kubectl -n learn-03 delete pod hello
$ kubectl -n learn-03 apply -f pod.yaml
$ kubectl -n learn-03 wait --for=condition=Ready pod/hello --timeout=60s
pod/hello condition met
```

## Basic commands

| Command | What it does |
|---|---|
| `kubectl get <type> [name]` | a list of objects; `-o wide` — more columns |
| `kubectl describe <type> <name>` | details and events of an object |
| `kubectl logs <pod>` | logs (the container's stdout) |
| `kubectl exec <pod> -- <command>` | run a command in a container |
| `kubectl port-forward pod/<name> port:port` | forward a port to your machine |
| `kubectl apply -f file.yaml` | create or update an object from a manifest |
| `kubectl delete -f file.yaml` / `delete <type> <name>` | delete |

Examples on our pod:

```text
$ kubectl -n learn-03 logs hello
listening on :8080
$ kubectl -n learn-03 port-forward pod/hello 18090:8080 &
$ curl -s localhost:18090
Hello from hello
```

In the reply the host name is `hello`: in Kubernetes a container's hostname equals the pod name. Port 8080 inside the pod appeared on `localhost:18090` of our machine.

```text
$ kubectl -n learn-03 get pod hello -o wide
NAME    READY   STATUS    IP            NODE
hello   1/1     Running   10.244.0.18   learn-control-plane
```

The `hello:multi` image is built on `scratch` and has no `sh`, so `kubectl exec` behaves like `docker exec` ([module 01](../01-containers/expert.en.md#gotcha-a-scratch-image-has-no-shell)):

```text
$ kubectl -n learn-03 exec hello -- sh
error: Internal error occurred: … OCI runtime exec failed: exec failed: unable to start container process: exec: "sh": executable file not found in $PATH
```

And if you call `exec` right after creating the pod, while the container is not yet running, the answer differs: `error: unable to upgrade connection: container not found ("app")`. Wait for `Running`.

## Labels

Objects have labels — key-value pairs. They are used to select objects (including by Services and Deployments):

```text
$ kubectl -n learn-03 label pod hello tier=backend
$ kubectl -n learn-03 get pods -l app=hello,tier=backend --show-labels
NAME    READY   STATUS    RESTARTS   AGE   LABELS
hello   1/1     Running   0          1s    app=hello,tier=backend
$ kubectl -n learn-03 get pods -l 'tier in (frontend)'
No resources found in learn-03 namespace.
```

## A scenario: repeatable application of a manifest

An online shop needs a Pod `web` with the label `app=shop`. The manifest is kept in a file and the commands are repeated at every change, so it is important that repeated execution is safe. The file `web.yaml`:

```yaml
apiVersion: v1
kind: Pod
metadata:
  name: web
  labels:
    app: shop
    tier: frontend
spec:
  containers:
    - name: nginx
      image: nginx:1.29
      imagePullPolicy: IfNotPresent
```

Applying, changing a label and comparing (the namespace `learn-s03` is created with `kubectl create namespace learn-s03`):

```text
$ kubectl -n learn-s03 apply -f web.yaml
pod/web created
$ kubectl -n learn-s03 apply -f web.yaml
pod/web unchanged
$ sed -i 's/tier: frontend/tier: edge/' web.yaml
$ kubectl -n learn-s03 diff -f web.yaml
-    tier: frontend
+    tier: edge
$ kubectl -n learn-s03 apply -f web.yaml
pod/web configured
$ kubectl -n learn-s03 create -f web.yaml
Error from server (AlreadyExists): error when creating "web.yaml": pods "web" already exists
$ kubectl -n learn-s03 get pods -l tier=edge --show-labels
NAME   READY   STATUS    RESTARTS   AGE   LABELS
web    1/1     Running   0          9s    app=shop,tier=edge
```

(in the `diff` output only the changed lines are kept; the `get pods` output is trimmed to the meaningful columns.)

### Walkthrough

- The first `apply` created the object (`created`), the second found no differences (`unchanged`). This very property — idempotence — makes `apply` fit for scripts and CI: the command can be run any number of times.
- `kubectl diff` shows the difference between the file and the state in the cluster before applying: one label changed. The habit of looking at `diff` before `apply` protects against unexpected edits.
- The third `apply` returned `configured`: the label was changed on the live Pod without recreation.
- `create` on an existing object gives `AlreadyExists`: it is not idempotent, so `apply` is used for repeatable actions.
- The selector `-l tier=edge` found the Pod by the new label. Labels are the basis of all links between objects (a Service selects Pods by them).
- Without `-n` the command works in the `default` namespace and reports `No resources found in default namespace.`; a search across all namespaces (`kubectl get pods -A -l app=shop`) finds the Pod in `learn-s03`.

## Limits on changing a Pod

Not everything can be changed on the fly. If a container is renamed in the manifest and `apply` is repeated, the API server answers with an error:

```text
The Pod "web" is invalid: spec: Forbidden: pod updates may not change fields other than `spec.containers[*].image`, `spec.initContainers[*].image`, `spec.activeDeadlineSeconds` ...
```

For a Pod it is allowed to change the image and a few service fields; the rest requires deleting and recreating. So in real work Pods are not edited but the description of a Deployment is changed, and it recreates the Pods itself ([module 05](../05-deployments/basics.en.md)).

Another technique is a "dry run": `kubectl run probe --image=nginx:1.29 --dry-run=client -o yaml` prints a manifest without creating an object. This gives a YAML blank that is then edited:

```text
apiVersion: v1
kind: Pod
metadata:
  labels:
    run: probe
  name: probe
spec:
  ...
```

## When to use what

| Task | Solution | Why |
|---|---|---|
| a one-off check | imperative commands (`kubectl run`, `create`) | fast, no file |
| repeatable deployment | `kubectl apply -f` and manifests in Git | idempotent, change history |
| see what will change | `kubectl diff -f` | the difference is visible before applying |
| get a YAML blank | `--dry-run=client -o yaml` | does not create an object |
| a local cluster for learning | kind (this module) | in containers, created in seconds |
| a cluster with several nodes and a load balancer | minikube, k3d, a cloud | other network and node capabilities |
| working with several clusters | contexts and `--context` | an explicit choice of target |

Analogues of local clusters: minikube (a virtual machine or a container), k3d (k3s in Docker), Docker Desktop (a built-in cluster, like `docker-desktop` in the list of contexts). kind comes up fastest and is good for tests but does not imitate a cloud load balancer.

## Try it yourself

1. Run `kubectl get pods` without `-n` in the namespace where the Pod was created. What comes back and why?
2. Run `kubectl apply -f web.yaml` twice. What does the second call write?
3. Rename the container in the manifest and apply. What does the API server answer?
4. Delete all the application's Pods with one command by label.

<details>
<summary>Answers</summary>

1. `No resources found in default namespace.`: without `-n` the namespace from the context is used, `default` by default.
2. `pod/web unchanged`: `apply` is idempotent.
3. `The Pod "web" is invalid: spec: Forbidden: pod updates may not change fields other than ...`: a container name cannot be changed, the Pod must be recreated.
4. `kubectl -n learn-s03 delete pod -l app=shop` prints `pod "web" deleted from learn-s03 namespace`; after that `get pods` writes `No resources found`. Cleanup: `kubectl delete namespace learn-s03`.

</details>

## Beginner mistakes

- ❌ Running a command in the wrong cluster → ✅ before dangerous commands check `kubectl config current-context`, use `--context` if needed.
- ❌ Forgetting the namespace → ✅ without `-n` the command works in `default` and "does not find" your objects.
- ❌ Expecting an image from local Docker to be visible to the cluster → ✅ `kind load docker-image` and an explicit tag.
- ❌ Editing an object and running `kubectl create` again → ✅ a repeated `create` gives `AlreadyExists`; use `apply` for repeatability.
- ❌ Leaving clusters and namespaces after experiments → ✅ `kubectl delete namespace learn-NN`, `kind delete cluster --name …`.

## Summary

- kind brings up a cluster in Docker containers; `kind create cluster`, `kind load docker-image`, `kind delete cluster` are the main commands.
- `kubectl` takes the address and credentials from kubeconfig; a context determines the cluster, the user and the namespace.
- Before dangerous commands check `kubectl config current-context`; `-n` and `--context` set the target explicitly.
- A manifest is applied through `apply` (idempotent), changes are viewed through `diff`; `create` must not be repeated.
- Labels and selectors (`-l`) link objects; in a Pod only the image changes on the fly.

**Next:** so far the Pod was created as a ready example. [Module 04](../04-pods/basics.en.md) covers the Pod in detail: the manifest, lifecycle phases, events, restarts and `CrashLoopBackOff`.

## Related materials

- Next: [advanced](advanced.en.md) — `apply` and `diff`, `explain`, several clusters
- Previous module: [02 · Kubernetes architecture](../02-architecture/overview.en.md)
- Containers and images: [01 · Containers and Docker](../01-containers/overview.en.md)
- Foundation: the [Linux track](../../../linux/overview.en.md)

## Sources

- [kind: Quick Start](https://kind.sigs.k8s.io/docs/user/quick-start/)
- [kind: Loading an image](https://kind.sigs.k8s.io/docs/user/quick-start/#loading-an-image-into-your-cluster)
- [Install kubectl](https://kubernetes.io/docs/tasks/tools/)
- [Organizing cluster access using kubeconfig](https://kubernetes.io/docs/concepts/configuration/organize-cluster-access-kubeconfig/)
- [kubectl: cheat sheet](https://kubernetes.io/docs/reference/kubectl/quick-reference/)
- [Labels and Selectors](https://kubernetes.io/docs/concepts/overview/working-with-objects/labels/)
- [Namespaces](https://kubernetes.io/docs/concepts/overview/working-with-objects/namespaces/)
