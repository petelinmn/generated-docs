---
title: "Practicum: probes and resources"
lang: en
track: kubernetes
kind: module
doc: practice
slug: 11-probes-and-resources
part: 2
tags: [kubernetes, probes, liveness-probe, readiness-probe, startup-probe, resources, qos, cgroups, cpu-throttling, oomkilled, practice]
versions: "kind v0.30, Kubernetes 1.34.0, kubectl 1.34.1"
status: draft
updated: 2026-12-19
---

# Practicum: probes and resources

🌐 [Русский](practice.ru.md) · **English**

Here all the module's commands go in a row: from an empty terminal to cleaning up. The theory is in the [basic](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the exercises are in the [exercises](exercises.en.md).

> How to read: run the blocks top to bottom in one terminal. Lines after `#` are comments, you don't need to type them. The output is trimmed; pod names, IP addresses, times and node capacity will differ for you.

## Part 0. Preparation

**Terminal.** Ubuntu in WSL or Git Bash, Docker Desktop running, the kind cluster `learn` from the [module 03 practicum](../03-local-cluster-and-kubectl/practice.en.md). Commands with paths inside a container (`/tmp/...`, `/sys/...`, `/proc/...`) start with `MSYS_NO_PATHCONV=1`: without it Git Bash turns the path into `C:/Program Files/Git/...`.

```bash
kubectl config use-context kind-learn   # work with the learn cluster, not another one
kubectl create namespace learn-11       # everything of this practicum lives here
mkdir -p /tmp/k8s11 && cd /tmp/k8s11    # all manifests below go here
```

```text
Switched to context "kind-learn".
namespace/learn-11 created
```

## Part 1. Liveness: restarting a hung app

nginx does not serve `/healthz` (the answer is 404), so the liveness probe fails and the kubelet restarts the container.

```bash
cat > live-http.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata: {name: live-http}
spec:
  containers:
    - name: c
      image: nginx:1.29
      livenessProbe:
        httpGet: {path: /healthz, port: 80}
        periodSeconds: 3
        failureThreshold: 2
EOF
kubectl -n learn-11 apply -f live-http.yaml
sleep 25                                         # several probe periods
kubectl -n learn-11 get pod live-http
kubectl -n learn-11 describe pod live-http | grep -E 'Liveness:|Unhealthy|Killing'
```

```text
pod/live-http created
NAME        READY   STATUS             RESTARTS     AGE
live-http   0/1     CrashLoopBackOff   2 (7s ago)   25s
    Liveness:       http-get http://:80/healthz delay=0s timeout=1s period=3s #success=1 #failure=2
  Warning  Unhealthy  7s (x6 over 22s)   kubelet            Liveness probe failed: HTTP probe failed with statuscode: 404
  Normal   Killing    7s (x3 over 19s)   kubelet            Container c failed liveness probe, will be restarted
```

**Check:** `RESTARTS` grows, and after several restarts the kubelet waits between them (`CrashLoopBackOff`).

```bash
kubectl -n learn-11 delete pod live-http --now
```

## Part 2. Readiness: ready to take traffic

The probe reads the file `/tmp/ready`: no file means the pod is not ready, but it is not restarted.

```bash
cat > ready-flip.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata: {name: ready-flip}
spec:
  containers:
    - name: c
      image: nginx:1.29
      command: ["sh", "-c", "touch /tmp/ready; exec nginx -g 'daemon off;'"]
      readinessProbe:
        exec: {command: ["cat", "/tmp/ready"]}
        periodSeconds: 2
EOF
kubectl -n learn-11 apply -f ready-flip.yaml
kubectl -n learn-11 wait --for=condition=Ready pod/ready-flip --timeout=60s
MSYS_NO_PATHCONV=1 kubectl -n learn-11 exec ready-flip -- rm /tmp/ready   # make it "not ready"
sleep 8                                          # 3 failures x 2 s
kubectl -n learn-11 get pod ready-flip
kubectl -n learn-11 describe pod ready-flip | grep Unhealthy
```

```text
pod/ready-flip created
pod/ready-flip condition met
NAME         READY   STATUS    RESTARTS   AGE
ready-flip   0/1     Running   0          25s
  Warning  Unhealthy  1s (x7 over 21s)  kubelet            Readiness probe failed: cat: /tmp/ready: No such file or directory
```

```bash
MSYS_NO_PATHCONV=1 kubectl -n learn-11 exec ready-flip -- touch /tmp/ready  # ready again
sleep 4
kubectl -n learn-11 get pod ready-flip
kubectl -n learn-11 delete pod ready-flip --now
```

