---
title: "Practicum: StatefulSet, DaemonSet, Job and CronJob"
lang: en
track: kubernetes
kind: module
doc: practice
slug: 12-workloads
part: 2
tags: [kubernetes, statefulset, daemonset, job, cronjob, practice]
versions: "kind v0.30, Kubernetes 1.34.0, kubectl 1.34.1"
status: draft
updated: 2026-12-19
---

# Practicum: StatefulSet, DaemonSet, Job and CronJob

🌐 [Русский](practice.ru.md) · **English**

Here all the module's commands go in a row: from an empty terminal to cleaning up. The theory is in the [basic](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the exercises are in the [exercises](exercises.en.md).

> How to read: run the blocks top to bottom in one terminal. Lines after `#` are comments, you don't need to type them. The output is trimmed; pod names, IP addresses, revision hashes, Job numbers and times will differ for you.

## Part 0. Preparation

**Terminal.** Ubuntu in WSL or Git Bash, Docker Desktop running, the kind cluster `learn` from the [module 03 practicum](../03-local-cluster-and-kubectl/practice.en.md): one node `learn-control-plane` without taints, the default StorageClass `standard`. Commands with paths inside a container start with `MSYS_NO_PATHCONV=1`.

```bash
kubectl config use-context kind-learn   # work with the learn cluster, not another one
kubectl create namespace learn-12       # everything of this practicum lives here
mkdir -p /tmp/k8s12 && cd /tmp/k8s12    # all manifests below go here
```

```text
Switched to context "kind-learn".
namespace/learn-12 created
```

## Part 1. StatefulSet: order, names and volumes

A headless Service and a StatefulSet of three replicas, each with its own PVC from `volumeClaimTemplates`.

```bash
cat > web.yaml <<'EOF'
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
EOF
kubectl -n learn-12 apply -f web.yaml
kubectl -n learn-12 rollout status sts/web --timeout=120s
kubectl -n learn-12 get pods,pvc | awk '{print $1,$2,$3}'
kubectl -n learn-12 get events --sort-by=.lastTimestamp --field-selector reason=SuccessfulCreate -o custom-columns=MSG:.message
```

```text
service/web created
statefulset.apps/web created
Waiting for 3 pods to be ready...
...
partitioned roll out complete: 3 new pods have been updated...
NAME READY STATUS
pod/web-0 1/1 Running
pod/web-1 1/1 Running
pod/web-2 1/1 Running
NAME STATUS VOLUME
persistentvolumeclaim/data-web-0 Bound pvc-e4951628-...
persistentvolumeclaim/data-web-1 Bound pvc-d811f1aa-...
persistentvolumeclaim/data-web-2 Bound pvc-822de305-...
MSG
create Claim data-web-0 Pod web-0 in StatefulSet web success
create Pod web-0 in StatefulSet web successful
create Claim data-web-1 Pod web-1 in StatefulSet web success
create Pod web-1 in StatefulSet web successful
create Claim data-web-2 Pod web-2 in StatefulSet web success
create Pod web-2 in StatefulSet web successful
```

The pods were created in order 0, 1, 2. Each has a DNS name `<pod>.<service>`; let's write a page of its own into each replica and reach one by name:

```bash
kubectl -n learn-12 run dns --rm -i --restart=Never --image=busybox:1.37 -- nslookup web-1.web.learn-12.svc.cluster.local
for i in 0 1 2; do
  MSYS_NO_PATHCONV=1 kubectl -n learn-12 exec web-$i -- sh -c "echo i-am-web-$i > /usr/share/nginx/html/index.html"
done
kubectl -n learn-12 run curl --rm -i --restart=Never --image=curlimages/curl:8.17.0 -- curl -s web-2.web
```

```text
Name:	web-1.web.learn-12.svc.cluster.local
Address: 10.244.0.136
pod "dns" deleted from learn-12 namespace
i-am-web-2
pod "curl" deleted from learn-12 namespace
```

**Check:** the name `web-2.web` always leads to the replica `web-2`.

## Part 2. Identity survives recreation

