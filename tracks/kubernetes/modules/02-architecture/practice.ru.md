---
title: "Практикум: архитектура Kubernetes"
lang: ru
track: kubernetes
kind: module
doc: practice
slug: 02-architecture
part: 1
tags: [kubernetes, architecture, control-plane, kubectl, practice]
versions: "Kubernetes 1.37.0 (kind v0.34), kubectl 1.36.1"
status: draft
updated: 2026-12-17
---

# Практикум: архитектура Kubernetes

🌐 **Русский** · [English](practice.en.md)

Здесь все команды модуля идут подряд: от пустого терминала до очистки. Ничего не нужно искать в других файлах. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, упражнения — в [упражнениях](exercises.ru.md).

> Как читать: выполняйте блоки сверху вниз в одном терминале. Строки после `#` — комментарии, их набирать не нужно. Вывод сокращён. Имена подов вида `web-689b9bdbdd-24sgv` у вас будут другими: там, где написано `<имя-пода>`, подставьте своё.

## Часть 0. Подготовка

**Терминал.** Ubuntu в WSL (удобнее всего) или Git Bash. В PowerShell префикс `ИМЯ=значение` перед командой не работает, поэтому команды ниже в нём не выполнятся. Нужны запущенный Docker Desktop, `kubectl` и кластер kind `learn`.

```bash
docker version --format '{{.Server.Version}}'   # Docker answers (Docker Desktop is running)
kubectl version --client                        # kubectl is installed
kind get clusters                               # expect the line: learn
```

Если кластера `learn` нет, создайте его (первый раз несколько минут): `kind create cluster --name learn`. Затем выберите его контекст и проверьте ноду:

```bash
kubectl config use-context kind-learn   # all commands below go to this cluster
kubectl get nodes                       # learn-control-plane must be Ready
```

> ⚠️ Части 4 и 5 останавливают компоненты control plane. Делайте их только в одноразовом кластере kind: перед каждой проверьте, что `kubectl config current-context` показывает `kind-learn`.

Создайте namespace модуля и Deployment `web` на две реплики:

```bash
kubectl create namespace learn-02                                       # a folder for our objects
kubectl -n learn-02 create deployment web --image=nginx:1.29 --replicas=2
kubectl -n learn-02 rollout status deploy/web                           # wait until it is ready
kubectl -n learn-02 get pods
```

```text
deployment "web" successfully rolled out
NAME                   READY   STATUS    RESTARTS   AGE
web-689b9bdbdd-24sgv   1/1     Running   0          21s
web-689b9bdbdd-7hpbd   1/1     Running   0          21s
```

**Проверка:** два пода в статусе `Running`. Если `ContainerCreating` затянулся, подождите: первый раз скачивается образ `nginx:1.29`.

## Часть 1. Что работает в кластере

Компоненты control plane — обычные поды в `kube-system`. Выведем их в сокращённом виде и посмотрим, откуда kubelet их берёт:

```bash
kubectl -n kube-system get pods -o custom-columns=NAME:.metadata.name,STATUS:.status.phase,NODE:.spec.nodeName
MSYS_NO_PATHCONV=1 docker exec learn-control-plane ls /etc/kubernetes/manifests   # static pod manifests on the node
MSYS_NO_PATHCONV=1 kubectl get --raw '/readyz?verbose' | head -4                      # API server health checks
MSYS_NO_PATHCONV=1 kubectl get --raw /version | grep -o '"gitVersion": *"[^"]*"'      # server version
```

```text
NAME                                          STATUS    NODE
coredns-559f6c778d-fcg82                      Running   learn-control-plane
etcd-learn-control-plane                      Running   learn-control-plane
kube-apiserver-learn-control-plane            Running   learn-control-plane
kube-controller-manager-learn-control-plane   Running   learn-control-plane
kube-scheduler-learn-control-plane            Running   learn-control-plane
...
etcd.yaml
kube-apiserver.yaml
kube-controller-manager.yaml
kube-scheduler.yaml
[+]ping ok
[+]log ok
[+]etcd ok
[+]etcd-readiness ok
"gitVersion": "v1.37.0"
```

