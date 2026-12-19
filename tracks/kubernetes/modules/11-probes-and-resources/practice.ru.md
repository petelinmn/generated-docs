---
title: "Практикум: пробы и ресурсы"
lang: ru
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

# Практикум: пробы и ресурсы

🌐 **Русский** · [English](practice.en.md)

Здесь все команды модуля идут подряд: от пустого терминала до очистки. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, упражнения — в [упражнениях](exercises.ru.md).

> Как читать: выполняйте блоки сверху вниз в одном терминале. Строки после `#` — комментарии, их набирать не нужно. Вывод сокращён; имена подов, IP-адреса, время и ёмкость ноды у вас будут другими.

## Часть 0. Подготовка

**Терминал.** Ubuntu в WSL или Git Bash, запущенный Docker Desktop, кластер kind `learn` из [практикума модуля 03](../03-local-cluster-and-kubectl/practice.ru.md). Команды с путями внутри контейнера (`/tmp/...`, `/sys/...`, `/proc/...`) начинаются с `MSYS_NO_PATHCONV=1`: без этого Git Bash превращает путь в `C:/Program Files/Git/...`.

```bash
kubectl config use-context kind-learn   # work with the learn cluster, not another one
kubectl create namespace learn-11       # everything of this practicum lives here
mkdir -p /tmp/k8s11 && cd /tmp/k8s11    # all manifests below go here
```

```text
Switched to context "kind-learn".
namespace/learn-11 created
```

## Часть 1. Liveness: перезапуск зависшего

nginx не отдаёт `/healthz` (ответ 404), поэтому liveness-проба падает, и kubelet перезапускает контейнер.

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

**Проверка:** `RESTARTS` растёт, а после нескольких перезапусков kubelet делает паузы между ними (`CrashLoopBackOff`).

```bash
kubectl -n learn-11 delete pod live-http --now
```

## Часть 2. Readiness: готов ли принимать трафик

Проба читает файл `/tmp/ready`: нет файла — под не готов, но не перезапускается.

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

**Проверка:** `READY` переключается `1/1 → 0/1 → 1/1`, а `RESTARTS` остаётся 0.

## Часть 3. Requests: планирование и проверка лимитов

Под, который просит 100 ядер, не помещается ни на одну ноду.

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

Лимит меньше заявки API-сервер отклоняет сразу:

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

## Часть 4. QoS-классы, cgroups и oom_score_adj

Четыре пода с разными ресурсами: requests = limits, requests меньше limits, без ресурсов, только requests.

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

Теперь посмотрим, во что превратились ресурсы внутри контейнера: квота CPU, лимит памяти, вес CPU и `oom_score_adj` у PID 1.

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

**Проверка:** лимит `100m` стал квотой `10000 100000` (10% ядра), 64Mi — `67108864` байт, без лимитов — `max`. `oom_score_adj` у `Guaranteed` около −1000, у `BestEffort` 1000. Вес `cpu.weight` растёт с `requests.cpu`; конкретные числа зависят от формулы пересчёта в среде выполнения контейнеров (здесь 4/2/1; в [продвинутой части](advanced.ru.md#ресурсы-через-cgroups) приведены значения другой версии).

```bash
kubectl -n learn-11 delete -f qos.yaml --now
```

## Часть 5. CPU throttling

Два пода 20 секунд крутят пустой цикл: один с лимитом `100m`, второй без лимита. Потом спят, чтобы можно было прочитать статистику cgroup.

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

**Проверка:** под с лимитом получил около 2 секунд CPU из 20 и притормаживался почти в каждом периоде; под без лимита занял целое ядро.

```bash
kubectl -n learn-11 delete -f burn.yaml --now
```

## Часть 6. Память и OOMKilled

Контейнер с лимитом 20Mi пытается удержать в памяти 100 МБ.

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

**Проверка:** причина `OOMKilled`, код выхода 137 (128 + сигнал 9, SIGKILL).

## Часть 7. Ёмкость ноды и kubectl top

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

**Проверка:** allocatable — то, с чем планировщик сравнивает сумму requests. `kubectl top` без metrics-server не работает; его установка — в модулях 15 и 16.

## Часть 8. Медленный старт и startup-проба

Приложение стартует 25 секунд. Без startup-пробы liveness убивает его раньше, чем оно успеет запуститься; со startup-пробой liveness ждёт до 15 × 3 = 45 секунд.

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

**Проверка:** `slow-nostartup` уже перезапущен и будет перезапускаться снова (при этом показывает `1/1`: у него нет readiness-пробы), `slow-startup` запустился без перезапусков.

```bash
kubectl -n learn-11 delete -f slow.yaml --now
```

## Часть 9. tcpSocket и gRPC на закрытых портах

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

**Проверка:** провал readiness оставляет под `Running` без трафика, провал liveness перезапускает контейнер.

## Убрать за собой

```bash
kubectl delete namespace learn-11               # all remaining pods go with it
cd ~ && rm -rf /tmp/k8s11
kubectl get namespace learn-11                  # expect: NotFound
```

```text
namespace "learn-11" deleted
Error from server (NotFound): namespaces "learn-11" not found
```

## Связанные материалы

- [Базовая теория](basics.ru.md), [продвинутая](advanced.ru.md), [экспертная](expert.ru.md), [упражнения](exercises.ru.md)
- Предыдущий практикум: [namespace и RBAC](../10-namespaces-and-rbac/practice.ru.md)
