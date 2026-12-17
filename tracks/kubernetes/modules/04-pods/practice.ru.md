---
title: "Практикум: поды"
lang: ru
track: kubernetes
kind: module
doc: practice
slug: 04-pods
part: 1
tags: [kubernetes, pod, init-container, sidecar, restart-policy, termination, practice]
versions: "kind v0.34 (node image kindest/node:v1.37.0), kubectl 1.36.1, Kubernetes 1.37.0"
status: draft
updated: 2026-12-17
---

# Практикум: поды

🌐 **Русский** · [English](practice.en.md)

Здесь все команды модуля идут подряд: от пустого терминала до очистки. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, упражнения — в [упражнениях](exercises.ru.md).

> Как читать: выполняйте блоки сверху вниз в одном терминале. Строки после `#` — комментарии, их набирать не нужно. Вывод сокращён, адреса, имена и возраст объектов у вас будут другими.

## Часть 0. Подготовка

**Терминал.** Ubuntu в WSL или Git Bash, запущенный Docker Desktop, кластер kind `learn` из [практикума модуля 03](../03-local-cluster-and-kubectl/practice.ru.md). Все манифесты ниже создаются в рабочей папке; namespace `learn-04` создаётся командой, а не предполагается.

```bash
kubectl config use-context kind-learn   # work with the learn cluster, not another one
kubectl get nodes                       # the node learn-control-plane must be Ready
kubectl create namespace learn-04       # namespace for this module
mkdir -p /tmp/k8s04 && cd /tmp/k8s04    # all files below go here
```

```text
NAME                  STATUS   ROLES           AGE   VERSION
learn-control-plane   Ready    control-plane   3d    v1.37.0
namespace/learn-04 created
```

**Проверка:** нода `Ready`, namespace создан. Если `learn-04` уже есть от прошлого прохода, сначала выполните раздел «Убрать за собой» в конце.

## Часть 1. Первый под и его состояние

```bash
cat > web.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata:
  name: web
  labels:
    app: web
spec:
  containers:
    - name: nginx
      image: nginx:1.29
      ports:
        - containerPort: 80
EOF
kubectl -n learn-04 apply -f web.yaml                                    # create the pod
kubectl -n learn-04 wait --for=condition=Ready pod/web --timeout=60s     # wait until it works
kubectl -n learn-04 get pod web -o wide
```

```text
pod/web created
pod/web condition met
NAME   READY   STATUS    RESTARTS   AGE   IP            NODE                  NOMINATED NODE   READINESS GATES
web    1/1     Running   0          1s    10.244.0.20   learn-control-plane   <none>           <none>
```

Фаза, условия, QoS-класс и состояние контейнера — это поля `status`, которые вы читаете через jsonpath:

```bash
kubectl -n learn-04 get pod web -o jsonpath='{.status.phase}{"\n"}'
kubectl -n learn-04 get pod web -o jsonpath='{range .status.conditions[*]}{.type}={.status}{"\n"}{end}'
kubectl -n learn-04 get pod web -o jsonpath='{.status.qosClass}{"\n"}'      # no requests/limits => BestEffort
kubectl -n learn-04 get pod web -o jsonpath='{.status.containerStatuses[0].state}{"\n"}'
```

```text
Running
PodReadyToStartContainers=True
Initialized=True
Ready=True
ContainersReady=True
PodScheduled=True
BestEffort
{"running":{"startedAt":"2026-12-17T13:31:16Z"}}
```

События, логи и вход в контейнер:

```bash
kubectl -n learn-04 describe pod web | sed -n '/^Events/,$p'   # what the scheduler and kubelet did
kubectl -n learn-04 logs web | tail -2                         # container stdout
kubectl -n learn-04 exec web -- nginx -v                       # run a command inside
kubectl -n learn-04 exec web -- sh -c 'hostname; ls /usr/share/nginx/html'
```

