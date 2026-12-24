---
title: "Deployment и ReplicaSet: базовая теория"
lang: ru
track: kubernetes
kind: module
doc: basics
slug: 05-deployments
part: 1
tags: [deployment, replicaset, scaling, rollout, rollback, pod-template-hash]
versions: "Kubernetes 1.37.0 (kind v0.34), kubectl 1.36.1"
status: draft
updated: 2026-12-24
---

# Deployment и ReplicaSet: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/examples/) · [6. Тесты](code/tests/)

**Пререквизиты:** [04 · Pod](../04-pods/overview.ru.md) · **Время:** ~2 ч

**Практикум:** все команды по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md). Здесь команды только упоминаются.

Все примеры выполнены в kind (Kubernetes 1.37.0), namespace `learn-05`: `kubectl create namespace learn-05`.

## О чём этот модуль

[Модуль 04](../04-pods/basics.ru.md) показал: одиночный Pod никто не восстановит и не масштабирует. Deployment решает эту задачу: описывает желаемое число копий приложения и шаблон Pod'а, а контроллер поддерживает это состояние и обновляет версии без остановки сервиса.

К концу модуля читатель умеет:

- описать Deployment и объяснить цепочку Deployment → ReplicaSet → Pod;
- масштабировать приложение и обновлять образ скользящим обновлением;
- настроить `maxSurge` и `maxUnavailable` и объяснить их действие на неудачном обновлении;
- откатить версию и прочитать историю ревизий.

## Зачем это нужно

Одиночный под не вернётся, если его удалят или упадёт нода. Приложение нужно запускать несколькими репликами и обновлять без простоя. Deployment решает обе задачи: вы описываете, какой образ и сколько копий нужно, а Kubernetes поддерживает это состояние и умеет менять его постепенно.

## Манифест Deployment

**Код:** [`examples/01-web.yaml`](code/examples/01-web.yaml)

```yaml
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
```

- `replicas` — сколько подов нужно.
- `selector.matchLabels` — по каким меткам Deployment находит «свои» поды.
- `template` — шаблон пода: всё, что в `spec` обычного пода (образ, порты, переменные).
- Метки `template.metadata.labels` обязаны совпадать с `selector`.

```text
$ kubectl -n learn-05 apply -f web.yaml
deployment.apps/web created
$ kubectl -n learn-05 rollout status deploy/web
deployment "web" successfully rolled out
```

## Deployment, ReplicaSet и поды

```text
$ kubectl -n learn-05 get deploy,rs,pods -L pod-template-hash
NAME                  READY  UP-TO-DATE  AVAILABLE  AGE
deployment.apps/web   3/3    3           3          88s

NAME                           DESIRED  CURRENT  READY  AGE
replicaset.apps/web-6d8567df8  3        3        3      88s

NAME                     READY  STATUS   RESTARTS  AGE
pod/web-6d8567df8-bqbpd  1/1    Running  0         88s
pod/web-6d8567df8-fjvhm  1/1    Running  0         88s
pod/web-6d8567df8-n9kgg  1/1    Running  0         88s
```

Deployment создал ReplicaSet `web-6d8567df8`, а тот — три пода. Имя ReplicaSet состоит из имени Deployment и хэша шаблона пода (`6d8567df8`); имя пода — из имени ReplicaSet и случайного суффикса. Хэш также записан в метке `pod-template-hash`.

Столбцы Deployment:

| Столбец | Смысл |
|---|---|
| `READY` | готовых подов / желаемых |
| `UP-TO-DATE` | подов с актуальным шаблоном |
| `AVAILABLE` | подов, доступных пользователям |

Значения по умолчанию, которые Kubernetes подставил сам:

```text
$ kubectl -n learn-05 get deploy web -o jsonpath='strategy={.spec.strategy}{"\n"}revHist={.spec.revisionHistoryLimit} progressDeadline={.spec.progressDeadlineSeconds}{"\n"}'
strategy={"rollingUpdate":{"maxSurge":"25%","maxUnavailable":"25%"},"type":"RollingUpdate"}
revHist=10 progressDeadline=600
```

