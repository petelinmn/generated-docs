---
title: "Практикум: планирование подов"
lang: ru
track: kubernetes
kind: module
doc: practice
slug: 18-scheduling
part: 3
tags: [kubernetes, scheduling, node-affinity, taints, tolerations, topology-spread, priority, pdb, practice]
versions: "kind v0.30 (временный кластер из 3 нод), Kubernetes 1.34.0, kubectl 1.34.1"
status: draft
updated: 2026-12-19
---

# Практикум: планирование подов

🌐 **Русский** · [English](practice.en.md)

Здесь все команды модуля идут подряд: от пустого терминала до очистки. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, упражнения — в [упражнениях](exercises.ru.md).

> Как читать: выполняйте блоки сверху вниз в одном терминале. Строки после `#` — комментарии, их набирать не нужно. Вывод сокращён; имена подов, время и то, какая из двух рабочих нод досталась поду, у вас могут отличаться.

## Часть 0. Подготовка

**Терминал.** Ubuntu в WSL или Git Bash, запущенный Docker Desktop, `kind` и `kubectl` из [практикума модуля 03](../03-local-cluster-and-kubectl/practice.ru.md). Для планирования нужно несколько нод, поэтому создаём **отдельный временный кластер** `learn18`: control-plane и две рабочие ноды. Кластер `learn` не трогаем; в конце временный кластер удаляется.

```bash
mkdir -p /tmp/k8s18 && cd /tmp/k8s18
cat > kind-learn18.yaml <<'EOF'
kind: Cluster
apiVersion: kind.x-k8s.io/v1alpha4
nodes:
  - role: control-plane
  - role: worker
  - role: worker
EOF
kind create cluster --name learn18 --config kind-learn18.yaml --wait 120s   # also switches the context
kubectl config current-context                                             # expect: kind-learn18
kubectl wait --for=condition=Ready node --all --timeout=120s
kubectl create namespace learn-18
```

```text
Creating cluster "learn18" ...
...
kind-learn18
node/learn18-control-plane condition met
node/learn18-worker condition met
node/learn18-worker2 condition met
namespace/learn-18 created
```

Метки нод для опытов и taint control-plane:

```bash
kubectl label node learn18-worker disk=ssd zone=a
kubectl label node learn18-worker2 zone=b
kubectl get nodes -L disk,zone
kubectl get node learn18-control-plane -o jsonpath='{.spec.taints}{"\n"}'
kubectl get node learn18-worker -o jsonpath='cpu={.status.allocatable.cpu}{"\n"}'   # needed in part 5
```

```text
NAME                    STATUS   ROLES           AGE   VERSION   DISK   ZONE
learn18-control-plane   Ready    control-plane   33s   v1.34.0
learn18-worker          Ready    <none>          20s   v1.34.0   ssd    a
learn18-worker2         Ready    <none>          19s   v1.34.0          b
[{"effect":"NoSchedule","key":"node-role.kubernetes.io/control-plane"}]
cpu=20
```

## Часть 1. nodeSelector и nodeAffinity

```bash
cat > sel.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata: {name: sel-ok}
spec:
  nodeSelector: {disk: ssd}
  containers: [{name: c, image: nginx:1.29}]
---
apiVersion: v1
kind: Pod
metadata: {name: sel-bad}
spec:
  nodeSelector: {disk: nvme}
  containers: [{name: c, image: nginx:1.29}]
---
apiVersion: v1
kind: Pod
metadata: {name: aff}
spec:
  affinity:
    nodeAffinity:
      requiredDuringSchedulingIgnoredDuringExecution:
        nodeSelectorTerms:
        - matchExpressions: [{key: zone, operator: In, values: [b]}]
      preferredDuringSchedulingIgnoredDuringExecution:
      - weight: 50
        preference:
          matchExpressions: [{key: disk, operator: In, values: [nvme]}]
  containers: [{name: c, image: nginx:1.29}]
EOF
kubectl -n learn-18 apply -f sel.yaml
sleep 20
kubectl -n learn-18 get pods -o wide | awk '{print $1,$2,$3,$7}'
kubectl -n learn-18 describe pod sel-bad | grep FailedScheduling
kubectl -n learn-18 delete pod --all --now
```

```text
NAME READY STATUS NODE
aff 0/1 ContainerCreating learn18-worker2
sel-bad 0/1 Pending <none>
sel-ok 0/1 ContainerCreating learn18-worker
  Warning  FailedScheduling  20s   default-scheduler  0/3 nodes are available: 1 node(s) had untolerated taint {node-role.kubernetes.io/control-plane: }, 2 node(s) didn't match Pod's node affinity/selector. no new claims to deallocate, preemption: 0/3 nodes are available: 3 Preemption is not helpful for scheduling.
```

