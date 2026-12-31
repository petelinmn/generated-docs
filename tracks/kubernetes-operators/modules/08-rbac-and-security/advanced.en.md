---
title: "08 · RBAC and security: advanced"
lang: en
track: kubernetes-operators
kind: module
doc: advanced
slug: 08-rbac-and-security
part: 2
tags: [kubernetes, operator, rbac, security, pod-security]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 08 · RBAC and security: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic theory](basics.en.md) · **Time:** ~40 min

## An operator of one namespace

Restricting an operator takes two things: a `Role` instead of a `ClusterRole`, and a cache that does not ask for a cluster-wide list.

```go
package main

import (
	"context"
	"fmt"
	"time"

	"github.com/go-logr/logr"
	corev1 "k8s.io/api/core/v1"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	ctrl "sigs.k8s.io/controller-runtime"
	"sigs.k8s.io/controller-runtime/pkg/cache"
	"sigs.k8s.io/controller-runtime/pkg/client"
	metricsserver "sigs.k8s.io/controller-runtime/pkg/metrics/server"
)

func main() {
	ctx, cancel := context.WithTimeout(context.Background(), 20*time.Second)
	defer cancel()
	mgr, err := ctrl.NewManager(ctrl.GetConfigOrDie(), ctrl.Options{
		Logger:  logr.Discard(),
		Metrics: metricsserver.Options{BindAddress: "0"},
		Cache: cache.Options{
			DefaultNamespaces: map[string]cache.Config{"teashop-system": {}},
		},
	})
	must(err)
	go func() { must(mgr.Start(ctx)) }()
	mgr.GetCache().WaitForCacheSync(ctx)

	for _, namespace := range []string{"teashop-system", "default"} {
		_ = mgr.GetClient().Create(ctx, &corev1.ConfigMap{
			ObjectMeta: metav1.ObjectMeta{Namespace: namespace, Name: "prices"},
		})
	}
	time.Sleep(time.Second)
	for _, namespace := range []string{"teashop-system", "default"} {
		var list corev1.ConfigMapList
		err := mgr.GetClient().List(ctx, &list, client.InNamespace(namespace))
		fmt.Println(namespace, len(list.Items), err)
	}
}

func must(err error) {
	if err != nil {
		panic(err)
	}
}
```

```text
teashop-system 1 <nil>
default 0 unable to list: default because of unknown namespace for the cache
```

In the second namespace the object was created (the program runs with administrator permissions), but the cache refused to read it: it does not track that namespace. Without `DefaultNamespaces` the cache would request a cluster-wide list and get `forbidden` with only a `Role`.

The marker `+kubebuilder:rbac:…,namespace=teashop-system` generates a `Role` instead of a `ClusterRole`.

## Hidden paths to other permissions

| Permission | What it really gives |
|---|---|
| creating Pods or Deployments | running a container with any `serviceAccountName` of that namespace and any of its `Secret` objects |
| `create` on `serviceaccounts/token` | obtaining another account's token |
| `escalate` or `bind` on roles | granting yourself more permissions |
| `impersonate` | acting on somebody else's behalf |
| `get`, `list` on `secrets` | reading tokens and passwords; `list` returns the content too |

An operator that creates a Deployment from a user's description hands part of its permissions to the user. If a shop lets one set `serviceAccountName`, anyone who can create a shop runs a container under another account. Do not carry such fields over from `spec` without a check.

## Roles created by the operator

The server does not let you grant permissions you do not hold yourself:

```bash
kubectl create clusterrole role-maker --verb=create,get --resource=roles.rbac.authorization.k8s.io > /dev/null
kubectl create clusterrolebinding role-maker --clusterrole=role-maker --user=maker > /dev/null
kubectl create role secret-reader --verb=get --resource=secrets --as=maker || true
```

```text
Error from server (Forbidden): roles.rbac.authorization.k8s.io "secret-reader" is forbidden: user "maker" (groups=["system:authenticated"]) is attempting to grant RBAC permissions not currently held:
{APIGroups:[""], Resources:["secrets"], Verbs:["get"]}
```

An operator that creates roles must itself have all those permissions or the `escalate` verb. It is better to prepare a `ClusterRole` in advance and allow `bind` on it by name (`resourceNames`).

## Secrets

- For `Secret` objects give the cache a namespace or a label, or disable caching of the type (`client.CacheOptions.DisableFor`): otherwise all secrets of the cluster end up in the operator's memory.
- `resourceNames` restricts `get`, `update`, `delete` by name; for `list` and `watch` the request must contain a `metadata.name=…` selector, and for `create` the restriction does not work.

## Metrics and network

Kubebuilder serves metrics over HTTPS and checks the caller through `TokenReview` and `SubjectAccessReview`; hence the `metrics-auth-role`. Permission to read metrics comes from `metrics-reader`. The `config/network-policy` folder restricts who can connect to the port.

## Related materials

- [Status and events](../07-status-and-events/overview.en.md)
- [Ownership and finalizers](../06-ownership-and-finalizers/overview.en.md)
- [Namespaces and RBAC](../../../kubernetes/modules/10-namespaces-and-rbac/overview.en.md)
- [Kubernetes security](../../../kubernetes/modules/17-security/overview.en.md)

## Sources

- [Role based access control good practices](https://kubernetes.io/docs/concepts/security/rbac-good-practices/)
- [cache.Options](https://pkg.go.dev/sigs.k8s.io/controller-runtime@v0.25.3/pkg/cache#Options)
- [Metrics in Kubebuilder](https://book.kubebuilder.io/reference/metrics.html)
