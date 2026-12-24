---
title: "Other workloads: basic theory"
lang: en
track: kubernetes
kind: module
doc: basics
slug: 12-workloads
part: 2
tags: [statefulset, daemonset, job, cronjob, headless-service, volumeclaimtemplates, workload]
versions: "Kubernetes 1.37.0 (kind v0.34), kubectl 1.36.1"
status: draft
updated: 2026-11-23
---

# Other workloads: basic theory

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [05 · Deployment and ReplicaSet](../05-deployments/overview.en.md), [08 · Storage](../08-storage/overview.en.md) · **Time:** ~3 h

**Practicum:** all the commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md). Here commands are only mentioned.

All examples were run in kind (Kubernetes 1.37.0), namespace `learn-12`. The DaemonSet is shown on a 3-node cluster (1 control plane + 2 workers).

## What this module is about

A [Deployment](../05-deployments/basics.en.md) manages identical interchangeable replicas, and [volumes](../08-storage/basics.en.md) keep data apart from Pods. But a database tells its replicas apart, a log agent is needed on every node, and a report runs once and must finish. The module introduces controllers for such workloads.

By the end of the module the reader can:

- choose between Deployment, StatefulSet, DaemonSet, Job and CronJob by the nature of the workload;
- create a StatefulSet with stable names and a separate PVC for each replica;
- run a Job with retries and recognise the cause of a failure;
- read a CronJob schedule and understand what happens when a run is missed.

## Why this is needed

In a Deployment all replicas are identical and replaceable. But a database must know which replica is the primary, and a log agent must have exactly one copy per node. You need controllers with different guarantees.

## StatefulSet