**Проверка:** `sel-ok` на ноде с `disk=ssd`, `aff` на `zone=b` (пожелание `disk=nvme` невыполнимо, но не мешает), `sel-bad` ждёт; событие разбирает причины по нодам. `ContainerCreating` — образ ещё скачивается на новую ноду.

## Часть 2. Taints и tolerations

```bash
kubectl taint node learn18-worker2 dedicated=gpu:NoSchedule
cat > tol.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata: {name: no-tol}
spec:
  nodeSelector: {zone: b}
  containers: [{name: c, image: nginx:1.29}]
---
apiVersion: v1
kind: Pod
metadata: {name: with-tol}
spec:
  nodeSelector: {zone: b}
  tolerations:
  - {key: dedicated, operator: Equal, value: gpu, effect: NoSchedule}
  containers: [{name: c, image: nginx:1.29}]
EOF
kubectl -n learn-18 apply -f tol.yaml
kubectl -n learn-18 wait --for=condition=Ready pod/with-tol --timeout=120s
kubectl -n learn-18 get pods -o wide | awk '{print $1,$2,$3,$7}'
kubectl -n learn-18 describe pod no-tol | grep FailedScheduling
```

```text
node/learn18-worker2 tainted
pod/no-tol created
pod/with-tol created
pod/with-tol condition met
NAME READY STATUS NODE
no-tol 0/1 Pending <none>
with-tol 1/1 Running learn18-worker2
  Warning  FailedScheduling  1s    default-scheduler  0/3 nodes are available: 1 node(s) didn't match Pod's node affinity/selector, 1 node(s) had untolerated taint {dedicated: gpu}, 1 node(s) had untolerated taint {node-role.kubernetes.io/control-plane: }. ...
```

Снимаем taint (тот же ключ со знаком `-`), и ждущий под планируется:

```bash
kubectl taint node learn18-worker2 dedicated=gpu:NoSchedule-
sleep 5
kubectl -n learn-18 get pod no-tol -o wide | awk '{print $1,$3,$7}'
kubectl -n learn-18 delete pod --all --now
```

```text
node/learn18-worker2 untainted
NAME STATUS NODE
no-tol Running learn18-worker2
```

## Часть 3. Pod anti-affinity и topologySpreadConstraints

Три реплики, «не больше одной на ноду», а рабочих нод две:

```bash
cat > anti.yaml <<'EOF'
apiVersion: apps/v1
kind: Deployment
metadata: {name: anti}
spec:
  replicas: 3
  selector: {matchLabels: {app: anti}}
  template:
    metadata: {labels: {app: anti}}
    spec:
      affinity:
        podAntiAffinity:
          requiredDuringSchedulingIgnoredDuringExecution:
          - labelSelector: {matchLabels: {app: anti}}
            topologyKey: kubernetes.io/hostname
      containers: [{name: c, image: nginx:1.29}]
EOF
kubectl -n learn-18 apply -f anti.yaml
sleep 15
kubectl -n learn-18 get pods -l app=anti -o wide | awk '{print $1,$3,$7}'
P=$(kubectl -n learn-18 get pods -l app=anti --field-selector=status.phase=Pending -o name)
kubectl -n learn-18 describe $P | grep FailedScheduling
kubectl -n learn-18 delete -f anti.yaml
```

```text
NAME STATUS NODE
anti-9986bb8f-5kj6h Running learn18-worker2
anti-9986bb8f-pkm9s Running learn18-worker
anti-9986bb8f-wvp7c Pending <none>
  Warning  FailedScheduling  8s    default-scheduler  0/3 nodes are available: 1 node(s) had untolerated taint {node-role.kubernetes.io/control-plane: }, 2 node(s) didn't match pod anti-affinity rules. no new claims to deallocate, preemption: 0/3 nodes are available: 1 Preemption is not helpful for scheduling, 2 No preemption victims found for incoming pod.
deployment.apps "anti" deleted from learn-18 namespace
```

Равномерное распределение по зонам с перекосом не больше одного:

```bash
cat > spread.yaml <<'EOF'
apiVersion: apps/v1
kind: Deployment
metadata: {name: spread}
spec:
  replicas: 4
  selector: {matchLabels: {app: spread}}
  template:
    metadata: {labels: {app: spread}}
    spec:
      topologySpreadConstraints:
      - maxSkew: 1
        topologyKey: zone
        whenUnsatisfiable: DoNotSchedule
        labelSelector: {matchLabels: {app: spread}}
      containers: [{name: c, image: nginx:1.29}]
EOF
kubectl -n learn-18 apply -f spread.yaml
kubectl -n learn-18 rollout status deploy/spread --timeout=90s >/dev/null
kubectl -n learn-18 get pods -l app=spread -o jsonpath='{range .items[*]}{.spec.nodeName}{"\n"}{end}' | sort | uniq -c
kubectl -n learn-18 scale deploy spread --replicas=5
kubectl -n learn-18 rollout status deploy/spread --timeout=90s >/dev/null
kubectl -n learn-18 get pods -l app=spread -o jsonpath='{range .items[*]}{.spec.nodeName}{"\n"}{end}' | sort | uniq -c
kubectl -n learn-18 delete -f spread.yaml
```

```text
deployment.apps/spread created
      2 learn18-worker
      2 learn18-worker2
deployment.apps/spread scaled
      2 learn18-worker
      3 learn18-worker2
deployment.apps "spread" deleted from learn-18 namespace
```

**Проверка:** anti-affinity оставила третью реплику в `Pending`, а spread поставил все пять с допустимым перекосом.

## Часть 4. NoExecute: выселение работающих подов

> ⚠️ Опасный шаг: taint `NoExecute` выселяет уже работающие поды без toleration. Возврат — снять taint той же командой со знаком `-`.

Два «голых» пода (без контроллера) на `learn18-worker2`:

```bash
kubectl -n learn-18 run bare1 --image=nginx:1.29 --overrides='{"spec":{"nodeSelector":{"zone":"b"}}}'
kubectl -n learn-18 run bare2 --image=nginx:1.29 --overrides='{"spec":{"nodeSelector":{"zone":"b"}}}'
kubectl -n learn-18 wait --for=condition=Ready pod/bare1 pod/bare2 --timeout=60s
kubectl taint node learn18-worker2 maint=true:NoExecute
sleep 10
kubectl -n learn-18 get pods
kubectl taint node learn18-worker2 maint=true:NoExecute-   # return: remove the taint
```

```text
pod/bare1 created
pod/bare2 created
pod/bare1 condition met
pod/bare2 condition met
node/learn18-worker2 tainted
No resources found in learn-18 namespace.
node/learn18-worker2 untainted
```

Поды удалены и не вернутся: за ними никто не следит. Теперь Deployment с `tolerationSeconds: 20` (по реплике на зону):

```bash
cat > tolsec.yaml <<'EOF'
apiVersion: apps/v1
kind: Deployment
metadata: {name: tolsec}
spec:
  replicas: 2
  selector: {matchLabels: {app: tolsec}}
  template:
    metadata: {labels: {app: tolsec}}
    spec:
      topologySpreadConstraints:
      - {maxSkew: 1, topologyKey: zone, whenUnsatisfiable: DoNotSchedule, labelSelector: {matchLabels: {app: tolsec}}}
      tolerations:
      - {key: maint, operator: Exists, effect: NoExecute, tolerationSeconds: 20}
      containers: [{name: c, image: nginx:1.29}]
EOF
kubectl -n learn-18 apply -f tolsec.yaml
kubectl -n learn-18 rollout status deploy/tolsec --timeout=60s >/dev/null
kubectl -n learn-18 get pods -l app=tolsec -o custom-columns=NAME:.metadata.name,NODE:.spec.nodeName --no-headers
kubectl taint node learn18-worker maint=true:NoExecute
for t in 10 20 30 40 50; do
  sleep 10
  echo "t=$t $(kubectl -n learn-18 get pods -l app=tolsec --field-selector=status.phase=Running -o jsonpath='{range .items[*]}{.metadata.name}({.spec.nodeName}) {end}')"
done
kubectl taint node learn18-worker maint=true:NoExecute-    # return: remove the taint
kubectl -n learn-18 get pod -l app=tolsec -o jsonpath='{.items[0].spec.tolerations}{"\n"}'
kubectl -n learn-18 delete -f tolsec.yaml
```

```text
tolsec-84d6f7ffb4-4492n   learn18-worker
tolsec-84d6f7ffb4-6bzdf   learn18-worker2
node/learn18-worker tainted
t=10 tolsec-84d6f7ffb4-4492n(learn18-worker) tolsec-84d6f7ffb4-6bzdf(learn18-worker2)
t=20 tolsec-84d6f7ffb4-4492n(learn18-worker) tolsec-84d6f7ffb4-6bzdf(learn18-worker2)
t=30 tolsec-84d6f7ffb4-6bzdf(learn18-worker2) tolsec-84d6f7ffb4-n62b8(learn18-worker)
t=40 tolsec-84d6f7ffb4-6bzdf(learn18-worker2)
t=50 tolsec-84d6f7ffb4-4dsqm(learn18-worker) tolsec-84d6f7ffb4-6bzdf(learn18-worker2)
node/learn18-worker untainted
[{"effect":"NoExecute","key":"maint","operator":"Exists","tolerationSeconds":20},{"effect":"NoExecute","key":"node.kubernetes.io/not-ready","operator":"Exists","tolerationSeconds":300},{"effect":"NoExecute","key":"node.kubernetes.io/unreachable","operator":"Exists","tolerationSeconds":300}]
deployment.apps "tolsec" deleted from learn-18 namespace
```