## Масштабирование

```text
$ kubectl -n learn-05 scale deploy/web --replicas=5
deployment.apps/web scaled
$ kubectl -n learn-05 get deploy web --no-headers | awk '{print $2}'
3/5
```

Сразу после команды `READY 3/5`: недостающие поды ещё стартуют. Тот же результат даёт правка `replicas` в манифесте и `apply`. Масштабирование не пересоздаёт существующие поды и не создаёт новый ReplicaSet.

## Обновление образа

Команда `kubectl set image` меняет шаблон пода:

```text
$ kubectl -n learn-05 set image deploy/web nginx=nginx:1.29
$ kubectl -n learn-05 rollout status deploy/web
Waiting for deployment "web" rollout to finish: 1 out of 3 new replicas have been updated...
Waiting for deployment "web" rollout to finish: 2 out of 3 new replicas have been updated...
Waiting for deployment "web" rollout to finish: 1 old replicas are pending termination...
deployment "web" successfully rolled out
```

Формат `nginx=nginx:1.29` — `имя-контейнера=образ`. Изменение шаблона дало новый хэш и новый ReplicaSet; старый ReplicaSet уменьшился до нуля реплик, но остался для отката:

```text
$ kubectl -n learn-05 get rs
NAME            DESIRED   CURRENT   READY
web-6d8567df8   0         0         0
web-c5748c689   3         3         3
```

(столбец AGE опущен). В декларативном стиле вы правите образ в YAML и делаете `apply`: результат тот же.

## Откат

```text
$ kubectl -n learn-05 rollout undo deploy/web
deployment.apps/web rolled back
$ kubectl -n learn-05 rollout status deploy/web
deployment "web" successfully rolled out
$ kubectl -n learn-05 get deploy web -o jsonpath='{.spec.template.spec.containers[0].image}{"\n"}'
nginx:1.28
```

