---
title: "Practicum: Deployment"
lang: en
track: kubernetes
kind: module
doc: practice
slug: 05-deployments
part: 1
tags: [kubernetes, deployment, replicaset, rolling-update, rollback, practice]
versions: "kind v0.30, Kubernetes 1.34.0, kubectl 1.34.1"
status: draft
updated: 2026-12-19
---

# Practicum: Deployment

🌐 [Русский](practice.ru.md) · **English**

All the commands of the module are here in order: from an empty terminal to cleaning up. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the exercises are in [exercises](exercises.en.md).

> How to read: run the blocks top to bottom in one terminal. Lines after `#` are comments, do not type them. Output is trimmed; ReplicaSet hashes, pod names, ages and timings will differ on your machine.

## Part 0. Preparation

**Terminal.** Ubuntu in WSL or Git Bash, Docker Desktop running, the kind cluster `learn` from the [module 03 practicum](../03-local-cluster-and-kubectl/practice.en.md).

```bash
kubectl config use-context kind-learn   # work with the learn cluster, not another one
kubectl get nodes                       # the node learn-control-plane must be Ready
kubectl create namespace learn-05       # namespace for this module
mkdir -p /tmp/k8s05 && cd /tmp/k8s05    # all files below go here
```

```text
NAME                  STATUS   ROLES           AGE   VERSION
learn-control-plane   Ready    control-plane   47h   v1.34.0
namespace/learn-05 created
```

**Check:** the node is `Ready`, the namespace is created. If `learn-05` is left from a previous run, run "Cleaning up" first.

## Part 1. Deployment, ReplicaSet and pods

```bash
cat > web.yaml <<'EOF'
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
EOF
kubectl -n learn-05 apply -f web.yaml
kubectl -n learn-05 rollout status deploy/web --timeout=120s   # waits until all replicas are available
kubectl -n learn-05 get deploy,rs,pods -L pod-template-hash    # three levels of objects
```

```text
deployment.apps/web created
Waiting for deployment "web" rollout to finish: 0 of 3 updated replicas are available...
deployment "web" successfully rolled out
NAME                  READY   UP-TO-DATE   AVAILABLE   AGE   POD-TEMPLATE-HASH
deployment.apps/web   3/3     3            3           22s

NAME                             DESIRED   CURRENT   READY   AGE   POD-TEMPLATE-HASH
replicaset.apps/web-7897cf5dcb   3         3         3       22s   7897cf5dcb

NAME                       READY   STATUS    RESTARTS   AGE   POD-TEMPLATE-HASH
pod/web-7897cf5dcb-fsfxt   1/1     Running   0          22s   7897cf5dcb
pod/web-7897cf5dcb-mxmmh   1/1     Running   0          22s   7897cf5dcb
pod/web-7897cf5dcb-z289c   1/1     Running   0          22s   7897cf5dcb
```

Who owns whom:

```bash
kubectl -n learn-05 get rs -o jsonpath='{.items[0].metadata.ownerReferences[0].kind}/{.items[0].metadata.ownerReferences[0].name}{"\n"}'
```

```text
Deployment/web
```

**Check:** the ReplicaSet name is the Deployment name plus the pod template hash, the pod name is the ReplicaSet name plus a random suffix. The `pod-template-hash` label ties them together.

## Part 2. Scaling and self-healing

```bash
kubectl -n learn-05 scale deploy/web --replicas=5
kubectl -n learn-05 rollout status deploy/web --timeout=60s
kubectl -n learn-05 get deploy web
```

```text
deployment.apps/web scaled
deployment "web" successfully rolled out
NAME   READY   UP-TO-DATE   AVAILABLE   AGE
web    5/5     5            5           24s
```

Delete one pod, and the ReplicaSet creates a replacement right away:

```bash
P=$(kubectl -n learn-05 get pods -l app=web -o jsonpath='{.items[0].metadata.name}')   # the first pod
kubectl -n learn-05 delete pod $P --wait=false
sleep 3
kubectl -n learn-05 get pods -l app=web       # one pod is a few seconds old
kubectl -n learn-05 scale deploy/web --replicas=3
```

