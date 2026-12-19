---
title: "Practicum: troubleshooting"
lang: en
track: kubernetes
kind: module
doc: practice
slug: 21-troubleshooting
part: 3
tags: [troubleshooting, debugging, crashloopbackoff, imagepullbackoff, oomkilled, kubectl-debug, practice]
versions: "kind v0.30, Kubernetes 1.34.0, kubectl 1.34.1"
status: draft
updated: 2026-12-19
---

# Practicum: troubleshooting

🌐 [Русский](practice.ru.md) · **English**

Here all the module's commands go in a row: from an empty terminal to cleaning up. The theory is in the [basic](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the exercises are in the [exercises](exercises.en.md).

> How to read: run the blocks top to bottom in one terminal. Lines after `#` are comments, you don't need to type them. The output is trimmed; times, IPs and pod names will differ for you. Parts 1–5 run on the `learn` cluster, part 6 on a temporary two-node cluster: one node is stopped there.

## Part 0. Preparation

**Terminal.** Ubuntu in WSL or Git Bash, Docker Desktop running, the kind cluster `learn` from the [module 03 practicum](../03-local-cluster-and-kubectl/practice.en.md), and `kind` for part 6.

```bash
kubectl config use-context kind-learn   # work with the learn cluster, not another one
kubectl create namespace learn-21       # all broken objects live here
mkdir -p /tmp/k8s21 && cd /tmp/k8s21    # manifests go here
```

```text
Switched to context "kind-learn".
namespace/learn-21 created
```

## Part 1. Typical pod failures

Eight objects, each with a deliberately wrong setting:

```bash
cat > broken.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata: {name: badimg}
spec:
  containers: [{name: app, image: nginx:no-such-tag}]
---
apiVersion: v1
kind: Pod
metadata: {name: noreg}
spec:
  containers: [{name: app, image: registry.invalid/app:1}]
---
apiVersion: v1
kind: Pod
metadata: {name: nocfg}
spec:
  containers:
  - name: app
    image: nginx:1.29
    envFrom: [{configMapRef: {name: missing-cm}}]
---
apiVersion: v1
kind: Pod
metadata: {name: badcmd}
spec:
  containers: [{name: app, image: busybox:1.37, command: ["/no/such/binary"]}]
---
apiVersion: v1
kind: Pod
metadata: {name: oom}
spec:
  containers:
  - name: app
    image: busybox:1.37
    command: ["sh", "-c", "head -c 100m /dev/zero | tail"]
    resources: {limits: {memory: 50Mi}}
---
apiVersion: v1
kind: Pod
metadata: {name: crash}
spec:
  containers: [{name: app, image: busybox:1.37, command: ["sh", "-c", "echo starting; echo 'config not found' >&2; exit 1"]}]
---
apiVersion: v1
kind: PersistentVolumeClaim
metadata: {name: nopv}
spec:
  storageClassName: no-such-class
  accessModes: [ReadWriteOnce]
  resources: {requests: {storage: 1Gi}}
---
apiVersion: v1
kind: Pod
metadata: {name: pvcpod}
spec:
  containers: [{name: app, image: busybox:1.37, command: ["sleep", "3600"], volumeMounts: [{name: d, mountPath: /data}]}]
  volumes: [{name: d, persistentVolumeClaim: {claimName: nopv}}]
EOF
kubectl -n learn-21 apply -f broken.yaml
sleep 45
kubectl -n learn-21 get pods
```

```text
pod/badimg created
...
pod/pvcpod created
NAME     READY   STATUS                       RESTARTS      AGE
badcmd   0/1     CrashLoopBackOff             2 (31s ago)   46s
badimg   0/1     ImagePullBackOff             0             46s
crash    0/1     Error                        3 (31s ago)   46s
nocfg    0/1     CreateContainerConfigError   0             46s
noreg    0/1     ImagePullBackOff             0             46s
oom      0/1     CrashLoopBackOff             2 (29s ago)   46s
pvcpod   0/1     Pending                      0             45s
```

The statuses `ErrImagePull`/`ImagePullBackOff`, `RunContainerError`/`CrashLoopBackOff` and `OOMKilled`/`CrashLoopBackOff` alternate: repeat `get pods`, and some of them will change. The causes are in the container's `state` and `lastState`:

```bash
kubectl -n learn-21 get pod badimg -o jsonpath='{.status.containerStatuses[0].state}{"\n"}'
kubectl -n learn-21 get pod noreg -o jsonpath='{.status.containerStatuses[0].state.waiting.message}{"\n"}'
kubectl -n learn-21 get pod nocfg -o jsonpath='{.status.containerStatuses[0].state}{"\n"}'
kubectl -n learn-21 get events --field-selector involvedObject.name=badcmd,reason=Failed -o jsonpath='{.items[0].message}{"\n"}'
kubectl -n learn-21 get pod badcmd -o jsonpath='{.status.containerStatuses[0].lastState.terminated.reason} {.status.containerStatuses[0].lastState.terminated.exitCode}{"\n"}'
kubectl -n learn-21 get pod oom -o jsonpath='{.status.containerStatuses[0].lastState.terminated}{"\n"}'
kubectl -n learn-21 get pod crash -o jsonpath='{.status.containerStatuses[0].lastState.terminated.reason} {.status.containerStatuses[0].lastState.terminated.exitCode}{"\n"}'
kubectl -n learn-21 logs crash --previous       # stdout and stderr of the previous run
```

```text
{"waiting":{"message":"Back-off pulling image \"nginx:no-such-tag\": ErrImagePull: rpc error: code = NotFound desc = failed to pull and unpack image \"docker.io/library/nginx:no-such-tag\": failed to resolve reference \"docker.io/library/nginx:no-such-tag\": docker.io/library/nginx:no-such-tag: not found","reason":"ImagePullBackOff"}}
failed to pull and unpack image "registry.invalid/app:1": failed to resolve reference "registry.invalid/app:1": failed to do request: Head "https://registry.invalid/v2/app/manifests/1": dial tcp: lookup registry.invalid on 192.168.65.254:53: server misbehaving
{"waiting":{"message":"configmap \"missing-cm\" not found","reason":"CreateContainerConfigError"}}
Error: failed to create containerd task: failed to create shim task: OCI runtime create failed: runc create failed: unable to start container process: error during container init: exec: "/no/such/binary": stat /no/such/binary: no such file or directory
StartError 128
{"containerID":"containerd://3346f2...","exitCode":137,"finishedAt":"2026-12-19T19:02:22Z","reason":"OOMKilled","startedAt":"2026-12-19T19:02:21Z"}
Error 1
starting
config not found
```

`Pending` is explained not by the pod itself but by the related PVC:

```bash
kubectl -n learn-21 describe pod pvcpod | tail -1
kubectl -n learn-21 describe pvc nopv | tail -1
```

```text
  Warning  FailedScheduling  51s   default-scheduler  0/1 nodes are available: pod has unbound immediate PersistentVolumeClaims. not found
  Warning  ProvisioningFailed  5s (x5 over 52s)  persistentvolume-controller  storageclass.storage.k8s.io "no-such-class" not found
```

## Part 2. Fixes and exit code 137 without OOM

Create the missing ConfigMap, and the pod starts by itself on the next attempt. A pod's image can be changed in place:

```bash
kubectl -n learn-21 create configmap missing-cm --from-literal=MODE=demo
kubectl -n learn-21 set image pod/badimg app=nginx:1.29
sleep 15
kubectl -n learn-21 get pod nocfg badimg
kubectl -n learn-21 exec nocfg -- printenv MODE
```

```text
configmap/missing-cm created
pod/badimg image updated
NAME     READY   STATUS    RESTARTS   AGE
nocfg    1/1     Running   0          77s
badimg   1/1     Running   0          77s
demo
```

A PVC's `storageClassName` cannot be changed, so we recreate the PVC and the pod with the existing `standard` class:

```bash
kubectl get storageclass
kubectl -n learn-21 delete pod pvcpod
kubectl -n learn-21 delete pvc nopv
cat > pvc.yaml <<'EOF'
apiVersion: v1
kind: PersistentVolumeClaim
metadata: {name: nopv}
spec:
  storageClassName: standard
  accessModes: [ReadWriteOnce]
  resources: {requests: {storage: 1Gi}}
---
apiVersion: v1
kind: Pod
metadata: {name: pvcpod}
spec:
  containers: [{name: app, image: busybox:1.37, command: ["sleep", "3600"], volumeMounts: [{name: d, mountPath: /data}]}]
  volumes: [{name: d, persistentVolumeClaim: {claimName: nopv}}]
EOF
kubectl -n learn-21 apply -f pvc.yaml
kubectl -n learn-21 wait --for=condition=Ready pod/pvcpod --timeout=120s
kubectl -n learn-21 get pvc nopv
```