`rollout undo` возвращает шаблон предыдущей ревизии. История и откат к конкретной ревизии — в [продвинутой теории](advanced.ru.md#история-ревизий-и-откат).

> ⚠️ После отката `kubectl` может предупредить: `resource deployments/web was previously managed with 'kubectl apply'. Rolling back will not update the kubectl.kubernetes.io/last-applied-configuration annotation`. Если вы ведёте манифесты в Git, после отката приведите файл в соответствие с кластером, иначе следующий `apply` вернёт старую версию.

## Самовосстановление

ReplicaSet следит за числом подов: удалённый под появляется снова ([модуль 02](../02-architecture/basics.ru.md#самовосстановление)). Поэтому для остановки приложения уменьшают `replicas` (`--replicas=0`) или удаляют Deployment.

```bash
kubectl -n learn-05 delete deploy web       # удалит и ReplicaSet, и поды
kubectl delete namespace learn-05           # убрать всё
```

## Сценарий: неудачный релиз магазина

Сервис `shop` работает в трёх репликах. Команда выпускает новую версию, но в теге образа допущена опечатка. Нужно, чтобы покупатели ничего не заметили, а откат занял секунды. Манифест `shop.yaml` (`maxUnavailable: 0` запрещает убирать работающую реплику, пока новая не стала готовой; `readinessProbe` сообщает, когда реплика готова принимать трафик, подробнее — [модуль 11](../11-probes-and-resources/basics.ru.md)):

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: shop
spec:
  replicas: 3
  selector:
    matchLabels:
      app: shop
  strategy:
    rollingUpdate:
      maxSurge: 1
      maxUnavailable: 0
  template:
    metadata:
      labels:
        app: shop
    spec:
      containers:
        - name: nginx
          image: nginx:1.28
          imagePullPolicy: IfNotPresent
          readinessProbe:
            httpGet: {path: /, port: 80}
            periodSeconds: 2
```

```text
$ kubectl -n learn-s05 apply -f shop.yaml
deployment.apps/shop created
$ kubectl -n learn-s05 rollout status deploy/shop
deployment "shop" successfully rolled out
$ kubectl -n learn-s05 set image deploy/shop nginx=nginx:1.99-nope
$ kubectl -n learn-s05 rollout status deploy/shop --timeout=5s
error: timed out waiting for the condition
$ kubectl -n learn-s05 get pods
(3 Pod'а 1/1 Running, 1 Pod 0/1 ImagePullBackOff)
$ kubectl -n learn-s05 get deploy shop
NAME   READY   UP-TO-DATE   AVAILABLE   AGE
shop   3/3     1            3           28s
$ kubectl -n learn-s05 rollout undo deploy/shop
deployment.apps/shop rolled back
$ kubectl -n learn-s05 get deploy shop -o jsonpath='{.spec.template.spec.containers[0].image}'
nginx:1.28
```

(строка с `get pods` пересказана: реальный вывод содержит имена Pod'ов и возраст.)

### Разбор

- Новый ReplicaSet создал один Pod, но образа `nginx:1.99-nope` не существует: Pod застрял в `ImagePullBackOff` и не стал готовым. `rollout status` ждёт завершения и по таймауту завершается ошибкой — в CI это сигнал остановить релиз.
- Благодаря `maxUnavailable: 0` три старых Pod'а остались `Running`: Deployment не убирает рабочую реплику, пока новая не готова. В колонках видно `READY 3/3` и `AVAILABLE 3` при `UP-TO-DATE 1`: сервис полностью доступен, хотя обновление не завершено. Покупатели ничего не заметили.
- `maxSurge: 1` позволил поднять одну лишнюю реплику сверх трёх (четвёртый Pod — тот самый зависший).
- `rollout undo` вернул образ `nginx:1.28` и убрал неудачный Pod; три рабочих реплики остались на месте, перезапускать их не пришлось.
- Без readiness-пробы кластер считал бы новый Pod готовым, как только контейнер запустится; здесь же образ вообще не скачался, и защита сработала бы и без неё. Проба важна для случая, когда контейнер стартует, но приложение внутри не отвечает.

## История ревизий

Каждое изменение шаблона Pod'а создаёт ревизию. После неудачного обновления и отката `kubectl rollout history deploy/shop` показывает ревизии 1 и 2. Особенность отката: ревизия, к которой вернулись, получает **новый номер**. После масштабирования до пяти реплик (`kubectl scale deploy/shop --replicas=5`, статус `5/5`), аннотации причины и ещё одного отката история выглядела так:

```text
$ kubectl -n learn-s05 annotate deploy/shop kubernetes.io/change-cause="rollback to 1.28"
$ kubectl -n learn-s05 rollout history deploy/shop
REVISION  CHANGE-CAUSE
2         <none>
3         rollback to 1.28
```

Ревизия 1 исчезла: она совпала с шаблоном, к которому откатились, и стала ревизией 3. Колонка `CHANGE-CAUSE` заполняется аннотацией `kubernetes.io/change-cause`; без неё в истории `<none>`, и разобраться, что менялось, трудно. Масштабирование (`replicas`) новой ревизии не создаёт: меняется только число копий, а не шаблон.

Осторожно с откатом на конкретную ревизию: `kubectl rollout undo deploy/shop --to-revision=2` вернул образ `nginx:1.99-nope`, потому что ревизия 2 — это и есть неудачная версия. Перед откатом смотрите содержимое ревизии: `kubectl rollout history deploy/shop --revision=2`. Число хранимых ревизий ограничивает `revisionHistoryLimit` (по умолчанию 10).

## Когда что использовать

| Задача | Объект | Почему |
|---|---|---|
| сервис без состояния, нужны реплики и обновления | Deployment | скользящее обновление, откат |
| сервис с устойчивыми именами и дисками | StatefulSet ([модуль 12](../12-workloads/basics.ru.md)) | у каждой реплики своя идентичность |
| по одному Pod'у на каждом узле | DaemonSet | агенты логов, мониторинг |
| одноразовая или периодическая задача | Job, CronJob | завершение — норма |
| нельзя ни секунды простоя | `maxUnavailable: 0` + readiness-проба | старые реплики держатся до готовности новых |
| старую версию нужно убрать до запуска новой | стратегия `Recreate` | допустим простой, версии несовместимы |
| один Pod для опыта | `kubectl run` | контроллер не нужен |

Сравнение: в Docker Compose обновление с `docker compose up` пересоздаёт контейнеры с простоем; в Nomad и ECS есть похожие стратегии «синего/зелёного» и скользящих обновлений. Более сложные стратегии (canary с долей трафика) в Kubernetes строят на Service и Ingress ([модуль 09](../09-ingress-and-gateway-api/basics.ru.md)) или на отдельных инструментах.

## Попробуйте сами

1. Увеличьте число реплик до пяти командой `kubectl scale`. Появится ли новая ревизия?
2. Выполните `kubectl rollout undo deploy/shop --to-revision=2` после отката. На какой образ вернётся Deployment и почему?
3. Что покажет `kubectl rollout history` после аннотации `kubernetes.io/change-cause`?
4. Как узнать, какой образ в ревизии, не откатываясь?

<details>
<summary>Ответы</summary>

1. Нет: `5/5` реплик, но история ревизий не пополнилась (в проверке остались ревизии 2 и 3). Ревизия создаётся только при изменении шаблона Pod'а.
2. На `nginx:1.99-nope`: ревизия 2 — это неудачное обновление. Откат «к ревизии» возвращает именно её содержимое.
3. Для текущей ревизии в колонке `CHANGE-CAUSE` появится текст аннотации (в проверке — `rollback to 1.28` у ревизии 3), у остальных останется `<none>`.
4. `kubectl rollout history deploy/shop --revision=N` печатает шаблон Pod'а ревизии, включая образ.

</details>

## Ошибки новичка

- ❌ Править поды вручную или удалять их, чтобы «обновить» → ✅ менять шаблон Deployment: контроллер сам заменит поды.
- ❌ Не совпадают `selector` и метки шаблона → ✅ они должны совпадать, иначе `apply` отклонён.
- ❌ Использовать тег `latest` и ждать обновления → ✅ без смены шаблона обновления нет; задавайте уникальные теги образа.
- ❌ Масштабировать и ждать нового ReplicaSet → ✅ масштабирование не меняет шаблон и ReplicaSet тот же.
- ❌ Ожидать, что `READY 3/5` сразу после `scale` — ошибка → ✅ поды ещё запускаются; смотрите `rollout status`.

## Итоги

- Deployment описывает желаемое число реплик и шаблон Pod'а; ReplicaSet поддерживает число, Deployment управляет ReplicaSet'ами при обновлениях.
- Скользящее обновление создаёт новый ReplicaSet и постепенно переносит на него реплики; `maxSurge` и `maxUnavailable` задают темп и запас.
- Неудачное обновление при `maxUnavailable: 0` не затрагивает рабочие реплики; `rollout status` сообщает о проблеме, `rollout undo` откатывает.
- Ревизия создаётся при изменении шаблона, а не числа реплик; при откате ревизия получает новый номер.
- Причины изменений записывают аннотацией `kubernetes.io/change-cause`.

**Дальше:** Pod'ы получают новые IP-адреса при каждой замене, и клиентам нужен стабильный адрес. [Модуль 06](../06-services/basics.ru.md) вводит Service, который даёт постоянное имя и распределяет трафик между репликами.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — rolling update по шагам, откат, застрявший деплой
- Следующий модуль: [06 · Service и сеть](../06-services/overview.ru.md)
- Предыдущий модуль: [04 · Pod](../04-pods/overview.ru.md)
- Цикл согласования: [02 · Архитектура Kubernetes](../02-architecture/overview.ru.md)

## Источники

- [Deployments](https://kubernetes.io/docs/concepts/workloads/controllers/deployment/)
- [ReplicaSet](https://kubernetes.io/docs/concepts/workloads/controllers/replicaset/)
- [Performing a Rolling Update](https://kubernetes.io/docs/tutorials/kubernetes-basics/update/update-intro/)
- [kubectl rollout](https://kubernetes.io/docs/reference/kubectl/generated/kubectl_rollout/)
- [kubectl scale](https://kubernetes.io/docs/reference/kubectl/generated/kubectl_scale/)