**Проверка:** под на `learn18-worker` выселен примерно через 20 секунд, его замена снова попала на ту же ноду (taint её не останавливает) и снова была выселена. Toleration `not-ready` и `unreachable` на 300 секунд добавил API-сервер.

## Часть 5. Приоритеты и вытеснение

Deployment `low` из двух подов по 15 CPU занимает обе рабочие ноды (у каждой 20 CPU). Затем два пода с высоким приоритетом: `vip` может вытеснять, `vip-nopre` — нет.

```bash
cat > prio.yaml <<'EOF'
apiVersion: scheduling.k8s.io/v1
kind: PriorityClass
metadata: {name: high-18}
value: 100000
---
apiVersion: scheduling.k8s.io/v1
kind: PriorityClass
metadata: {name: low-18}
value: 100
---
apiVersion: scheduling.k8s.io/v1
kind: PriorityClass
metadata: {name: high-nopre-18}
value: 100000
preemptionPolicy: Never
---
apiVersion: apps/v1
kind: Deployment
metadata: {name: low}
spec:
  replicas: 2
  selector: {matchLabels: {app: low}}
  template:
    metadata: {labels: {app: low}}
    spec:
      priorityClassName: low-18
      containers:
      - {name: c, image: nginx:1.29, resources: {requests: {cpu: "15"}}}
EOF
kubectl -n learn-18 apply -f prio.yaml
kubectl -n learn-18 rollout status deploy/low --timeout=90s >/dev/null
kubectl get priorityclass
```

```text
priorityclass.scheduling.k8s.io/high-18 created
priorityclass.scheduling.k8s.io/low-18 created
priorityclass.scheduling.k8s.io/high-nopre-18 created
deployment.apps/low created
NAME                      VALUE        GLOBAL-DEFAULT   AGE     PREEMPTIONPOLICY
high-18                   100000       false            2s      PreemptLowerPriority
high-nopre-18             100000       false            2s      Never
low-18                    100          false            2s      PreemptLowerPriority
system-cluster-critical   2000000000   false            3m18s   PreemptLowerPriority
system-node-critical      2000001000   false            3m18s   PreemptLowerPriority
```

```bash
cat > vip.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata: {name: vip-nopre}
spec:
  priorityClassName: high-nopre-18
  containers:
  - {name: c, image: nginx:1.29, resources: {requests: {cpu: "15"}}}
---
apiVersion: v1
kind: Pod
metadata: {name: vip}
spec:
  priorityClassName: high-18
  containers:
  - {name: c, image: nginx:1.29, resources: {requests: {cpu: "15"}}}
EOF
kubectl -n learn-18 apply -f vip.yaml
sleep 15
kubectl -n learn-18 get pods -o wide | awk '{print $1,$3,$7}'
kubectl -n learn-18 get events --field-selector reason=Preempted -o custom-columns=MSG:.message
kubectl -n learn-18 describe pod vip-nopre | grep FailedScheduling | grep -o 'preemption:.*'
kubectl -n learn-18 delete -f vip.yaml -f prio.yaml --now   # PriorityClass objects are cluster-scoped
```

```text
pod/vip-nopre created
pod/vip created
NAME STATUS NODE
low-649cddf7f-8wkhl Pending <none>
low-649cddf7f-nbz5g Running learn18-worker2
vip Running learn18-worker
vip-nopre Pending <none>
MSG
Preempted by pod 20f93020-d6ce-4391-9e6f-d747d471f836 on node learn18-worker
preemption: not eligible due to preemptionPolicy=Never.
Warning: deleting cluster-scoped resources, not scoped to the provided namespace
...
```

**Проверка:** `vip` вытеснил один под `low` (его замена теперь `Pending`), а `vip-nopre` с тем же приоритетом никого не вытеснил.

## Часть 6. cordon, drain и PodDisruptionBudget

> ⚠️ Опасный шаг: `cordon` и `drain` выводят ноду из работы. Возврат — `kubectl uncordon <нода>`.

