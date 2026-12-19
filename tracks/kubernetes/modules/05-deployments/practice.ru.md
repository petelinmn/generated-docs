---
title: "Практикум: Deployment"
lang: ru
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

# Практикум: Deployment

🌐 **Русский** · [English](practice.en.md)

Здесь все команды модуля идут подряд: от пустого терминала до очистки. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, упражнения — в [упражнениях](exercises.ru.md).

> Как читать: выполняйте блоки сверху вниз в одном терминале. Строки после `#` — комментарии, их набирать не нужно. Вывод сокращён; хэши ReplicaSet, имена подов, возраст и время у вас будут другими.

## Часть 0. Подготовка

**Терминал.** Ubuntu в WSL или Git Bash, запущенный Docker Desktop, кластер kind `learn` из [практикума модуля 03](../03-local-cluster-and-kubectl/practice.ru.md).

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

**Проверка:** нода `Ready`, namespace создан. Если `learn-05` уже есть от прошлого прохода, сначала выполните раздел «Убрать за собой».

## Часть 1. Deployment, ReplicaSet и поды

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

Кто чей владелец:

```bash
kubectl -n learn-05 get rs -o jsonpath='{.items[0].metadata.ownerReferences[0].kind}/{.items[0].metadata.ownerReferences[0].name}{"\n"}'
```

```text
Deployment/web
```

**Проверка:** имя ReplicaSet — имя Deployment плюс хэш шаблона пода, имя пода — имя ReplicaSet плюс случайный суффикс. Метка `pod-template-hash` связывает их.

## Часть 2. Масштабирование и самовосстановление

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

Удалите один под — ReplicaSet сразу создаст замену:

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

**Проверка:** подов снова пять сразу после удаления: контроллер сравнивает желаемое число с фактическим.

## Часть 3. Обновление образа, история и откат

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

События показывают обновление по одному поду: новый ReplicaSet растёт, старый уменьшается.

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

Откат на предыдущую ревизию:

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

**Проверка:** образ снова `nginx:1.28`, но ревизия новая — 3, а ревизия 1 исчезла из истории: откат не возвращает номер, а переносит старый шаблон в конец.

## Часть 4. Rolling update по шагам

Отдельный Deployment `roll` с `maxSurge: 0, maxUnavailable: 1`: новый под создаётся только после того, как удалён старый.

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

Запустите наблюдение за ReplicaSet в фоне, обновите образ и посмотрите записанные шаги:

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

**Проверка:** сумма `READY` двух ReplicaSet ни разу не превышает 3 (`maxSurge: 0`) и не опускается ниже 2 (`maxUnavailable: 1`).

## Часть 5. Стратегия Recreate

Переведите `web` на `Recreate` (поле `rollingUpdate` при этом нужно убрать) и обновите образ:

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

**Проверка:** через секунду после обновления все три старых пода уже остановлены (`Completed`: nginx завершается по `SIGTERM` с кодом 0), а новых ещё нет. Пока новые не стали `Ready`, приложение недоступно — это цена `Recreate`. Новый ReplicaSet — тот же `76f9cd986f`, что был у ревизии с `nginx:1.29`: одинаковый шаблон даёт одинаковый хэш.

## Часть 6. Застрявший деплой

Образ, которого нет, и короткий `progressDeadlineSeconds`:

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

- Два старых пода продолжают работать: `maxUnavailable: 1` позволил убрать только один. Поэтому `Available=True`, и деплой «выглядит здоровым».
- `ProgressDeadlineExceeded` только отмечает проблему: Kubernetes сам ничего не откатывает.

## Часть 7. Откат и номера ревизий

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

**Проверка:** ReplicaSet с `nginx:1.29` был ревизией 2, после отката стал ревизией 4. Номер ревизии хранится в аннотации ReplicaSet, история — это просто список существующих ReplicaSet.

## Часть 8. Pause, resume и restart

На паузе изменения шаблона копятся, но не применяются; после `resume` они выкатываются одной ревизией:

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

`rollout restart` пересоздаёт поды, записывая в шаблон аннотацию со временем, — это обычное обновление с новой ревизией:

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

## Часть 9. Неизменяемый selector

```bash
kubectl -n learn-05 patch deploy roll -p '{"spec":{"selector":{"matchLabels":{"app":"roll2"}}}}'
```

```text
The Deployment "roll" is invalid:
* spec.template.metadata.labels: Invalid value: {"app":"roll"}: `selector` does not match template `labels`
* spec.selector: Invalid value: {"matchLabels":{"app":"roll2"}}: field is immutable
```

**Проверка:** две ошибки сразу — селектор после создания не меняется, и он обязан совпадать с метками шаблона. Чтобы сменить селектор, Deployment пересоздают.

## Убрать за собой

```bash
kubectl delete namespace learn-05     # removes Deployments, ReplicaSets and pods at once
cd ~ && rm -rf /tmp/k8s05
kubectl get namespace learn-05        # expect: NotFound
```

```text
namespace "learn-05" deleted
Error from server (NotFound): namespaces "learn-05" not found
```

## Связанные материалы

- [Базовая теория](basics.ru.md), [продвинутая](advanced.ru.md), [экспертная](expert.ru.md), [упражнения](exercises.ru.md)
- Предыдущий практикум: [поды](../04-pods/practice.ru.md)