```text
pod "web-7897cf5dcb-72dj4" deleted from learn-05 namespace
NAME                   READY   STATUS    RESTARTS   AGE
web-7897cf5dcb-fsfxt   1/1     Running   0          28s
web-7897cf5dcb-mxmmh   1/1     Running   0          28s
web-7897cf5dcb-nxc9m   1/1     Running   0          3s
web-7897cf5dcb-z289c   1/1     Running   0          28s
web-7897cf5dcb-znrkj   1/1     Running   0          5s
deployment.apps/web scaled
```

**Check:** there are five pods again right after the deletion: the controller compares the desired count with the actual one.

## Part 3. Updating the image, history and rollback

```bash
kubectl -n learn-05 set image deploy/web nginx=nginx:1.29                         # container=image
kubectl -n learn-05 annotate deploy/web kubernetes.io/change-cause="nginx 1.29" --overwrite
kubectl -n learn-05 rollout status deploy/web --timeout=120s
kubectl -n learn-05 get rs -L pod-template-hash          # the old ReplicaSet stays with 0 replicas
kubectl -n learn-05 rollout history deploy/web
```

```text
deployment.apps/web image updated
deployment.apps/web annotated
deployment "web" successfully rolled out
NAME             DESIRED   CURRENT   READY   AGE   POD-TEMPLATE-HASH
web-76f9cd986f   3         3         3       3s    76f9cd986f
web-7897cf5dcb   0         0         0       37s   7897cf5dcb
deployment.apps/web
REVISION  CHANGE-CAUSE
1         <none>
2         nginx 1.29
```

The events show the update one pod at a time: the new ReplicaSet grows, the old one shrinks.

```bash
kubectl -n learn-05 describe deploy web | sed -n '/^Events/,$p' | tail -6
```

```text
  Normal  ScalingReplicaSet  4s    deployment-controller  Scaled up replica set web-76f9cd986f from 0 to 1
  Normal  ScalingReplicaSet  3s    deployment-controller  Scaled down replica set web-7897cf5dcb from 3 to 2
  Normal  ScalingReplicaSet  3s    deployment-controller  Scaled up replica set web-76f9cd986f from 1 to 2
  Normal  ScalingReplicaSet  2s    deployment-controller  Scaled down replica set web-7897cf5dcb from 2 to 1
  Normal  ScalingReplicaSet  2s    deployment-controller  Scaled up replica set web-76f9cd986f from 2 to 3
  Normal  ScalingReplicaSet  1s    deployment-controller  Scaled down replica set web-7897cf5dcb from 1 to 0
```

Rolling back to the previous revision:

```bash
kubectl -n learn-05 rollout undo deploy/web
kubectl -n learn-05 rollout status deploy/web --timeout=120s
kubectl -n learn-05 rollout history deploy/web
kubectl -n learn-05 get deploy web -o jsonpath='{.spec.template.spec.containers[0].image} rev={.metadata.annotations.deployment\.kubernetes\.io/revision}{"\n"}'
```

```text
deployment.apps/web rolled back
deployment "web" successfully rolled out
deployment.apps/web
REVISION  CHANGE-CAUSE
2         nginx 1.29
3         <none>

nginx:1.28 rev=3
```

**Check:** the image is `nginx:1.28` again, but the revision is a new one, 3, and revision 1 is gone from the history: a rollback does not bring the number back, it moves the old template to the end.

## Part 4. A rolling update step by step

A separate Deployment `roll` with `maxSurge: 0, maxUnavailable: 1`: a new pod is created only after an old one is removed.

```bash
cat > roll.yaml <<'EOF'
apiVersion: apps/v1
kind: Deployment
metadata:
  name: roll
spec:
  replicas: 3
  selector:
    matchLabels: {app: roll}
  strategy:
    type: RollingUpdate
    rollingUpdate:
      maxSurge: 0
      maxUnavailable: 1
  template:
    metadata:
      labels: {app: roll}
    spec:
      terminationGracePeriodSeconds: 1
      containers:
        - name: nginx
          image: nginx:1.28
EOF
kubectl -n learn-05 apply -f roll.yaml
kubectl -n learn-05 rollout status deploy/roll --timeout=90s
```

Start watching the ReplicaSets in the background, update the image and look at the recorded steps:

```bash
kubectl -n learn-05 get rs -l app=roll -w > watch.txt &     # record every change
sleep 1
kubectl -n learn-05 set image deploy/roll nginx=nginx:1.29
kubectl -n learn-05 rollout status deploy/roll --timeout=90s
kill %1                                                     # stop the watch
cat watch.txt
```

```text
NAME             DESIRED   CURRENT   READY   AGE
roll-87db8b988   3         3         3       1s
roll-c8c798587   0         0         0       0s
roll-87db8b988   2         3         3       2s
roll-87db8b988   2         2         2       2s
roll-c8c798587   1         1         1       2s
roll-87db8b988   1         1         1       4s
roll-c8c798587   2         2         2       3s
roll-87db8b988   0         0         0       5s
roll-c8c798587   3         3         3       4s
```

**Check:** the sum of `READY` of the two ReplicaSets never goes above 3 (`maxSurge: 0`) and never below 2 (`maxUnavailable: 1`).

## Part 5. The Recreate strategy

Switch `web` to `Recreate` (the `rollingUpdate` field has to be removed then) and update the image:

```bash
kubectl -n learn-05 patch deploy web --type=merge -p '{"spec":{"strategy":{"type":"Recreate","rollingUpdate":null}}}'
kubectl -n learn-05 set image deploy/web nginx=nginx:1.29
sleep 1
kubectl -n learn-05 get pods -l app=web                # all old pods are stopping at once, no new ones
kubectl -n learn-05 rollout status deploy/web --timeout=120s
kubectl -n learn-05 get rs -l app=web
```

```text
deployment.apps/web patched
deployment.apps/web image updated
NAME                   READY   STATUS      RESTARTS   AGE
web-7897cf5dcb-fc7kz   0/1     Completed   0          21s
web-7897cf5dcb-gjpmb   0/1     Completed   0          18s
web-7897cf5dcb-p8tgx   0/1     Completed   0          19s
Waiting for deployment "web" rollout to finish: 0 out of 3 new replicas have been updated...
Waiting for deployment "web" rollout to finish: 0 of 3 updated replicas are available...
deployment "web" successfully rolled out
NAME             DESIRED   CURRENT   READY   AGE
web-76f9cd986f   3         3         3       29s
web-7897cf5dcb   0         0         0       31s
```

**Check:** a second after the update all three old pods are already stopped (`Completed`: nginx exits with code 0 on `SIGTERM`), and there are no new ones yet. Until the new ones are `Ready`, the application is unavailable: this is the price of `Recreate`. The new ReplicaSet is the same `76f9cd986f` the `nginx:1.29` revision had: the same template gives the same hash.

## Part 6. A stuck rollout

An image that does not exist and a short `progressDeadlineSeconds`:

```bash
kubectl -n learn-05 patch deploy roll -p '{"spec":{"progressDeadlineSeconds":20}}'
kubectl -n learn-05 set image deploy/roll nginx=nginx:0.0-missing
kubectl -n learn-05 rollout status deploy/roll --timeout=60s; echo "exit=$?"   # non-zero exit code for CI
kubectl -n learn-05 get deploy roll
kubectl -n learn-05 get pods -l app=roll
kubectl -n learn-05 get deploy roll -o jsonpath='{range .status.conditions[*]}{.type}={.status} {.reason}{"\n"}{end}'
```

```text
deployment.apps/roll patched
deployment.apps/roll image updated
Waiting for deployment "roll" rollout to finish: 1 out of 3 new replicas have been updated...
error: deployment "roll" exceeded its progress deadline
exit=1
NAME   READY   UP-TO-DATE   AVAILABLE   AGE
roll   2/3     1            2           29s
NAME                   READY   STATUS             RESTARTS   AGE
roll-c8c798587-n2wvv   1/1     Running            0          27s
roll-c8c798587-vxkz9   1/1     Running            0          25s
roll-dc78f9956-dkfft   0/1     ImagePullBackOff   0          21s
Available=True MinimumReplicasAvailable
Progressing=False ProgressDeadlineExceeded
```

- Two old pods keep running: `maxUnavailable: 1` allowed removing only one. So `Available=True`, and the rollout "looks healthy".
- `ProgressDeadlineExceeded` only marks the problem: Kubernetes rolls nothing back by itself.

