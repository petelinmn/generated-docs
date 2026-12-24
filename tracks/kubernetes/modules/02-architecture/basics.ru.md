---
title: "Архитектура Kubernetes: базовая теория"
lang: ru
track: kubernetes
kind: module
doc: basics
slug: 02-architecture
part: 1
tags: [kubernetes, architecture, control-plane, api-server, etcd, scheduler, kubelet, controller]
versions: "Kubernetes 1.37.0 (kind v0.34, containerd 2.3.4), kubectl 1.36.1"
status: draft
updated: 2026-12-24
---

# Архитектура Kubernetes: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/examples/) · [6. Тесты](code/tests/)

**Пререквизиты:** [01 · Контейнеры и Docker](../01-containers/overview.ru.md) · **Время:** ~2 ч

Все примеры вывода получены на кластере kind (один узел `learn-control-plane`) с Kubernetes 1.37.0. Как создать такой кластер, — в [модуле 03](../03-local-cluster-and-kubectl/overview.ru.md).

## Подготовка стенда

Команды модуля повторяются на кластере kind `learn` в namespace `learn-02`. Пошаговая инструкция от пустого терминала до очистки, с комментариями к каждой команде, — в [практикуме](practice.ru.md#часть-0-подготовка): он готовит кластер, namespace и Deployment `web`. В этом файле команды только упоминаются, а выводы показывают результат.

## О чём этот модуль

После [модуля о контейнерах](../01-containers/overview.ru.md) известно, как запустить один контейнер. Модуль отвечает на вопрос, чем кластер Kubernetes отличается от десятков запущенных вручную контейнеров: какие компоненты в нём работают, кто принимает решения и как система сама возвращает желаемое состояние после сбоя.

К концу модуля читатель умеет:

- назвать компоненты кластера и их роли;
- найти компоненты управляющей плоскости в работающем kind-кластере;
- проследить по событиям путь от `kubectl create deployment` до запущенного контейнера;
- объяснить самовосстановление через цепочку владельцев Pod → ReplicaSet → Deployment.

## Зачем это нужно

Один контейнер запускает Docker. Когда контейнеров сотни, на десятках машин, возникают вопросы: на какой машине запустить, что делать, если она упала, как раздать трафик, как обновить без простоя. Kubernetes отвечает на них, принимая от вас **описание желаемого состояния** («хочу 3 копии этого образа») и непрерывно поддерживая его.

## Из чего состоит кластер

```mermaid
flowchart TB
    U[kubectl и другие клиенты] --> A
    subgraph CP[Control plane]
        A[kube-apiserver] <--> E[(etcd)]
        S[kube-scheduler] --> A
        C[kube-controller-manager] --> A
    end
    subgraph N[Нода]
        K[kubelet] --> A
        P[kube-proxy] --> A
        R[containerd] --- K
        K --> PODS[Pod-ы]
    end
```

Кластер делится на две части:

- **Control plane** — «мозг»: хранит состояние и принимает решения.
- **Ноды (nodes)** — машины (физические или виртуальные), на которых работают поды.

В маленьком кластере (в том числе kind) control plane и ноды могут находиться на одной машине.

| Компонент | Где | Что делает | Порт (в нашем kind) |
|---|---|---|---|
| `kube-apiserver` | control plane | единственная точка входа REST API: проверяет запросы, читает и пишет etcd | 6443 |
| `etcd` | control plane | хранилище состояния кластера | 2379 (клиенты), 2380 (между узлами etcd) |
| `kube-scheduler` | control plane | выбирает ноду для нового пода | 10259 |
| `kube-controller-manager` | control plane | запускает контроллеры (Deployment, ReplicaSet, Node и др.) | 10257 |
| `kubelet` | каждая нода | запускает и контролирует поды своей ноды | 10250 |
| `kube-proxy` | каждая нода | реализует Service: правила маршрутизации сети | 10256 |
| контейнерный рантайм (`containerd`) | каждая нода | запускает контейнеры по запросу kubelet | — |

Порты получены командой `ss -ltnp` внутри ноды. Scheduler и controller-manager в kind слушают только `127.0.0.1`, kubelet — на всех интерфейсах.

## Что видно в kind

**Код:** [`examples/02-control-plane.sh`](code/examples/02-control-plane.sh)

Компоненты control plane — обычные поды в namespace `kube-system`:

```bash
kubectl get pods -n kube-system
```

Вывод ниже сокращён до столбцов `NAME`, `READY`, `STATUS` и `NODE` (в настоящем выводе есть ещё `RESTARTS` и `AGE`):

```text
$ kubectl get pods -n kube-system
NAME                                          READY  STATUS   NODE
coredns-559f6c778d-fcg82                      1/1    Running  learn-control-plane
coredns-559f6c778d-x7s57                      1/1    Running  learn-control-plane
etcd-learn-control-plane                      1/1    Running  learn-control-plane
kindnet-mvczw                                 1/1    Running  learn-control-plane
kube-apiserver-learn-control-plane            1/1    Running  learn-control-plane
kube-controller-manager-learn-control-plane   1/1    Running  learn-control-plane
kube-proxy-nxs9n                              1/1    Running  learn-control-plane
kube-scheduler-learn-control-plane            1/1    Running  learn-control-plane
```

Кроме компонентов самого кластера здесь есть **CoreDNS** (DNS внутри кластера) и **kindnet** (сетевой плагин; в других кластерах это Calico, Cilium и т. д.).

Эти четыре компонента control plane kubelet запускает как «статические поды» из манифестов в папке на ноде:

```text
$ MSYS_NO_PATHCONV=1 docker exec learn-control-plane ls /etc/kubernetes/manifests
etcd.yaml
kube-apiserver.yaml
kube-controller-manager.yaml
kube-scheduler.yaml
```

На самой ноде работают процессы `kubelet` и `containerd`, а `kube-apiserver`, `etcd`, `kube-scheduler`, `kube-controller-manager` видны как обычные процессы хоста-ноды.

Проверить состояние API server можно запросом `readyz`:

```text
$ kubectl get --raw '/readyz?verbose' | head -4
[+]ping ok
[+]log ok
[+]etcd ok
[+]etcd-readiness ok
```

И версия:

```text
$ kubectl get --raw /version
{ "major": "1", "minor": "37", "gitVersion": "v1.37.0", "goVersion": "go1.26.6", "platform": "linux/amd64", ... }
```

## Что происходит при создании Deployment

**Код:** [`examples/01-web-deployment.yaml`](code/examples/01-web-deployment.yaml)

Команда `kubectl create deployment web --image=nginx:1.29 --replicas=2` (шаг 3 подготовки) запускает цепочку, которую можно прочитать в событиях. События уже лежат в вашем namespace, выведите их:

```bash
kubectl -n learn-02 get events -o custom-columns=REASON:.reason,SOURCE:.reportingComponent,MSG:.message
```

Вот нужные строки из такого вывода:

```text
REASON              SOURCE                  MSG
ScalingReplicaSet   deployment-controller   Scaled up replica set web-689b9bdbdd from 0 to 2
SuccessfulCreate    replicaset-controller   Created pod: web-689b9bdbdd-24sgv
SuccessfulCreate    replicaset-controller   Created pod: web-689b9bdbdd-7hpbd
Scheduled           default-scheduler       Successfully assigned learn-02/web-689b9bdbdd-24sgv to learn-control-plane
Pulling             kubelet                 Pulling image "nginx:1.29"
Pulled              kubelet                 Successfully pulled image "nginx:1.29" in 15.768s (15.768s including waiting). Image size: 62964090 bytes.
Created             kubelet                 Container created
Started             kubelet                 Container started
```

(строки выбраны из реального вывода и переставлены в логическом порядке: в настоящей выдаче `kubectl get events --sort-by=.metadata.creationTimestamp` порядок внутри одной секунды произвольный, см. [подвохи](expert.ru.md#подвох-порядок-событий-неточен))

По шагам:

1. **kubectl** отправляет запрос в API server; тот проверяет его и записывает объект Deployment в etcd.
2. **deployment-controller** видит новый Deployment и создаёт ReplicaSet.
3. **replicaset-controller** видит ReplicaSet с 2 репликами и создаёт два объекта Pod (пока без ноды).
4. **scheduler** видит поды без ноды и для каждого записывает выбранную ноду.
5. **kubelet** этой ноды видит назначенный ему под, скачивает образ и запускает контейнер через containerd.
6. kubelet сообщает о статусе пода в API server.

Каждый компонент делает только свою часть и общается через API server.

## Самовосстановление

**Код:** [`examples/03-self-healing.sh`](code/examples/03-self-healing.sh)

Контроллеры поддерживают желаемое состояние. Возьмите имя любого пода из `kubectl -n learn-02 get pods` (ниже имена из нашего запуска, у вас будут другие) и удалите его:

```text
$ kubectl -n learn-02 delete pod web-689b9bdbdd-24sgv
$ kubectl -n learn-02 get pods
NAME                  READY  STATUS   AGE
web-689b9bdbdd-7hpbd  1/1    Running  21s
web-689b9bdbdd-r4tkv  1/1    Running  3s
```

Появился новый под `r4tkv` (возраст 3 с): ReplicaSet заметил, что реплик стало меньше желаемых двух, и создал недостающий.

## Сценарий: кто отвечает за каждую реплику

Интернет-магазин запускает два экземпляра сервиса `shop`. Чтобы понять, как кластер поддерживает их число, достаточно создать Deployment во временном пространстве имён `learn-s02` и посмотреть три вещи: цепочку владельцев объектов, узел, на который назначен Pod, и события.

```bash
kubectl create namespace learn-s02
kubectl -n learn-s02 create deployment shop --image=nginx:1.29 --replicas=2
kubectl -n learn-s02 rollout status deploy/shop --timeout=120s
POD=$(kubectl -n learn-s02 get pod -o name | head -1)
kubectl -n learn-s02 get $POD -o jsonpath='{.metadata.ownerReferences[0].kind}/{.metadata.ownerReferences[0].name}{"\n"}'
RS=$(kubectl -n learn-s02 get rs -o name)
kubectl -n learn-s02 get $RS -o jsonpath='{.metadata.ownerReferences[0].kind}/{.metadata.ownerReferences[0].name}{"\n"}'
kubectl -n learn-s02 get $POD -o jsonpath='{.spec.nodeName}{"\n"}'
kubectl -n learn-s02 get events --sort-by=.metadata.creationTimestamp -o custom-columns=REASON:.reason,SOURCE:.reportingComponent,MSG:.message
```

```text
deployment "shop" successfully rolled out
ReplicaSet/shop-bb79654b4
Deployment/shop
learn-control-plane
REASON              SOURCE                  MSG
Scheduled           default-scheduler       Successfully assigned learn-s02/shop-bb79654b4-mvrt6 to learn-control-plane
Scheduled           default-scheduler       Successfully assigned learn-s02/shop-bb79654b4-n586s to learn-control-plane
SuccessfulCreate    replicaset-controller   Created pod: shop-bb79654b4-n586s
SuccessfulCreate    replicaset-controller   Created pod: shop-bb79654b4-mvrt6
ScalingReplicaSet   deployment-controller   Scaled up replica set shop-bb79654b4 from 0 to 2
Pulled              kubelet                 Container image "nginx:1.29" already present on machine
Created             kubelet                 Created container: nginx
Started             kubelet                 Started container nginx
(повтор Pulled/Created/Started для второго пода)
```

### Разбор

- Pod `shop-bb79654b4-mvrt6` принадлежит ReplicaSet `shop-bb79654b4`, а тот — Deployment `shop`. Эта цепочка `ownerReferences` — основа самовосстановления: контроллер ReplicaSet отвечает за свои Pod'ы, Deployment — за свои ReplicaSet'ы.
- В колонке `SOURCE` видны разные компоненты: `deployment-controller` создал ReplicaSet, `replicaset-controller` — два Pod'а, `default-scheduler` назначил узел, `kubelet` запустил контейнеры. Каждый занят только своей частью и общается через API-сервер.
- Порядок строк внутри одной секунды в выводе условный (события сортируются по времени создания с точностью до секунды), поэтому `Scheduled` может оказаться выше `SuccessfulCreate`; логическая последовательность — создание, назначение, запуск.
- Образ не скачивался (`already present on machine`): он остался на узле после предыдущих модулей, поэтому запуск занял секунды.
- Узел единственный (`learn-control-plane`): в kind управляющая плоскость и рабочий узел совмещены.

## Контроллер возвращает состояние: два эксперимента

Что произойдёт, если сломать цепочку? Удаление ReplicaSet (`kubectl -n learn-s02 delete rs -l app=shop`) и затем `kubectl -n learn-s02 get rs,pods`:

```text
replicaset.apps/shop-bb79654b4 2 2
pod/shop-bb79654b4-qk79x 1/1 Running
pod/shop-bb79654b4-rn7sz 1/1 Running
```

ReplicaSet создан заново с тем же именем, а Pod'ы — новые (суффиксы `qk79x`, `rn7sz`, а не прежние): Deployment заметил, что подчинённого объекта нет, и воссоздал его. Это тот же цикл «сравнить желаемое с фактическим и устранить разницу», который повторяется на каждом уровне.

Второй эксперимент: `kubectl -n learn-s02 scale deploy/shop --replicas=0`. Через несколько секунд `kubectl get pods` отвечает `No resources found in learn-s02 namespace.`, а `kubectl get deploy shop` показывает `0/0`. Кластер не «ломается» при нуле реплик: желаемое состояние изменилось, и контроллер привёл факт в соответствие. Очистка: `kubectl delete namespace learn-s02`.

## Когда что использовать

| Ситуация | Решение | Почему |
|---|---|---|
| один контейнер на одной машине, отдельный сервис | Docker или Compose ([трек Docker](../../../docker/overview.ru.md)) | кластер избыточен |
| несколько сервисов на одном хосте | Docker Compose | проще, достаточно для разработки |
| десятки сервисов, нужны самовосстановление и обновления без простоя | Kubernetes | контроллеры поддерживают желаемое состояние |
| учёба и проверка манифестов | kind ([модуль 03](../03-local-cluster-and-kubectl/overview.ru.md)) | кластер в контейнерах за минуту |
| не хочется управлять управляющей плоскостью | управляемый Kubernetes облака | провайдер ведёт API-сервер и etcd |
| простая задача по расписанию | systemd timer или cron | кластер не нужен |

Сравнение с похожими системами: Docker Swarm проще, но менее распространён; Nomad гибок и не требует контейнеров; для виртуальных машин аналог — оркестраторы облаков. В Kubernetes выигрыш даёт общая модель «объект с желаемым состоянием и контроллер», расширяемая своими ресурсами ([модуль 19](../19-crd-and-operators/overview.ru.md)).

## Попробуйте сами

1. Удалите один Pod деплоймента `shop` и посмотрите, что произойдёт с именами Pod'ов. Почему появился новый, а не вернулся прежний?
2. Откуда в событиях берётся строка `Scheduled`? Какой компонент её пишет?
3. Удалите Deployment: `kubectl -n learn-s02 delete deploy shop`. Что станет с ReplicaSet и Pod'ами?
4. Какая цепочка владельцев у Pod'а, созданного командой `kubectl run solo --image=nginx:1.29`?

<details>
<summary>Ответы</summary>

1. Появляется Pod с новым суффиксом: Pod — одноразовый объект, ReplicaSet создаёт новый, а не воскрешает удалённый (см. «Самовосстановление» выше).
2. `default-scheduler`: он выбирает узел и записывает назначение (в колонке `SOURCE` видно имя компонента).
3. Удаляются и ReplicaSet, и Pod'ы: объекты подчинены владельцу, и сборка мусора удаляет «осиротевшие» зависимые объекты (каскадное удаление по умолчанию).
4. Владельца нет: Pod создан напрямую, и если его удалить, никто не создаст новый. Именно поэтому в продакшене Pod'ы не создают вручную, а запускают через Deployment.

</details>

## Ошибки новичка

- ❌ Считать, что под — виртуальная машина, которую нужно «чинить» → ✅ под одноразовый: его заменяют, а не лечат; постоянные данные хранят вне пода.
- ❌ Удалять под, надеясь остановить приложение → ✅ контроллер создаст его заново; уменьшайте `replicas` или удаляйте Deployment.
- ❌ Ожидать мгновенного результата → ✅ изменения асинхронны: после `kubectl apply` кластер приводит состояние к желаемому за секунды; смотрите `kubectl get events`.
- ❌ Искать запущенные контейнеры командой `docker ps` на своей машине → ✅ в kind ноды — это контейнеры Docker, а поды внутри них идут через containerd; используйте `kubectl`.

## Итоги

- Кластер состоит из управляющей плоскости (API-сервер, etcd, планировщик, менеджер контроллеров) и узлов (kubelet, kube-proxy, среда запуска контейнеров).
- Все компоненты общаются только через API-сервер, а состояние хранит etcd.
- Работа идёт по циклу «желаемое состояние → сравнение → исправление»; цепочка владельцев Deployment → ReplicaSet → Pod делает его самовосстанавливающимся.
- Pod одноразовый: его заменяют, а не чинят.
- Изменения асинхронны, ход событий виден в `kubectl get events`.

**Дальше:** чтобы всё это пробовать на своей машине, нужен локальный кластер и умение работать с `kubectl`. [Модуль 03](../03-local-cluster-and-kubectl/basics.ru.md) создаёт кластер kind и разбирает основные команды.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — цикл согласования, watch, путь запроса
- Следующий модуль: [03 · Локальный кластер и kubectl](../03-local-cluster-and-kubectl/overview.ru.md)
- Предыдущий модуль: [01 · Контейнеры и Docker](../01-containers/overview.ru.md)
- Фундамент: [трек Linux](../../../linux/overview.ru.md)

## Источники

- [Kubernetes Components](https://kubernetes.io/docs/concepts/overview/components/)
- [Cluster Architecture](https://kubernetes.io/docs/concepts/architecture/)
- [Nodes](https://kubernetes.io/docs/concepts/architecture/nodes/)
- [Ports and Protocols](https://kubernetes.io/docs/reference/networking/ports-and-protocols/)
- [kind: быстрый старт](https://kind.sigs.k8s.io/docs/user/quick-start/)