```text
NAME                 PROVISIONER             RECLAIMPOLICY   VOLUMEBINDINGMODE      ALLOWVOLUMEEXPANSION   AGE
standard (default)   rancher.io/local-path   Delete          WaitForFirstConsumer   false                  2d2h
pod "pvcpod" deleted from learn-21 namespace
persistentvolumeclaim "nopv" deleted from learn-21 namespace
persistentvolumeclaim/nopv created
pod/pvcpod created
pod/pvcpod condition met
NAME   STATUS   VOLUME                                     CAPACITY   ACCESS MODES   STORAGECLASS   VOLUMEATTRIBUTESCLASS   AGE
nopv   Bound    pvc-87039814-cf94-4ff9-83f5-711ce778023f   1Gi        RWO            standard       <unset>                 6s
```

Do not apply `broken.yaml` again: `apply` would give `badimg` the broken image back. Exit code `137` also happens without running out of memory — it is just `SIGKILL`:

```bash
kubectl -n learn-21 run k137 --image=busybox:1.37 --restart=Never -- sh -c 'sleep 1000 & kill -9 $!; wait $!'
sleep 8
kubectl -n learn-21 get pod k137
kubectl -n learn-21 get pod k137 -o jsonpath='{.status.containerStatuses[0].state.terminated.reason} {.status.containerStatuses[0].state.terminated.exitCode}{"\n"}'
```

```text
pod/k137 created
NAME   READY   STATUS   RESTARTS   AGE
k137   0/1     Error    0          8s
Error 137
```

**Check:** `oom` and `k137` both have code `137`, but the `reason` differs: `OOMKilled` and `Error`.

## Part 3. A Service without endpoints and a stuck rollout

A `web` Deployment with a readiness probe, three Services for it (a correct one, one with a typo in the selector, one with a wrong `targetPort`) and a client:

```bash
cat > web.yaml <<'EOF'
apiVersion: apps/v1
kind: Deployment
metadata: {name: web}
spec:
  replicas: 2
  selector: {matchLabels: {app: web}}
  template:
    metadata: {labels: {app: web}}
    spec:
      containers:
      - name: nginx
        image: nginx:1.29
        ports: [{containerPort: 80}]
        readinessProbe: {httpGet: {path: /, port: 80}, periodSeconds: 2}
---
apiVersion: v1
kind: Service
metadata: {name: web}
spec: {selector: {app: web}, ports: [{port: 80}]}
---
apiVersion: v1
kind: Service
metadata: {name: web-typo}
spec: {selector: {app: wbe}, ports: [{port: 80}]}
---
apiVersion: v1
kind: Service
metadata: {name: web-port}
spec: {selector: {app: web}, ports: [{port: 80, targetPort: 8080}]}
---
apiVersion: v1
kind: Pod
metadata: {name: client}
spec:
  containers: [{name: c, image: busybox:1.37, command: ["sleep", "3600"]}]
EOF
kubectl -n learn-21 apply -f web.yaml
kubectl -n learn-21 rollout status deploy/web --timeout=120s
kubectl -n learn-21 wait --for=condition=Ready pod/client --timeout=60s
kubectl -n learn-21 get endpoints web web-typo web-port
kubectl -n learn-21 get endpointslices
for s in web web-typo web-port; do echo -n "$s: "; kubectl -n learn-21 exec client -- wget -q -T 3 -O /dev/null http://$s 2>&1 && echo OK; done
```

```text
deployment "web" successfully rolled out
pod/client condition met
Warning: v1 Endpoints is deprecated in v1.33+; use discovery.k8s.io/v1 EndpointSlice
NAME       ENDPOINTS                           AGE
web        10.244.0.38:80,10.244.0.39:80       2s
web-typo   <none>                              2s
web-port   10.244.0.38:8080,10.244.0.39:8080   2s
NAME             ADDRESSTYPE   PORTS     ENDPOINTS                 AGE
web-fz8s8        IPv4          80        10.244.0.38,10.244.0.39   2s
web-port-65jxz   IPv4          8080      10.244.0.38,10.244.0.39   2s
web-typo-z5r77   IPv4          <unset>   <unset>                   2s
web: OK
web-typo: wget: can't connect to remote host (10.96.196.141): Connection refused
command terminated with exit code 1
web-port: wget: can't connect to remote host (10.96.98.214): Connection refused
command terminated with exit code 1
```

