---
title: "Pod scheduling: basics"
lang: en
track: kubernetes
kind: module
doc: basics
slug: 18-scheduling
part: 3
tags: [scheduler, nodeselector, nodeaffinity, taints, tolerations, pending]
versions: "Kubernetes 1.37.0 (kind v0.34, 3 nodes), kubectl 1.36.1"
status: draft
updated: 2026-11-23
---

# Pod scheduling: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [04 · Pod](../04-pods/overview.en.md), [05 · Deployment](../05-deployments/overview.en.md) · **Time:** ~2 h

**Practicum:** all the commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md). Here commands are only mentioned.

All examples were run in kind (Kubernetes 1.37.0) on three nodes: `learn-control-plane`, `learn-worker`, `learn-worker2`; namespace `learn-18`. The nodes got labels with `kubectl label node learn-worker disk=ssd zone=a` and `kubectl label node learn-worker2 zone=b`.

## What this module is about

In modules 04–17 Pods landed on nodes without the reader's involvement: [module 02](../02-architecture/basics.en.md) named the scheduler (kube-scheduler) as the component that chooses a node, and [module 11](../11-probes-and-resources/basics.en.md) showed that it takes `requests` into account. Here the choice of node is brought under control: a database needs a fast disk, an agent is needed on every node, replicas of one service must not end up on one machine.

By the end of the module the reader can:

- set requirements for a node with `nodeSelector` and `nodeAffinity` (hard and soft);
- mark a node with a taint and allow a Pod to tolerate it (a toleration);
- read the cause of `Pending` from the `FailedScheduling` event;
- choose between a hard requirement and a preference.

## Why it matters

By default a pod can end up on any node with enough resources. Real tasks are harder: a database needs a fast disk, an agent needs a GPU, and replicas of one service should not be stacked on one node. Scheduling rules express these requirements in the manifest.

## How the scheduler chooses a node

`kube-scheduler` watches for pods without `spec.nodeName` and for each of them:

1. **Filters** the nodes: are there enough free `requests` (CPU, memory), do labels match, does a taint get in the way, and so on.
2. **Scores** the remaining ones and picks the best.
3. Writes the choice to `spec.nodeName` (binding). After that the kubelet of that node starts the pod.

If no node is left after filtering, the pod stays `Pending`, and the scheduler writes a `FailedScheduling` event with a per-node breakdown of reasons. This is the main diagnostic tool:

```text
$ kubectl -n learn-18 describe pod sel-bad
  Warning  FailedScheduling  15s   default-scheduler  0/3 nodes are available: 1 node(s) had untolerated taint(s), 2 node(s) didn't match Pod's node affinity/selector. preemption: 0/3 nodes are available: 3 Preemption is not helpful for scheduling.
```

Read it like this: of the three nodes one was rejected because of a taint (control-plane), two because the labels did not match.

## nodeSelector

The simplest rule: the pod goes only to nodes that have **all** the listed labels.

```yaml
apiVersion: v1
kind: Pod
metadata: {name: sel-ok}
spec:
  nodeSelector: {disk: ssd}
  containers: [{name: c, image: nginx:1.29}]
```

```text
$ kubectl -n learn-18 get pod sel-ok -o wide
NAME     READY   STATUS    NODE
sel-ok   1/1     Running   learn-worker
```