```text
Events:
  Type    Reason     Age   From               Message
  ----    ------     ----  ----               -------
  Normal  Scheduled  1s    default-scheduler  Successfully assigned learn-04/web to learn-control-plane
  Normal  Pulled     1s    kubelet            spec.containers{nginx}: Container image "nginx:1.29" already present on machine and can be accessed by the pod
  Normal  Created    1s    kubelet            spec.containers{nginx}: Container created
  Normal  Started    1s    kubelet            spec.containers{nginx}: Container started
2026/12/17 13:31:16 [notice] 1#1: start worker process 43
2026/12/17 13:31:16 [notice] 1#1: start worker process 44
nginx version: nginx/1.29.8
web
50x.html
index.html
```

**Проверка:** `Scheduled → Pulled → Created → Started` — это цепочка из [модуля 02](../02-architecture/practice.ru.md): scheduler выбрал ноду, kubelet запустил контейнер.

## Часть 2. restartPolicy и CrashLoopBackOff

Три пода с разным поведением: `once` завершается успешно с `Never`, `crash` падает при политике по умолчанию (`Always`), `failnever` падает с `Never`.

```bash
cat > restart.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata: {name: once}
spec:
  restartPolicy: Never
  containers:
    - name: c
      image: alpine:3.22
      command: ["sh", "-c", "echo done; exit 0"]
---
apiVersion: v1
kind: Pod
metadata: {name: crash}
spec:
  containers:
    - name: c
      image: alpine:3.22
      command: ["sh", "-c", "echo boom; exit 1"]
---
apiVersion: v1
kind: Pod
metadata: {name: failnever}
spec:
  restartPolicy: Never
  containers:
    - name: c
      image: alpine:3.22
      command: ["sh", "-c", "exit 3"]
EOF
kubectl -n learn-04 apply -f restart.yaml
sleep 40                                  # let crash restart a few times
kubectl -n learn-04 get pods
```

```text
NAME        READY   STATUS      RESTARTS      AGE
crash       0/1     Error       3 (24s ago)   40s
failnever   0/1     Error       0             40s
once        0/1     Completed   0             40s
web         1/1     Running     0             42s
```

`crash` перезапускается с нарастающей паузой: статус чередуется между `Error` и `CrashLoopBackOff`. Фазу и код выхода можно прочитать точно:

```bash
kubectl -n learn-04 get pod once -o jsonpath='{.status.phase}{"\n"}'
kubectl -n learn-04 get pod failnever -o jsonpath='{.status.phase} exit={.status.containerStatuses[0].state.terminated.exitCode}{"\n"}'
kubectl -n learn-04 logs once
kubectl -n learn-04 logs crash
kubectl -n learn-04 get pod crash -o jsonpath='restarts={.status.containerStatuses[0].restartCount}{"\n"}'
```

```text
Succeeded
Failed exit=3
done
boom
restarts=3
```

Уберите три пода, они больше не нужны:

```bash
kubectl -n learn-04 delete pod once crash failnever --wait=false
```

## Часть 3. Несколько контейнеров в поде

Под `multi`: `web` отдаёт файл, который пишет `writer`, через общий `emptyDir`; `probe` — пустой контейнер для проверок.

```bash
cat > multi.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata: {name: multi}
spec:
  volumes:
    - name: shared
      emptyDir: {}
  containers:
    - name: web
      image: nginx:1.29
      volumeMounts:
        - {name: shared, mountPath: /usr/share/nginx/html}
      env:
        - name: POD_NAME
          valueFrom: {fieldRef: {fieldPath: metadata.name}}
        - name: POD_IP
          valueFrom: {fieldRef: {fieldPath: status.podIP}}
    - name: writer
      image: alpine:3.22
      command: ["sh", "-c", "while true; do date +%T > /data/index.html; sleep 2; done"]
      volumeMounts:
        - {name: shared, mountPath: /data}
    - name: probe
      image: alpine:3.22
      command: ["sh", "-c", "sleep 3600"]
EOF
kubectl -n learn-04 apply -f multi.yaml
kubectl -n learn-04 wait --for=condition=Ready pod/multi --timeout=90s
kubectl -n learn-04 get pod multi
```

```text
pod/multi created
pod/multi condition met
NAME    READY   STATUS    RESTARTS   AGE
multi   3/3     Running   0          1s
```

Контейнеры делят сеть (`localhost`, один IP) и тома, но не файловую систему и не процессы. Флаг `-c` выбирает контейнер:

```bash
kubectl -n learn-04 exec multi -c probe -- wget -qO- http://localhost     # reach nginx via localhost
kubectl -n learn-04 exec multi -c probe -- sh -c 'echo ip: $(hostname -i)'
kubectl -n learn-04 exec multi -c web -- sh -c 'echo ip: $(hostname -i)'   # the same IP
kubectl -n learn-04 exec multi -c web -- sh -c 'echo $POD_NAME $POD_IP'    # env from fieldRef
kubectl -n learn-04 exec multi -c probe -- ps                              # only its own processes
```

```text
13:31:59
ip: 10.244.0.24
ip: 10.244.0.24
multi 10.244.0.24
PID   USER     TIME  COMMAND
    1 root      0:00 sleep 3600
   24 root      0:00 ps
```

Без `-c` команда `logs` берёт первый контейнер и сообщает об этом в stderr:

```bash
kubectl -n learn-04 logs multi 2>&1 | head -2
kubectl -n learn-04 logs multi -c writer                 # empty: writer prints nothing
kubectl -n learn-04 logs multi --all-containers --tail=1
```

```text
Defaulted container "web" out of: web, writer, probe
/docker-entrypoint.sh: /docker-entrypoint.d/ is not empty, will attempt to perform configuration
::1 - - [17/Dec/2026:13:32:00 +0000] "GET / HTTP/1.1" 200 9 "-" "Wget" "-"
```

Общее пространство процессов (`shareProcessNamespace`) и контейнер по умолчанию (аннотация `default-container`):

```bash
cat > spn.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata: {name: spn}
spec:
  shareProcessNamespace: true
  terminationGracePeriodSeconds: 1
  containers:
    - {name: a, image: alpine:3.22, command: ["sleep", "3600"]}
    - {name: b, image: alpine:3.22, command: ["sleep", "3601"]}
---
apiVersion: v1
kind: Pod
metadata:
  name: dflt
  annotations:
    kubectl.kubernetes.io/default-container: app
spec:
  terminationGracePeriodSeconds: 1
  containers:
    - {name: helper, image: alpine:3.22, command: ["sh", "-c", "echo from-helper; sleep 3600"]}
    - {name: app, image: alpine:3.22, command: ["sh", "-c", "echo from-app; sleep 3600"]}
EOF
kubectl -n learn-04 apply -f spn.yaml
kubectl -n learn-04 wait --for=condition=Ready pod/spn pod/dflt --timeout=60s
kubectl -n learn-04 exec spn -c a -- ps          # sees the processes of both containers
kubectl -n learn-04 logs dflt                    # default-container: app, no "Defaulted" message
kubectl -n learn-04 logs dflt -c helper
```

```text
PID   USER     TIME  COMMAND
    1 65535     0:00 /pause
    7 root      0:00 sleep 3600
   17 root      0:00 sleep 3601
   27 root      0:00 ps
from-app
from-helper
```

**Проверка:** в `spn` виден `/pause` с PID 1 и `sleep` обоих контейнеров, в `multi` — только свои процессы.

## Часть 4. Init-контейнеры и sidecar

`init-demo` проходит два init-контейнера по очереди, `init-fail` застревает на упавшем:

```bash
cat > init.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata: {name: init-demo}
spec:
  terminationGracePeriodSeconds: 1
  initContainers:
    - {name: wait-a, image: alpine:3.22, command: ["sh", "-c", "echo init-a; sleep 6"]}
    - {name: wait-b, image: alpine:3.22, command: ["sh", "-c", "echo init-b; sleep 3"]}
  containers:
    - {name: app, image: alpine:3.22, command: ["sh", "-c", "echo app-started; sleep 3600"]}
---
apiVersion: v1
kind: Pod
metadata: {name: init-fail}
spec:
  terminationGracePeriodSeconds: 1
  initContainers:
    - {name: setup, image: alpine:3.22, command: ["sh", "-c", "echo failing; exit 1"]}
  containers:
    - {name: app, image: alpine:3.22, command: ["sleep", "3600"]}
EOF
kubectl -n learn-04 apply -f init.yaml
sleep 3;  kubectl -n learn-04 get pods init-demo init-fail    # wait-a runs
sleep 5;  kubectl -n learn-04 get pods init-demo init-fail    # wait-b runs
sleep 6;  kubectl -n learn-04 get pods init-demo init-fail    # the app runs
```