```bash
kubectl -n learn-12 get pod web-1 -o jsonpath='ip={.status.podIP} uid={.metadata.uid}{"\n"}'
MSYS_NO_PATHCONV=1 kubectl -n learn-12 exec web-1 -- sh -c 'echo custom-data > /usr/share/nginx/html/custom.txt'
kubectl -n learn-12 delete pod web-1 --now
kubectl -n learn-12 wait --for=condition=Ready pod/web-1 --timeout=60s
kubectl -n learn-12 get pod web-1 -o jsonpath='ip={.status.podIP} uid={.metadata.uid}{"\n"}'
MSYS_NO_PATHCONV=1 kubectl -n learn-12 exec web-1 -- cat /usr/share/nginx/html/custom.txt
kubectl -n learn-12 get pod web-1 -o jsonpath='{.spec.volumes[0].persistentVolumeClaim.claimName}{"\n"}'
```

```text
ip=10.244.0.136 uid=494083c3-ae36-429f-9439-130ff6f7823d
pod "web-1" deleted from learn-12 namespace
pod/web-1 condition met
ip=10.244.0.143 uid=5e67d69b-6aeb-4bf8-8ecb-b74ff54b9e28
custom-data
data-web-1
```

**Check:** the name and the PVC (with the data) are the same, the IP and UID are new.

## Part 3. Scaling and PVCs

```bash
kubectl -n learn-12 scale sts/web --replicas=1
kubectl -n learn-12 wait --for=delete pod/web-1 pod/web-2 --timeout=60s
kubectl -n learn-12 get pods,pvc --no-headers | awk '{print $1,$2}'
kubectl -n learn-12 scale sts/web --replicas=3
kubectl -n learn-12 rollout status sts/web --timeout=120s | tail -1
MSYS_NO_PATHCONV=1 kubectl -n learn-12 exec web-1 -- cat /usr/share/nginx/html/custom.txt   # data is back
kubectl -n learn-12 get sts web -o jsonpath='{.spec.persistentVolumeClaimRetentionPolicy}{"\n"}{.spec.podManagementPolicy}{"\n"}{.spec.updateStrategy}{"\n"}'
```

```text
statefulset.apps/web scaled
pod/web-1 condition met
pod/web-0 1/1
persistentvolumeclaim/data-web-0 Bound
persistentvolumeclaim/data-web-1 Bound
persistentvolumeclaim/data-web-2 Bound
statefulset.apps/web scaled
partitioned roll out complete: 3 new pods have been updated...
custom-data
{"whenDeleted":"Retain","whenScaled":"Retain"}
OrderedReady
{"rollingUpdate":{"partition":0},"type":"RollingUpdate"}
```

**Check:** scaling down removed the pods but kept the PVCs (`Retain`); the returning `web-1` sees its data again.

## Part 4. Update with partition

Only pods with an ordinal not less than `partition` are updated.

```bash
kubectl -n learn-12 patch sts web -p '{"spec":{"updateStrategy":{"type":"RollingUpdate","rollingUpdate":{"partition":2}}}}'
kubectl -n learn-12 set image sts/web nginx=nginx:1.28
sleep 15
kubectl -n learn-12 get pods -o custom-columns=NAME:.metadata.name,IMAGE:.spec.containers[0].image,REV:.metadata.labels.controller-revision-hash
kubectl -n learn-12 get sts web -o jsonpath='updated={.status.updatedReplicas} current={.status.currentReplicas} cur={.status.currentRevision} upd={.status.updateRevision}{"\n"}'
```

```text
statefulset.apps/web patched
statefulset.apps/web image updated
NAME    IMAGE        REV
web-0   nginx:1.29   web-5cd874566
web-1   nginx:1.29   web-5cd874566
web-2   nginx:1.28   web-7db8d84d9f
updated=1 current=2 cur=web-5cd874566 upd=web-7db8d84d9f
```

The canary `web-2` works, so roll out to the rest:

```bash
kubectl -n learn-12 patch sts web -p '{"spec":{"updateStrategy":{"rollingUpdate":{"partition":0}}}}'
kubectl -n learn-12 rollout status sts/web --timeout=120s | tail -1
kubectl -n learn-12 get pods -o custom-columns=NAME:.metadata.name,IMAGE:.spec.containers[0].image
```

```text
statefulset.apps/web patched
partitioned roll out complete: 3 new pods have been updated...
NAME    IMAGE
web-0   nginx:1.28
web-1   nginx:1.28
web-2   nginx:1.28
```

**Check:** until `partition` was lowered only `web-2` was updated, and the status shows two revisions.

## Part 5. PVC policy: Delete

> ⚠️ Dangerous step: with the `Delete` policy the PVCs and the data on them are deleted together with the pods. They cannot be brought back, so we do this only in the practice namespace.

