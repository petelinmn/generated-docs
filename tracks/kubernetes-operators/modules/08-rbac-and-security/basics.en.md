---
title: "08 · RBAC and security: basics"
lang: en
track: kubernetes-operators
kind: module
doc: basics
slug: 08-rbac-and-security
part: 2
tags: [kubernetes, operator, rbac, security, pod-security]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 08 · RBAC and security: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 07](../07-status-and-events/basics.en.md) · **Time:** ~1.5 h

## What this module is about

`make run` starts the operator with the developer's permissions, usually those of an administrator. In a cluster the operator gets its own account, and everything not explicitly allowed ends with a `forbidden` error. By the end of the module you can:

- grant the operator exactly the permissions it needs;
- check them before deployment;
- run the container without root.

## The model: a key ring

The manager of a chain of tea stalls gets a key ring. The warehouse key is needed daily, the safe key never. If the ring is stolen, the damage is limited to what it opens. An operator's permissions are the same kind of ring.

```mermaid
flowchart LR
  P[operator Pod] --> SA[ServiceAccount]
  SA --> B[ClusterRoleBinding]
  B --> R[ClusterRole: list of permissions]
  P -->|request| API[API server]
  API -->|"is it in the role?"| R
```

| Object | Part in the scheme |
|---|---|
| `ServiceAccount` | the account on whose behalf the Pod acts |
| `Role`, `ClusterRole` | a list of permissions: API group, resource, verb |
| `RoleBinding`, `ClusterRoleBinding` | who is given the role |

**RBAC** (role-based access control) is covered in detail in the [Kubernetes track](../../../kubernetes/modules/10-namespaces-and-rbac/basics.en.md). What matters here: permissions only add up, there are no denying rules.

## Setup

The `teashop` project as it is after [module 07](../07-status-and-events/basics.en.md) and a development cluster where you are an administrator. Save the programs to `demo/main.go` and run `go run ./demo`.

## Permissions from markers

There are comments above `Reconcile`:

```go
// +kubebuilder:rbac:groups=shop.example.com,resources=teashops,verbs=get;list;watch
// +kubebuilder:rbac:groups=shop.example.com,resources=teashops/status,verbs=get;update;patch
// +kubebuilder:rbac:groups=apps,resources=deployments,verbs=get;list;watch;create;update;patch
// +kubebuilder:rbac:groups=events.k8s.io,resources=events,verbs=create;patch
```

`make manifests` turns them into a role file:

```bash
cat config/rbac/role.yaml
```

```text
---
apiVersion: rbac.authorization.k8s.io/v1
kind: ClusterRole
metadata:
  name: manager-role
rules:
- apiGroups:
  - apps
  resources:
  - deployments
  verbs:
  - create
  - get
  - list
  - patch
  - update
  - watch
- apiGroups:
  - events.k8s.io
  resources:
  - events
  verbs:
  - create
  - patch
- apiGroups:
  - shop.example.com
  resources:
  - teashops
  verbs:
  - get
  - list
  - watch
- apiGroups:
  - shop.example.com
  resources:
  - teashops/status
  verbs:
  - get
  - patch
  - update
```

Each rule matches a line of code:

| Code | Verbs needed |
|---|---|
| `r.Get` through the cache, `For`, `Owns` | `get`, `list`, `watch` |
| `CreateOrUpdate` | `create`, `update` |
| `r.Status().Patch` | `patch` on `teashops/status` |
| `r.Recorder.Eventf` | `create`, `patch` on `events` |

The manager's cache first lists the objects and then watches them. So even a single `Get` needs `list` and `watch`. The `status` subresource is a separate permission: the operator changes a shop's status but not its `spec`.

## Checking permissions

Create an account and give it the role:

```bash
kubectl create namespace teashop-system
kubectl create serviceaccount teashop-controller-manager -n teashop-system
kubectl apply -f config/rbac/role.yaml
kubectl create clusterrolebinding teashop-manager --clusterrole=manager-role \
  --serviceaccount=teashop-system:teashop-controller-manager
```

```text
namespace/teashop-system created
serviceaccount/teashop-controller-manager created
clusterrole.rbac.authorization.k8s.io/manager-role created
clusterrolebinding.rbac.authorization.k8s.io/teashop-manager created
```