## Part 7. Rollback and revision numbers

```bash
kubectl -n learn-05 rollout history deploy/roll     # before the undo
kubectl -n learn-05 rollout undo deploy/roll
kubectl -n learn-05 rollout status deploy/roll --timeout=60s
kubectl -n learn-05 rollout history deploy/roll     # after the undo
kubectl -n learn-05 get rs -l app=roll -o custom-columns='NAME:.metadata.name,REVISION:.metadata.annotations.deployment\.kubernetes\.io/revision,IMAGE:.spec.template.spec.containers[0].image,READY:.status.readyReplicas'
```

```text
REVISION  CHANGE-CAUSE
1         <none>
2         <none>
3         <none>

deployment.apps/roll rolled back
deployment "roll" successfully rolled out
REVISION  CHANGE-CAUSE
1         <none>
3         <none>
4         <none>

NAME             REVISION   IMAGE               READY
roll-87db8b988   1          nginx:1.28          <none>
roll-c8c798587   4          nginx:1.29          3
roll-dc78f9956   3          nginx:0.0-missing   <none>
```

**Check:** the ReplicaSet with `nginx:1.29` was revision 2 and became revision 4 after the rollback. The revision number is kept in a ReplicaSet annotation; the history is just the list of existing ReplicaSets.

## Part 8. Pause, resume and restart

While paused, template changes pile up but are not applied; after `resume` they roll out as one revision:

```bash
kubectl -n learn-05 rollout pause deploy/roll
kubectl -n learn-05 set env deploy/roll MODE=paused
kubectl -n learn-05 set resources deploy/roll -c nginx --requests=cpu=10m,memory=16Mi
sleep 2
kubectl -n learn-05 get rs -l app=roll               # no new ReplicaSet yet
kubectl -n learn-05 rollout resume deploy/roll
kubectl -n learn-05 rollout status deploy/roll --timeout=90s
kubectl -n learn-05 rollout history deploy/roll      # two changes, one revision 5
```

```text
deployment.apps/roll paused
deployment.apps/roll env updated
deployment.apps/roll resource requirements updated
NAME             DESIRED   CURRENT   READY   AGE
roll-87db8b988   0         0         0       34s
roll-c8c798587   3         3         3       32s
roll-dc78f9956   0         0         0       26s
deployment.apps/roll resumed
deployment "roll" successfully rolled out
REVISION  CHANGE-CAUSE
1         <none>
3         <none>
4         <none>
5         <none>
```

`rollout restart` recreates the pods by writing an annotation with the time into the template: it is an ordinary update with a new revision:

```bash
kubectl -n learn-05 rollout restart deploy/roll
kubectl -n learn-05 rollout status deploy/roll --timeout=90s
kubectl -n learn-05 get deploy roll -o jsonpath='{.spec.template.metadata.annotations}{"\n"}'
kubectl -n learn-05 rollout history deploy/roll | tail -2
```

```text
deployment.apps/roll restarted
deployment "roll" successfully rolled out
{"kubectl.kubernetes.io/restartedAt":"2026-12-19T20:52:03+04:00"}
6         <none>

```

## Part 9. The immutable selector

```bash
kubectl -n learn-05 patch deploy roll -p '{"spec":{"selector":{"matchLabels":{"app":"roll2"}}}}'
```

```text
The Deployment "roll" is invalid:
* spec.template.metadata.labels: Invalid value: {"app":"roll"}: `selector` does not match template `labels`
* spec.selector: Invalid value: {"matchLabels":{"app":"roll2"}}: field is immutable
```

**Check:** two errors at once: the selector does not change after creation, and it must match the template labels. To change the selector, the Deployment is recreated.

## Cleaning up

```bash
kubectl delete namespace learn-05     # removes Deployments, ReplicaSets and pods at once
cd ~ && rm -rf /tmp/k8s05
kubectl get namespace learn-05        # expect: NotFound
```

```text
namespace "learn-05" deleted
Error from server (NotFound): namespaces "learn-05" not found
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md), [expert](expert.en.md), [exercises](exercises.en.md)
- Previous practicum: [pods](../04-pods/practice.en.md)