```bash
kubectl -n learn-12 patch sts web -p '{"spec":{"persistentVolumeClaimRetentionPolicy":{"whenDeleted":"Delete","whenScaled":"Delete"}}}'
kubectl -n learn-12 scale sts/web --replicas=2
sleep 10
kubectl -n learn-12 get pvc --no-headers | awk '{print $1}'
kubectl -n learn-12 delete sts web
sleep 10
kubectl -n learn-12 get pvc
```

```text
statefulset.apps/web patched
statefulset.apps/web scaled
data-web-0
data-web-1
statefulset.apps "web" deleted from learn-12 namespace
No resources found in learn-12 namespace.
```

**Check:** scaling down removed `data-web-2`, deleting the set removed the other PVCs.

## Part 6. podManagementPolicy: OrderedReady and Parallel

Two sets of three replicas with a readiness probe that never passes.

```bash
cat > stuck.yaml <<'EOF'
apiVersion: apps/v1
kind: StatefulSet
metadata: {name: stuck}
spec:
  serviceName: web
  replicas: 3
  selector: {matchLabels: {app: stuck}}
  template:
    metadata: {labels: {app: stuck}}
    spec:
      containers:
        - name: c
          image: nginx:1.29
          readinessProbe:
            exec: {command: ["false"]}
            periodSeconds: 2
---
apiVersion: apps/v1
kind: StatefulSet
metadata: {name: par}
spec:
  serviceName: web
  replicas: 3
  podManagementPolicy: Parallel
  selector: {matchLabels: {app: par}}
  template:
    metadata: {labels: {app: par}}
    spec:
      containers:
        - name: c
          image: nginx:1.29
          readinessProbe:
            exec: {command: ["false"]}
            periodSeconds: 2
EOF
kubectl -n learn-12 apply -f stuck.yaml
sleep 20
kubectl -n learn-12 get pods
kubectl -n learn-12 delete -f stuck.yaml
```

```text
statefulset.apps/stuck created
statefulset.apps/par created
NAME      READY   STATUS    RESTARTS   AGE
par-0     0/1     Running   0          20s
par-1     0/1     Running   0          20s
par-2     0/1     Running   0          20s
stuck-0   0/1     Running   0          20s
statefulset.apps "stuck" deleted from learn-12 namespace
statefulset.apps "par" deleted from learn-12 namespace
```

**Check:** `OrderedReady` got stuck at `stuck-0`, `Parallel` created all three pods at once.

## Part 7. DaemonSet

```bash
cat > agent.yaml <<'EOF'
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
EOF
kubectl -n learn-12 apply -f agent.yaml
kubectl -n learn-12 rollout status ds/agent --timeout=90s
kubectl -n learn-12 get ds agent
kubectl -n learn-12 logs ds/agent
kubectl -n learn-12 get ds agent -o jsonpath='{.spec.updateStrategy}{"\n"}'
```

```text
daemonset.apps/agent created
daemon set "agent" successfully rolled out
NAME    DESIRED   CURRENT   READY   UP-TO-DATE   AVAILABLE   NODE SELECTOR   AGE
agent   1         1         1       1            1           <none>          2s
agent on learn-control-plane
{"rollingUpdate":{"maxSurge":0,"maxUnavailable":1},"type":"RollingUpdate"}
```

A deleted pod comes back on the same node:

```bash
kubectl -n learn-12 delete pod -l app=agent --now
sleep 3
kubectl -n learn-12 get pods -l app=agent -o custom-columns=NAME:.metadata.name,NODE:.spec.nodeName
```

```text
pod "agent-tmzg9" deleted from learn-12 namespace
NAME          NODE
agent-m6dwp   learn-control-plane
```

Now restrict the DaemonSet to nodes labeled `disk=ssd`. The pod takes about 30 seconds to go away: `sleep` as PID 1 ignores SIGTERM, so we wait for the deletion before setting the label.

```bash
kubectl -n learn-12 patch ds agent -p '{"spec":{"template":{"spec":{"nodeSelector":{"disk":"ssd"}}}}}'
kubectl -n learn-12 wait --for=delete pod -l app=agent --timeout=60s
kubectl -n learn-12 get ds agent
kubectl label node learn-control-plane disk=ssd   # the node now matches
sleep 5
kubectl -n learn-12 get ds agent
kubectl label node learn-control-plane disk-      # return: remove the label from the node
kubectl -n learn-12 delete ds agent
```

