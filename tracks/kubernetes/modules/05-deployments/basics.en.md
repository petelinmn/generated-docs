---
title: "Deployment and ReplicaSet: basics"
lang: en
track: kubernetes
kind: module
doc: basics
slug: 05-deployments
part: 1
tags: [deployment, replicaset, scaling, rollout, rollback, pod-template-hash]
versions: "Kubernetes 1.37.0 (kind v0.34), kubectl 1.36.1"
status: draft
updated: 2026-12-24
---

# Deployment and ReplicaSet: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/examples/) · [6. Tests](code/tests/)

**Prerequisites:** [04 · Pod](../04-pods/overview.en.md) · **Time:** ~2 h

**Practicum:** all the commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md). Here commands are only mentioned.

All examples were run in kind (Kubernetes 1.37.0), namespace `learn-05`: `kubectl create namespace learn-05`.

## What this module is about

[Module 04](../04-pods/basics.en.md) showed that nobody restores or scales a single Pod. A Deployment solves this: it describes the desired number of copies of an application and a Pod template, and a controller maintains this state and updates versions without stopping the service.

By the end of the module the reader can:

- describe a Deployment and explain the chain Deployment → ReplicaSet → Pod;
- scale an application and update the image with a rolling update;
- set `maxSurge` and `maxUnavailable` and explain their effect on a failed update;
- roll back a version and read the revision history.

## Why it matters

A single pod does not come back if it is deleted or its node fails. An application must run in several replicas and be updated without downtime. A Deployment solves both tasks: you describe which image and how many copies are needed, and Kubernetes maintains that state and can change it gradually.

## The Deployment manifest

**Code:** [`examples/01-web.yaml`](code/examples/01-web.yaml)

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: web
spec:
  replicas: 3
  selector:
    matchLabels:
      app: web
  template:
    metadata:
      labels:
        app: web
    spec:
      containers:
        - name: nginx
          image: nginx:1.28
          ports:
            - containerPort: 80
```

- `replicas` — how many pods are needed.
- `selector.matchLabels` — by which labels the Deployment finds "its" pods.
- `template` — the pod template: everything that is in the `spec` of an ordinary pod (the image, ports, variables).
- The labels `template.metadata.labels` must match `selector`.

```text
$ kubectl -n learn-05 apply -f web.yaml
deployment.apps/web created
$ kubectl -n learn-05 rollout status deploy/web
deployment "web" successfully rolled out
```

## Deployment, ReplicaSet and pods

```text
$ kubectl -n learn-05 get deploy,rs,pods -L pod-template-hash
NAME                  READY  UP-TO-DATE  AVAILABLE  AGE
deployment.apps/web   3/3    3           3          88s

NAME                           DESIRED  CURRENT  READY  AGE
replicaset.apps/web-6d8567df8  3        3        3      88s

