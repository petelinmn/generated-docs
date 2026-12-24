---
title: "Диагностика: базовая теория"
lang: ru
track: kubernetes
kind: module
doc: basics
slug: 21-troubleshooting
part: 3
tags: [troubleshooting, describe, events, imagepullbackoff, crashloopbackoff, oomkilled, pending, createcontainerconfigerror]
versions: "Kubernetes 1.37.0 (kind v0.34, 3 ноды), kubectl 1.36.1"
status: draft
updated: 2026-11-23
---

# Диагностика: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [04 · Pod](../04-pods/overview.ru.md), [16 · Наблюдаемость](../16-observability/basics.ru.md) · **Время:** ~2 ч

**Практикум:** все команды по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md). Здесь команды только упоминаются.

Все примеры выполнены в kind (Kubernetes 1.37.0), namespace `learn-21`: для каждой типовой поломки создан под с нарочно неверной настройкой.

## О чём этот модуль

Предыдущие модули научили создавать объекты, а на практике большую часть времени уходит на вопрос «почему не работает». Модуль собирает приёмы диагностики из [модуля 16](../16-observability/basics.ru.md) (статус, события, логи) в единый порядок действий и разбирает типичные сбои Pod'ов.

К концу модуля читатель умеет:

- идти от статуса Pod'а к причине по фиксированному порядку проверок;
- читать состояние контейнера (`state`, `lastState`, `reason`, `exitCode`);
- различать сбои запуска, сбои работы и сбои сети;
- находить сразу несколько наложенных ошибок, последовательно устраняя каждую.

## Зачем это нужно

Большая часть времени с Kubernetes уходит не на написание манифестов, а на вопрос «почему не работает». Ответ почти всегда уже есть в кластере: нужно уметь его найти и прочитать.

## Метод: от статуса к причине