```text
NAME         READY   STATUS    RESTARTS   AGE
ready-flip   1/1     Running   0          30s
pod "ready-flip" deleted from learn-11 namespace
```

**Check:** `READY` switches `1/1 → 0/1 → 1/1`, while `RESTARTS` stays 0.

## Part 3. Requests: scheduling and limit validation

A pod that asks for 100 cores fits on no node.

```bash
cat > huge.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata: {name: huge}
spec:
  containers:
    - name: c
      image: nginx:1.29
      resources:
        requests: {cpu: "100"}
EOF
kubectl -n learn-11 apply -f huge.yaml
sleep 3
kubectl -n learn-11 get pod huge
kubectl -n learn-11 describe pod huge | grep FailedScheduling
kubectl -n learn-11 delete pod huge --now
```

```text
pod/huge created
NAME   READY   STATUS    RESTARTS   AGE
huge   0/1     Pending   0          3s
  Warning  FailedScheduling  3s    default-scheduler  0/1 nodes are available: 1 Insufficient cpu. no new claims to deallocate, preemption: 0/1 nodes are available: 1 Preemption is not helpful for scheduling.
pod "huge" deleted from learn-11 namespace
```

The API server rejects a limit below the request right away:

```bash
cat > badlimit.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata: {name: badlimit}
spec:
  containers:
    - name: c
      image: nginx:1.29
      resources:
        requests: {memory: 128Mi}
        limits: {memory: 64Mi}
EOF
kubectl -n learn-11 apply -f badlimit.yaml       # expect: error, nothing created
```

```text
The Pod "badlimit" is invalid: spec.containers[0].resources.requests: Invalid value: "128Mi": must be less than or equal to memory limit of 64Mi
```

## Part 4. QoS classes, cgroups and oom_score_adj

Four pods with different resources: requests = limits, requests below limits, no resources, requests only.

```bash
cat > qos.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata: {name: guaranteed}
spec:
  containers:
    - name: c
      image: busybox:1.37
      command: ["sleep", "3600"]
      resources:
        requests: {cpu: 100m, memory: 64Mi}
        limits: {cpu: 100m, memory: 64Mi}
---
apiVersion: v1
kind: Pod
metadata: {name: burstable}
spec:
  containers:
    - name: c
      image: busybox:1.37
      command: ["sleep", "3600"]
      resources:
        requests: {cpu: 50m, memory: 32Mi}
        limits: {memory: 128Mi}
---
apiVersion: v1
kind: Pod
metadata: {name: besteffort}
spec:
  containers:
    - name: c
      image: busybox:1.37
      command: ["sleep", "3600"]
---
apiVersion: v1
kind: Pod
metadata: {name: onlyreq}
spec:
  containers:
    - name: c
      image: busybox:1.37
      command: ["sleep", "3600"]
      resources:
        requests: {cpu: 100m, memory: 64Mi}
EOF
kubectl -n learn-11 apply -f qos.yaml
kubectl -n learn-11 wait --for=condition=Ready pod --all --timeout=90s
kubectl -n learn-11 get pods -o custom-columns=NAME:.metadata.name,QOS:.status.qosClass
```

```text
NAME         QOS
besteffort   BestEffort
burstable    Burstable
guaranteed   Guaranteed
onlyreq      Burstable
```

Now let's see what the resources turned into inside the container: the CPU quota, the memory limit, the CPU weight and `oom_score_adj` of PID 1.

```bash
for p in guaranteed burstable besteffort onlyreq; do
  echo "-- $p: $(MSYS_NO_PATHCONV=1 kubectl -n learn-11 exec $p -- cat /sys/fs/cgroup/cpu.max)" \
       "| $(MSYS_NO_PATHCONV=1 kubectl -n learn-11 exec $p -- cat /sys/fs/cgroup/memory.max)" \
       "| weight=$(MSYS_NO_PATHCONV=1 kubectl -n learn-11 exec $p -- cat /sys/fs/cgroup/cpu.weight)" \
       "| oom=$(MSYS_NO_PATHCONV=1 kubectl -n learn-11 exec $p -- cat /proc/1/oom_score_adj)"
done
```

```text
-- guaranteed: 10000 100000 | 67108864 | weight=4 | oom=-997
-- burstable: max 100000 | 134217728 | weight=2 | oom=999
-- besteffort: max 100000 | max | weight=1 | oom=1000
-- onlyreq: max 100000 | max | weight=4 | oom=998
```