NAME                     READY  STATUS   RESTARTS  AGE
pod/web-6d8567df8-bqbpd  1/1    Running  0         88s
pod/web-6d8567df8-fjvhm  1/1    Running  0         88s
pod/web-6d8567df8-n9kgg  1/1    Running  0         88s
```

The Deployment created the ReplicaSet `web-6d8567df8`, and it created three pods. A ReplicaSet name consists of the Deployment name and the pod template hash (`6d8567df8`); a pod name consists of the ReplicaSet name and a random suffix. The hash is also recorded in the label `pod-template-hash`.

The Deployment columns:

| Column | Meaning |
|---|---|
| `READY` | ready pods / desired |
| `UP-TO-DATE` | pods with the current template |
| `AVAILABLE` | pods available to users |

The default values that Kubernetes filled in itself:

```text
$ kubectl -n learn-05 get deploy web -o jsonpath='strategy={.spec.strategy}{"\n"}revHist={.spec.revisionHistoryLimit} progressDeadline={.spec.progressDeadlineSeconds}{"\n"}'
strategy={"rollingUpdate":{"maxSurge":"25%","maxUnavailable":"25%"},"type":"RollingUpdate"}
revHist=10 progressDeadline=600
```

## Scaling

```text
$ kubectl -n learn-05 scale deploy/web --replicas=5
deployment.apps/web scaled
$ kubectl -n learn-05 get deploy web --no-headers | awk '{print $2}'
3/5
```

Right after the command `READY 3/5`: the missing pods are still starting. Editing `replicas` in the manifest and running `apply` gives the same result. Scaling neither recreates the existing pods nor creates a new ReplicaSet.

## Updating the image

The `kubectl set image` command changes the pod template:

```text
$ kubectl -n learn-05 set image deploy/web nginx=nginx:1.29
$ kubectl -n learn-05 rollout status deploy/web
Waiting for deployment "web" rollout to finish: 1 out of 3 new replicas have been updated...
Waiting for deployment "web" rollout to finish: 2 out of 3 new replicas have been updated...
Waiting for deployment "web" rollout to finish: 1 old replicas are pending termination...
deployment "web" successfully rolled out
```

The format `nginx=nginx:1.29` is `container-name=image`. Changing the template gave a new hash and a new ReplicaSet; the old ReplicaSet shrank to zero replicas but stayed for rollback:

```text
$ kubectl -n learn-05 get rs
NAME            DESIRED   CURRENT   READY
web-6d8567df8   0         0         0
web-c5748c689   3         3         3
```

(the AGE column is omitted). In the declarative style you edit the image in YAML and run `apply`: the result is the same.

## Rollback

```text
$ kubectl -n learn-05 rollout undo deploy/web
deployment.apps/web rolled back
$ kubectl -n learn-05 rollout status deploy/web
deployment "web" successfully rolled out
$ kubectl -n learn-05 get deploy web -o jsonpath='{.spec.template.spec.containers[0].image}{"\n"}'
nginx:1.28
```

`rollout undo` returns the template of the previous revision. History and rollback to a specific revision are in [advanced](advanced.en.md#history-of-revisions-and-rollback).

> ⚠️ After a rollback `kubectl` may warn: `resource deployments/web was previously managed with 'kubectl apply'. Rolling back will not update the kubectl.kubernetes.io/last-applied-configuration annotation`. If you keep manifests in Git, after a rollback bring the file in line with the cluster, otherwise the next `apply` will bring back the old version.

## Self-healing

The ReplicaSet watches the number of pods: a deleted pod appears again ([module 02](../02-architecture/basics.en.md#self-healing)). So to stop an application, reduce `replicas` (`--replicas=0`) or delete the Deployment.

```bash
kubectl -n learn-05 delete deploy web       # deletes both the ReplicaSet and the pods
kubectl delete namespace learn-05           # remove everything
```

## A scenario: a failed shop release

The `shop` service runs in three replicas. The team releases a new version, but the image tag has a typo. Customers must notice nothing, and the rollback must take seconds. The manifest `shop.yaml` (`maxUnavailable: 0` forbids removing a working replica until a new one is ready; `readinessProbe` reports when a replica is ready to accept traffic, more in [module 11](../11-probes-and-resources/basics.en.md)):

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: shop
spec:
  replicas: 3
  selector:
    matchLabels:
      app: shop
  strategy:
    rollingUpdate:
      maxSurge: 1
      maxUnavailable: 0
  template:
    metadata:
      labels:
        app: shop
    spec:
      containers:
        - name: nginx
          image: nginx:1.28
          imagePullPolicy: IfNotPresent
          readinessProbe:
            httpGet: {path: /, port: 80}
            periodSeconds: 2
```

```text
$ kubectl -n learn-s05 apply -f shop.yaml
deployment.apps/shop created
$ kubectl -n learn-s05 rollout status deploy/shop
deployment "shop" successfully rolled out
$ kubectl -n learn-s05 set image deploy/shop nginx=nginx:1.99-nope
$ kubectl -n learn-s05 rollout status deploy/shop --timeout=5s
error: timed out waiting for the condition
$ kubectl -n learn-s05 get pods
(3 Pod'а 1/1 Running, 1 Pod 0/1 ImagePullBackOff)
$ kubectl -n learn-s05 get deploy shop
NAME   READY   UP-TO-DATE   AVAILABLE   AGE
shop   3/3     1            3           28s
$ kubectl -n learn-s05 rollout undo deploy/shop
deployment.apps/shop rolled back
$ kubectl -n learn-s05 get deploy shop -o jsonpath='{.spec.template.spec.containers[0].image}'
nginx:1.28
```

(the `get pods` line is paraphrased: the real output has Pod names and ages.)

### Walkthrough

- The new ReplicaSet created one Pod, but the image `nginx:1.99-nope` does not exist: the Pod got stuck in `ImagePullBackOff` and did not become ready. `rollout status` waits for completion and ends with an error on timeout — in CI this is a signal to stop the release.
- Thanks to `maxUnavailable: 0` the three old Pods stayed `Running`: the Deployment does not remove a working replica until the new one is ready. The columns show `READY 3/3` and `AVAILABLE 3` at `UP-TO-DATE 1`: the service is fully available though the update is not finished. Customers noticed nothing.
- `maxSurge: 1` allowed one extra replica above three (the fourth Pod is the stuck one).
- `rollout undo` returned the image `nginx:1.28` and removed the failed Pod; the three working replicas stayed in place, with no need to restart them.
- Without a readiness probe the cluster would consider a new Pod ready as soon as the container starts; here the image was not pulled at all, and protection would work without it. The probe matters when a container starts but the application inside does not answer.

## Revision history

Every change of the Pod template creates a revision. After the failed update and the rollback `kubectl rollout history deploy/shop` shows revisions 1 and 2. A peculiarity of rolling back: the revision returned to gets a **new number**. After scaling to five replicas (`kubectl scale deploy/shop --replicas=5`, status `5/5`), a cause annotation and another rollback the history looked like this:

```text
$ kubectl -n learn-s05 annotate deploy/shop kubernetes.io/change-cause="rollback to 1.28"
$ kubectl -n learn-s05 rollout history deploy/shop
REVISION  CHANGE-CAUSE
2         <none>
3         rollback to 1.28
```