```text
daemonset.apps/agent patched
pod/agent-f7szf condition met
NAME    DESIRED   CURRENT   READY   UP-TO-DATE   AVAILABLE   NODE SELECTOR   AGE
agent   0         0         0       0            0           disk=ssd        33s
node/learn-control-plane labeled
NAME    DESIRED   CURRENT   READY   UP-TO-DATE   AVAILABLE   NODE SELECTOR   AGE
agent   1         1         1       1            1           disk=ssd        39s
node/learn-control-plane unlabeled
daemonset.apps "agent" deleted from learn-12 namespace
```

**Check:** `DESIRED` equals the number of matching nodes: 0 without the label, 1 with it. The node label is a cluster-level object, so we remove it separately.

## Part 8. Job: success, retries, parallelism, TTL

Four Jobs: a simple one, a failing one with `backoffLimit: 2`, an indexed one with `completions: 6` and `parallelism: 2`, and one deleted automatically after 15 seconds.

```bash
cat > jobs.yaml <<'EOF'
apiVersion: batch/v1
kind: Job
metadata: {name: simple}
spec:
  template:
    spec:
      restartPolicy: Never
      containers: [{name: c, image: alpine:3.22, command: ["sh","-c","echo job-done; exit 0"]}]
---
apiVersion: batch/v1
kind: Job
metadata: {name: failing}
spec:
  backoffLimit: 2
  template:
    spec:
      restartPolicy: Never
      containers: [{name: c, image: alpine:3.22, command: ["sh","-c","echo boom; exit 1"]}]
---
apiVersion: batch/v1
kind: Job
metadata: {name: parallel}
spec:
  completions: 6
  parallelism: 2
  completionMode: Indexed
  template:
    spec:
      restartPolicy: Never
      containers: [{name: c, image: alpine:3.22, command: ["sh","-c","echo index=$JOB_COMPLETION_INDEX; sleep 2"]}]
---
apiVersion: batch/v1
kind: Job
metadata: {name: ttl}
spec:
  ttlSecondsAfterFinished: 15
  template:
    spec:
      restartPolicy: Never
      containers: [{name: c, image: alpine:3.22, command: ["sh","-c","echo short-lived"]}]
EOF
kubectl -n learn-12 apply -f jobs.yaml
kubectl -n learn-12 wait --for=condition=Complete job/simple job/parallel --timeout=120s
kubectl -n learn-12 logs job/simple
kubectl -n learn-12 get job parallel -o jsonpath='succeeded={.status.succeeded} completedIndexes={.status.completedIndexes}{"\n"}'
kubectl -n learn-12 get pods -l job-name=parallel --sort-by=.status.startTime \
  -o custom-columns='NAME:.metadata.name,INDEX:.metadata.annotations.batch\.kubernetes\.io/job-completion-index,START:.status.startTime'
kubectl -n learn-12 get job ttl
```

```text
job.batch/simple condition met
job.batch/parallel condition met
job-done
succeeded=6 completedIndexes=0-5
NAME               INDEX   START
parallel-0-cx6j5   0       2026-12-19T17:36:12Z
parallel-1-s9lx7   1       2026-12-19T17:36:12Z
parallel-2-b2pl9   2       2026-12-19T17:36:17Z
parallel-3-56dv6   3       2026-12-19T17:36:17Z
parallel-4-x4f5c   4       2026-12-19T17:36:23Z
parallel-5-hs4rq   5       2026-12-19T17:36:23Z
NAME   STATUS     COMPLETIONS   DURATION   AGE
ttl    Complete   1/1           4s         16s
```

The pods started in pairs. Let's wait for the TTL to fire and for the failing Job to use up its retries:

```bash
sleep 20
kubectl -n learn-12 get job ttl                  # expect: NotFound
kubectl -n learn-12 wait --for=condition=Failed job/failing --timeout=150s
kubectl -n learn-12 get job failing
kubectl -n learn-12 get pods -l job-name=failing
kubectl -n learn-12 get job failing -o jsonpath='{range .status.conditions[*]}{.type}={.status} ({.reason}): {.message}{"\n"}{end}'
kubectl -n learn-12 delete -f jobs.yaml --ignore-not-found
```

