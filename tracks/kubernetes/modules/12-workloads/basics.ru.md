---
title: "Другие workload-ы: базовая теория"
lang: ru
track: kubernetes
kind: module
doc: basics
slug: 12-workloads
part: 2
tags: [statefulset, daemonset, job, cronjob, headless-service, volumeclaimtemplates, workload]
versions: "Kubernetes 1.37.0 (kind v0.34), kubectl 1.36.1"
status: draft
updated: 2026-11-23
---

# Другие workload-ы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [05 · Deployment и ReplicaSet](../05-deployments/overview.ru.md), [08 · Хранилище](../08-storage/overview.ru.md) · **Время:** ~3 ч

**Практикум:** все команды по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md). Здесь команды только упоминаются.

Все примеры выполнены в kind (Kubernetes 1.37.0), namespace `learn-12`. DaemonSet показан на кластере из 3 нод (1 control plane + 2 worker).

## О чём этот модуль

[Deployment](../05-deployments/basics.ru.md) управляет одинаковыми взаимозаменяемыми репликами, а [тома](../08-storage/basics.ru.md) хранят данные отдельно от Pod'ов. Но база данных различает свои реплики, агент журналов нужен на каждом узле, а отчёт запускается один раз и должен завершиться. Модуль знакомит с контроллерами для таких нагрузок.

К концу модуля читатель умеет:

- выбирать между Deployment, StatefulSet, DaemonSet, Job и CronJob по характеру нагрузки;
- создавать StatefulSet с устойчивыми именами и собственным PVC у каждой реплики;
- запускать Job с повторами и распознавать причину отказа;
- читать расписание CronJob и понимать, что произойдёт при пропуске запуска.

## Зачем это нужно

У Deployment все реплики одинаковы и заменяемы. Но база данных должна знать, кто из реплик первичный, а у агента логов должна быть ровно одна копия на ноду. Нужны контроллеры с другими гарантиями.

## StatefulSet