1. **Статус:** `kubectl get pods` — колонка `STATUS` называет этап.
2. **Описание и события:** `kubectl describe pod <под>` — раздел `Events` внизу объясняет причину.
3. **Логи:** `kubectl logs <под>` (и `--previous` для перезапущенного контейнера, см. [модуль 16](../16-observability/basics.ru.md#логи-упавшего-контейнера---previous)).
4. **Вход внутрь:** `kubectl exec` или `kubectl debug` ([продвинутая теория](advanced.ru.md#kubectl-debug-заглянуть-внутрь)).
5. **Связанные объекты:** Service, PVC, нода, namespace (квота).

Состояние контейнера лежит в самом поде: `status.containerStatuses[].state` (сейчас) и `lastState` (предыдущий запуск) с полями `reason`, `message` и `exitCode`.

## Типовые поломки

Все шесть подов созданы одновременно:

```text
$ kubectl -n learn-21 get pods
NAME     READY   STATUS                       RESTARTS      AGE
badcmd   0/1     RunContainerError            2 (20s ago)   45s
badimg   0/1     ImagePullBackOff             0             45s
nocfg    0/1     CreateContainerConfigError   0             45s
noreg    0/1     ErrImagePull                 0             45s
oom      0/1     Error                        2 (29s ago)   45s
pvcpod   0/1     Pending                      0             45s
```

### ImagePullBackOff и ErrImagePull

Образ не скачивается: нет такого тега или недоступен реестр. `ErrImagePull` — сама ошибка, `ImagePullBackOff` — пауза перед очередной попыткой.

```text
$ kubectl -n learn-21 get pod badimg -o jsonpath='{.status.containerStatuses[0].state}'
{"waiting":{"message":"Back-off pulling image \"nginx:no-such-tag\": ErrImagePull: rpc error: code = NotFound desc = failed to pull and unpack image \"docker.io/library/nginx:no-such-tag\": … docker.io/library/nginx:no-such-tag: not found","reason":"ImagePullBackOff"}}
```

Под `noreg` с образом `registry.invalid/app:1` получил тот же статус из-за недоступного реестра. Проверьте имя, тег, права (`imagePullSecrets`) и сеть до реестра.

### CreateContainerConfigError

Под ссылается на ConfigMap или Secret, которого нет:

```text
$ kubectl -n learn-21 get pod nocfg -o jsonpath='{.status.containerStatuses[0].state}'
{"waiting":{"message":"configmap \"missing-cm\" not found","reason":"CreateContainerConfigError"}}
```

Образ скачан (`Successfully pulled image`), но контейнер создать не удалось. Создайте недостающий объект ([модуль 07](../07-config-and-secrets/overview.ru.md)); под запустится сам при следующей попытке.

### RunContainerError

Контейнер создан, но процесс не стартует (команда `/no/such/binary`):

```text
Error: failed to create containerd task: failed to create shim task: OCI runtime create failed: runc create failed: unable to start container process: error during container init: exec: "/no/such/binary": stat /no/such/binary: no such file or directory
```

Затем под уходит в `BackOff`. Проверьте `command` и `args`, путь в образе и права на исполнение.

### OOMKilled

Контейнер превысил лимит памяти (`limits.memory: 50Mi`) и был убит ядром:

```text
$ kubectl -n learn-21 get pod oom -o jsonpath='{.status.containerStatuses[0].lastState.terminated}'
{"exitCode":137,"finishedAt":"2026-11-23T13:55:12Z","reason":"OOMKilled","startedAt":"2026-11-23T13:55:12Z"}
$ kubectl -n learn-21 get pod oom
NAME   READY   STATUS      RESTARTS      AGE
oom    0/1     OOMKilled   2 (24s ago)   25s
```

Код `137` равен 128 + 9, то есть сигнал `SIGKILL`. Увеличьте лимит или найдите утечку ([модуль 11](../11-probes-and-resources/basics.ru.md)).

В одном из опытов под, который пытался занять память командой `x=$(head -c 200000000 /dev/zero | tr …)`, завершился с кодом `255` и причиной `Error`, а не `OOMKilled`. Поэтому не делайте вывод о нехватке памяти по одному коду выхода, а смотрите `lastState.reason`.

### CrashLoopBackOff

Контейнер запускается и сразу завершается с ошибкой (`exit 1`); kubelet перезапускает его с растущей паузой, а статус показывает `Error` между попытками (в опыте модуля 16) и `CrashLoopBackOff` во время паузы (по документации). Причину ищите в логах (`logs`, `logs --previous`) и коде выхода (`lastState.terminated.exitCode`). Пример и тонкости `--previous` — в [модуле 16](../16-observability/basics.ru.md#логи-упавшего-контейнера---previous).

### Pending

Под принят, но не размещён. Причина — в событии пода:

```text
$ kubectl -n learn-21 describe pod pvcpod | tail -3
  Warning  FailedScheduling  46s   default-scheduler  0/3 nodes are available: pod has unbound immediate PersistentVolumeClaims. not found
$ kubectl -n learn-21 describe pvc nopv | tail -3
  Warning  ProvisioningFailed  14s (x4 over 51s)  persistentvolume-controller  storageclass.storage.k8s.io "no-such-class" not found
```

Под ждёт PVC, а у PVC указан несуществующий StorageClass. Вывод: смотреть нужно связанный объект (PVC), а не только сам под. Другие причины `Pending` (ресурсы, taints, селекторы) разобраны в [модуле 18](../18-scheduling/basics.ru.md#как-планировщик-выбирает-ноду), а PVC — в [модуле 08](../08-storage/overview.ru.md).

## Таблица «статус → первая проверка»

| Статус | Первая проверка |
|---|---|
| `Pending` | события пода, PVC, ресурсы нод, taints |
| `ImagePullBackOff`, `ErrImagePull` | имя и тег образа, реестр, `imagePullSecrets` |
| `CreateContainerConfigError` | ConfigMap и Secret, на которые есть ссылки |
| `RunContainerError` | `command`, `args`, путь в образе |
| `CrashLoopBackOff`, `Error` | `logs`, `logs --previous`, код выхода |
| `OOMKilled` (`137`) | `limits.memory`, утечки памяти |
| `0/1 Running` | readiness-проба, `describe` ([продвинутая теория](advanced.ru.md#service-без-endpoints)) |

## Сценарий: все Pod'ы Running, а сервис недоступен

Самый коварный класс сбоев — когда статусы зелёные. Манифест `shop.yaml` создаёт Deployment `shop` (nginx, порт 80), клиентский Pod `client` и Service с двумя ошибками сразу: селектор `app: shopp` (опечатка) и `targetPort: 8080`, хотя nginx слушает 80:

```yaml
apiVersion: apps/v1
kind: Deployment
metadata: {name: shop}
spec:
  replicas: 2
  selector: {matchLabels: {app: shop}}
  template:
    metadata: {labels: {app: shop}}
    spec:
      containers:
        - name: web
          image: nginx:1.29
          imagePullPolicy: IfNotPresent
          ports: [{containerPort: 80}]
---
apiVersion: v1
kind: Service
metadata: {name: shop}
spec:
  selector: {app: shopp}
  ports: [{port: 80, targetPort: 8080}]
---
apiVersion: v1
kind: Pod
metadata: {name: client}
spec:
  containers:
    - {name: c, image: busybox:1.37, imagePullPolicy: IfNotPresent, command: ["sleep", "3600"]}
```

```text
$ kubectl -n learn-21 get pods
client                  1/1   Running
shop-849777f49c-tvq8f   1/1   Running
shop-849777f49c-wsv8b   1/1   Running
$ kubectl -n learn-21 exec client -- wget -q -T 3 -O- http://shop
wget: can't connect to remote host (10.96.101.122): Connection refused
$ kubectl -n learn-21 get endpoints shop
NAME   ENDPOINTS   AGE
shop   <none>      14s
$ kubectl -n learn-21 get svc shop -o jsonpath='{.spec.selector}'
{"app":"shopp"}
$ kubectl -n learn-21 patch svc shop --type merge -p '{"spec":{"selector":{"app":"shop"}}}'
service/shop patched
$ kubectl -n learn-21 get endpoints shop
NAME   ENDPOINTS                           AGE
shop   10.244.0.82:8080,10.244.0.83:8080   17s
$ kubectl -n learn-21 exec client -- wget -q -T 3 -O- http://shop
wget: can't connect to remote host (10.96.101.122): Connection refused
$ kubectl -n learn-21 patch svc shop --type json -p '[{"op":"replace","path":"/spec/ports/0/targetPort","value":80}]'
service/shop patched
$ kubectl -n learn-21 get endpoints shop
NAME   ENDPOINTS                       AGE
shop   10.244.0.82:80,10.244.0.83:80   20s
$ kubectl -n learn-21 exec client -- wget -q -T 3 -O- http://shop
<!DOCTYPE html>
<html>
<head>
<title>Welcome to nginx!</title>
```

(команда `get endpoints` в этой версии печатает предупреждение об устаревании `v1 Endpoints` в пользу EndpointSlice; предупреждения из вывода убраны.)

### Разбор

- Статусы Pod'ов не помогли: они `Running` и `1/1`, потому что Pod'ы здоровы. Проблема лежит между клиентом и Pod'ами, поэтому первую проверку делают на самом пути: запрос изнутри кластера (`exec client -- wget`) воспроизводит то, что видит настоящий клиент.
- `Connection refused` сам по себе не называет причину. Следующий вопрос — есть ли у Service адреса: `ENDPOINTS <none>` означает, что селектор не выбрал ни одного готового Pod'а. Сравнение `{{"app":"shopp"}}` с меткой `app: shop` у Pod'ов показывает опечатку.
- После исправления селектора адреса появились, но с портом `8080`: Service перенаправляет на порт, который Pod не слушает, поэтому `Connection refused` остался. Теперь причина в `targetPort`, и это видно по самому списку адресов (`10.244.0.82:8080`). Исправив его на 80, получаем страницу nginx.
- Две независимые ошибки скрывали друг друга: исправление первой не дало результата, и кажется, что оно не помогло. Поэтому после каждой правки проверяют результат заново, а не считают, что причина одна.
- Короткий порядок для сети: клиент → Service (`get svc`, селектор и порты) → адреса (`get endpoints`) → Pod'ы (метки, готовность, порт, который слушает контейнер).

## Когда что использовать

| Симптом | Куда смотреть | Инструмент |
|---|---|---|
| Pod не запускается (`Pending`, `ImagePullBackOff`) | события Pod'а | `describe pod` |
| Pod перезапускается | код выхода и логи | `describe`, `logs` |
| Pod `Running`, но не готов (`0/1`) | readiness-проверка | `describe`, события |
| Pod работает, адрес недоступен | Service, адреса, порты | `get endpoints`, `exec ... wget` |
| внутри Pod'а нет нужных утилит | временный контейнер | `kubectl debug` ([продвинутая теория](advanced.ru.md#kubectl-debug-заглянуть-внутрь)) |
| проблема в узле или во всём кластере | узлы и компоненты | `get nodes`, `describe node`, [модуль 02](../02-architecture/basics.ru.md) |

Сравнение: на обычном сервере диагностику ведут снизу вверх (процесс, порт, файрвол, маршрут: `ps`, `ss`, `curl`, [Linux](../../../linux/overview.ru.md)). В Kubernetes та же логика, но поверх неё лежит слой объектов: каждый уровень (Pod, Service, адреса) проверяется отдельной командой, а у каждого объекта есть события и статусы, которых у процесса на сервере нет.

## Попробуйте сами

1. Исправьте только `targetPort`, оставив опечатку в селекторе. Что покажут `get endpoints` и `wget`?
2. Как проверить, что Service выбрал именно эти Pod'ы, не заходя в манифест?
3. Какой первый шаг, если Pod в `CrashLoopBackOff`?

<details>
<summary>Ответы</summary>

1. `ENDPOINTS <none>` и `Connection refused`: без адресов порт не имеет значения.
2. `kubectl get endpoints shop` показывает адреса выбранных Pod'ов, а `kubectl get pods -o wide` — адреса всех Pod'ов для сравнения.
3. `kubectl logs <pod>` и `describe pod`: код выхода и последнее состояние ([модуль 16](../16-observability/basics.ru.md)).

</details>

## Ошибки новичка

- ❌ Смотреть только `logs`, когда контейнер ещё не создан → ✅ `describe` и события.
- ❌ Удалять и создавать под заново, не прочитав события → ✅ сначала собрать факты.
- ❌ Путать `ErrImagePull` и `ImagePullBackOff` → ✅ первая — ошибка, вторая — пауза между попытками.
- ❌ Считать код `137` всегда OOM → ✅ проверить `lastState.reason`.
- ❌ Искать причину `Pending` в самом приложении → ✅ планировщик и тома.

## Итоги

- Диагностика идёт по порядку: статус, описание и события, логи, вход внутрь, связанные объекты.
- Статус Pod'а подсказывает первую проверку: `Pending` — планировщик и ресурсы, `ImagePullBackOff` — образ, `CrashLoopBackOff` — логи, `OOMKilled` — лимит памяти.
- Зелёные статусы Pod'ов не гарантируют работу сети: проверяют Service, список адресов и порты изнутри кластера.
- Несколько ошибок могут скрывать друг друга: после каждой правки результат проверяют заново.
- Состояние контейнера (`reason`, `exitCode`, `lastState`) хранится в самом Pod'е и доступно через `describe` и `-o yaml`.

**Дальше:** базовый курс Kubernetes пройден. Продвинутая теория каждого модуля ([advanced](advanced.ru.md)) разбирает внутренние механизмы, а общая картина наблюдаемости, безопасности и доставки продолжается в соседних треках.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — Service, DNS, `kubectl debug`, квота, `Terminating`, нода
- Логи и события: [16 · Наблюдаемость](../16-observability/overview.ru.md)
- Ресурсы и пробы: [11 · Probes и ресурсы](../11-probes-and-resources/overview.ru.md)
- Хранилище: [08 · Хранилище](../08-storage/overview.ru.md)

## Источники

- [Debug Pods](https://kubernetes.io/docs/tasks/debug/debug-application/debug-pods/)
- [Troubleshoot Applications](https://kubernetes.io/docs/tasks/debug/debug-application/)
- [Determine the Reason for Pod Failure](https://kubernetes.io/docs/tasks/debug/debug-application/determine-reason-pod-failure/)
- [Images (pull policy and ImagePullBackOff)](https://kubernetes.io/docs/concepts/containers/images/)