Revision 1 disappeared: it matched the template that was rolled back to and became revision 3. The `CHANGE-CAUSE` column is filled by the annotation `kubernetes.io/change-cause`; without it the history shows `<none>` and it is hard to tell what changed. Scaling (`replicas`) does not create a new revision: only the number of copies changes, not the template.

Be careful with a rollback to a specific revision: `kubectl rollout undo deploy/shop --to-revision=2` returned the image `nginx:1.99-nope` because revision 2 is the failed version. Before a rollback look at a revision's content: `kubectl rollout history deploy/shop --revision=2`. The number of stored revisions is limited by `revisionHistoryLimit` (10 by default).

## When to use what

| Task | Object | Why |
|---|---|---|
| a stateless service, replicas and updates needed | Deployment | rolling update, rollback |
| a service with stable names and disks | StatefulSet ([module 12](../12-workloads/basics.en.md)) | each replica has its own identity |
| one Pod on every node | DaemonSet | log agents, monitoring |
| a one-off or periodic task | Job, CronJob | finishing is normal |
| not a second of downtime allowed | `maxUnavailable: 0` + a readiness probe | old replicas are held until new ones are ready |
| the old version must go before the new one starts | the `Recreate` strategy | downtime is acceptable, versions are incompatible |
| one Pod for an experiment | `kubectl run` | no controller needed |

Comparison: in Docker Compose an update with `docker compose up` recreates containers with downtime; Nomad and ECS have similar blue/green and rolling strategies. More complex strategies (a canary with a share of traffic) in Kubernetes are built on a Service and Ingress ([module 09](../09-ingress-and-gateway-api/basics.en.md)) or with separate tools.

## Try it yourself

1. Increase the number of replicas to five with `kubectl scale`. Will a new revision appear?
2. Run `kubectl rollout undo deploy/shop --to-revision=2` after the rollback. Which image will the Deployment return to and why?
3. What does `kubectl rollout history` show after the `kubernetes.io/change-cause` annotation?
4. How to find out which image a revision has without rolling back?

<details>
<summary>Answers</summary>

1. No: `5/5` replicas, but the revision history did not grow (revisions 2 and 3 remained in the check). A revision is created only when the Pod template changes.
2. To `nginx:1.99-nope`: revision 2 is the failed update. A rollback "to a revision" returns exactly its content.
3. For the current revision the annotation text appears in the `CHANGE-CAUSE` column (in the check — `rollback to 1.28` at revision 3), the others stay `<none>`.
4. `kubectl rollout history deploy/shop --revision=N` prints the revision's Pod template, including the image.

</details>

## Beginner mistakes

- ❌ Editing pods by hand or deleting them to "update" → ✅ change the Deployment template: the controller will replace pods itself.
- ❌ `selector` and the template labels do not match → ✅ they must match, otherwise `apply` is rejected.
- ❌ Using the `latest` tag and expecting an update → ✅ without a template change there is no update; set unique image tags.
- ❌ Scaling and waiting for a new ReplicaSet → ✅ scaling does not change the template and the ReplicaSet is the same.
- ❌ Considering `READY 3/5` right after `scale` an error → ✅ the pods are still starting; watch `rollout status`.

## Summary

- A Deployment describes the desired number of replicas and a Pod template; a ReplicaSet maintains the number, a Deployment manages ReplicaSets during updates.
- A rolling update creates a new ReplicaSet and gradually moves replicas to it; `maxSurge` and `maxUnavailable` set the pace and the reserve.
- A failed update with `maxUnavailable: 0` does not touch working replicas; `rollout status` reports the problem, `rollout undo` rolls back.
- A revision is created when the template changes, not the number of replicas; on a rollback the revision gets a new number.
- Reasons for changes are recorded with the annotation `kubernetes.io/change-cause`.

**Next:** Pods get new IP addresses at every replacement, and clients need a stable address. [Module 06](../06-services/basics.en.md) introduces the Service, which gives a permanent name and distributes traffic between replicas.

## Related materials

- Next: [advanced](advanced.en.md) — a rolling update step by step, rollback, a stuck rollout
- Next module: [06 · Service and networking](../06-services/overview.en.md)
- Previous module: [04 · Pod](../04-pods/overview.en.md)
- The reconciliation loop: [02 · Kubernetes architecture](../02-architecture/overview.en.md)

## Sources

- [Deployments](https://kubernetes.io/docs/concepts/workloads/controllers/deployment/)
- [ReplicaSet](https://kubernetes.io/docs/concepts/workloads/controllers/replicaset/)
- [Performing a Rolling Update](https://kubernetes.io/docs/tutorials/kubernetes-basics/update/update-intro/)
- [kubectl rollout](https://kubernetes.io/docs/reference/kubectl/generated/kubectl_rollout/)
- [kubectl scale](https://kubernetes.io/docs/reference/kubectl/generated/kubectl_scale/)