The `--as` option asks the server on somebody else's behalf:

```bash
SA=system:serviceaccount:teashop-system:teashop-controller-manager
check() { printf '%-56s %s\n' "$*" "$(kubectl auth can-i "$@" --as=$SA -n default 2>/dev/null)"; }
check create deployments.apps
check delete deployments.apps
check get secrets
check update teashops.shop.example.com
check patch teashops.shop.example.com --subresource=status
```

```text
create deployments.apps                                  yes
delete deployments.apps                                  no
get secrets                                              no
update teashops.shop.example.com                         no
patch teashops.shop.example.com --subresource=status     yes
```

`delete` is missing on purpose: the cluster's garbage collector removes the Deployment by its owner reference ([module 06](../06-ownership-and-finalizers/basics.en.md)).

## Reconcile under another name

Checking verbs does not guarantee that nothing is forgotten. Running the pass itself with the operator's permissions is more reliable. The `Impersonate` field does for a program what `--as` does for `kubectl`:

```go
package main

import (
	"context"
	"fmt"

	appsv1 "k8s.io/api/apps/v1"
	corev1 "k8s.io/api/core/v1"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	"k8s.io/apimachinery/pkg/runtime"
	clientgoscheme "k8s.io/client-go/kubernetes/scheme"
	"k8s.io/client-go/tools/events"
	ctrl "sigs.k8s.io/controller-runtime"
	"sigs.k8s.io/controller-runtime/pkg/client"

	shopv1 "example.com/teashop/api/v1"
	"example.com/teashop/internal/controller"
)

func main() {
	ctx := context.Background()
	scheme := runtime.NewScheme()
	must(clientgoscheme.AddToScheme(scheme))
	must(shopv1.AddToScheme(scheme))

	cfg := ctrl.GetConfigOrDie()
	admin, err := client.New(cfg, client.Options{Scheme: scheme})
	must(err)
	cfg.Impersonate.UserName = "system:serviceaccount:teashop-system:teashop-controller-manager"
	operator, err := client.New(cfg, client.Options{Scheme: scheme})
	must(err)

	key := client.ObjectKey{Namespace: "default", Name: "rights"}
	metadata := metav1.ObjectMeta{Namespace: key.Namespace, Name: key.Name}
	_ = admin.Delete(ctx, &appsv1.Deployment{ObjectMeta: metadata})
	_ = admin.Delete(ctx, &shopv1.TeaShop{ObjectMeta: metadata})
	must(admin.Create(ctx, &shopv1.TeaShop{ObjectMeta: metadata, Spec: shopv1.TeaShopSpec{Image: "tea-shop:1.0"}}))

	r := &controller.TeaShopReconciler{Client: operator, Scheme: scheme, Recorder: events.NewFakeRecorder(10)}
	_, err = r.Reconcile(ctx, ctrl.Request{NamespacedName: key})
	fmt.Println("reconcile:", err)

	fmt.Println("list secrets:", operator.List(ctx, &corev1.SecretList{}))
	fmt.Println("delete deployment:", operator.Delete(ctx, &appsv1.Deployment{ObjectMeta: metadata}))
}

func must(err error) {
	if err != nil {
		panic(err)
	}
}
```

```text
reconcile: <nil>
list secrets: secrets is forbidden: User "system:serviceaccount:teashop-system:teashop-controller-manager" cannot list resource "secrets" in API group "" at the cluster scope
delete deployment: deployments.apps "rights" is forbidden: User "system:serviceaccount:teashop-system:teashop-controller-manager" cannot delete resource "deployments" in API group "apps" in the namespace "default"
```

The pass ended without errors: the permissions are sufficient. The last two requests are forbidden, and the server's message names everything needed for a fix: who, the verb, the resource, the group and the namespace. It translates directly into a marker, if the permission is really needed.

## A container without root

API permissions are half of the job. The other half is what the process may do on the node. The `restricted` security profile requires that a container does not run as root and cannot raise its privileges. Enable it for the operator's namespace and try to create an ordinary Pod. The file `plain.yaml`:

```yaml
apiVersion: v1
kind: Pod
metadata:
  name: plain
  namespace: teashop-system
spec:
  containers:
    - name: manager
      image: tea-operator:1.0
```