StatefulSet запускает поды с **стабильной идентичностью**. Ему нужен headless Service ([модуль 06](../06-services/advanced.ru.md#headless-service)) и шаблон PVC:

```yaml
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
```

### Что даёт StatefulSet

**Порядок и имена.** Поды создаются по одному и по порядку, у них предсказуемые имена `<имя набора>-<номер>`:

```text
web-0 0/1 Pending → ContainerCreating → 1/1 Running
web-1 0/1 Pending → ContainerCreating → 1/1 Running       # только после готовности web-0
web-2 0/1 Pending → ContainerCreating → 1/1 Running
```

**Свой PVC на каждую реплику.** По шаблону `volumeClaimTemplates` создаются `data-web-0`, `data-web-1`, `data-web-2`:

```text
$ kubectl -n learn-12 get pods,pvc --no-headers | awk '{print $1,$2,$3}'
web-0 1/1 Running
web-1 1/1 Running
web-2 1/1 Running
data-web-0 Bound pvc-54252831-…
data-web-1 Bound pvc-8c9baee0-…
data-web-2 Bound pvc-373d6e26-…
```

**Стабильные имена и DNS.** Hostname пода равен его имени, а у каждого пода своя DNS-запись через headless Service (`<под>.<сервис>.<namespace>.svc`):

```text
$ for i in 0 1 2; do kubectl -n learn-12 exec web-$i -- hostname; done
web-0
web-1
web-2
$ kubectl -n learn-12 exec dns -- nslookup web-1.web.learn-12.svc.cluster.local
Name:	web-1.web.learn-12.svc.cluster.local
Address: 10.244.0.31
$ kubectl -n learn-12 exec dns -- wget -qO- http://web-2.web
hello from web-2
```

Клиент может обратиться к конкретной реплике (например, к первичной базе `web-0`), а не к случайной.

## DaemonSet

DaemonSet запускает ровно один под на каждой подходящей ноде. Типичные задачи: сбор логов, метрики ноды, сетевые плагины.

```yaml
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
```

На кластере из 3 нод (control plane с taint и два worker):

```text
$ kubectl -n learn-12 get ds agent
NAME    DESIRED   CURRENT   READY   UP-TO-DATE   AVAILABLE   NODE SELECTOR   AGE
agent   2         2         2       2            2           <none>          25s
$ kubectl -n learn-12 get pods -o wide
agent-29n99 Running learn-multi-worker2
agent-56hbr Running learn-multi-worker
```

Подов два, а не три: на ноде control plane стоит taint, и под без toleration туда не попадает ([модуль 03](../03-local-cluster-and-kubectl/advanced.ru.md#многоузловой-kind)). Поведение с toleration — в [продвинутой теории](advanced.ru.md#daemonset-ноды-toleration-и-селектор). Реплик в DaemonSet нет: число подов определяется числом нод.

## Job

Job запускает под(ы) до **успешного завершения**: в отличие от Deployment, завершившийся под не перезапускается без нужды.

```yaml
apiVersion: batch/v1
kind: Job
metadata: {name: simple}
spec:
  template:
    spec:
      restartPolicy: Never
      containers: [{name: c, image: alpine:3.22, command: ["sh","-c","echo job-done; exit 0"]}]
```

```text
$ kubectl -n learn-12 wait --for=condition=complete job/simple --timeout=90s
job.batch/simple condition met
$ kubectl -n learn-12 logs job/simple
job-done
```

`restartPolicy` у Job только `Never` или `OnFailure`; `Always` отклоняется:

```text
The Job "always" is invalid: spec.template.spec.restartPolicy: Required value: valid values: "OnFailure", "Never"
```

### Несколько запусков: completions и parallelism

```yaml
spec:
  completions: 6        # сколько успешных подов нужно
  parallelism: 2        # сколько одновременно
  completionMode: Indexed
```

В режиме `Indexed` каждому поду выдаётся номер в переменной `JOB_COMPLETION_INDEX`:

```text
$ kubectl -n learn-12 logs -l job-name=parallel,batch.kubernetes.io/job-completion-index=3 --tail=1
index=3
$ kubectl -n learn-12 get job parallel -o jsonpath='succeeded={.status.succeeded} completedIndexes={.status.completedIndexes}'
succeeded=6 completedIndexes=0-5
```

Шесть подов выполнены по два одновременно: каждые несколько секунд `running=2`, затем следующая пара. Имена подов содержат индекс (`parallel-0-tx4fs`).

## CronJob

CronJob создаёт Job по расписанию в формате cron из 5 полей (`минута час день месяц день_недели`):

```yaml
apiVersion: batch/v1
kind: CronJob
metadata: {name: tick}
spec:
  schedule: "* * * * *"          # каждую минуту
  jobTemplate:
    spec:
      template:
        spec:
          restartPolicy: OnFailure
          containers: [{name: c, image: alpine:3.22, command: ["sh","-c","date +%T; echo tick"]}]
```

```text
$ kubectl -n learn-12 get cronjob tick
NAME   SCHEDULE    TIMEZONE   SUSPEND   ACTIVE   LAST SCHEDULE   AGE
tick   * * * * *   <none>     False     1        2s              2m34s
$ kubectl -n learn-12 get jobs
tick-29923831 Complete
tick-29923832 Complete
tick-29923833 Running
```

Имя Job — имя CronJob и число (время запуска в минутах от начала эпохи). Запустить задачу вручную, не дожидаясь расписания:

```text
$ kubectl -n learn-12 create job manual-run --from=cronjob/tick
$ kubectl -n learn-12 get job manual-run -o jsonpath='owner={.metadata.ownerReferences[0].kind}/{.metadata.ownerReferences[0].name}'
owner=CronJob/tick
```

Неверное расписание отвергается сразу:

```text
The CronJob "badsched" is invalid: spec.schedule: Invalid value: "every minute": expected exactly 5 fields, found 2: [every minute]
```

## Сценарий: хранилище с данными и отчёт, который падает

Манифест `wl.yaml` задаёт StatefulSet `db` из двух реплик (каждая при старте дописывает своё имя в файл `/data/id` на собственном томе) и Job `report`, команда которого всегда завершается с ошибкой. `backoffLimit: 2` ограничивает число повторов, `ttlSecondsAfterFinished: 60` удалит завершённый Job через минуту:

```yaml
apiVersion: v1
kind: Service
metadata: {name: db}
spec:
  clusterIP: None
  selector: {app: db}
  ports: [{port: 80}]
---
apiVersion: apps/v1
kind: StatefulSet
metadata: {name: db}
spec:
  serviceName: db
  replicas: 2
  selector: {matchLabels: {app: db}}
  template:
    metadata: {labels: {app: db}}
    spec:
      containers:
        - name: app
          image: busybox:1.37
          imagePullPolicy: IfNotPresent
          command: ["sh", "-c", "echo $(hostname) >> /data/id; sleep 3600"]
          volumeMounts: [{name: data, mountPath: /data}]
  volumeClaimTemplates:
    - metadata: {name: data}
      spec:
        accessModes: [ReadWriteOnce]
        resources: {requests: {storage: 50Mi}}
---
apiVersion: batch/v1
kind: Job
metadata: {name: report}
spec:
  backoffLimit: 2
  ttlSecondsAfterFinished: 60
  template:
    spec:
      restartPolicy: Never
      containers:
        - name: report
          image: busybox:1.37
          imagePullPolicy: IfNotPresent
          command: ["sh", "-c", "echo building report; exit 1"]
```

```text
$ kubectl -n learn-12 apply -f wl.yaml
service/db created
statefulset.apps/db created
job.batch/report created
$ kubectl -n learn-12 get pods              # after ~45 s
NAME           READY   STATUS    RESTARTS   AGE
db-0           1/1     Running   0          45s
db-1           1/1     Running   0          39s
report-5d6nm   0/1     Error     0          34s
report-5qpkt   0/1     Error     0          13s
report-mbtb6   0/1     Error     0          45s
$ kubectl -n learn-12 get pvc
NAME        STATUS   VOLUME                                     CAPACITY   ACCESS MODES   STORAGECLASS
data-db-0   Bound    pvc-27f728fa-…                             50Mi       RWO            standard
data-db-1   Bound    pvc-dc3825ac-…                             50Mi       RWO            standard
$ kubectl -n learn-12 get job report
NAME     STATUS   COMPLETIONS   DURATION   AGE
report   Failed   0/1           46s        46s
$ kubectl -n learn-12 get job report -o jsonpath='{.status.conditions[*].reason}'
BackoffLimitExceeded BackoffLimitExceeded
$ kubectl -n learn-12 delete pod db-1
$ kubectl -n learn-12 get pods -l app=db    # after ~12 s
NAME   READY   STATUS    RESTARTS   AGE
db-0   1/1     Running   0          90s
db-1   1/1     Running   0          13s
$ kubectl -n learn-12 exec db-1 -- cat /data/id
db-1
db-1
$ kubectl -n learn-12 delete sts db
$ kubectl -n learn-12 get pvc --no-headers | wc -l
2
```

### Разбор

- Реплики StatefulSet называются `db-0`, `db-1`: имена порядковые, а не случайные, как `report-5d6nm`. Запускаются они по очереди: `db-1` на 6 секунд моложе `db-0`, потому что стартует после того, как `db-0` готов.
- Для каждой реплики создан собственный PVC (`data-db-0`, `data-db-1`) из шаблона `volumeClaimTemplates`. У Deployment все реплики делили бы один PVC.
- После удаления `db-1` контроллер создал Pod с тем же именем (`db-1`, возраст 13 секунд) и подключил к нему тот же PVC: файл `/data/id` содержит две строки `db-1`, то есть старую и новую. Устойчивая идентичность вместе с устойчивым хранилищем — главное отличие StatefulSet.
- Job создал три Pod'а (первый запуск и два повтора по `backoffLimit: 2`), все в статусе `Error`; затем Job получил состояние `Failed` с причиной `BackoffLimitExceeded`. Это итог, а не зависание: Job не будет повторять запуски бесконечно, в отличие от Pod'а под Deployment.
- Pod'ы неудачных попыток остаются: из них можно прочитать логи (`building report`). Они удалятся вместе с Job по `ttlSecondsAfterFinished` либо вручную.
- Удаление StatefulSet не удалило PVC (в выводе осталось 2): данные защищены от случайной потери, и освобождать их нужно отдельно.

## Как выбрать контроллер

Выбор начинается с вопроса, различает ли приложение свои реплики. Если нет, подходит Deployment: Pod можно удалить и заменить любым другим. Если реплика должна сохранять имя и данные (узел базы данных, брокер сообщений с журналом на диске), нужен StatefulSet с headless-Service, который даёт каждой реплике собственную DNS-запись вида `db-0.db`. Если приложение должно работать на каждом узле, а не в заданном числе копий, берут DaemonSet: при добавлении узла Pod появится на нём сам.

Для задач, которые заканчиваются, выбор делают по частоте. Разовый запуск — Job, периодический — CronJob. Основной риск у Job — бесконечные повторы: `backoffLimit` и `activeDeadlineSeconds` ограничивают их число и общее время. Основной риск у CronJob — наложение запусков, если прошлый ещё не закончился, и пропущенные запуски при простое контроллера; поведение задаётся `concurrencyPolicy` и `startingDeadlineSeconds` ([продвинутая теория](advanced.ru.md)).

Типичная ошибка новичка — взять StatefulSet «на всякий случай», потому что приложению нужен диск. Диск даёт и Deployment с одним PVC и одной репликой. StatefulSet оправдан, когда реплик несколько и у каждой должен быть свой том и своё имя. Он сложнее в эксплуатации: обновления идут по одной реплике, а удаление хранилища требует отдельных действий.

## Когда что использовать

| Нагрузка | Контроллер | Почему |
|---|---|---|
| веб-сервис без состояния | Deployment | реплики взаимозаменяемы |
| база, брокер, кластер с идентичностью | StatefulSet | устойчивые имена и свой PVC |
| агент на каждом узле (журналы, метрики, сеть) | DaemonSet | по одному Pod'у на узел |
| разовая задача (миграция, отчёт) | Job | завершается и повторяется до успеха |
| задача по расписанию | CronJob | создаёт Job по cron |
| сложная база с репликацией и бэкапами | оператор ([модуль 19](../19-crd-and-operators/basics.ru.md)) | StatefulSet сам не умеет failover |

Сравнение: на одном сервере аналоги — systemd-сервис, таймер systemd и cron ([Linux](../../../linux/overview.ru.md)). Kubernetes добавляет размещение на нужные узлы, повторы при сбоях и привязку тома к идентичности.

## Попробуйте сами

1. Масштабируйте StatefulSet `db` до 3 реплик. Как назовётся новый Pod и какой PVC появится?
2. Поставьте `backoffLimit: 0`. Сколько Pod'ов создаст Job `report`?
3. Удалите StatefulSet и создайте его заново из того же манифеста. Что окажется в `/data/id` у `db-1`?

<details>
<summary>Ответы</summary>

1. Pod `db-2` и PVC `data-db-2`: имя образуется из имени StatefulSet и порядкового номера.
2. Один: без повторов первая же неудача исчерпывает лимит, и Job получает `Failed`.
3. Строки накопятся: PVC после удаления StatefulSet остались, и новый `db-1` подключается к тому же `data-db-1`, поэтому в файле будет ещё одна строка `db-1`.

</details>

## Ошибки новичка

- ❌ Запускать базу данных Deployment-ом → ✅ StatefulSet: стабильные имена и отдельный PVC на реплику.
- ❌ Считать, что DaemonSet запустится на всех нодах → ✅ для нод с taint нужен toleration (в опыте 2 пода вместо 3).
- ❌ Ставить `restartPolicy: Always` в Job → ✅ только `Never` или `OnFailure`.
- ❌ Ждать от CronJob точного момента и ровно одного запуска → ✅ делать задачи идемпотентными.
- ❌ Удалять StatefulSet и ждать, что данные удалятся → ✅ PVC остаются (по умолчанию).

## Итоги

- StatefulSet даёт устойчивые имена и собственный PVC каждой реплике; данные переживают пересоздание Pod'а и даже удаление StatefulSet.
- DaemonSet запускает по одному Pod'у на узел, Job — задачу до успешного завершения, CronJob — Job по расписанию.
- Job ограничивает повторы (`backoffLimit`) и после исчерпания получает `Failed` с причиной `BackoffLimitExceeded`.
- Завершённые Job и Pod'ы неудачных попыток чистят вручную или через `ttlSecondsAfterFinished`.
- Для сложных баз StatefulSet недостаточно: failover и бэкапы берут на себя операторы.

**Дальше:** приложения запускаются, но их ещё нужно устанавливать и версионировать десятками манифестов. [Модуль 13](../13-helm/basics.ru.md) показывает Helm.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — идентичность, `partition`, политика PVC, повторы Job, параллелизм CronJob
- Предыдущий модуль: [11 · Probes и ресурсы](../11-probes-and-resources/overview.ru.md)
- Хранилище для StatefulSet: [08 · Хранилище](../08-storage/overview.ru.md)
- Остановка подов: [04 · Pod](../04-pods/advanced.ru.md#остановка-пода)

## Источники

- [StatefulSets](https://kubernetes.io/docs/concepts/workloads/controllers/statefulset/)
- [DaemonSet](https://kubernetes.io/docs/concepts/workloads/controllers/daemonset/)
- [Jobs](https://kubernetes.io/docs/concepts/workloads/controllers/job/)
- [CronJob](https://kubernetes.io/docs/concepts/workloads/controllers/cron-jobs/)
- [Indexed Job for Parallel Processing](https://kubernetes.io/docs/tasks/job/indexed-parallel-processing-static/)