Look at node labels with `kubectl get nodes --show-labels`, set them with `kubectl label node <name> key=value`. If there are no suitable nodes (`nodeSelector: {disk: nvme}`), the pod stays `Pending` (see the example in the [overview](overview.en.md#minimal-example)).

## nodeAffinity

`nodeAffinity` does the same as `nodeSelector` but is more expressive: it has operators (`In`, `NotIn`, `Exists`, `DoesNotExist`, `Gt`, `Lt`) and two modes.

> ⚠️ Verify: the operators `NotIn`, `Exists`, `DoesNotExist`, `Gt`, `Lt` are taken from the documentation; only `In` was used in the experiments.

```yaml
affinity:
  nodeAffinity:
    requiredDuringSchedulingIgnoredDuringExecution:   # hard rule
      nodeSelectorTerms:
      - matchExpressions: [{key: zone, operator: In, values: [b]}]
    preferredDuringSchedulingIgnoredDuringExecution:  # a wish
    - weight: 50
      preference:
        matchExpressions: [{key: disk, operator: In, values: [nvme]}]
```

- **`required…`** — like `nodeSelector`: no suitable node means `Pending`. In the experiment the pod with `zone In [b]` landed on `learn-worker2`.
- **`preferred…`** — the scheduler adds weight to the score of matching nodes but does not forbid the others. In the experiment the pod with the wish `disk=nvme` (no such node) started calmly on `learn-worker`.
- The long name reads: "the requirement applies during scheduling and is **ignored during execution**". If the node labels change after the start, an already running pod does not move.

## Taints and tolerations

A **taint** is put on a node and repels pods that have no matching **toleration**.

```text
$ kubectl taint node learn-worker2 dedicated=gpu:NoSchedule
node/learn-worker2 tainted
```

Format: `key=value:effect`. The `NoSchedule` effect forbids **new** pods without a toleration from using the node. A pod with a toleration:

```yaml
spec:
  tolerations:
  - {key: dedicated, operator: Equal, value: gpu, effect: NoSchedule}
```

Experiment: two pods asked for the node `zone=b` (`learn-worker2`):

```text
$ kubectl -n learn-18 get pods -o wide
NAME       READY   STATUS    NODE
no-tol     0/1     Pending   <none>
with-tol   1/1     Running   learn-worker2
$ kubectl -n learn-18 describe pod no-tol
  Warning  FailedScheduling  … 0/3 nodes are available: 1 node(s) didn't match Pod's node affinity/selector, 2 node(s) had untolerated taint(s). …
```

Important: **a toleration only permits, it does not attract.** A pod with a toleration can land on any suitable node, including one without a taint. To pin a pod to a dedicated node, combine a taint (repels outsiders) and `nodeSelector` or affinity (attracts your own).

To remove a taint, use the same key with a minus: `kubectl taint node learn-worker2 dedicated=gpu:NoSchedule-`.

### The control-plane taint

The control-plane node in kind already has a taint:

```text
$ kubectl get node learn-control-plane -o jsonpath='{.spec.taints}'
[{"effect":"NoSchedule","key":"node-role.kubernetes.io/control-plane"}]
```

That is why ordinary pods do not land there, while system pods (kube-proxy, kindnet) and a [DaemonSet](../12-workloads/overview.en.md) with the right toleration do.

## A scenario: a disk requirement and a preference

A database of orders wants a node with a fast disk (the label `disk=ssd`). The manifest `sched.yaml` describes two candidates: `db-required` with a hard `nodeSelector` and `db-preferred` with a soft `nodeAffinity` preference (weight 100). The experiment was run in a single-node cluster `learn-control-plane`, which has no `disk` label:

```yaml
apiVersion: v1
kind: Pod
metadata: {name: db-required}
spec:
  nodeSelector: {disk: ssd}
  containers:
    - {name: app, image: busybox:1.37, imagePullPolicy: IfNotPresent, command: ["sleep", "3600"]}
---
apiVersion: v1
kind: Pod
metadata: {name: db-preferred}
spec:
  affinity:
    nodeAffinity:
      preferredDuringSchedulingIgnoredDuringExecution:
        - weight: 100
          preference:
            matchExpressions: [{key: disk, operator: In, values: [ssd]}]
  containers:
    - {name: app, image: busybox:1.37, imagePullPolicy: IfNotPresent, command: ["sleep", "3600"]}
```

```text
$ kubectl -n learn-18 apply -f sched.yaml
pod/db-required created
pod/db-preferred created
$ kubectl -n learn-18 get pods -o wide        # columns NAME, READY, STATUS, NODE
NAME           READY   STATUS    NODE
db-preferred   1/1     Running   learn-control-plane
db-required    0/1     Pending   <none>
$ kubectl -n learn-18 describe pod db-required | grep FailedScheduling
  Warning  FailedScheduling  8s  default-scheduler  0/1 nodes are available: 1 node(s) didn't match Pod's node affinity/selector. ...
$ kubectl label node learn-control-plane disk=ssd
node/learn-control-plane labeled
$ kubectl -n learn-18 get pods -o wide        # after 8 s
NAME           READY   STATUS    NODE
db-preferred   1/1     Running   learn-control-plane
db-required    1/1     Running   learn-control-plane
$ kubectl label node learn-control-plane disk-
node/learn-control-plane unlabeled
```

### Walkthrough

- `db-required` stayed `Pending` with `NODE <none>`: the hard requirement is met by no node, and the scheduler does not violate it. The `FailedScheduling` event from `default-scheduler` names the cause in human terms: `1 node(s) didn't match Pod's node affinity/selector`. The message pattern is "0/N nodes are available" and the reason of refusal for each node.
- `db-preferred` started on the same single node: a preference only raises the score of suitable nodes, and when there are none a Pod is placed wherever there is room. A soft rule cannot leave a Pod without a place.
- Adding the label `disk=ssd` immediately "woke up" the waiting Pod: the scheduler periodically reconsiders Pods in `Pending` and reacts to node changes, so nothing has to be recreated.
- The label was removed with `disk-` (a minus after the name deletes a label). Already running Pods stayed on the node: for rules with `IgnoredDuringExecution` in the name the check is done only at placement.
- This is how to choose between a requirement and a preference: if the application is unusable without the condition (a GPU), a hard rule is needed and readiness to tolerate `Pending`; if the condition is merely desirable (a fast disk speeds up but is not mandatory), a preference is needed.

## When to use what

| Task | Solution | Why |
|---|---|---|
| a Pod only on nodes with a label | `nodeSelector` | the simplest, a hard equality |
| conditions more complex than equality (`In`, `NotIn`, `Exists`) | `nodeAffinity` required | expressions over labels |
| desirable but not mandatory | `nodeAffinity` preferred | does not leave a Pod in `Pending` |
| nodes only for certain workloads (GPU, system) | a taint on the node and a toleration on Pods | the node repels strangers |
| replicas not on one node | `podAntiAffinity` or `topologySpreadConstraints` | resilience to losing a node |
| a Pod on every node | DaemonSet ([module 12](../12-workloads/basics.en.md)) | no scheduler needed |
| exact nodes by name | `nodeName` | bypasses the scheduler, use with care |

Comparison: a taint and a nodeSelector act in opposite directions. A `nodeSelector` is the Pod's initiative ("I want to go here"), a taint is the node's initiative ("I do not admit strangers"). Dedicated nodes need both: a taint closes the node to outsiders and a selector or affinity directs the right Pods there. In cloud clusters node pools with labels and taints play the same roles.

## Try it yourself

1. Change `db-preferred` to the hard rule `requiredDuringSchedulingIgnoredDuringExecution` on a node without the label. What will the status be?
2. What happens to a running `db-required` if the `disk` label is removed from the node?
3. How to understand why a Pod is `Pending` without going onto nodes?

<details>
<summary>Answers</summary>

1. `Pending` with a `FailedScheduling` event: the hard rule is not met on any node, as with `db-required`.
2. Nothing: the Pod keeps running because the check is `IgnoredDuringExecution` in the name; in this experiment the label was removed after both Pods started and both stayed `Running`.
3. `kubectl describe pod <name>`: the `Events` section contains `FailedScheduling` and the reason for each node.

</details>

## Beginner mistakes

- ❌ Expecting a toleration to "attract" a pod to a tainted node → ✅ add `nodeSelector` or affinity.
- ❌ Not reading `FailedScheduling` and guessing → ✅ `kubectl describe pod`: the event lists reasons per node.
- ❌ A typo in a label value (`ssd ` or `SSD`) → ✅ labels are case-sensitive; compare with `kubectl get nodes --show-labels`.
- ❌ Hard rules on all pods → ✅ `preferred…` where a wish is enough.
- ❌ Assuming pods will move after node labels change → ✅ `IgnoredDuringExecution`: running pods stay in place.

## Summary

- The scheduler chooses a node for a Pod without `nodeName`, taking `requests`, labels, taints and placement rules into account.
- `nodeSelector` and `required` affinity are hard conditions: if unmet, a Pod stays `Pending`; `preferred` ones are soft and only affect the score.
- A taint repels Pods from a node, a toleration lets them stay; dedicated nodes need a taint and a selector together.
- The cause of `Pending` is given in the `FailedScheduling` event and in `describe pod`.
- `IgnoredDuringExecution` rules are checked only at placement, running Pods are not evicted.

**Next:** the built-in objects have sufficed so far, but platforms extend the API with their own types. [Module 19](../19-crd-and-operators/basics.en.md) shows CRDs and operators.

## Related materials

- Next: [advanced theory](advanced.en.md) — antiAffinity, topology spread, priorities, drain
- Pod and its lifecycle: [04 · Pod](../04-pods/overview.en.md)
- Requests as scheduler input: [11 · Probes and resources](../11-probes-and-resources/overview.en.md)
- DaemonSet and tolerations: [12 · Other workloads](../12-workloads/overview.en.md)

## Sources

- [Assigning Pods to Nodes](https://kubernetes.io/docs/concepts/scheduling-eviction/assign-pod-node/)
- [Taints and Tolerations](https://kubernetes.io/docs/concepts/scheduling-eviction/taint-and-toleration/)
- [Kubernetes Scheduler](https://kubernetes.io/docs/concepts/scheduling-eviction/kube-scheduler/)
