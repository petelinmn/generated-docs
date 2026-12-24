---
title: "Планирование подов: базовая теория"
lang: ru
track: kubernetes
kind: module
doc: basics
slug: 18-scheduling
part: 3
tags: [scheduler, nodeselector, nodeaffinity, taints, tolerations, pending]
versions: "Kubernetes 1.37.0 (kind v0.34, 3 ноды), kubectl 1.36.1"
status: draft
updated: 2026-11-23
---

# Планирование подов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [04 · Pod](../04-pods/overview.ru.md), [05 · Deployment](../05-deployments/overview.ru.md) · **Время:** ~2 ч

**Практикум:** все команды по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md). Здесь команды только упоминаются.

Все примеры выполнены в kind (Kubernetes 1.37.0) на трёх нодах: `learn-control-plane`, `learn-worker`, `learn-worker2`; namespace `learn-18`. Ноды получили метки командами `kubectl label node learn-worker disk=ssd zone=a` и `kubectl label node learn-worker2 zone=b`.

## О чём этот модуль

В модулях 04–17 Pod'ы попадали на узлы без участия читателя: [модуль 02](../02-architecture/basics.ru.md) назвал планировщик (kube-scheduler) компонентом, который выбирает узел, а [модуль 11](../11-probes-and-resources/basics.ru.md) показал, что он учитывает `requests`. Здесь выбор узла берётся под контроль: базе нужен быстрый диск, агенту нужен каждый узел, реплики одного сервиса не должны оказаться на одной машине.

К концу модуля читатель умеет:

- задать требования к узлу через `nodeSelector` и `nodeAffinity` (жёсткие и мягкие);
- пометить узел taint'ом и разрешить Pod'у его терпеть (toleration);
- прочитать причину `Pending` из события `FailedScheduling`;
- выбрать между жёстким требованием и предпочтением.

## Зачем это нужно

По умолчанию под может оказаться на любой ноде, где хватает ресурсов. Реальные задачи сложнее: базе данных нужен быстрый диск, агенту GPU, а реплики одного сервиса лучше не складывать на одну ноду. Правила планирования выражают эти требования в манифесте.

## Как планировщик выбирает ноду

`kube-scheduler` следит за подами без `spec.nodeName` и для каждого:

1. **Фильтрует** ноды: хватает ли свободных `requests` (CPU, память), совпадают ли метки, не мешает ли taint и так далее.
2. **Оценивает** оставшиеся и выбирает лучшую.
3. Записывает выбор в `spec.nodeName` (привязка, binding). Дальше под запускает kubelet этой ноды.

Если после фильтрации не осталось ни одной ноды, под остаётся в `Pending`, а планировщик пишет событие `FailedScheduling` с разбором причин по нодам. Это главный инструмент диагностики:

```text
$ kubectl -n learn-18 describe pod sel-bad
  Warning  FailedScheduling  15s   default-scheduler  0/3 nodes are available: 1 node(s) had untolerated taint(s), 2 node(s) didn't match Pod's node affinity/selector. preemption: 0/3 nodes are available: 3 Preemption is not helpful for scheduling.
```

Читать так: из трёх нод одна отброшена из-за taint (control-plane), две — потому что метки не подошли.

## nodeSelector

Самое простое правило: под идёт только на ноды, у которых есть **все** перечисленные метки.

```yaml
apiVersion: v1
kind: Pod
metadata: {name: sel-ok}
spec:
  nodeSelector: {disk: ssd}
  containers: [{name: c, image: nginx:1.29}]
```

```text
$ kubectl -n learn-18 get pod sel-ok -o wide
NAME     READY   STATUS    NODE
sel-ok   1/1     Running   learn-worker
```