```bash
kubectl -n learn-18 create deployment web --image=nginx:1.29 --replicas=4
kubectl -n learn-18 rollout status deploy/web --timeout=90s >/dev/null
kubectl cordon learn18-worker
kubectl get nodes
kubectl get node learn18-worker -o jsonpath='{.spec.taints}{"\n"}'
kubectl -n learn-18 rollout restart deploy/web          # new pods avoid the cordoned node
kubectl -n learn-18 rollout status deploy/web --timeout=90s >/dev/null
sleep 10
kubectl -n learn-18 get pods -l app=web -o jsonpath='{range .items[*]}{.spec.nodeName}{"\n"}{end}' | sort | uniq -c
```

```text
deployment.apps/web created
node/learn18-worker cordoned
NAME                    STATUS                     ROLES           AGE     VERSION
learn18-control-plane   Ready                      control-plane   3m51s   v1.34.0
learn18-worker          Ready,SchedulingDisabled   <none>          3m38s   v1.34.0
learn18-worker2         Ready                      <none>          3m37s   v1.34.0
[{"effect":"NoSchedule","key":"node.kubernetes.io/unschedulable","timeAdded":"2026-12-19T18:37:07Z"}]
deployment.apps/web restarted
      4 learn18-worker2
```

Сливаем единственную открытую рабочую ноду, затем возвращаем обе:

```bash
kubectl drain learn18-worker2 --ignore-daemonsets --delete-emptydir-data 2>&1 | tail -3
sleep 3
kubectl -n learn-18 get pods -l app=web --no-headers | awk '{print $1,$3}'
kubectl uncordon learn18-worker learn18-worker2         # return: both nodes back in service
kubectl -n learn-18 rollout status deploy/web --timeout=90s | tail -1
```

```text
pod/web-fc48554f9-lw49w evicted
pod/web-fc48554f9-zgr5c evicted
node/learn18-worker2 drained
web-fc48554f9-8bd5t Pending
web-fc48554f9-m9khj Pending
web-fc48554f9-mk6xw Pending
web-fc48554f9-qb4wt Pending
node/learn18-worker uncordoned
node/learn18-worker2 uncordoned
deployment "web" successfully rolled out
```

PDB, который требует все четыре реплики, не даёт слить ноду:

```bash
kubectl -n learn-18 create pdb web-pdb --selector=app=web --min-available=4
kubectl -n learn-18 get pdb
kubectl drain learn18-worker2 --ignore-daemonsets --delete-emptydir-data --timeout=15s 2>&1 | tail -3
kubectl uncordon learn18-worker2                        # return: drain left the node cordoned
kubectl -n learn-18 delete pdb web-pdb
```

```text
poddisruptionbudget.policy/web-pdb created
NAME      MIN AVAILABLE   MAX UNAVAILABLE   ALLOWED DISRUPTIONS   AGE
web-pdb   4               N/A               0                     0s
error when evicting pods/"web-5fb99bbb8c-tcqzc" -n "learn-18": global timeout reached: 15s
error when evicting pods/"web-5fb99bbb8c-7xpfz" -n "learn-18": global timeout reached: 15s
error when evicting pods/"web-5fb99bbb8c-2fntt" -n "learn-18": global timeout reached: 15s
node/learn18-worker2 uncordoned
poddisruptionbudget.policy "web-pdb" deleted from learn-18 namespace
```

## Часть 7. nodeName: в обход планировщика

```bash
kubectl -n learn-18 run byname --image=nginx:1.29 --overrides='{"spec":{"nodeName":"learn18-control-plane"}}'
sleep 3
kubectl -n learn-18 get pod byname -o wide | awk '{print $1,$2,$3,$7}'
```

```text
pod/byname created
NAME READY STATUS NODE
byname 0/1 ContainerCreating learn18-control-plane
```

**Проверка:** под попал на control-plane несмотря на `NoSchedule`: этот taint проверяет планировщик, а его обошли.

## Убрать за собой

Временный кластер удаляется целиком вместе с метками, taints и всеми объектами; затем возвращаемся к кластеру `learn`.

```bash
kind delete cluster --name learn18
kubectl config use-context kind-learn
kind get clusters                                # expect: learn only
cd ~ && rm -rf /tmp/k8s18
```

```text
Deleting cluster "learn18" ...
Deleted nodes: ["learn18-worker2" "learn18-control-plane" "learn18-worker"]
Switched to context "kind-learn".
learn
```

## Связанные материалы

- [Базовая теория](basics.ru.md), [продвинутая](advanced.ru.md), [экспертная](expert.ru.md), [упражнения](exercises.ru.md)
- Предыдущий практикум: [безопасность](../17-security/practice.ru.md)