**Проверка:** в списке `etcd`, `kube-apiserver`, `kube-controller-manager`, `kube-scheduler`; в папке манифестов четыре файла. Подробности — в [базовой теории](basics.ru.md#что-видно-в-kind).

## Часть 2. Цепочка событий

Создание Deployment оставило события: по ним видно, какой компонент что сделал.

```bash
kubectl -n learn-02 get events -o custom-columns=REASON:.reason,SOURCE:.reportingComponent,MSG:.message
```

```text
REASON              SOURCE                  MSG
ScalingReplicaSet   deployment-controller   Scaled up replica set web-689b9bdbdd from 0 to 2
SuccessfulCreate    replicaset-controller   Created pod: web-689b9bdbdd-24sgv
Scheduled           default-scheduler       Successfully assigned learn-02/web-689b9bdbdd-24sgv to learn-control-plane
Pulling             kubelet                 Pulling image "nginx:1.29"
Started             kubelet                 Container started
```

Порядок строк у вас может быть другим: метка времени события хранит только секунды ([подвох](expert.ru.md#подвох-порядок-событий-неточен)).

## Часть 3. Самовосстановление

```bash
kubectl -n learn-02 get pods                    # take the name of any pod
kubectl -n learn-02 delete pod <pod-name>       # delete it
kubectl -n learn-02 get pods                    # a new pod with age of a few seconds appears
```

**Проверка:** подов снова два, один из них совсем свежий (`AGE` несколько секунд): ReplicaSet заметил расхождение и создал недостающий.

## Часть 4. Опыт: остановлен scheduler

> ⚠️ Только одноразовый кластер kind. Если опыт прервётся, выполните шаг 4 (возврат манифеста) ещё раз: пока файла нет на месте, scheduler не работает.

**Шаг 1.** Уберите манифест scheduler с ноды: kubelet увидит, что файла нет, и остановит под.

```bash
MSYS_NO_PATHCONV=1 docker exec learn-control-plane mv /etc/kubernetes/manifests/kube-scheduler.yaml /tmp/ks.yaml
```

**Шаг 2.** Подождите несколько секунд и проверьте, что пода scheduler больше нет (ответ `NotFound`). Повторяйте, пока не получите его.

```bash
kubectl -n kube-system get pod kube-scheduler-learn-control-plane
```

**Шаг 3.** Увеличьте число реплик с 2 до 3 и посмотрите на поды и события:

```bash
kubectl -n learn-02 scale deploy/web --replicas=3
kubectl -n learn-02 get pods
kubectl -n learn-02 get events --field-selector reason=FailedScheduling
```

```text
web-689b9bdbdd-7hpbd   1/1   Running
web-689b9bdbdd-jcc7k   0/1   Pending
web-689b9bdbdd-r4tkv   1/1   Running
No resources found in learn-02 namespace.
```

Под создан (контроллеры работают), но остаётся `Pending`: без scheduler у него нет ноды. Событий `FailedScheduling` нет, потому что их порождает сам scheduler.

**Шаг 4.** Верните манифест и дождитесь, пока под получит ноду. Оставьте 3 реплики: следующий опыт их использует.

```bash
MSYS_NO_PATHCONV=1 docker exec learn-control-plane mv /tmp/ks.yaml /etc/kubernetes/manifests/kube-scheduler.yaml
kubectl -n learn-02 rollout status deploy/web     # waits until all 3 pods are Running
```

## Часть 5. Опыт: остановлен controller-manager

> ⚠️ Только одноразовый кластер kind. При обрыве выполните шаг 3 ещё раз.

**Шаг 1.** Уберите манифест и дождитесь, пока под исчезнет (повторяйте вторую команду до `NotFound`).

```bash
MSYS_NO_PATHCONV=1 docker exec learn-control-plane mv /etc/kubernetes/manifests/kube-controller-manager.yaml /tmp/kcm.yaml
kubectl -n kube-system get pod kube-controller-manager-learn-control-plane
```

**Шаг 2.** Удалите один под и посмотрите на поды и на Deployment:

```bash
kubectl -n learn-02 get pods                       # take the name of any pod
kubectl -n learn-02 delete pod <pod-name> --now
kubectl -n learn-02 get pods
kubectl -n learn-02 get deploy web
```

```text
web-689b9bdbdd-jcc7k   1/1   Running
web-689b9bdbdd-r4tkv   1/1   Running
NAME   READY   UP-TO-DATE   AVAILABLE   AGE
web    3/3     3            3           13m
```

Подов два, а Deployment показывает `3/3`: статус пишет контроллер, которого сейчас нет, и самовосстановления нет.

**Шаг 3.** Верните манифест и дождитесь трёх подов (`rollout status` не годится: он читает тот же устаревший статус). Затем верните две реплики.

```bash
MSYS_NO_PATHCONV=1 docker exec learn-control-plane mv /tmp/kcm.yaml /etc/kubernetes/manifests/kube-controller-manager.yaml
kubectl -n learn-02 get pods                       # repeat until there are 3 Running
kubectl -n learn-02 scale deploy/web --replicas=2
```

## Часть 6. Watch и пагинация

Откройте второй терминал. В первом запустите watch и оставьте его работать:

```bash
kubectl -n learn-02 get pods -w --no-headers
```

Во втором выполните `scale`, посмотрите, как в первом появляются новые строки, и остановите watch клавишами Ctrl+C. Затем верните две реплики:

```bash
kubectl -n learn-02 scale deploy/web --replicas=3
kubectl -n learn-02 rollout status deploy/web      # wait for the third pod
kubectl -n learn-02 scale deploy/web --replicas=2
kubectl -n learn-02 get pods                       # repeat until only 2 pods remain (the third is Terminating for a while)
```

Обычный `get` — это HTTP-запрос. Флаг `-v=6` показывает его, а `limit=1` показывает постраничное чтение:

```bash
kubectl -n learn-02 get pods -v=6 2>&1 >/dev/null | grep -o 'verb="GET" url="[^"]*pods[^"]*"'
MSYS_NO_PATHCONV=1 kubectl get --raw "/api/v1/namespaces/learn-02/pods?limit=1" | grep -o '"remainingItemCount":[0-9]*'
```

```text
verb="GET" url="https://127.0.0.1:PORT/api/v1/namespaces/learn-02/pods?limit=500"
"remainingItemCount":1
```

## Часть 7. Владельцы объектов

```bash
kubectl -n learn-02 get pods -o custom-columns=NAME:.metadata.name,OWNER:.metadata.ownerReferences[0].kind
kubectl -n learn-02 get rs -o custom-columns=NAME:.metadata.name,OWNER:.metadata.ownerReferences[0].kind
```

```text
NAME                   OWNER
web-689b9bdbdd-24sgv   ReplicaSet
web-689b9bdbdd-7hpbd   ReplicaSet
NAME             OWNER
web-689b9bdbdd   Deployment
```

Цепочка Deployment → ReplicaSet → Pod. Удаление владельца удаляет и зависимые объекты (проверим в очистке).

## Часть 8. Конфликт версий

Прочитаем версию записи, затем отправим объект с устаревшей версией `"1"`: сервер должен отказать.

```bash
kubectl -n learn-02 get deploy web -o jsonpath='{.metadata.resourceVersion}{"\n"}'
kubectl -n learn-02 get deploy web -o json | sed 's/"resourceVersion": "[0-9]*"/"resourceVersion": "1"/' | kubectl replace -f -
```

```text
Error from server (Conflict): error when replacing "STDIN": Operation cannot be fulfilled on deployments.apps "web": the object has been modified; please apply your changes to the latest version and try again
```

## Часть 9. Права, группы API, leader election

```bash
kubectl auth can-i create pods -n learn-02                                       # yes
kubectl auth can-i get nodes --as=system:serviceaccount:learn-02:default         # no
MSYS_NO_PATHCONV=1 kubectl get --raw /apis | grep -o '"name":"[a-z.0-9-]*"' | head -4               # API groups
kubectl -n kube-system get lease                                                 # who holds the leader locks
```

## Часть 10. Как данные лежат в etcd

etcd доступен через `etcdctl` внутри пода `etcd-…`; нужны клиентские сертификаты. Ключи Deployment и подов:

```bash
MSYS_NO_PATHCONV=1 kubectl -n kube-system exec etcd-learn-control-plane -- etcdctl --cacert=/etc/kubernetes/pki/etcd/ca.crt --cert=/etc/kubernetes/pki/etcd/server.crt --key=/etc/kubernetes/pki/etcd/server.key get /registry/deployments/learn-02 --prefix --keys-only
MSYS_NO_PATHCONV=1 kubectl -n kube-system exec etcd-learn-control-plane -- etcdctl --cacert=/etc/kubernetes/pki/etcd/ca.crt --cert=/etc/kubernetes/pki/etcd/server.crt --key=/etc/kubernetes/pki/etcd/server.key get /registry/pods/learn-02 --prefix --keys-only
```

Значение — не YAML: первые байты покажут префикс `k8s\0` и бинарный protobuf.

```bash
MSYS_NO_PATHCONV=1 kubectl -n kube-system exec etcd-learn-control-plane -- etcdctl --cacert=/etc/kubernetes/pki/etcd/ca.crt --cert=/etc/kubernetes/pki/etcd/server.crt --key=/etc/kubernetes/pki/etcd/server.key get /registry/deployments/learn-02/web --print-value-only | head -c 32 | od -c | head -2
```

```text
0000000   k   8   s  \0  \n 025  \n  \a   a   p   p   s   /   v   1 022
0000020  \n   D   e   p   l   o   y   m   e   n   t 022 ...
```

## Часть 11. Finalizer и «застрявший» Terminating

```bash
kubectl -n learn-02 create configmap fin --from-literal=a=b
kubectl -n learn-02 patch configmap fin -p '{"metadata":{"finalizers":["example.com/block"]}}'
kubectl -n learn-02 delete configmap fin --wait=false          # returns at once, the object stays
kubectl -n learn-02 get configmap fin -o jsonpath='{.metadata.deletionTimestamp} {.metadata.finalizers}{"\n"}'
kubectl -n learn-02 patch configmap fin -p '{"metadata":{"finalizers":null}}'   # remove the finalizer by hand
kubectl -n learn-02 get configmap fin
```

```text
2026-11-22T16:02:41Z ["example.com/block"]
Error from server (NotFound): configmaps "fin" not found
```

Время у вас будет другое. Вручную finalizer снимают, только если очистка внешних ресурсов не нужна.

## Часть 12. Под в обход scheduler

```bash
kubectl -n learn-02 apply -f - <<'EOF'
apiVersion: v1
kind: Pod
metadata: {name: manual}
spec:
  nodeName: learn-control-plane
  containers: [{name: c, image: "nginx:1.29"}]
EOF
kubectl -n learn-02 wait --for=condition=Ready pod/manual --timeout=60s
kubectl -n learn-02 get events --field-selector involvedObject.name=manual -o custom-columns=REASON:.reason,SOURCE:.reportingComponent
```

```text
REASON    SOURCE
Pulled    kubelet
Created   kubelet
Started   kubelet
```

События `Scheduled` нет: под сразу пошёл на ноду, минуя scheduler.

## Убрать за собой

Удаление Deployment убирает ReplicaSet и поды (сборщик мусора), удаление namespace — всё остальное. Проверьте, что оба манифеста control plane на месте:

```bash
kubectl -n learn-02 delete pod manual --now
kubectl -n learn-02 delete deployment web
kubectl -n learn-02 get rs,pods                  # No resources found (may take a few seconds)
kubectl delete namespace learn-02
MSYS_NO_PATHCONV=1 docker exec learn-control-plane ls /etc/kubernetes/manifests   # must list all four files
```

Дальше: теория в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, затем [упражнения](exercises.ru.md) и [квиз](quiz.ru.md).