```bash
kubectl label namespace teashop-system pod-security.kubernetes.io/enforce=restricted --overwrite
kubectl apply -f plain.yaml || true
```

```text
namespace/teashop-system labeled
Error from server (Forbidden): error when creating "plain.yaml": pods "plain" is forbidden: violates PodSecurity "restricted:latest": allowPrivilegeEscalation != false (container "manager" must set securityContext.allowPrivilegeEscalation=false), unrestricted capabilities (container "manager" must set securityContext.capabilities.drop=["ALL"]), runAsNonRoot != true (pod or container "manager" must set securityContext.runAsNonRoot=true), seccompProfile (pod or container "manager" must set securityContext.seccompProfile.type to "RuntimeDefault" or "Localhost")
```

The server listed all violations. The fixed `safe.yaml`:

```yaml
apiVersion: v1
kind: Pod
metadata:
  name: safe
  namespace: teashop-system
spec:
  securityContext:
    runAsNonRoot: true
    seccompProfile:
      type: RuntimeDefault
  containers:
    - name: manager
      image: tea-operator:1.0
      securityContext:
        allowPrivilegeEscalation: false
        readOnlyRootFilesystem: true
        capabilities:
          drop: ["ALL"]
```

```bash
kubectl apply -f safe.yaml
```

```text
pod/safe created
```

The Kubebuilder manifest `config/manager/manager.yaml` already has these settings, and the `Dockerfile` runs the operator as user `65532` in an image without a shell. For more on profiles see the [Kubernetes security module](../../../kubernetes/modules/17-security/overview.en.md).

## When to use it

| Option | Fits | Does not fit |
|---|---|---|
| `ClusterRole` with exact rules | an operator for the whole cluster | — |
| `Role` in one namespace | an operator of one team | resources without a namespace |
| `cluster-admin` | never for a running operator | a quick way to "fix" `forbidden` |
| an asterisk `*` in verbs or resources | — | it also opens resources that do not exist yet |

## Try it yourself

1. Remove `list` and `watch` for `teashops` and run the operator in a cluster. What happens?

<details>
<summary>Answer</summary>


The cache cannot fill: the log repeats `forbidden … cannot list resource "teashops"`, and the manager exits when the cache sync times out (2 minutes by default).


</details>

2. The operator started to read a `ConfigMap` with `r.Get`. Which permissions to add?

<details>
<summary>Answer</summary>


`get;list;watch` on `configmaps` in the `""` group: reads go through the cache. If only one known object is needed, restrict the cache by name or read through `mgr.GetAPIReader()`; then `get` is enough.


</details>

3. Why did `check update teashops` return `no` although the operator changes the shop?

<details>
<summary>Answer</summary>


It changes only the `status` subresource, which is a separate permission. `spec` belongs to the user.


</details>

## Beginner mistakes

- ❌ Test the operator only with `make run` → ✅ run a pass with `Impersonate` or in a cluster.
- ❌ Grant `cluster-admin` after the first `forbidden` → ✅ read the message and add one verb.
- ❌ Edit `config/rbac/role.yaml` by hand → ✅ change the marker: `make manifests` overwrites the file.
- ❌ `get;list` on all `secrets` → ✅ a permission for a named `Secret` in your own namespace.

## Summary

- A Pod acts on behalf of a `ServiceAccount`; a role describes its permissions.
- Markers keep permissions next to the code that needs them.
- Reading through the cache takes `get`, `list` and `watch`.
- `can-i --as` and `Impersonate` find missing permissions before deployment.
- The operator's container passes the `restricted` profile.

## Next

The checks in this module were run by hand. How to turn them into tests that run on every change is covered in [module 09](../09-testing/overview.en.md).

## Related materials

- [Status and events](../07-status-and-events/overview.en.md)
- [Ownership and finalizers](../06-ownership-and-finalizers/overview.en.md)
- [Namespaces and RBAC](../../../kubernetes/modules/10-namespaces-and-rbac/overview.en.md)
- [Kubernetes security](../../../kubernetes/modules/17-security/overview.en.md)

## Sources

- [Using RBAC authorization](https://kubernetes.io/docs/reference/access-authn-authz/rbac/)
- [RBAC markers](https://book.kubebuilder.io/reference/markers/rbac.html)
- [Pod Security Standards](https://kubernetes.io/docs/concepts/security/pod-security-standards/)