```text
NAME        READY   STATUS       RESTARTS     AGE
init-demo   0/1     Init:0/2     0            3s
init-fail   0/1     Init:Error   1 (3s ago)   3s
NAME        READY   STATUS       RESTARTS     AGE
init-demo   0/1     Init:1/2     0            8s
init-fail   0/1     Init:Error   1 (8s ago)   8s
NAME        READY   STATUS                  RESTARTS      AGE
init-demo   1/1     Running                 0             14s
init-fail   0/1     Init:CrashLoopBackOff   1 (13s ago)   14s
```

```bash
kubectl -n learn-04 logs init-demo -c wait-a     # logs of an init container: -c
kubectl -n learn-04 logs init-fail -c setup
kubectl -n learn-04 logs init-demo               # the main container by default
```

```text
init-a
failing
Defaulted container "app" out of: app, wait-a (init), wait-b (init)
app-started
```

Нативный sidecar — init-контейнер с `restartPolicy: Always`: он стартует до приложения и живёт вместе с ним.

```bash
cat > sidecar.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata: {name: sidecar-demo}
spec:
  terminationGracePeriodSeconds: 1
  initContainers:
    - name: logger
      image: alpine:3.22
      restartPolicy: Always
      command: ["sh", "-c", "while true; do echo sidecar-alive; sleep 5; done"]
  containers:
    - {name: app, image: alpine:3.22, command: ["sh", "-c", "echo app-up; sleep 3600"]}
EOF
kubectl -n learn-04 apply -f sidecar.yaml
kubectl -n learn-04 wait --for=condition=Ready pod/sidecar-demo --timeout=60s
kubectl -n learn-04 get pod sidecar-demo
kubectl -n learn-04 logs sidecar-demo -c logger --tail=2
```

```text
NAME           READY   STATUS    RESTARTS   AGE
sidecar-demo   2/2     Running   0          1s
sidecar-alive
```

**Проверка:** `READY 2/2` — sidecar считается контейнером пода, хотя описан в `initContainers`.

## Часть 5. Завершение пода

Четыре пода: `term-ignore` игнорирует SIGTERM (`sleep` как PID 1), `term-trap` обрабатывает его, `term-short` ждёт всего 5 секунд, `prestop` выполняет хук перед сигналом.

```bash
cat > term.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata: {name: term-ignore}
spec:
  containers:
    - {name: c, image: alpine:3.22, command: ["sleep", "3600"]}
---
apiVersion: v1
kind: Pod
metadata: {name: term-trap}
spec:
  containers:
    - {name: c, image: alpine:3.22, command: ["sh", "-c", "trap 'echo got-SIGTERM; exit 0' TERM; sleep 3600 & wait"]}
---
apiVersion: v1
kind: Pod
metadata: {name: term-short}
spec:
  terminationGracePeriodSeconds: 5
  containers:
    - {name: c, image: alpine:3.22, command: ["sleep", "3600"]}
---
apiVersion: v1
kind: Pod
metadata: {name: prestop}
spec:
  containers:
    - name: c
      image: alpine:3.22
      command: ["sh", "-c", "trap 'echo got-SIGTERM; exit 0' TERM; sleep 3600 & wait"]
      lifecycle:
        preStop:
          exec:
            command: ["sh", "-c", "echo preStop-running >> /proc/1/fd/1; sleep 3"]
EOF
kubectl -n learn-04 apply -f term.yaml
kubectl -n learn-04 wait --for=condition=Ready pod/term-ignore pod/term-trap pod/term-short pod/prestop --timeout=60s
```

Замерьте удаление: время зависит от того, реагирует ли процесс на SIGTERM. Последняя команда ждёт 30 секунд (`terminationGracePeriodSeconds` по умолчанию), потом приходит SIGKILL.

```bash
time kubectl -n learn-04 delete pod term-trap     # exits at once on SIGTERM
time kubectl -n learn-04 delete pod term-short    # killed after 5 s
time kubectl -n learn-04 delete pod term-ignore   # killed after 30 s
```