Both mistakes give the same `Connection refused`; they differ only in the endpoints. Now break the probe: the `/ready` path returns `404` in nginx.

```bash
kubectl -n learn-21 patch deploy web --type=json -p '[{"op":"replace","path":"/spec/template/spec/containers/0/readinessProbe/httpGet/path","value":"/ready"}]'
sleep 15
kubectl -n learn-21 get pods -l app=web
kubectl -n learn-21 get deploy web
kubectl -n learn-21 rollout status deploy/web --timeout=10s
kubectl -n learn-21 get events --field-selector reason=Unhealthy -o jsonpath='{.items[0].message}{"\n"}'
kubectl -n learn-21 get endpoints web 2>/dev/null
kubectl -n learn-21 get endpointslices -l kubernetes.io/service-name=web -o jsonpath='{range .items[0].endpoints[*]}{.addresses[0]} ready={.conditions.ready}{"\n"}{end}'
```

```text
deployment.apps/web patched
NAME                   READY   STATUS    RESTARTS   AGE
web-77dbf98677-fzw97   0/1     Running   0          15s
web-85f68797dd-9nvjn   1/1     Running   0          22s
web-85f68797dd-gr42v   1/1     Running   0          22s
NAME   READY   UP-TO-DATE   AVAILABLE   AGE
web    2/2     1            2           22s
Waiting for deployment "web" rollout to finish: 1 out of 2 new replicas have been updated...
error: timed out waiting for the condition
Readiness probe failed: HTTP probe failed with statuscode: 404
NAME   ENDPOINTS                       AGE
web    10.244.0.38:80,10.244.0.39:80   36s
10.244.0.38 ready=true
10.244.0.39 ready=true
10.244.0.41 ready=false
```

The new pod is in the EndpointSlice with `ready=false`, but gets no traffic: it is not in `Endpoints`. The old pods keep working. Roll back to the previous version:

```bash
kubectl -n learn-21 rollout undo deploy/web
kubectl -n learn-21 rollout status deploy/web --timeout=60s
```

```text
deployment.apps/web rolled back
deployment "web" successfully rolled out
```

## Part 4. DNS and kubectl debug

```bash
kubectl -n learn-21 exec client -- nslookup web.learn-21.svc.cluster.local
kubectl -n learn-21 exec client -- nslookup nosuch.learn-21.svc.cluster.local
MSYS_NO_PATHCONV=1 kubectl -n learn-21 exec client -- cat /etc/resolv.conf
kubectl -n kube-system get svc kube-dns
kubectl -n kube-system get pods -l k8s-app=kube-dns
```

```text
Server:		10.96.0.10
Address:	10.96.0.10:53

Name:	web.learn-21.svc.cluster.local
Address: 10.96.115.231

Server:		10.96.0.10
Address:	10.96.0.10:53

** server can't find nosuch.learn-21.svc.cluster.local: NXDOMAIN
...
command terminated with exit code 1
search learn-21.svc.cluster.local svc.cluster.local cluster.local
nameserver 10.96.0.10
options ndots:5
NAME       TYPE        CLUSTER-IP   EXTERNAL-IP   PORT(S)                  AGE
kube-dns   ClusterIP   10.96.0.10   <none>        53/UDP,53/TCP,9153/TCP   2d2h
NAME                       READY   STATUS    RESTARTS       AGE
coredns-66bc5c9577-8rjc2   1/1     Running   1 (148m ago)   2d2h
coredns-66bc5c9577-ss9h5   1/1     Running   1 (148m ago)   2d2h
```

An image without a shell: `exec` is useless, while an ephemeral container sees the target's processes (`--target`):

```bash
kubectl -n learn-21 run nosh --image=registry.k8s.io/pause:3.10
kubectl -n learn-21 wait --for=condition=Ready pod/nosh --timeout=60s
kubectl -n learn-21 exec nosh -- sh -c 'echo hi'                 # expect: sh not found
kubectl -n learn-21 debug pod/nosh --image=busybox:1.37 --target=nosh -c dbg -- sleep 300   # no --profile: legacy
sleep 5
MSYS_NO_PATHCONV=1 kubectl -n learn-21 exec nosh -c dbg -- sh -c 'ps; ls /proc/1/root/'
```

