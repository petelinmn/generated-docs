---
title: "Practicum: 06 · Ownership and finalizers"
lang: en
track: kubernetes-operators
kind: module
doc: practice
slug: 06-ownership-and-finalizers
part: 2
tags: [kubernetes, operator, owner-references, finalizers, garbage-collection]
versions: "Kubernetes 1.34"
status: draft
updated: 2027-01-02
---

# Practicum: 06 · Ownership and finalizers

🌐 [Русский](practice.ru.md) · **English**

Ownership links and finalizers are set by hand, with no operator code, which shows what the cluster itself does.

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments: do not type them. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

The kind cluster `learn` from the [Kubernetes practicum](../../../kubernetes/modules/03-local-cluster-and-kubectl/practice.en.md) is needed.

```bash
kubectl config use-context kind-learn                        # the learning cluster, not another one
kubectl create namespace learn-op6
kubectl config set-context --current --namespace=learn-op6
```

```text
Switched to context "kind-learn".
namespace/learn-op6 created
Context "kind-learn" modified.
```

## Part 1. The owner

```bash
kubectl create configmap shop; U=$(kubectl get configmap shop -o jsonpath='{.metadata.uid}')
child() { printf 'apiVersion: v1\nkind: ConfigMap\nmetadata:\n  name: %s\n  ownerReferences:\n    - {apiVersion: v1, kind: ConfigMap, name: shop, uid: %s, blockOwnerDeletion: true}\n' "$1" "$2"; }
child page "$U" | kubectl apply -f -; child prices "$U" | kubectl apply -f -
kubectl delete configmap shop; sleep 3
kubectl get configmap --field-selector metadata.name!=kube-root-ca.crt
```

```text
configmap/shop created
configmap/page created
configmap/prices created
configmap "shop" deleted from learn-op6 namespace
No resources found in learn-op6 namespace.
```

**Check:** only the owner was deleted, the cluster garbage collector removed the rest.

## Part 2. Keeping the children

```bash
kubectl create configmap shop; U=$(kubectl get configmap shop -o jsonpath='{.metadata.uid}')
child page "$U" | kubectl apply -f -
kubectl delete configmap shop --cascade=orphan; sleep 2
kubectl get configmap page -o jsonpath='{.metadata.name} owners={.metadata.ownerReferences}{"\n"}'
```

```text
configmap/shop created
configmap/page created
configmap "shop" deleted from learn-op6 namespace
page owners=
```

## Part 3. A wrong uid

```bash
child lost 00000000-0000-0000-0000-000000000000 | kubectl apply -f -
for i in $(seq 1 30); do kubectl get configmap lost >/dev/null 2>&1 || { echo "removed by the garbage collector"; break; }; sleep 1; done
```

```text
configmap/lost created
removed by the garbage collector
```

**Check:** an object with a reference to a non-existent owner disappeared. So take the reference from an owner you have read, and do not write it by hand.

## Part 4. A finalizer

```bash
kubectl create configmap bucket
kubectl patch configmap bucket --type=merge -p '{"metadata":{"finalizers":["example.com/cleanup"]}}'
kubectl delete configmap bucket --wait=false
kubectl get configmap bucket -o jsonpath='deleting={.metadata.deletionTimestamp} finalizers={.metadata.finalizers}{"\n"}' | sed -E 's/=[0-9-]+T[0-9:]+Z/=<time>/'
```

```text
configmap/bucket created
configmap/bucket patched
configmap "bucket" deleted from learn-op6 namespace
deleting=<time> finalizers=["example.com/cleanup"]
```

**Check:** the object is marked for deletion but stays: the cluster waits for the operator to clean up external resources.

## Part 5. While the object is being deleted

```bash
kubectl patch configmap bucket --type=json -p '[{"op":"add","path":"/metadata/finalizers/-","value":"example.com/late"}]' 2>&1 | grep -oE 'Forbidden: .*'
kubectl create configmap bucket 2>&1 | grep -oE 'object is being deleted.*|already exists'
```

```text
Forbidden: no new finalizers can be added if the object is being deleted, found new finalizers []string{"example.com/late"}
object is being deleted: configmaps "bucket" already exists
```

## Part 6. The operator has finished

```bash
echo "external bucket removed"                                # an operator would do real work here
kubectl patch configmap bucket --type=json -p '[{"op":"remove","path":"/metadata/finalizers"}]'
kubectl get configmap bucket 2>&1 | head -1
```

```text
external bucket removed
configmap/bucket patched
Error from server (NotFound): configmaps "bucket" not found
```

> ⚠️ Verify: if you remove the finalizer of a stuck object by hand, the external resource is left without an owner. First find out why the operator did not do it.

## Part 7. A stuck namespace

```bash
kubectl create namespace learn-op6b
kubectl create configmap stuck -n learn-op6b
kubectl patch configmap stuck -n learn-op6b --type=merge -p '{"metadata":{"finalizers":["example.com/cleanup"]}}'
kubectl delete namespace learn-op6b --wait=false; sleep 8
kubectl get namespace learn-op6b -o jsonpath='{range .status.conditions[?(@.status=="True")]}{.type}: {.message}{"\n"}{end}'
kubectl patch configmap stuck -n learn-op6b --type=merge -p '{"metadata":{"finalizers":null}}'
kubectl wait --for=delete namespace/learn-op6b --timeout=60s && echo gone
```

```text
namespace/learn-op6b created
configmap/stuck created
configmap/stuck patched
namespace "learn-op6b" deleted
NamespaceContentRemaining: Some resources are remaining: configmaps. has 1 resource instances
NamespaceFinalizersRemaining: Some content in the namespace has finalizers remaining: example.com/cleanup in 1 resource instances
configmap/stuck patched
namespace/learn-op6b condition met
gone
```

**Check:** the namespace condition itself names the object and the finalizer that hold the deletion.

## Cleaning up

```bash
kubectl config set-context --current --namespace=default
kubectl delete namespace learn-op6
```

```text
Context "kind-learn" modified.
namespace "learn-op6" deleted
```

## Related materials

- [Overview](overview.en.md)
- [Basic theory](basics.en.md)
- [Advanced theory](advanced.en.md)
- [Expert theory](expert.en.md)
- [Exercises](exercises.en.md)