```text
pod "term-trap" deleted from learn-04 namespace
real	0m2.702s
pod "term-short" deleted from learn-04 namespace
real	0m6.019s
pod "term-ignore" deleted from learn-04 namespace
real	0m31.086s
```

Хук `preStop` отрабатывает до SIGTERM (3 секунды в нашем манифесте); удаляем под без ожидания:

```bash
kubectl -n learn-04 delete pod prestop --wait=false
```

## Часть 6. Под капотом и причины завершения

Sandbox пода на ноде. Нода — контейнер Docker, `crictl` показывает то, что видит containerd. Путь внутри контейнера, поэтому в Git Bash нужен префикс `MSYS_NO_PATHCONV=1`; команды без путей префикса не требуют.

```bash
docker exec learn-control-plane crictl pods --name multi        # one sandbox per pod
MSYS_NO_PATHCONV=1 docker exec learn-control-plane sh -c 'ps -eo pid,comm,args | grep pause | head -3'
docker exec learn-control-plane crictl ps --pod $(docker exec learn-control-plane crictl pods --name multi -q)
```

```text
POD ID              CREATED              STATE               NAME                NAMESPACE           ATTEMPT             RUNTIME
b663bc0a367b7       About a minute ago   Ready               multi               learn-04            0                   (default)
    432 pause           /pause
    450 pause           /pause
   1559 pause           /pause
CONTAINER           IMAGE               CREATED              STATE               NAME                ATTEMPT             POD ID              POD                 NAMESPACE
67bcff8ff1a05       812e99317af70       About a minute ago   Running             probe               0                   b663bc0a367b7       multi               learn-04
a91222f24fcda       812e99317af70       About a minute ago   Running             writer              0                   b663bc0a367b7       multi               learn-04
f2efe416acb65       5dfe511714e1f       About a minute ago   Running             web                 0                   b663bc0a367b7       multi               learn-04
```

Три пода с разными причинами завершения: `oom` (лимит памяти 20 МиБ, `tail /dev/zero`), `msg` (сообщение в `/dev/termination-log`), `deadline` (`activeDeadlineSeconds: 8`).

```bash
cat > exits.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata: {name: oom}
spec:
  restartPolicy: Never
  containers:
    - name: c
      image: alpine:3.22
      command: ["sh", "-c", "tail /dev/zero"]
      resources:
        limits: {memory: 20Mi}
---
apiVersion: v1
kind: Pod
metadata: {name: msg}
spec:
  restartPolicy: Never
  containers:
    - name: c
      image: alpine:3.22
      command: ["sh", "-c", "echo reason-for-exit > /dev/termination-log; exit 2"]
---
apiVersion: v1
kind: Pod
metadata: {name: deadline}
spec:
  activeDeadlineSeconds: 8
  terminationGracePeriodSeconds: 1
  containers:
    - {name: c, image: alpine:3.22, command: ["sleep", "3600"]}
EOF
kubectl -n learn-04 apply -f exits.yaml
sleep 20
kubectl -n learn-04 get pod oom -o jsonpath='phase={.status.phase} reason={.status.containerStatuses[0].state.terminated.reason} exit={.status.containerStatuses[0].state.terminated.exitCode}{"\n"}'
kubectl -n learn-04 get pod oom -o jsonpath='{.status.qosClass}{"\n"}'      # only a limit => Burstable
kubectl -n learn-04 get pod msg -o jsonpath='{.status.containerStatuses[0].state.terminated.message}{"\n"}'
kubectl -n learn-04 get pod deadline -o jsonpath='phase={.status.phase} reason={.status.reason} msg={.status.message}{"\n"}'
```

```text
phase=Failed reason=OOMKilled exit=137
Burstable
reason-for-exit
phase=Failed reason=DeadlineExceeded msg=Pod was active on the node longer than the specified deadline
```

**Проверка:** код 137 = 128 + 9 (SIGKILL от OOM killer), причина `OOMKilled`; сообщение из `/dev/termination-log` попало в `status`.

## Убрать за собой

```bash
kubectl delete namespace learn-04     # removes all pods of the module at once
cd ~ && rm -rf /tmp/k8s04
kubectl get namespace learn-04        # expect: NotFound
```

```text
namespace "learn-04" deleted
Error from server (NotFound): namespaces "learn-04" not found
```
