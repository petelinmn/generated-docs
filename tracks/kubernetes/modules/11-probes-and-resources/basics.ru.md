---
title: "Probes и ресурсы: базовая теория"
lang: ru
track: kubernetes
kind: module
doc: basics
slug: 11-probes-and-resources
part: 2
tags: [probes, liveness-probe, readiness-probe, resources, requests, limits, qos]
versions: "Kubernetes 1.37.0 (kind v0.34, cgroup v2), kubectl 1.36.1"
status: draft
updated: 2026-11-23
---

# Probes и ресурсы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [04 · Pod](../04-pods/overview.ru.md) · **Время:** ~3 ч

**Практикум:** все команды по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md). Здесь команды только упоминаются.

Все примеры выполнены в kind (Kubernetes 1.37.0), namespace `learn-11`.

## О чём этот модуль

Pod из [модуля 04](../04-pods/basics.ru.md) считается здоровым, пока жив процесс, и занимает столько ресурсов узла, сколько захочет. Этого мало: приложение может зависнуть, не успеть прогреться или съесть всю память узла. Модуль вводит проверки здоровья (probes) и ресурсные запросы и лимиты.

К концу модуля читатель умеет:

- выбирать между liveness, readiness и startup-проверкой и объяснять реакцию kubelet на каждую;
- настраивать `requests` и `limits` и предсказывать класс QoS;
- распознавать по статусу `Pending`, перезапуски и `OOMKilled` и находить причину;
- не допускать типичной ошибки: liveness-проверки, которая убивает медленно стартующее приложение.

## Зачем это нужно

Контейнер может быть «запущен», но не работать: приложение зависло, ещё не прогрелось или потеряло связь с базой. Без подсказок Kubernetes видит лишь, что процесс жив. Пробы позволяют kubelet проверять само приложение. Второй вопрос — ресурсы: без заявки планировщик не знает, сколько места нужно поду, а без потолка один под может съесть всю ноду.

## Пробы

### Три вида

| Проба | Вопрос | Реакция при провале |
|---|---|---|
| `livenessProbe` | приложение живо? | kubelet **перезапускает** контейнер |
| `readinessProbe` | приложение готово принимать трафик? | под убирается из endpoints Service, **без перезапуска** |
| `startupProbe` | приложение закончило запуск? | пока не пройдена, liveness и readiness не выполняются; при провале — перезапуск |

### Механизмы

| Механизм | Как проверяет | Успех |
|---|---|---|
| `httpGet` | HTTP GET на адрес пода | код 200–399 |
| `tcpSocket` | попытка открыть TCP-соединение | порт принимает соединение |
| `exec` | команда в контейнере | код выхода 0 |
| `grpc` | gRPC health-запрос | статус `SERVING` |