Метки нод смотрим так: `kubectl get nodes --show-labels`, задаём — `kubectl label node <имя> ключ=значение`. Если подходящих нод нет (`nodeSelector: {disk: nvme}`), под остаётся `Pending` (см. пример в [обзоре](overview.ru.md#минимальный-пример)).

## nodeAffinity

`nodeAffinity` делает то же, что `nodeSelector`, но выразительнее: есть операторы (`In`, `NotIn`, `Exists`, `DoesNotExist`, `Gt`, `Lt`) и два режима.

> ⚠️ Проверить: операторы `NotIn`, `Exists`, `DoesNotExist`, `Gt`, `Lt` взяты из документации; в опытах использован только `In`.

```yaml
affinity:
  nodeAffinity:
    requiredDuringSchedulingIgnoredDuringExecution:   # жёсткое правило
      nodeSelectorTerms:
      - matchExpressions: [{key: zone, operator: In, values: [b]}]
    preferredDuringSchedulingIgnoredDuringExecution:  # пожелание
    - weight: 50
      preference:
        matchExpressions: [{key: disk, operator: In, values: [nvme]}]
```

- **`required…`** — как `nodeSelector`: нет подходящей ноды — `Pending`. В опыте под с `zone In [b]` оказался на `learn-worker2`.
- **`preferred…`** — планировщик добавляет вес к оценке подходящих нод, но не запрещает остальные. В опыте под с пожеланием `disk=nvme` (такой ноды нет) спокойно запустился на `learn-worker`.
- Длинное название читается так: «требование действует при планировании, **игнорируется при работе**». Если метки ноды изменятся после запуска, уже работающий под не переедет.

## Taints и tolerations

**Taint** вешается на ноду и отталкивает поды, у которых нет соответствующей **toleration**.

```text
$ kubectl taint node learn-worker2 dedicated=gpu:NoSchedule
node/learn-worker2 tainted
```

Формат: `ключ=значение:эффект`. Эффект `NoSchedule` запрещает **новым** подам без toleration занимать ноду. Под с toleration:

```yaml
spec:
  tolerations:
  - {key: dedicated, operator: Equal, value: gpu, effect: NoSchedule}
```

Опыт: два пода просили ноду `zone=b` (`learn-worker2`):

```text
$ kubectl -n learn-18 get pods -o wide
NAME       READY   STATUS    NODE
no-tol     0/1     Pending   <none>
with-tol   1/1     Running   learn-worker2
$ kubectl -n learn-18 describe pod no-tol
  Warning  FailedScheduling  … 0/3 nodes are available: 1 node(s) didn't match Pod's node affinity/selector, 2 node(s) had untolerated taint(s). …
```

Важно: **toleration только разрешает, а не притягивает.** Под с toleration может попасть на любую подходящую ноду, в том числе без taint. Чтобы закрепить под за выделенной нодой, комбинируют taint (отталкивает чужих) и `nodeSelector` или affinity (притягивает своих).

Снять taint — тот же ключ со знаком минус: `kubectl taint node learn-worker2 dedicated=gpu:NoSchedule-`.

### Taint на control-plane

На ноде control-plane в kind уже висит taint:

```text
$ kubectl get node learn-control-plane -o jsonpath='{.spec.taints}'
[{"effect":"NoSchedule","key":"node-role.kubernetes.io/control-plane"}]
```

Поэтому обычные поды туда не попадают, а системные (kube-proxy, kindnet) и [DaemonSet](../12-workloads/overview.ru.md) с нужной toleration — попадают.

## Сценарий: требование к диску и предпочтение

База заказов хочет узел с быстрым диском (метка `disk=ssd`). Манифест `sched.yaml` описывает двух кандидатов: `db-required` с жёстким `nodeSelector` и `db-preferred` с мягким предпочтением `nodeAffinity` (вес 100). Эксперимент выполнялся в кластере из одного узла `learn-control-plane`, у которого метки `disk` нет:

```yaml
apiVersion: v1
kind: Pod
metadata: {name: db-required}
spec:
  nodeSelector: {disk: ssd}
  containers:
    - {name: app, image: busybox:1.37, imagePullPolicy: IfNotPresent, command: ["sleep", "3600"]}
---
apiVersion: v1
kind: Pod
metadata: {name: db-preferred}
spec:
  affinity:
    nodeAffinity:
      preferredDuringSchedulingIgnoredDuringExecution:
        - weight: 100
          preference:
            matchExpressions: [{key: disk, operator: In, values: [ssd]}]
  containers:
    - {name: app, image: busybox:1.37, imagePullPolicy: IfNotPresent, command: ["sleep", "3600"]}
```

```text
$ kubectl -n learn-18 apply -f sched.yaml
pod/db-required created
pod/db-preferred created
$ kubectl -n learn-18 get pods -o wide        # columns NAME, READY, STATUS, NODE
NAME           READY   STATUS    NODE
db-preferred   1/1     Running   learn-control-plane
db-required    0/1     Pending   <none>
$ kubectl -n learn-18 describe pod db-required | grep FailedScheduling
  Warning  FailedScheduling  8s  default-scheduler  0/1 nodes are available: 1 node(s) didn't match Pod's node affinity/selector. ...
$ kubectl label node learn-control-plane disk=ssd
node/learn-control-plane labeled
$ kubectl -n learn-18 get pods -o wide        # after 8 s
NAME           READY   STATUS    NODE
db-preferred   1/1     Running   learn-control-plane
db-required    1/1     Running   learn-control-plane
$ kubectl label node learn-control-plane disk-
node/learn-control-plane unlabeled
```

### Разбор

- `db-required` остался `Pending` с `NODE <none>`: жёсткое требование не выполнено ни одним узлом, и планировщик не нарушает его. Событие `FailedScheduling` с источником `default-scheduler` называет причину по-человечески: `1 node(s) didn't match Pod's node affinity/selector`. Формула сообщения — «0/N nodes are available» и по каждому узлу причина отказа.
- `db-preferred` запущен на том же единственном узле: предпочтение лишь повышает оценку подходящих узлов, а при их отсутствии Pod размещается там, где есть место. Мягкое правило не может оставить Pod без места.
- Добавление метки `disk=ssd` сразу «разбудило» ожидающий Pod: планировщик периодически пересматривает Pod'ы в `Pending` и реагирует на изменения узлов, поэтому ничего пересоздавать не нужно.
- Метка снята командой `disk-` (знак минус после имени удаляет метку). Уже запущенные Pod'ы при этом остались на узле: у правил с `IgnoredDuringExecution` в названии проверка выполняется только при размещении.
- Так выбирают между требованием и предпочтением: если приложение без этого условия неработоспособно (GPU), нужно жёсткое правило и готовность терпеть `Pending`; если условие лишь желательно (быстрый диск ускоряет, но не обязателен), нужно предпочтение.

## Когда что использовать

| Задача | Решение | Почему |
|---|---|---|
| Pod только на узлах с меткой | `nodeSelector` | проще всего, жёсткое равенство |
| условия сложнее равенства (`In`, `NotIn`, `Exists`) | `nodeAffinity` required | выражения над метками |
| желательно, но не обязательно | `nodeAffinity` preferred | не оставляет Pod в `Pending` |
| узлы только для отдельных нагрузок (GPU, система) | taint на узле и toleration у Pod'ов | узел отталкивает чужих |
| реплики не на одном узле | `podAntiAffinity` или `topologySpreadConstraints` | устойчивость к потере узла |
| Pod на каждом узле | DaemonSet ([модуль 12](../12-workloads/basics.ru.md)) | планировщик не нужен |
| нужны точные узлы по имени | `nodeName` | обходит планировщик, применять с осторожностью |

Сравнение: taint и nodeSelector действуют в противоположных направлениях. `nodeSelector` — инициатива Pod'а («хочу сюда»), taint — инициатива узла («не пускаю чужих»). Для выделенных узлов нужны оба: taint закрывает узел от посторонних, а селектор или affinity направляет туда нужные Pod'ы. В облачных кластерах те же роли играют пулы узлов с метками и taint'ами.

## Попробуйте сами

1. Измените `db-preferred` на жёсткое правило `requiredDuringSchedulingIgnoredDuringExecution` в узле без метки. Каким будет статус?
2. Что произойдёт с работающим `db-required`, если снять метку `disk` с узла?
3. Как понять, почему Pod в `Pending`, не заходя на узлы?

<details>
<summary>Ответы</summary>

1. `Pending` с событием `FailedScheduling`: жёсткое правило не выполняется ни на одном узле, как у `db-required`.
2. Ничего: Pod продолжает работать, потому что проверка в названии стоит `IgnoredDuringExecution`; в этом эксперименте метку сняли после запуска обоих Pod'ов, и оба остались `Running`.
3. `kubectl describe pod <имя>`: раздел `Events` содержит `FailedScheduling` и причину по каждому узлу.

</details>

## Ошибки новичка

- ❌ Ждать, что toleration «притянет» под на ноду с taint → ✅ добавить `nodeSelector` или affinity.
- ❌ Не читать `FailedScheduling` и гадать → ✅ `kubectl describe pod`: в событии перечислены причины по нодам.
- ❌ Опечатка в значении метки (`ssd ` или `SSD`) → ✅ метки чувствительны к регистру; сверять с `kubectl get nodes --show-labels`.
- ❌ Жёсткие правила на все поды → ✅ `preferred…` там, где достаточно пожелания.
- ❌ Считать, что после смены меток нод поды переедут → ✅ `IgnoredDuringExecution`: уже работающие поды остаются на месте.

## Итоги

- Планировщик выбирает узел для Pod'а без `nodeName`, учитывая `requests`, метки, taint'ы и правила размещения.
- `nodeSelector` и `required`-affinity — жёсткие условия: при невыполнении Pod остаётся `Pending`; `preferred` — мягкие, лишь влияют на оценку.
- Taint отталкивает Pod'ы от узла, toleration позволяет им остаться; выделенные узлы требуют taint и селектор вместе.
- Причина `Pending` указана в событии `FailedScheduling` и в `describe pod`.
- Правила `IgnoredDuringExecution` проверяются только при размещении, уже запущенные Pod'ы не выселяются.

**Дальше:** до сих пор встроенных объектов хватало, но платформы расширяют API собственными типами. [Модуль 19](../19-crd-and-operators/basics.ru.md) показывает CRD и операторы.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — antiAffinity, topology spread, приоритеты, drain
- Pod и его жизненный цикл: [04 · Pod](../04-pods/overview.ru.md)
- Requests как входные данные планировщика: [11 · Probes и ресурсы](../11-probes-and-resources/overview.ru.md)
- DaemonSet и tolerations: [12 · Другие workloads](../12-workloads/overview.ru.md)

## Источники

- [Assigning Pods to Nodes](https://kubernetes.io/docs/concepts/scheduling-eviction/assign-pod-node/)
- [Taints and Tolerations](https://kubernetes.io/docs/concepts/scheduling-eviction/taint-and-toleration/)
- [Kubernetes Scheduler](https://kubernetes.io/docs/concepts/scheduling-eviction/kube-scheduler/)
