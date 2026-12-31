---
title: "01 · The API and the reconciliation loop: basics"
lang: en
track: kubernetes-operators
kind: module
doc: basics
slug: 01-api-and-controllers
part: 1
tags: [kubernetes, operator, controller, reconciliation, kubernetes-api]
versions: "Kubernetes 1.38, Go 1.27"
status: draft
updated: 2026-12-30
---

# 01 · The API and the reconciliation loop: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Kubernetes architecture](../../../kubernetes/modules/02-architecture/basics.en.md), [Deployment](../../../kubernetes/modules/05-deployments/basics.en.md), [CRDs and operators](../../../kubernetes/modules/19-crd-and-operators/basics.en.md) · **Time:** ~1.5 h

## What this module is about

"Tea Stall" is deployed to Kubernetes, and part of its maintenance is repeated by hand. An operator has to do it itself. Before writing code, the model all of Kubernetes works by has to be understood. By the end of the module the reader can:

- read an API object and tell `metadata`, `spec`, `status` apart;
- explain what a controller does;
- write idempotent reconciliation.

## Model: a thermostat

A thermostat is given a temperature and switches heating on and off by itself. It does not need to know why it got colder: comparing the desired with the actual is enough.

```mermaid
flowchart LR
  U["user"] -->|"spec"| API["API server (etcd)"]
  API -->|"watch"| C["controller"]
  C -->|"create / update / delete"| API
  C -->|"status"| API
```

This repeating loop is called **reconciliation**, and the program performing it a **controller**. An **operator** is a controller with its own resource types and knowledge of a particular application.

## An object

| Part | Contents | Written by |
|---|---|---|
| `apiVersion`, `kind` | the type | the client |
| `metadata` | name, namespace, labels, `uid`, `resourceVersion`, `generation` | client and server |
| `spec` | the desired state | the user |
| `status` | the observed state | the controller |

## An API without controllers

Experiments need no cluster: **envtest** from controller-runtime runs only `etcd` and `kube-apiserver`.

```bash
go run sigs.k8s.io/controller-runtime/tools/setup-envtest@release-0.25 use -p path
```

The command downloads the binaries and prints the path to them. The outputs of the track were obtained on such a server, version 1.38. The same commands work in a kind cluster, but there controllers change the objects at once.

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: shop
  labels:
    app: shop
spec:
  replicas: 3
  selector:
    matchLabels:
      app: shop
  template:
    metadata:
      labels:
        app: shop
    spec:
      containers:
        - name: web
          image: nginx:1.29
```

```bash
kubectl delete deployment shop --ignore-not-found > /dev/null
kubectl apply -f shop.yaml
kubectl get deployment shop -o jsonpath='spec.replicas={.spec.replicas} generation={.metadata.generation}{"\n"}'
kubectl get deployment shop -o jsonpath='status={.status}{"\n"}'
kubectl get pods
```

```text
deployment.apps/shop created
spec.replicas=3 generation=1
status={}
No resources found in default namespace.
```

Walkthrough:

- The object is accepted and got a `generation`.
- `status` is empty and there are no pods: there is nobody to carry out the desire. In a real cluster the Deployment and ReplicaSet controllers do it.

All of this is an ordinary HTTP API:

```bash
MSYS_NO_PATHCONV=1 kubectl get --raw /apis/apps/v1 | grep -o '"name":"deployments[^"]*"'
MSYS_NO_PATHCONV=1 kubectl get --raw /api/v1/namespaces/default | grep -o '"kind":"[A-Za-z]*"'
```

```text
"name":"deployments"
"name":"deployments/scale"
"name":"deployments/status"
"kind":"Namespace"
```

## Level, not event

```go
package main

import (
	"fmt"
	"slices"
)

type Shop struct{ Replicas int } // desired state (spec)

type Cluster struct {
	pods []string
	next int
}

// Reconcile looks at the current level, not at what has happened.
func Reconcile(desired Shop, c *Cluster) {
	for len(c.pods) < desired.Replicas {
		c.next++
		c.pods = append(c.pods, fmt.Sprintf("web-%d", c.next))
		fmt.Println("  create", c.pods[len(c.pods)-1])
	}
	for len(c.pods) > desired.Replicas {
		fmt.Println("  delete", c.pods[len(c.pods)-1])
		c.pods = c.pods[:len(c.pods)-1]
	}
}

func main() {
	cluster := &Cluster{}
	shop := Shop{Replicas: 2}

	fmt.Println("first run")
	Reconcile(shop, cluster)

	fmt.Println("a pod died")
	cluster.pods = slices.Delete(cluster.pods, 0, 1)
	Reconcile(shop, cluster)

	fmt.Println("nothing changed")
	Reconcile(shop, cluster)

	fmt.Println("two edits happened, only the last one matters")
	shop.Replicas = 5
	shop.Replicas = 1
	Reconcile(shop, cluster)
	fmt.Println(cluster.pods)
}
```

```text
first run
  create web-1
  create web-2
a pod died
  create web-3
nothing changed
two edits happened, only the last one matters
  delete web-3
[web-2]
```

Walkthrough:

- The function receives only the desired and the actual.
- The death of a pod was repaired by the same code as the first run.
- A repeated call without changes does nothing — that is **idempotency**.
- The controller did not see the intermediate value 5 and did not need to.

Reacting to events ("a pod was deleted — create one") breaks when an event is missed: the controller was restarting or the connection dropped.

## When to use

**An operator fits** when operations require decisions: upgrade order, restoring from a backup, switching roles.

**It does not fit** when applying manifests is enough.

| Tool | What it does | After installation |
|---|---|---|
| Helm, Kustomize | produce manifests | nothing watches |
| GitOps | keeps the cluster equal to the repository | watches manifests |
| Operator | runs your own logic | watches the meaning |

## Try it yourself

<details>
<summary>What does `Reconcile` from the example do with `Replicas = 0`?</summary>


Deletes all pods: the level is zero.


</details>

<details>
<summary>Why is `status` not kept in `spec`?</summary>


They are written by different actors with different rights; updating the status must not change the desired state.


</details>

## Beginner mistakes

- ❌ "Create" without checking whether it exists → ✅ compare and create what is missing.
- ❌ Keeping state in the controller's memory → ✅ read it from the cluster.
- ❌ Waiting inside reconciliation → ✅ come back later.
- ❌ Writing the observed into `spec` → ✅ into `status`.

## Summary

- The API stores intentions, controllers carry them out.
- Reconciliation looks at the level.
- Idempotency is mandatory.

**Next:** how a Go program reads objects and learns about changes — [module 02](../02-client-go/overview.en.md).

## Related materials

- [CRDs and operators](../../../kubernetes/modules/19-crd-and-operators/overview.en.md)
- [Kubernetes architecture](../../../kubernetes/modules/02-architecture/overview.en.md)
- [Deployments](../../../kubernetes/modules/05-deployments/overview.en.md)
- [Synchronisation and context](../../../golang/modules/10-synchronization-and-context/overview.en.md)

## Sources

- [Objects in Kubernetes](https://kubernetes.io/docs/concepts/overview/working-with-objects/)
- [Controllers](https://kubernetes.io/docs/concepts/architecture/controller/)
- [envtest](https://book.kubebuilder.io/reference/envtest.html)
