---
title: "Practicum: 01 · The API and the reconciliation loop"
lang: en
track: kubernetes-operators
kind: module
doc: practice
slug: 01-api-and-controllers
part: 1
tags: [kubernetes, operator, controller, reconciliation, kubernetes-api]
versions: "Kubernetes 1.34"
status: draft
updated: 2027-01-02
---

# Practicum: 01 · The API and the reconciliation loop

🌐 [Русский](practice.ru.md) · **English**

Objects are created and changed through the API, and controllers fix the differences. It shows which of them does what and how the server settles disputes.

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments: do not type them. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

The kind cluster `learn` from the [Kubernetes practicum](../../../kubernetes/modules/03-local-cluster-and-kubectl/practice.en.md) is needed.

```bash
kubectl config use-context kind-learn                        # the learning cluster, not another one
kubectl create namespace learn-op1
kubectl config set-context --current --namespace=learn-op1
```

```text
Switched to context "kind-learn".
namespace/learn-op1 created
Context "kind-learn" modified.
```

## Part 1. Desired and actual

```bash
kubectl create deployment shop --image=nginx:1.29 --replicas=2
kubectl rollout status deployment/shop | tail -1
kubectl get deployment shop -o jsonpath='want={.spec.replicas} have={.status.readyReplicas}{"\n"}'
kubectl get rs,pods -o custom-columns='KIND:.kind,OWNER:.metadata.ownerReferences[0].kind'
```

```text
deployment.apps/shop created
deployment "shop" successfully rolled out
want=2 have=2
KIND         OWNER
ReplicaSet   Deployment
Pod          ReplicaSet
Pod          ReplicaSet
```

**Check:** you created one object. The Deployment controller created the ReplicaSet, and the ReplicaSet controller created the Pods.

## Part 2. A controller fixes things

```bash
kubectl delete pod -l app=shop --wait=false >/dev/null
kubectl rollout status deployment/shop | tail -1
RS=$(kubectl get rs -o name | head -1)
kubectl scale $RS --replicas=5; sleep 3
kubectl get $RS -o jsonpath='replicas={.spec.replicas}{"\n"}'
```

```text
deployment "shop" successfully rolled out
replicaset.apps/shop-bb79654b4 scaled
replicas=2
```

**Check:** the Pods were created again. The ReplicaSet edit was undone: the Deployment sets its number of copies.

## Part 3. Change numbers

```bash
V='generation={.metadata.generation} observed={.status.observedGeneration}{"\n"}'
kubectl get deployment shop -o jsonpath="$V"
kubectl label deployment shop team=core; kubectl get deployment shop -o jsonpath="$V"
kubectl scale deployment shop --replicas=3; sleep 1; kubectl get deployment shop -o jsonpath="$V"
```

```text
generation=1 observed=1
deployment.apps/shop labeled
generation=1 observed=1
deployment.apps/shop scaled
generation=2 observed=2
```

**Check:** `generation` grows only when `spec` changes, a label does not affect it. Once `observedGeneration` catches up, the controller has seen your edit.

## Part 4. Two authors

```bash
kubectl create configmap settings --from-literal=colour=red
kubectl get configmap settings -o yaml > old.yaml
kubectl patch configmap settings --type=merge -p '{"data":{"colour":"blue"}}'
sed -i 's/colour: red/colour: green/' old.yaml
kubectl replace -f old.yaml 2>&1 | grep -oE 'Conflict|the object has been modified'
kubectl get configmap settings -o jsonpath='{.data.colour}{"\n"}'
```

```text
configmap/settings created
configmap/settings patched
Conflict
the object has been modified
blue
```

**Check:** saving the old version was refused because of `resourceVersion`. An operator then reads the object again and retries.

## Part 5. Who owns a field

```bash
cm() { printf 'apiVersion: v1\nkind: ConfigMap\nmetadata: {name: shared}\ndata: {%s}\n' "$1"; }
cm 'size: "1"' | kubectl apply --server-side --field-manager=anna -f -
cm 'mode: fast' | kubectl apply --server-side --field-manager=bob -f -
cm 'size: "9"' | kubectl apply --server-side --field-manager=bob -f - 2>&1 | grep -oE 'conflict with .*'
kubectl get configmap shared -o jsonpath='{.data}{"\n"}'
```

```text
configmap/shared serverside-applied
configmap/shared serverside-applied
conflict with "anna": .data.size
{"mode":"fast","size":"1"}
```

**Check:** the authors change different fields and do not get in each other's way. Somebody else's field cannot be changed without `--force-conflicts`.

## Part 6. Watching for changes

```bash
kubectl get configmap settings -w --output-watch-events > events.txt & sleep 1
for c in one two; do kubectl patch configmap settings --type=merge -p "{\"data\":{\"colour\":\"$c\"}}" >/dev/null; done
kubectl delete configmap settings; sleep 1; kill $!; cat events.txt
```

```text
configmap "settings" deleted from learn-op1 namespace
EVENT      NAME       DATA   AGE
ADDED      settings   1      <age>
MODIFIED   settings   1      <age>
MODIFIED   settings   1      <age>
DELETED    settings   1      <age>
```

This is how controllers learn about changes: the server sends the events itself.

## Cleaning up

```bash
rm old.yaml events.txt
kubectl config set-context --current --namespace=default
kubectl delete namespace learn-op1
```

```text
Context "kind-learn" modified.
namespace "learn-op1" deleted
```

## Related materials

- [Overview](overview.en.md)
- [Basic theory](basics.en.md)
- [Advanced theory](advanced.en.md)
- [Expert theory](expert.en.md)
- [Exercises](exercises.en.md)