```text
pod/nosh created
pod/nosh condition met
error: Internal error occurred: ... exec: "sh": executable file not found in $PATH
Targeting container "nosh". If you don't see processes from this container it may be because the container runtime doesn't support this feature.
--profile=legacy is deprecated and will be removed in the future. It is recommended to explicitly specify a profile, for example "--profile=general".
PID   USER     TIME  COMMAND
    1 65535     0:00 /pause
   17 root      0:00 sleep 300
   27 root      0:00 sh -c ps; ls /proc/1/root/
   33 root      0:00 ps
ls: /proc/1/root/: Permission denied
command terminated with exit code 1
```

`pause` runs as user `65535`, and the deprecated default profile `legacy` gives no right to read another process's files. With the `general` profile (and `sysadmin`) it works:

```bash
kubectl -n learn-21 debug pod/nosh --image=busybox:1.37 --target=nosh --profile=general -c dbg2 -- sleep 300
sleep 5
MSYS_NO_PATHCONV=1 kubectl -n learn-21 exec nosh -c dbg2 -- ls /proc/1/root/
```

```text
Targeting container "nosh". If you don't see processes from this container it may be because the container runtime doesn't support this feature.
dev
etc
pause
proc
product_uuid
sys
var
```

In nginx the master process runs as `root`, and its files are visible with any profile. The containers of a pod share the network:

```bash
W=$(kubectl -n learn-21 get pod -l app=web -o jsonpath='{.items[0].metadata.name}')
kubectl -n learn-21 debug pod/$W --image=busybox:1.37 --target=nginx --profile=general -c dbg -- sleep 300
sleep 5
MSYS_NO_PATHCONV=1 kubectl -n learn-21 exec $W -c dbg -- sh -c 'ps | head -4; ls /proc/1/root/etc/nginx | head -3; wget -qO- -T2 localhost | head -2'
kubectl -n learn-21 get pod $W -o jsonpath='{.spec.ephemeralContainers[0].name}{"\n"}'
```

```text
Targeting container "nginx". If you don't see processes from this container it may be because the container runtime doesn't support this feature.
PID   USER     TIME  COMMAND
    1 root      0:00 nginx: master process nginx -g daemon off;
   33 101       0:00 nginx: worker process
   34 101       0:00 nginx: worker process
conf.d
fastcgi_params
mime.types
<!DOCTYPE html>
<html>
dbg
```

A crashing pod can be copied with another command and the copy inspected:

```bash
kubectl -n learn-21 debug crash --copy-to=crash-dbg --container=app --profile=general -- sleep 3600
kubectl -n learn-21 wait --for=condition=Ready pod/crash-dbg --timeout=60s
kubectl -n learn-21 get pod crash crash-dbg
kubectl -n learn-21 exec crash-dbg -- sh -c 'echo inside; ls / | head -3'
```

```text
pod/crash-dbg condition met
NAME        READY   STATUS    RESTARTS       AGE
crash       0/1     Error     5 (100s ago)   3m11s
crash-dbg   1/1     Running   0              2s
inside
bin
dev
etc
```

Debugging a node: a pod with the node's file system in `/host`. It stays after it finishes, so delete it:

```bash
MSYS_NO_PATHCONV=1 kubectl -n learn-21 debug node/learn-control-plane --image=busybox:1.37 --profile=general -- sh -c 'ls /host/etc/kubernetes; cat /host/etc/hostname'
sleep 8
P=$(kubectl -n learn-21 get pods -o name | grep node-debugger)
kubectl -n learn-21 get $P
kubectl -n learn-21 logs $P
kubectl -n learn-21 delete $P
```

```text
Creating debugging pod node-debugger-learn-control-plane-lk87f with container debugger on node learn-control-plane.
NAME                                      READY   STATUS      RESTARTS   AGE
node-debugger-learn-control-plane-lk87f   0/1     Completed   0          9s
admin.conf
controller-manager.conf
kubelet.conf
manifests
pki
scheduler.conf
super-admin.conf
learn-control-plane
pod "node-debugger-learn-control-plane-lk87f" deleted from learn-21 namespace
```

## Part 5. Terminating and a quota

A finalizer holds the object after `delete`:

```bash
kubectl -n learn-21 create cm fin
kubectl -n learn-21 patch cm fin -p '{"metadata":{"finalizers":["example.com/block"]}}'
kubectl -n learn-21 delete cm fin --wait=false
kubectl -n learn-21 get cm fin -o jsonpath='{.metadata.deletionTimestamp}{" "}{.metadata.finalizers}{"\n"}'
kubectl -n learn-21 patch cm fin --type=merge -p '{"metadata":{"finalizers":null}}'
kubectl -n learn-21 get cm fin                   # expect: NotFound
```