> ⚠️ Проверить: диапазон кодов 200–399 для `httpGet` и статус `SERVING` для `grpc` даны по документации; запуском проверены провал `httpGet` (код 404), `tcpSocket`, `exec` и провал `grpc` на закрытом порту (подробнее — в [продвинутой теории](advanced.ru.md#как-проектировать-пробы)).

### Параметры и значения по умолчанию

Значения, которые Kubernetes подставил сам (из `kubectl describe pod`):

```text
Liveness:   tcp-socket :80 delay=0s timeout=1s period=10s #success=1 #failure=3
Readiness:  http-get http://:80/ delay=0s timeout=1s period=10s #success=1 #failure=3
```

| Поле | Смысл | По умолчанию |
|---|---|---|
| `initialDelaySeconds` | задержка перед первой проверкой | 0 |
| `periodSeconds` | интервал между проверками | 10 |
| `timeoutSeconds` | сколько ждать ответ | 1 |
| `successThreshold` | подряд успешных для «успех» | 1 |
| `failureThreshold` | подряд неудачных для «провал» | 3 |

## Liveness: перезапуск зависшего

Под, у которого liveness-проба ходит на несуществующий путь `/healthz` (nginx отвечает `404`):

```yaml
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
```

```text
$ kubectl -n learn-11 get pod live-http
NAME        READY   STATUS    RESTARTS     AGE
live-http   1/1     Running   2 (1s ago)   25s
$ kubectl -n learn-11 describe pod live-http
    Last State:     Terminated
      Reason:       Completed
      Exit Code:    0
    Restart Count:  2
    Liveness:       http-get http://:80/healthz delay=0s timeout=1s period=3s #success=1 #failure=2
  Warning  Unhealthy  1s (x4 over 10s)  kubelet  Liveness probe failed: HTTP probe failed with statuscode: 404
  Normal   Killing    1s (x2 over 7s)   kubelet  Container c failed liveness probe, will be restarted
```

После двух подряд неудач (`#failure=2`) kubelet убил контейнер (`Killing … will be restarted`), счётчик `RESTARTS` вырос. Контейнер завершился с кодом `0` и причиной `Completed`: nginx штатно обработал `SIGTERM` ([модуль 04](../04-pods/advanced.ru.md#остановка-пода)). Это не авария приложения, а решение kubelet.

## Readiness: готов ли принимать трафик

Проба `exec` читает файл `/tmp/ready`; пока файл есть, под готов:

```yaml
spec:
  containers:
    - name: c
      image: nginx:1.29
      command: ["sh", "-c", "touch /tmp/ready; exec nginx -g 'daemon off;'"]
      readinessProbe:
        exec: {command: ["cat", "/tmp/ready"]}
        periodSeconds: 2
```

```text
$ kubectl -n learn-11 get pod ready-flip
ready-flip: 1/1
$ kubectl -n learn-11 exec ready-flip -- rm /tmp/ready
$ kubectl -n learn-11 get pod ready-flip          # через ~6 с
after rm: 0/1 Running
$ kubectl -n learn-11 get pod ready-flip -o jsonpath='{range .status.conditions[*]}{.type}={.status} {end}'
PodReadyToStartContainers=True Initialized=True Ready=False ContainersReady=False PodScheduled=True
$ kubectl -n learn-11 exec ready-flip -- touch /tmp/ready
after touch: 1/1 Running
```

Под остаётся `Running`, но `Ready=False`: kubelet не перезапускал контейнер, а Service перестал отправлять ему трафик (адрес исчезает из EndpointSlice, [модуль 06](../06-services/advanced.ru.md#готовность-подов-и-endpoints)). Когда проба снова проходит, под возвращается в Service сам.

Readiness работает и при выкатке: [Deployment](../05-deployments/advanced.ru.md#застрявший-деплой) считает новый под готовым к замене старого только после успешной readiness.

## Ресурсы: requests и limits

```yaml
resources:
  requests: {cpu: 100m, memory: 64Mi}
  limits: {cpu: 200m, memory: 128Mi}
```

- **`requests`** — сколько ресурсов гарантированно нужно: планировщик ищет ноду, где свободно не меньше.
- **`limits`** — потолок: превысить его контейнер не может.
- **Единицы:** CPU — ядра (`1`) или милли-ядра (`100m` = 0.1 ядра); память — байты с суффиксами `Mi`, `Gi` (`64Mi`).

### Планирование идёт по requests

Под, просящий больше, чем есть на ноде, не планируется:

```text
$ kubectl -n learn-11 get pod huge
0/1 Pending
$ kubectl -n learn-11 describe pod huge
  Warning  FailedScheduling  default-scheduler  0/1 nodes are available: 1 Insufficient cpu. preemption: 0/1 nodes are available: 1 Preemption is not helpful for scheduling.
```

Это под с `requests.cpu: "100"` на ноде с 12 ядрами. Событие `Insufficient cpu` — самая частая причина `Pending` ([модуль 04](../04-pods/basics.ru.md#фазы-и-статусы)). Сколько ресурсов уже занято заявками, видно в `kubectl describe node`:

```text
Allocated resources:
  Resource           Requests     Limits
  cpu                1200m (10%)  100m (0%)
  memory             450Mi (1%)   532Mi (1%)
```

Это суммы заявок и потолков всех подов на ноде, а не фактическое потребление.

### Лимит не может быть меньше запроса

```text
The Pod "badlimits" is invalid: spec.containers[0].resources.requests: Invalid value: "500m": must be less than or equal to cpu limit of 100m
```

## QoS-классы

Класс вычисляется из заданных requests и limits:

| Класс | Условие | Пример |
|---|---|---|
| `Guaranteed` | у каждого контейнера и CPU, и память: requests = limits | `requests` = `limits` = `100m`/`64Mi` |
| `Burstable` | что-то задано, но не как у `Guaranteed` | лимит только по памяти, или только requests |
| `BestEffort` | ничего не задано | под без ресурсов |

```text
$ for p in guaranteed burstable besteffort onlyreq; do printf "%s -> " $p; kubectl -n learn-11 get pod $p -o jsonpath='{.status.qosClass}{"\n"}'; done
guaranteed -> Guaranteed       # requests = limits для CPU и памяти
burstable -> Burstable         # requests 50m/32Mi, лимит только по памяти 128Mi
besteffort -> BestEffort       # без resources
onlyreq -> Burstable           # только requests
```

QoS нужен при нехватке ресурсов на ноде: первыми вытесняют `BestEffort`, затем `Burstable`, последними `Guaranteed` (подробнее — в [экспертной теории](expert.ru.md#qos-и-oom_score_adj)).

## Фактическое потребление: kubectl top

`kubectl top` показывает реальное потребление, но ему нужен metrics-server. В нашем kind его нет:

```text
$ kubectl top pods -n learn-11
error: Metrics API not available
```

Установка metrics-server и мониторинг — в модулях 15 и 16.

## Сценарий: медленный старт и утечка памяти

Приложение инициализируется 20 секунд (в примере это `sleep 20` и создание файла `/tmp/up`). Манифест `slow.yaml` запускает его дважды: Pod `slow-plain` только с liveness-проверкой и Pod `slow-startup` с дополнительной startup-проверкой, которая даёт до 15 × 3 = 45 секунд на старт:

```yaml
apiVersion: v1
kind: Pod
metadata: {name: slow-plain}
spec:
  containers:
    - name: app
      image: busybox:1.37
      imagePullPolicy: IfNotPresent
      # the app needs 20 s to start, then serves /tmp/up
      command: ["sh", "-c", "sleep 20; touch /tmp/up; sleep 3600"]
      livenessProbe:
        exec: {command: ["cat", "/tmp/up"]}
        periodSeconds: 3
        failureThreshold: 2
---
apiVersion: v1
kind: Pod
metadata: {name: slow-startup}
spec:
  containers:
    - name: app
      image: busybox:1.37
      imagePullPolicy: IfNotPresent
      command: ["sh", "-c", "sleep 20; touch /tmp/up; sleep 3600"]
      startupProbe:
        exec: {command: ["cat", "/tmp/up"]}
        periodSeconds: 3
        failureThreshold: 15
      livenessProbe:
        exec: {command: ["cat", "/tmp/up"]}
        periodSeconds: 3
        failureThreshold: 2
```

Второй опыт — утечка памяти: `oom.yaml` запускает `tail /dev/zero`, который накапливает в памяти бесконечную строку, при лимите 32 МиБ:

```yaml
apiVersion: v1
kind: Pod
metadata: {name: leaky}
spec:
  restartPolicy: Never
  containers:
    - name: app
      image: alpine:3.22
      imagePullPolicy: IfNotPresent
      # tail buffers a line without newline in memory until the limit is hit
      command: ["tail", "/dev/zero"]
      resources:
        limits: {memory: 32Mi}
```

```text
$ kubectl -n learn-s11 apply -f slow.yaml -f oom.yaml
$ kubectl -n learn-s11 get pods              # after ~40 s
NAME           READY   STATUS      RESTARTS     AGE
slow-plain     1/1     Running     1 (4s ago)   41s
slow-startup   1/1     Running     0            41s
$ kubectl -n learn-s11 describe pod slow-plain | grep -E "Liveness probe|Killing"
  Normal   Killing    34s    kubelet  Container app failed liveness probe, will be restarted
  Warning  Unhealthy  1s (x3 over 37s)  kubelet  Liveness probe failed: cat: can't open '/tmp/up': No such file or directory
$ kubectl -n learn-s11 get pod leaky
NAME    READY   STATUS      RESTARTS   AGE
leaky   0/1     OOMKilled   0          12s
$ kubectl -n learn-s11 get pod leaky -o jsonpath='{.status.containerStatuses[0].state.terminated.reason} {.status.containerStatuses[0].state.terminated.exitCode}'
OOMKilled 137
$ kubectl -n learn-s11 get pods              # after ~80 s
NAME           READY   STATUS      RESTARTS     AGE
slow-plain     1/1     Running     2 (6s ago)   79s
slow-startup   1/1     Running     0            79s
$ kubectl -n learn-s11 exec slow-startup -- ls /tmp
up
```

### Разбор

- `slow-plain` перезапускается: liveness-проверка начинается сразу (`delay=0s`), файла `/tmp/up` ещё нет, и после двух неудач подряд (`failureThreshold: 2`, период 3 секунды) kubelet убивает контейнер (`Killing … will be restarted`). Новый контейнер снова спит 20 секунд, поэтому этот цикл не прекращается: счётчик `RESTARTS` растёт (1, затем 2), а приложение так и не успевает запуститься.
- `slow-startup` не перезапускается: пока startup-проверка не прошла, liveness не выполняется. Файл появился на 20-й секунде, startup-проверка прошла, и только после этого начала работать liveness. В `ls /tmp` виден `up`: приложение достигло готовности.
- Поэтому для приложений с долгим стартом вместо большого `initialDelaySeconds` у liveness используют startup-проверку: она даёт запас времени на старт и не ослабляет быстрое обнаружение зависания после старта.
- `leaky` завершился со статусом `OOMKilled` и кодом 137 (128 + сигнал 9): процесс превысил лимит памяти 32 МиБ, и ядро его убило. Это не решение kubelet, как у liveness, а срабатывание лимита cgroup.
- Из-за `restartPolicy: Never` перезапуска нет (`RESTARTS 0`). Для Pod'а в Deployment (`Always`) такая утечка выглядела бы как `OOMKilled` с растущим числом перезапусков и `CrashLoopBackOff`.

## Когда что использовать

| Ситуация | Что настроить | Почему |
|---|---|---|
| приложение может зависнуть, но восстановится перезапуском | liveness | kubelet перезапустит контейнер |
| приложение временно не может принимать запросы (прогрев, потеря базы) | readiness | Pod выйдет из Service без перезапуска |
| долгий старт (JVM, миграции, большой кеш) | startup + liveness | liveness не мешает запуску |
| нужно гарантированно разместить Pod | `requests` | планировщик резервирует ресурсы |
| нужно защитить узел от утечек | `limits` памяти | превышение даёт `OOMKilled` вместо падения узла |
| критичный Pod, который нельзя вытеснять | requests равны limits (Guaranteed) | высший приоритет при нехватке памяти |

Сравнение: в Docker аналогом служат `HEALTHCHECK` и флаги `--memory`, `--cpus` ([Docker](../../../docker/overview.ru.md)). Разница в реакции: Docker лишь помечает контейнер `unhealthy`, а Kubernetes сам перезапускает его (liveness) или убирает из балансировки (readiness).

## Попробуйте сами

1. Уменьшите `failureThreshold` у startup-проверки `slow-startup` до 3. Что произойдёт и почему?
2. Увеличьте лимит памяти `leaky` до 256Mi. Изменится ли исход при `tail /dev/zero`?
3. Каким будет `qosClass` у Pod'а только с `limits` памяти и CPU, без `requests`?

<details>
<summary>Ответы</summary>

1. Startup-проверка даёт 3 × 3 = 9 секунд, а старт занимает 20: после трёх неудач kubelet убьёт контейнер, как и в `slow-plain`.
2. Нет: `tail` накапливает память без предела, поэтому процесс всё равно упрётся в лимит (позже) и будет убит с `OOMKilled`.
3. `Guaranteed`: если заданы только `limits`, Kubernetes берёт `requests` равными им, и Pod получает высший класс (см. раздел «QoS-классы»).

</details>

## Ошибки новичка

- ❌ Не задавать readiness и считать под готовым сразу → ✅ без readiness контейнер `Ready` сразу после запуска, даже если приложение ещё не слушает порт.
- ❌ Делать liveness-пробу той же, что readiness, с коротким таймаутом → ✅ liveness должна быть мягче: лишний перезапуск хуже лишней задержки.
- ❌ Не задавать requests → ✅ без заявки планировщик не знает, сколько нужно, и под получает класс `BestEffort`.
- ❌ Путать requests и фактическое потребление → ✅ планировщик и `describe node` считают заявки, а не нагрузку.
- ❌ Ставить `limits` меньше `requests` → ✅ такой под отклоняется.

## Итоги

- Liveness перезапускает зависший контейнер, readiness снимает Pod с трафика без перезапуска, startup защищает медленный старт.
- Слишком строгая liveness-проверка вредна: она убивает приложение, которое просто не успело запуститься.
- `requests` нужны планировщику для размещения, `limits` ограничивают потребление; превышение лимита памяти даёт `OOMKilled` (код 137).
- Класс QoS (Guaranteed, Burstable, BestEffort) определяет, кого вытеснят первым при нехватке памяти узла.
- `Pending` с `Insufficient cpu` означает, что запрос не помещается ни на один узел.

**Дальше:** до сих пор все Pod'ы создавались через Deployment, но не всякая нагрузка — «N одинаковых реплик». [Модуль 12](../12-workloads/basics.ru.md) показывает StatefulSet, DaemonSet, Job и CronJob.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — startup-проба, cgroups, throttling
- Следующий модуль: модуль 12 · Другие workload-ы (в дорожной карте [трека](../../overview.ru.md))
- Предыдущие модули: [06 · Service и сеть](../06-services/overview.ru.md), [04 · Pod](../04-pods/overview.ru.md)
- Квоты и LimitRange: [10 · Namespace и RBAC](../10-namespaces-and-rbac/advanced.ru.md#resourcequota-лимиты-namespace)
- Фундамент: [трек Linux](../../../linux/overview.ru.md)

## Источники

- [Configure Liveness, Readiness and Startup Probes](https://kubernetes.io/docs/tasks/configure-pod-container/configure-liveness-readiness-startup-probes/)
- [Liveness, Readiness, and Startup Probes](https://kubernetes.io/docs/concepts/configuration/liveness-readiness-startup-probes/)
- [Resource Management for Pods and Containers](https://kubernetes.io/docs/concepts/configuration/manage-resources-containers/)
- [Pod Quality of Service Classes](https://kubernetes.io/docs/concepts/workloads/pods/pod-qos/)
- [Assign CPU Resources to Containers and Pods](https://kubernetes.io/docs/tasks/configure-pod-container/assign-cpu-resource/)