StatefulSet runs pods with a **stable identity**. It needs a headless Service ([module 06](../06-services/advanced.en.md#headless-service)) and a PVC template:

```yaml
apiVersion: v1
kind: Service
metadata: {name: web}
spec:
  clusterIP: None
  selector: {app: web}
  ports: [{port: 80, name: http}]
---
apiVersion: apps/v1
kind: StatefulSet
metadata: {name: web}
spec:
  serviceName: web
  replicas: 3
  selector: {matchLabels: {app: web}}
  template:
    metadata: {labels: {app: web}}
    spec:
      containers:
        - name: nginx
          image: nginx:1.29
          volumeMounts: [{name: data, mountPath: /usr/share/nginx/html}]
  volumeClaimTemplates:
    - metadata: {name: data}
      spec:
        accessModes: [ReadWriteOnce]
        resources: {requests: {storage: 100Mi}}
```

### What StatefulSet gives you

**Order and names.** Pods are created one by one and in order, and have predictable names `<set name>-<number>`:

```text
web-0 0/1 Pending → ContainerCreating → 1/1 Running
web-1 0/1 Pending → ContainerCreating → 1/1 Running       # only after web-0 is ready
web-2 0/1 Pending → ContainerCreating → 1/1 Running
```

**Its own PVC per replica.** The `volumeClaimTemplates` template creates `data-web-0`, `data-web-1`, `data-web-2`:

```text
$ kubectl -n learn-12 get pods,pvc --no-headers | awk '{print $1,$2,$3}'
web-0 1/1 Running
web-1 1/1 Running
web-2 1/1 Running
data-web-0 Bound pvc-54252831-…
data-web-1 Bound pvc-8c9baee0-…
data-web-2 Bound pvc-373d6e26-…
```

**Stable names and DNS.** A pod's hostname equals its name, and every pod has its own DNS record through the headless Service (`<pod>.<service>.<namespace>.svc`):

```text
$ for i in 0 1 2; do kubectl -n learn-12 exec web-$i -- hostname; done
web-0
web-1
web-2
$ kubectl -n learn-12 exec dns -- nslookup web-1.web.learn-12.svc.cluster.local
Name:	web-1.web.learn-12.svc.cluster.local
Address: 10.244.0.31
$ kubectl -n learn-12 exec dns -- wget -qO- http://web-2.web
hello from web-2
```

A client can address a specific replica (for example, the primary database `web-0`) rather than a random one.

## DaemonSet

DaemonSet runs exactly one pod on every suitable node. Typical tasks: log collection, node metrics, network plugins.

```yaml
apiVersion: apps/v1
kind: DaemonSet
metadata: {name: agent}
spec:
  selector: {matchLabels: {app: agent}}
  template:
    metadata: {labels: {app: agent}}
    spec:
      containers:
        - name: c
          image: alpine:3.22
          command: ["sh","-c","echo agent on $NODE; sleep 3600"]
          env: [{name: NODE, valueFrom: {fieldRef: {fieldPath: spec.nodeName}}}]
```

On a 3-node cluster (a control plane with a taint and two workers):

```text
$ kubectl -n learn-12 get ds agent
NAME    DESIRED   CURRENT   READY   UP-TO-DATE   AVAILABLE   NODE SELECTOR   AGE
agent   2         2         2       2            2           <none>          25s
$ kubectl -n learn-12 get pods -o wide
agent-29n99 Running learn-multi-worker2
agent-56hbr Running learn-multi-worker
```

There are two pods, not three: the control plane node has a taint, and a pod without a toleration does not land there ([module 03](../03-local-cluster-and-kubectl/advanced.en.md#multi-node-kind)). The behavior with a toleration is in [advanced theory](advanced.en.md#daemonset-nodes-tolerations-and-selector). A DaemonSet has no replicas: the number of pods is determined by the number of nodes.

## Job

A Job runs pod(s) until **successful completion**: unlike a Deployment, a finished pod is not restarted without need.

```yaml
apiVersion: batch/v1
kind: Job
metadata: {name: simple}
spec:
  template:
    spec:
      restartPolicy: Never
      containers: [{name: c, image: alpine:3.22, command: ["sh","-c","echo job-done; exit 0"]}]
```

```text
$ kubectl -n learn-12 wait --for=condition=complete job/simple --timeout=90s
job.batch/simple condition met
$ kubectl -n learn-12 logs job/simple
job-done
```

A Job's `restartPolicy` can only be `Never` or `OnFailure`; `Always` is rejected:

```text
The Job "always" is invalid: spec.template.spec.restartPolicy: Required value: valid values: "OnFailure", "Never"
```

### Several runs: completions and parallelism

```yaml
spec:
  completions: 6        # how many successful pods are needed
  parallelism: 2        # how many at a time
  completionMode: Indexed
```

In `Indexed` mode each pod gets a number in the `JOB_COMPLETION_INDEX` variable:

```text
$ kubectl -n learn-12 logs -l job-name=parallel,batch.kubernetes.io/job-completion-index=3 --tail=1
index=3
$ kubectl -n learn-12 get job parallel -o jsonpath='succeeded={.status.succeeded} completedIndexes={.status.completedIndexes}'
succeeded=6 completedIndexes=0-5
```

Six pods were completed two at a time: every few seconds `running=2`, then the next pair. Pod names contain the index (`parallel-0-tx4fs`).

## CronJob

A CronJob creates Jobs on a schedule in the 5-field cron format (`minute hour day month weekday`):

```yaml
apiVersion: batch/v1
kind: CronJob
metadata: {name: tick}
spec:
  schedule: "* * * * *"          # every minute
  jobTemplate:
    spec:
      template:
        spec:
          restartPolicy: OnFailure
          containers: [{name: c, image: alpine:3.22, command: ["sh","-c","date +%T; echo tick"]}]
```

```text
$ kubectl -n learn-12 get cronjob tick
NAME   SCHEDULE    TIMEZONE   SUSPEND   ACTIVE   LAST SCHEDULE   AGE
tick   * * * * *   <none>     False     1        2s              2m34s
$ kubectl -n learn-12 get jobs
tick-29923831 Complete
tick-29923832 Complete
tick-29923833 Running
```

A Job name is the CronJob name plus a number (the launch time in minutes since the epoch). Run the task manually without waiting for the schedule:

```text
$ kubectl -n learn-12 create job manual-run --from=cronjob/tick
$ kubectl -n learn-12 get job manual-run -o jsonpath='owner={.metadata.ownerReferences[0].kind}/{.metadata.ownerReferences[0].name}'
owner=CronJob/tick
```

An invalid schedule is rejected immediately:

```text
The CronJob "badsched" is invalid: spec.schedule: Invalid value: "every minute": expected exactly 5 fields, found 2: [every minute]
```

## A scenario: a data store and a report that fails

The manifest `wl.yaml` defines a StatefulSet `db` of two replicas (each appends its own name to the file `/data/id` on its own volume at startup) and a Job `report` whose command always fails. `backoffLimit: 2` limits the number of retries, `ttlSecondsAfterFinished: 60` removes the finished Job after a minute:

```yaml
apiVersion: v1
kind: Service
metadata: {name: db}
spec:
  clusterIP: None
  selector: {app: db}
  ports: [{port: 80}]
---
apiVersion: apps/v1
kind: StatefulSet
metadata: {name: db}
spec:
  serviceName: db
  replicas: 2
  selector: {matchLabels: {app: db}}
  template:
    metadata: {labels: {app: db}}
    spec:
      containers:
        - name: app
          image: busybox:1.37
          imagePullPolicy: IfNotPresent
          command: ["sh", "-c", "echo $(hostname) >> /data/id; sleep 3600"]
          volumeMounts: [{name: data, mountPath: /data}]
  volumeClaimTemplates:
    - metadata: {name: data}
      spec:
        accessModes: [ReadWriteOnce]
        resources: {requests: {storage: 50Mi}}
---
apiVersion: batch/v1
kind: Job
metadata: {name: report}
spec:
  backoffLimit: 2
  ttlSecondsAfterFinished: 60
  template:
    spec:
      restartPolicy: Never
      containers:
        - name: report
          image: busybox:1.37
          imagePullPolicy: IfNotPresent
          command: ["sh", "-c", "echo building report; exit 1"]
```

```text
$ kubectl -n learn-12 apply -f wl.yaml
service/db created
statefulset.apps/db created
job.batch/report created
$ kubectl -n learn-12 get pods              # after ~45 s
NAME           READY   STATUS    RESTARTS   AGE
db-0           1/1     Running   0          45s
db-1           1/1     Running   0          39s
report-5d6nm   0/1     Error     0          34s
report-5qpkt   0/1     Error     0          13s
report-mbtb6   0/1     Error     0          45s
$ kubectl -n learn-12 get pvc
NAME        STATUS   VOLUME                                     CAPACITY   ACCESS MODES   STORAGECLASS
data-db-0   Bound    pvc-27f728fa-…                             50Mi       RWO            standard
data-db-1   Bound    pvc-dc3825ac-…                             50Mi       RWO            standard
$ kubectl -n learn-12 get job report
NAME     STATUS   COMPLETIONS   DURATION   AGE
report   Failed   0/1           46s        46s
$ kubectl -n learn-12 get job report -o jsonpath='{.status.conditions[*].reason}'
BackoffLimitExceeded BackoffLimitExceeded
$ kubectl -n learn-12 delete pod db-1
$ kubectl -n learn-12 get pods -l app=db    # after ~12 s
NAME   READY   STATUS    RESTARTS   AGE
db-0   1/1     Running   0          90s
db-1   1/1     Running   0          13s
$ kubectl -n learn-12 exec db-1 -- cat /data/id
db-1
db-1
$ kubectl -n learn-12 delete sts db
$ kubectl -n learn-12 get pvc --no-headers | wc -l
2
```

### Walkthrough

- StatefulSet replicas are named `db-0`, `db-1`: the names are ordinal, not random like `report-5d6nm`. They start one by one: `db-1` is 6 seconds younger than `db-0` because it starts after `db-0` is ready.
- Each replica got its own PVC (`data-db-0`, `data-db-1`) from the `volumeClaimTemplates` template. With a Deployment all replicas would share one PVC.
- After deleting `db-1` the controller created a Pod with the same name (`db-1`, age 13 seconds) and attached the same PVC: the file `/data/id` contains two lines `db-1`, the old one and the new one. A stable identity together with stable storage is the main difference of a StatefulSet.
- The Job created three Pods (the first run and two retries per `backoffLimit: 2`), all with the status `Error`; then the Job got the state `Failed` with the reason `BackoffLimitExceeded`. This is a result, not a hang: a Job does not repeat runs forever, unlike a Pod under a Deployment.
- Pods of failed attempts stay: their logs can be read (`building report`). They are deleted with the Job after `ttlSecondsAfterFinished` or manually.
- Deleting the StatefulSet did not delete the PVCs (2 remain in the output): data is protected from accidental loss and must be released separately.

## How to choose a controller

The choice starts with the question of whether the application tells its replicas apart. If not, a Deployment fits: a Pod can be deleted and replaced with any other. If a replica must keep its name and data (a database node, a message broker with a log on disk), a StatefulSet with a headless Service is needed, which gives each replica its own DNS record like `db-0.db`. If an application must run on every node rather than in a set number of copies, a DaemonSet is taken: when a node is added, a Pod appears on it by itself.

For tasks that end, the choice is made by frequency. A one-off run is a Job, a periodic one is a CronJob. The main risk of a Job is endless retries: `backoffLimit` and `activeDeadlineSeconds` limit their number and total time. The main risk of a CronJob is overlapping runs if the previous one has not finished and missed runs when the controller is down; the behaviour is set by `concurrencyPolicy` and `startingDeadlineSeconds` ([advanced theory](advanced.en.md)).

A typical beginner mistake is to take a StatefulSet "just in case" because the application needs a disk. A disk is also given by a Deployment with one PVC and one replica. A StatefulSet is justified when there are several replicas and each must have its own volume and name. It is harder to operate: updates go one replica at a time, and removing storage requires separate actions.

## When to use what

| Workload | Controller | Why |
|---|---|---|
| a stateless web service | Deployment | replicas are interchangeable |
| a database, a broker, a cluster with identity | StatefulSet | stable names and own PVC |
| an agent on every node (logs, metrics, network) | DaemonSet | one Pod per node |
| a one-off task (migration, report) | Job | finishes and is retried until success |
| a scheduled task | CronJob | creates Jobs by cron |
| a complex database with replication and backups | an operator ([module 19](../19-crd-and-operators/basics.en.md)) | a StatefulSet cannot do failover itself |

Comparison: on one server the analogues are a systemd service, a systemd timer and cron ([Linux](../../../linux/overview.en.md)). Kubernetes adds placement on suitable nodes, retries on failures and binding a volume to an identity.

## Try it yourself

1. Scale the StatefulSet `db` to 3 replicas. What will the new Pod be called and which PVC will appear?
2. Set `backoffLimit: 0`. How many Pods will the Job `report` create?
3. Delete the StatefulSet and create it again from the same manifest. What will `/data/id` of `db-1` contain?

<details>
<summary>Answers</summary>

1. The Pod `db-2` and the PVC `data-db-2`: the name is formed from the StatefulSet name and the ordinal number.
2. One: without retries the very first failure exhausts the limit and the Job gets `Failed`.
3. The lines accumulate: the PVCs remained after deleting the StatefulSet and the new `db-1` attaches to the same `data-db-1`, so the file gets one more `db-1` line.

</details>

## Beginner mistakes

- ❌ Running a database as a Deployment → ✅ StatefulSet: stable names and a separate PVC per replica.
- ❌ Assuming a DaemonSet will run on all nodes → ✅ nodes with a taint need a toleration (in the experiment 2 pods instead of 3).
- ❌ Setting `restartPolicy: Always` in a Job → ✅ only `Never` or `OnFailure`.
- ❌ Expecting an exact moment and exactly one run from a CronJob → ✅ make tasks idempotent.
- ❌ Deleting a StatefulSet and expecting the data to go → ✅ PVCs remain (by default).

## Summary

- A StatefulSet gives stable names and a separate PVC to each replica; data survives recreating a Pod and even deleting the StatefulSet.
- A DaemonSet runs one Pod per node, a Job runs a task until successful completion, a CronJob runs a Job on a schedule.
- A Job limits retries (`backoffLimit`) and after exhaustion gets `Failed` with the reason `BackoffLimitExceeded`.
- Finished Jobs and Pods of failed attempts are cleaned up manually or through `ttlSecondsAfterFinished`.
- For complex databases a StatefulSet is not enough: failover and backups are taken over by operators.

**Next:** applications run, but they must still be installed and versioned as dozens of manifests. [Module 13](../13-helm/basics.en.md) shows Helm.

## Related materials

- Next: [advanced theory](advanced.en.md) — identity, `partition`, PVC policy, Job retries, CronJob concurrency
- Previous module: [11 · Probes and resources](../11-probes-and-resources/overview.en.md)
- Storage for StatefulSet: [08 · Storage](../08-storage/overview.en.md)
- Stopping pods: [04 · Pod](../04-pods/advanced.en.md#pod-termination)

## Sources

- [StatefulSets](https://kubernetes.io/docs/concepts/workloads/controllers/statefulset/)
- [DaemonSet](https://kubernetes.io/docs/concepts/workloads/controllers/daemonset/)
- [Jobs](https://kubernetes.io/docs/concepts/workloads/controllers/job/)
- [CronJob](https://kubernetes.io/docs/concepts/workloads/controllers/cron-jobs/)
- [Indexed Job for Parallel Processing](https://kubernetes.io/docs/tasks/job/indexed-parallel-processing-static/)