```text
configmap/fin created
configmap/fin patched
configmap "fin" deleted from learn-21 namespace
2026-12-19T19:05:34Z ["example.com/block"]
configmap/fin patched
Error from server (NotFound): configmaps "fin" not found
```

The quota goes into a separate namespace so that the pod count is predictable:

```bash
kubectl create namespace learn-21q
kubectl -n learn-21q create quota q --hard=pods=2
kubectl -n learn-21q create deploy qd --image=nginx:1.29 --replicas=5
sleep 10
kubectl -n learn-21q get deploy qd
kubectl -n learn-21q get quota q
kubectl -n learn-21q get events --field-selector reason=FailedCreate -o jsonpath='{.items[0].message}{"\n"}'
kubectl -n learn-21q get deploy qd -o jsonpath='{.status.conditions[?(@.type=="ReplicaFailure")].reason}{"\n"}'
```

```text
namespace/learn-21q created
resourcequota/q created
deployment.apps/qd created
NAME   READY   UP-TO-DATE   AVAILABLE   AGE
qd     2/5     2            2           10s
NAME   REQUEST     LIMIT   AGE
q      pods: 2/2           10s
Error creating: pods "qd-f7bb677cc-qzj59" is forbidden: exceeded quota: q, requested: pods=1, used: pods=2, limited: pods=2
FailedCreate
```

## Part 6. A NotReady node

> ⚠️ Dangerous step: a node container is stopped here. Do it only on the temporary `learn21` cluster; the way back is `docker start learn21-worker`, and the whole cluster is deleted at the end of the part.

```bash
cat > kind21.yaml <<'EOF'
kind: Cluster
apiVersion: kind.x-k8s.io/v1alpha4
nodes:
- role: control-plane
- role: worker
EOF
kind create cluster --name learn21 --config kind21.yaml   # about 30 s; switches kubectl to kind-learn21
kubectl config current-context
kubectl wait --for=condition=Ready node --all --timeout=120s
```

```text
Creating cluster "learn21" ...
...
kind-learn21
node/learn21-control-plane condition met
node/learn21-worker condition met
```

A Deployment with `tolerationSeconds: 30` and a bare pod with the default toleration, both on `learn21-worker`:

```bash
cat > tol.yaml <<'EOF'
apiVersion: apps/v1
kind: Deployment
metadata: {name: app}
spec:
  replicas: 2
  selector: {matchLabels: {app: app}}
  template:
    metadata: {labels: {app: app}}
    spec:
      nodeSelector: {kubernetes.io/hostname: learn21-worker}
      tolerations:
      - {key: node.kubernetes.io/unreachable, operator: Exists, effect: NoExecute, tolerationSeconds: 30}
      containers: [{name: c, image: busybox:1.37, command: ["sleep", "3600"]}]
---
apiVersion: v1
kind: Pod
metadata: {name: plain}
spec:
  nodeSelector: {kubernetes.io/hostname: learn21-worker}
  containers: [{name: c, image: busybox:1.37, command: ["sleep", "3600"]}]
EOF
kubectl apply -f tol.yaml
kubectl rollout status deploy/app --timeout=120s
kubectl wait --for=condition=Ready pod/plain --timeout=60s
kubectl get pod plain -o jsonpath='{range .spec.tolerations[*]}{.key} {.effect} {.tolerationSeconds}{"\n"}{end}'
```

```text
deployment.apps/app created
pod/plain created
deployment "app" successfully rolled out
pod/plain condition met
node.kubernetes.io/not-ready NoExecute 300
node.kubernetes.io/unreachable NoExecute 300
```

Stop the node and watch for 7 minutes (the loop prints a line every 10 seconds):

```bash
docker stop learn21-worker
s=$(date +%s); for i in $(seq 1 40); do sleep 10; t=$(( $(date +%s)-s )); st=$(kubectl get node learn21-worker -o jsonpath='{.status.conditions[?(@.type=="Ready")].status}'); pods=$(kubectl get pods --no-headers | awk '{printf "%s:%s ", $1, $3}'); echo "t=$t ready=$st $pods"; done
```