**Check:** the `100m` limit became the quota `10000 100000` (10% of a core), 64Mi became `67108864` bytes, no limit means `max`. `oom_score_adj` is about −1000 for `Guaranteed` and 1000 for `BestEffort`. The `cpu.weight` grows with `requests.cpu`; the exact numbers depend on the conversion formula in the container runtime (4/2/1 here; the [advanced part](advanced.en.md#resources-through-cgroups) shows the values of another version).

```bash
kubectl -n learn-11 delete -f qos.yaml --now
```

## Part 5. CPU throttling

Two pods spin an empty loop for 20 seconds: one with a `100m` limit, the other without a limit. Then they sleep so the cgroup statistics can be read.

```bash
cat > burn.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata: {name: burn-limited}
spec:
  restartPolicy: Never
  containers:
    - name: c
      image: busybox:1.37
      command: ["sh", "-c", "timeout 20 sh -c 'while :; do :; done'; sleep 3600"]
      resources:
        limits: {cpu: 100m}
---
apiVersion: v1
kind: Pod
metadata: {name: burn-free}
spec:
  restartPolicy: Never
  containers:
    - name: c
      image: busybox:1.37
      command: ["sh", "-c", "timeout 20 sh -c 'while :; do :; done'; sleep 3600"]
EOF
kubectl -n learn-11 apply -f burn.yaml
kubectl -n learn-11 wait --for=condition=Ready pod --all --timeout=90s
sleep 25                                         # let the 20-second loop finish
for p in burn-limited burn-free; do
  echo "=== $p"
  MSYS_NO_PATHCONV=1 kubectl -n learn-11 exec $p -- cat /sys/fs/cgroup/cpu.stat | grep -E '^(usage_usec|nr_periods|nr_throttled|throttled_usec)'
done
```

```text
=== burn-limited
usage_usec 2070683
nr_periods 209
nr_throttled 205
throttled_usec 15965467
=== burn-free
usage_usec 20079380
nr_periods 0
nr_throttled 0
throttled_usec 0
```

**Check:** the limited pod got about 2 seconds of CPU out of 20 and was throttled in almost every period; the unlimited pod took a whole core.

```bash
kubectl -n learn-11 delete -f burn.yaml --now
```

## Part 6. Memory and OOMKilled

A container with a 20Mi limit tries to hold 100 MB in memory.

```bash
cat > oom.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata: {name: oom}
spec:
  restartPolicy: Never
  containers:
    - name: c
      image: busybox:1.37
      command: ["sh", "-c", "head -c 100m /dev/zero | tail"]
      resources:
        limits: {memory: 20Mi}
EOF
kubectl -n learn-11 apply -f oom.yaml
sleep 8
kubectl -n learn-11 get pod oom
kubectl -n learn-11 get pod oom -o jsonpath='reason={.status.containerStatuses[0].state.terminated.reason} exit={.status.containerStatuses[0].state.terminated.exitCode}{"\n"}'
kubectl -n learn-11 delete pod oom --now
```

```text
pod/oom created
NAME   READY   STATUS      RESTARTS   AGE
oom    0/1     OOMKilled   0          8s
reason=OOMKilled exit=137
pod "oom" deleted from learn-11 namespace
```

**Check:** the reason is `OOMKilled`, exit code 137 (128 + signal 9, SIGKILL).

## Part 7. Node capacity and kubectl top

```bash
kubectl get node learn-control-plane -o jsonpath='cpu={.status.allocatable.cpu} mem={.status.allocatable.memory} pods={.status.allocatable.pods}{"\n"}'
kubectl describe node learn-control-plane | sed -n '/Allocated resources/,/Events/p'
kubectl top pods -n learn-11                     # expect: error, there is no metrics-server
```

```text
cpu=20 mem=32697496Ki pods=110
Allocated resources:
  (Total limits may be over 100 percent, i.e., overcommitted.)
  Resource           Requests    Limits
  --------           --------    ------
  cpu                950m (4%)   100m (0%)
  memory             290Mi (0%)  390Mi (1%)
  ephemeral-storage  0 (0%)      0 (0%)
...
Events:
error: Metrics API not available
```

**Check:** allocatable is what the scheduler compares the sum of requests with. `kubectl top` does not work without metrics-server; installing it is covered in modules 15 and 16.

## Part 8. Slow start and the startup probe

The app takes 25 seconds to start. Without a startup probe, liveness kills it before it manages to start; with a startup probe, liveness waits up to 15 × 3 = 45 seconds.

```bash
cat > slow.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata: {name: slow-nostartup}
spec:
  containers:
    - name: c
      image: nginx:1.29
      command: ["sh", "-c", "sleep 25; exec nginx -g 'daemon off;'"]
      livenessProbe:
        httpGet: {path: /, port: 80}
        periodSeconds: 3
        failureThreshold: 2
---
apiVersion: v1
kind: Pod
metadata: {name: slow-startup}
spec:
  containers:
    - name: c
      image: nginx:1.29
      command: ["sh", "-c", "sleep 25; exec nginx -g 'daemon off;'"]
      startupProbe:
        httpGet: {path: /, port: 80}
        periodSeconds: 3
        failureThreshold: 15
      livenessProbe:
        httpGet: {path: /, port: 80}
        periodSeconds: 3
        failureThreshold: 2
      readinessProbe:
        httpGet: {path: /, port: 80}
        periodSeconds: 3
EOF
kubectl -n learn-11 apply -f slow.yaml
sleep 45
kubectl -n learn-11 get pods
kubectl -n learn-11 get events --field-selector involvedObject.name=slow-nostartup,reason=Unhealthy
kubectl -n learn-11 get events --field-selector involvedObject.name=slow-startup,reason=Unhealthy
```

```text
NAME             READY   STATUS    RESTARTS     AGE
slow-nostartup   1/1     Running   1 (9s ago)   46s
slow-startup     1/1     Running   0            45s
LAST SEEN   TYPE      REASON      OBJECT               MESSAGE
3s          Warning   Unhealthy   pod/slow-nostartup   Liveness probe failed: Get "http://10.244.0.129:80/": dial tcp 10.244.0.129:80: connect: connection refused
LAST SEEN   TYPE      REASON      OBJECT             MESSAGE
21s         Warning   Unhealthy   pod/slow-startup   Startup probe failed: Get "http://10.244.0.130:80/": dial tcp 10.244.0.130:80: connect: connection refused
```

**Check:** `slow-nostartup` has already been restarted and will be restarted again (and it shows `1/1` because it has no readiness probe), `slow-startup` started without restarts.

```bash
kubectl -n learn-11 delete -f slow.yaml --now
```

## Part 9. tcpSocket and gRPC on closed ports

```bash
cat > probes-closed.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata: {name: tcp-bad}
spec:
  containers:
    - name: c
      image: nginx:1.29
      readinessProbe:
        tcpSocket: {port: 9999}
        periodSeconds: 3
---
apiVersion: v1
kind: Pod
metadata: {name: grpc-probe}
spec:
  containers:
    - name: c
      image: nginx:1.29
      livenessProbe:
        grpc: {port: 9000}
        periodSeconds: 3
EOF
kubectl -n learn-11 apply -f probes-closed.yaml
sleep 12
kubectl -n learn-11 get pods
kubectl -n learn-11 describe pod tcp-bad | grep -E 'Readiness:|Unhealthy'
kubectl -n learn-11 describe pod grpc-probe | grep -E 'Liveness:|Unhealthy'
```

```text
NAME         READY   STATUS    RESTARTS     AGE
grpc-probe   1/1     Running   1 (2s ago)   13s
tcp-bad      0/1     Running   0            13s
    Readiness:      tcp-socket :9999 delay=0s timeout=1s period=3s #success=1 #failure=3
  Warning  Unhealthy  3s (x5 over 11s)  kubelet            Readiness probe failed: dial tcp 10.244.0.131:9999: connect: connection refused
    Liveness:       grpc <pod>:9000  delay=0s timeout=1s period=3s #success=1 #failure=3
  Warning  Unhealthy  2s (x3 over 8s)   kubelet            Liveness probe failed: timeout: failed to connect service "10.244.0.132:9000" within 1s: context deadline exceeded
```

**Check:** a failed readiness probe leaves the pod `Running` without traffic, a failed liveness probe restarts the container.

## Cleaning up

```bash
kubectl delete namespace learn-11               # all remaining pods go with it
cd ~ && rm -rf /tmp/k8s11
kubectl get namespace learn-11                  # expect: NotFound
```

```text
namespace "learn-11" deleted
Error from server (NotFound): namespaces "learn-11" not found
```

## Related materials

- [Basic theory](basics.en.md), [advanced](advanced.en.md), [expert](expert.en.md), [exercises](exercises.en.md)
- Previous practicum: [namespaces and RBAC](../10-namespaces-and-rbac/practice.en.md)