```text
Error from server (NotFound): jobs.batch "ttl" not found
job.batch/failing condition met
NAME      STATUS   COMPLETIONS   DURATION   AGE
failing   Failed   0/1           40s        40s
NAME            READY   STATUS   RESTARTS   AGE
failing-fsjdz   0/1     Error    0          29s
failing-lhmfw   0/1     Error    0          8s
failing-mmkq8   0/1     Error    0          40s
FailureTarget=True (BackoffLimitExceeded): Job has reached the specified backoff limit
Failed=True (BackoffLimitExceeded): Job has reached the specified backoff limit
job.batch "simple" deleted from learn-12 namespace
job.batch "failing" deleted from learn-12 namespace
job.batch "parallel" deleted from learn-12 namespace
```

**Check:** `failing` has three pods (the run and two retries) with growing pauses; `ttl` deleted itself.

## Part 9. CronJob: history, Forbid, pause

`tick` runs every minute and keeps two successful Jobs; `slow` works for 100 seconds on the same schedule with the `Forbid` policy.

```bash
cat > cron.yaml <<'EOF'
apiVersion: batch/v1
kind: CronJob
metadata: {name: tick}
spec:
  schedule: "* * * * *"
  successfulJobsHistoryLimit: 2
  jobTemplate:
    spec:
      template:
        spec:
          restartPolicy: OnFailure
          containers: [{name: c, image: alpine:3.22, command: ["sh","-c","date +%T; echo tick"]}]
---
apiVersion: batch/v1
kind: CronJob
metadata: {name: slow}
spec:
  schedule: "* * * * *"
  concurrencyPolicy: Forbid
  jobTemplate:
    spec:
      template:
        spec:
          restartPolicy: OnFailure
          containers: [{name: c, image: alpine:3.22, command: ["sh","-c","sleep 100"]}]
EOF
kubectl -n learn-12 apply -f cron.yaml
kubectl -n learn-12 get cronjob tick -o jsonpath='policy={.spec.concurrencyPolicy} suspend={.spec.suspend} history={.spec.successfulJobsHistoryLimit}/{.spec.failedJobsHistoryLimit}{"\n"}'
sleep 210                                        # three and a half minutes of schedule
kubectl -n learn-12 get cronjobs
kubectl -n learn-12 get jobs
kubectl -n learn-12 logs job/<latest-tick-job>   # e.g. tick-29961700
kubectl -n learn-12 get events --field-selector involvedObject.name=slow,reason=JobAlreadyActive
```

```text
cronjob.batch/tick created
cronjob.batch/slow created
policy=Allow suspend=false history=2/1
NAME   SCHEDULE    TIMEZONE   SUSPEND   ACTIVE   LAST SCHEDULE   AGE
slow   * * * * *   <none>     False     1        91s             3m31s
tick   * * * * *   <none>     False     0        31s             3m31s
NAME            STATUS     COMPLETIONS   DURATION   AGE
slow-29961698   Complete   1/1           103s       2m31s
slow-29961699   Running    0/1           47s        47s
tick-29961699   Complete   1/1           3s         91s
tick-29961700   Complete   1/1           3s         31s
17:40:00
tick
LAST SEEN   TYPE     REASON             OBJECT         MESSAGE
31s         Normal   JobAlreadyActive   cronjob/slow   Not starting job because prior execution is running and concurrency policy is Forbid
```

Pause `tick` and wait a minute:

```bash
kubectl -n learn-12 patch cronjob tick -p '{"spec":{"suspend":true}}'
sleep 70
kubectl -n learn-12 get jobs --no-headers | grep tick
kubectl -n learn-12 get cronjob tick
```

```text
cronjob.batch/tick patched
tick-29961699   Complete   1/1   3s     2m46s
tick-29961700   Complete   1/1   3s     106s
NAME   SCHEDULE    TIMEZONE   SUSPEND   ACTIVE   LAST SCHEDULE   AGE
tick   * * * * *   <none>     True      0        106s            4m46s
```

**Check:** `tick` keeps only two finished Jobs, `slow` has at most one at a time, and while paused no new Jobs appear (`LAST SCHEDULE` did not change).

## Cleaning up

```bash
kubectl delete namespace learn-12                # CronJobs, Jobs, Service and the rest
cd ~ && rm -rf /tmp/k8s12
kubectl get namespace learn-12                   # expect: NotFound
kubectl get node learn-control-plane --show-labels | grep -c disk=   # expect: 0
```

```text
namespace "learn-12" deleted
Error from server (NotFound): namespaces "learn-12" not found
0
```

## Related materials

- [Basic theory](basics.en.md), [advanced](advanced.en.md), [expert](expert.en.md), [exercises](exercises.en.md)
- Previous practicum: [probes and resources](../11-probes-and-resources/practice.en.md)