```text
learn21-worker
t=10 ready=True app-5c68c7cff7-pkhbb:Running app-5c68c7cff7-rlp4p:Running plain:Running
t=42 ready=True app-5c68c7cff7-pkhbb:Running app-5c68c7cff7-rlp4p:Running plain:Running
t=52 ready=Unknown app-5c68c7cff7-pkhbb:Running app-5c68c7cff7-rlp4p:Running plain:Running
t=73 ready=Unknown app-5c68c7cff7-pkhbb:Running app-5c68c7cff7-rlp4p:Running plain:Running
t=84 ready=Unknown app-5c68c7cff7-8chc9:Pending app-5c68c7cff7-h6ddv:Pending app-5c68c7cff7-pkhbb:Terminating app-5c68c7cff7-rlp4p:Terminating plain:Running
...
t=346 ready=Unknown ... plain:Running
t=356 ready=Unknown ... plain:Terminating
...
t=419 ready=Unknown app-5c68c7cff7-8chc9:Pending app-5c68c7cff7-h6ddv:Pending app-5c68c7cff7-pkhbb:Terminating app-5c68c7cff7-rlp4p:Terminating plain:Terminating
```

- For about 50 seconds the node is still `Ready`, then the conditions become `Unknown`.
- The `app` pods are evicted about 30 seconds after that; the new ones are `Pending`, because `nodeSelector` pins them to the unreachable node.
- `plain` is evicted about 300 seconds after `NotReady`, and until then it showed `Running`, although the node was already gone.
- The evicted pods stay `Terminating`: the kubelet does not confirm that they stopped.

```bash
kubectl get node learn21-worker -o jsonpath='{range .spec.taints[*]}{.key} {.effect}{"\n"}{end}'
kubectl get node learn21-worker -o jsonpath='{range .status.conditions[*]}{.type} {.status} {.reason}{"\n"}{end}'
kubectl get nodes
docker start learn21-worker                       # return the node
s=$(date +%s); for i in $(seq 1 18); do sleep 5; st=$(kubectl get node learn21-worker -o jsonpath='{.status.conditions[?(@.type=="Ready")].status}'); echo "t=$(( $(date +%s)-s )) ready=$st"; [ "$st" = True ] && break; done
sleep 20
kubectl get pods -o wide
kubectl get node learn21-worker -o jsonpath='{.spec.taints}{"\n"}'   # expect: empty
```

```text
node.kubernetes.io/unreachable NoSchedule
node.kubernetes.io/unreachable NoExecute
MemoryPressure Unknown NodeStatusUnknown
DiskPressure Unknown NodeStatusUnknown
PIDPressure Unknown NodeStatusUnknown
Ready Unknown NodeStatusUnknown
NAME                    STATUS     ROLES           AGE     VERSION
learn21-control-plane   Ready      control-plane   7m51s   v1.34.0
learn21-worker          NotReady   <none>          7m39s   v1.34.0
learn21-worker
t=5 ready=True
NAME                   READY   STATUS    RESTARTS   AGE     IP           NODE             NOMINATED NODE   READINESS GATES
app-5c68c7cff7-8chc9   1/1     Running   0          6m14s   10.244.1.3   learn21-worker   <none>           <none>
app-5c68c7cff7-h6ddv   1/1     Running   0          6m14s   10.244.1.2   learn21-worker   <none>           <none>
```

The node is back, the taints are removed, and the Deployment runs its two replicas again. The bare pod `plain` did not come back: nobody recreates it.

```bash
kind delete cluster --name learn21
kubectl config use-context kind-learn
```

```text
Deleting cluster "learn21" ...
Deleted nodes: ["learn21-control-plane" "learn21-worker"]
Switched to context "kind-learn".
```

## Cleaning up

```bash
kubectl delete namespace learn-21 learn-21q      # pods, PVC (its volume is deleted too), Services
cd ~ && rm -rf /tmp/k8s21
kubectl get pv                                   # expect: No resources found
kind get clusters                                # learn21 is gone
```

```text
namespace "learn-21" deleted
namespace "learn-21q" deleted
No resources found
learn
```

## Related materials

- [Basic theory](basics.en.md), [advanced](advanced.en.md), [expert](expert.en.md), [exercises](exercises.en.md)
- Logs and events: [module 16 practicum](../16-observability/practice.en.md); taints and `tolerationSeconds`: [module 18 practicum](../18-scheduling/practice.en.md)
- Previous practicum: [GitOps and Argo CD](../20-gitops/practice.en.md)
