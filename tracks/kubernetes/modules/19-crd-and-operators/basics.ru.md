---
title: "CRD и операторы: базовая теория"
lang: ru
track: kubernetes
kind: module
doc: basics
slug: 19-crd-and-operators
part: 3
tags: [crd, custom-resource, openapi-schema, validation, defaults, status-subresource, kubectl-explain]
versions: "Kubernetes 1.37.0 (kind v0.34), kubectl 1.36.1"
status: draft
updated: 2026-11-23
---

# CRD и операторы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [02 · Архитектура](../02-architecture/overview.ru.md), [05 · Deployment](../05-deployments/overview.ru.md) · **Время:** ~2 ч

**Практикум:** все команды по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md). Здесь команды только упоминаются.

Все примеры выполнены в kind (Kubernetes 1.37.0), namespace `learn-19`. Объект предметной области — `Widget`: «виджет», который в [продвинутой теории](advanced.ru.md#игрушечный-оператор) превратится в Deployment.

## О чём этот модуль

Встроенных типов Kubernetes (Pod, Service, Deployment) хватало в модулях 04–18. Платформы и команды описывают свои понятия: «сертификат», «база данных», «резервная копия». [Модуль 02](../02-architecture/basics.ru.md) показал, что любые объекты проходят через API-сервер и хранятся в etcd, поэтому новые типы можно добавить в тот же API.

К концу модуля читатель умеет:

- объяснить, чем CustomResourceDefinition (CRD) отличается от пользовательского ресурса (custom resource, CR) и от оператора;
- описать CRD со схемой, значениями по умолчанию и колонками для `kubectl get`;
- создавать объекты нового типа и понимать, как API-сервер их проверяет;
- знать последствия удаления CRD и опечаток в полях.

## Зачем это нужно

Встроенных типов (Pod, Service, Deployment) не хватает, когда нужно говорить на языке своей задачи: «сертификат», «база данных», «приложение в Git». CRD добавляет такой тип в API кластера, и с ним работают привычные `kubectl get/apply/delete`, RBAC, `describe`, `--watch`.

## Создаём CRD

```yaml
apiVersion: apiextensions.k8s.io/v1
kind: CustomResourceDefinition
metadata: {name: widgets.example.com}      # <plural>.<group>
spec:
  group: example.com
  scope: Namespaced
  names: {kind: Widget, listKind: WidgetList, plural: widgets, singular: widget, shortNames: [wg]}
  versions:
  - name: v1
    served: true
    storage: true
    subresources: {status: {}}
    additionalPrinterColumns:
    - {name: Replicas, type: integer, jsonPath: .spec.replicas}
    - {name: Phase, type: string, jsonPath: .status.phase}
    schema:
      openAPIV3Schema:
        type: object
        properties:
          spec:
            type: object
            required: [image]
            properties:
              image: {type: string}
              replicas: {type: integer, minimum: 1, maximum: 5, default: 1}
              tier: {type: string, enum: [free, pro]}
          status:
            type: object
            properties:
              phase: {type: string}
```

- Имя CRD обязано быть `<plural>.<group>`.
- `scope`: `Namespaced` или `Cluster`.
- `versions[]`: у каждой версии свои `served` (отдаётся ли в API) и `storage` (в какой версии хранится в etcd; ровно одна).
- `additionalPrinterColumns` задаёт колонки `kubectl get`.

```text
$ kubectl get crd widgets.example.com
NAME                  CREATED AT
widgets.example.com   2026-11-23T14:00:10Z
$ kubectl api-resources --api-group=example.com
NAME      SHORTNAMES   APIVERSION       NAMESPACED   KIND
widgets   wg           example.com/v1   true         Widget
```

## Создаём объект

```yaml
apiVersion: example.com/v1
kind: Widget
metadata: {name: w1}
spec: {image: nginx:1.29}
```

```text
$ kubectl -n learn-19 apply -f w1.yaml
widget.example.com/w1 created
$ kubectl -n learn-19 get wg
NAME   REPLICAS   PHASE
w1     1          
$ kubectl -n learn-19 get widget w1 -o yaml     # фрагмент
spec:
  image: nginx:1.29
  replicas: 1
```

Колонка `Replicas` взята из `.spec.replicas`, а само значение 1 подставлено API-сервером из `default` схемы: в манифесте его не было. Колонка `Phase` пуста — статуса ещё никто не записал.

## Проверки схемы

API-сервер отклоняет объекты, не подходящие под схему. Все примеры — реальные ответы:

```text
spec: {image: nginx, replicas: 9}
  spec.replicas: Invalid value: 9: spec.replicas in body should be less than or equal to 5

spec: {replicas: 2}
  spec.image: Required value

spec: {image: nginx, tier: gold}
  spec.tier: Unsupported value: "gold": supported values: "free", "pro"

spec: {image: nginx, replicas: "two"}
  spec.replicas: Invalid value: "string": spec.replicas in body must be of type integer: "string"
```

Правила схемы: тип (`type`), обязательность (`required`), диапазон (`minimum`/`maximum`), перечисление (`enum`), значение по умолчанию (`default`). Более гибкие проверки — на языке CEL, см. [продвинутую теорию](advanced.ru.md#правила-cel).

## `kubectl explain`: документация из схемы

Схема CRD используется и для подсказок:

```text
$ kubectl -n learn-19 explain widget.spec
GROUP:      example.com
KIND:       Widget
VERSION:    v1

FIELD: spec <Object>

FIELDS:
  image	<string> -required-
  replicas	<integer>
  …
```

Если в схеме добавить `description`, пояснения появятся и здесь (в опыте описаний не было: `<no description>`).

## Status subresource

В CRD включён `subresources: {status: {}}`. Теперь у `status` особый статус: его меняют не обычными изменениями ресурса, а через `/status`. Об этом подробнее в [продвинутой теории](advanced.ru.md#status-subresource).

## Сценарий: тип Backup для магазина

Команде нужен объект «резервная копия базы»: расписание и число хранимых копий. CRD `backups.shop.example.com` описывает тип со схемой и значением по умолчанию `keep: 7` (`backup.yaml`):

```yaml
apiVersion: apiextensions.k8s.io/v1
kind: CustomResourceDefinition
metadata: {name: backups.shop.example.com}
spec:
  group: shop.example.com
  scope: Namespaced
  names: {kind: Backup, plural: backups, singular: backup}
  versions:
    - name: v1
      served: true
      storage: true
      schema:
        openAPIV3Schema:
          type: object
          properties:
            spec:
              type: object
              properties:
                schedule: {type: string}
                keep: {type: integer, default: 7}
```

Объект `nightly.yaml` содержит опечатку: поле `kepe` вместо `keep`:

```yaml
apiVersion: shop.example.com/v1
kind: Backup
metadata: {name: nightly}
spec:
  schedule: "0 3 * * *"
  kepe: 14
```

```text
$ kubectl apply -f backup.yaml
customresourcedefinition.apiextensions.k8s.io/backups.shop.example.com created
$ kubectl -n learn-19 apply -f nightly.yaml
Error from server (BadRequest): error when creating "nightly.yaml": Backup in version "v1" cannot be handled as a Backup: strict decoding error: unknown field "spec.kepe"
$ kubectl -n learn-19 apply -f nightly.yaml --validate=ignore
backup.shop.example.com/nightly created
$ kubectl -n learn-19 get backup nightly -o jsonpath='{.spec}'
{"keep":7,"schedule":"0 3 * * *"}
$ kubectl delete crd backups.shop.example.com
customresourcedefinition.apiextensions.k8s.io "backups.shop.example.com" deleted
$ kubectl -n learn-19 get backups
Error from server (NotFound): Unable to list "shop.example.com/v1, Resource=backups": the server could not find the requested resource (get backups.shop.example.com)
$ kubectl apply -f backup.yaml          # the CRD again
$ kubectl -n learn-19 get backups
No resources found in learn-19 namespace.
```

### Разбор

- Обычный `apply` отклонил объект с ошибкой `unknown field "spec.kepe"`: строгая проверка полей включена по умолчанию, и опечатка обнаруживается сразу. Это защита от тихих ошибок конфигурации.
- Режим `--validate=ignore` отключает проверку, и тогда проявляется свойство CRD: поля, которых нет в схеме, **молча отбрасываются** (pruning, подробнее в [продвинутой теории](advanced.ru.md#pruning-неизвестные-поля)). В сохранённом объекте остались только `schedule` и `keep`; число 14 из `kepe` потеряно, а `keep` получил значение по умолчанию 7 из схемы. Если опечатку не заметить, резервные копии будут храниться 7 дней вместо 14.
- Значение `keep: 7` не было в манифесте: его подставил API-сервер из `default`. Значения по умолчанию, типы и ограничения схемы проверяются и применяются на стороне сервера, поэтому они одинаковы для всех клиентов: `kubectl`, веб-интерфейсов и контроллеров.
- Удаление CRD удалило и все объекты этого типа: после повторного создания того же CRD список пуст. CRD — не «описание», а само хранилище типа, и `kubectl delete crd` в рабочем кластере требует такой же осторожности, как удаление таблицы в базе данных.
- Сам по себе объект `Backup` ничего не делает: он только хранит желаемое состояние. Действовать должен контроллер, который читает такие объекты и создаёт CronJob с резервным копированием. CRD вместе с таким контроллером называют оператором ([продвинутая теория](advanced.ru.md#игрушечный-оператор)).

## Как работать с чужими CRD

В реальных кластерах большинство CRD приходит вместе с установленными платформами: cert-manager, Gateway API, операторы баз данных. Работать с ними можно теми же командами, что и со встроенными типами. Список типов показывает `kubectl api-resources`, описание полей — `kubectl explain <тип>.spec`, а текущее состояние и причины сбоя обычно записаны в `status` объекта и в событиях (`kubectl describe`). Поэтому вместо чтения исходного кода оператора начинают с `explain` и `describe`.

Типичный жизненный цикл выглядит так. Сначала устанавливают CRD и контроллер (часто одним Helm-chart'ом, [модуль 13](../13-helm/basics.ru.md)). Затем создают объекты нового типа, как обычные манифесты в Git. Контроллер замечает объект и приводит кластер к описанному состоянию, а прогресс отражает в `status`. При удалении платформы CRD нужно убирать последним: пока CRD есть, объекты хранятся в etcd, а при его удалении исчезают вместе со всеми данными о них. Обновление платформы с новой версией схемы нужно проверять на тестовом кластере: изменение схемы может отклонить ранее принятые объекты при их следующем изменении.

## Зачем схема и строгая проверка

Схема в CRD выполняет ту же роль, что типы в языке программирования: она переносит ошибку из момента работы контроллера в момент создания объекта. Без схемы опечатка в имени поля обнаруживалась бы по странному поведению через часы или дни, а с ней API-сервер отвечает сразу и называет поле. Поэтому поля, которые нужны контроллеру, помечают `required`, допустимые значения ограничивают `enum`, `minimum` и `maximum`, а необязательным полям задают `default`, чтобы поведение не зависело от того, кто и как создал объект. Рабочая привычка: после написания схемы проверить два-три некорректных манифеста и убедиться, что API-сервер их отклоняет, как это делает пример выше.

## Когда что использовать

| Задача | Решение | Почему |
|---|---|---|
| хранить настройки приложения | ConfigMap ([модуль 07](../07-config-and-secrets/basics.ru.md)) | новый тип не нужен |
| описать предметное понятие со схемой и проверками | CRD | типы, значения по умолчанию, `kubectl` и RBAC |
| автоматизировать жизненный цикл (база, сертификат) | CRD и контроллер (оператор) | объект описывает «что», контроллер делает «как» |
| подключить готовую функциональность (cert-manager, Gateway API) | готовые CRD и операторы | не писать самому |
| сложная проверка при создании объектов | admission-вебхук или правила CEL | схема не умеет межполевых проверок |
| нужен только скрипт по расписанию | CronJob ([модуль 12](../12-workloads/basics.ru.md)) | оператор избыточен |

Сравнение: CRD похож на добавление таблицы с проверками в базу данных, а оператор — на хранимую процедуру или фоновый сервис, который эту таблицу обрабатывает. Платформы, которые Kubernetes использует «из коробки» (Gateway API, [модуль 09](../09-ingress-and-gateway-api/basics.ru.md)), поставляются как наборы CRD.

## Попробуйте сами

1. Примените `nightly.yaml` с правильным полем `keep: 14`. Какое значение окажется в объекте?
2. Что произойдёт, если в CRD изменить `default` у `keep` на 30, а существующие объекты не трогать?
3. Как убедиться, что CRD создан, не создавая объектов?

<details>
<summary>Ответы</summary>

1. 14: явное значение имеет приоритет над `default`.
2. Уже сохранённые значения остаются прежними (в сохранённом объекте уже записано 7), новые объекты без `keep` получат 30.
3. `kubectl get crd backups.shop.example.com` или `kubectl api-resources --api-group=shop.example.com`.

</details>

## Ошибки новичка

- ❌ Имя CRD не по форме `<plural>.<group>` → ✅ по документации оно обязано совпадать с `names.plural` и `group` (запуском не проверялось).
- ❌ Ждать, что объект CRD «сам что-то сделает» → ✅ нужен контроллер.
- ❌ Забыть `required` и значения по умолчанию в схеме → ✅ схема — это контракт.
- ❌ Положить в манифест поле, которого нет в схеме → ✅ см. pruning.
- ❌ Менять схему несовместимо у `v1` → ✅ добавлять новую версию (см. [экспертную теорию](expert.ru.md)).

## Итоги

- CRD добавляет в API кластера новый тип; объекты этого типа проверяются схемой и работают с `kubectl` и RBAC.
- Схема задаёт типы, ограничения и значения по умолчанию; неизвестные поля отклоняются или тихо отбрасываются (pruning).
- Удаление CRD удаляет все объекты типа.
- Объект хранит желаемое состояние; действует контроллер, а CRD вместе с контроллером образуют оператор.
- Для простых настроек достаточно ConfigMap, для разовых задач по расписанию — CronJob.

**Дальше:** осталось собрать всё в рабочий процесс выкладки: хранить манифесты в Git и применять их автоматически. [Модуль 20](../20-gitops/basics.ru.md) показывает GitOps.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — CEL, pruning, игрушечный оператор, cert-manager
- Контроллеры и API-сервер: [02 · Архитектура](../02-architecture/overview.ru.md)
- Namespace и RBAC: [10 · Namespaces и RBAC](../10-namespaces-and-rbac/overview.ru.md)

## Источники

- [Custom Resources](https://kubernetes.io/docs/concepts/extend-kubernetes/api-extension/custom-resources/)
- [Extend the Kubernetes API with CustomResourceDefinitions](https://kubernetes.io/docs/tasks/extend-kubernetes/custom-resources/custom-resource-definitions/)
- [Operator pattern](https://kubernetes.io/docs/concepts/extend-kubernetes/operator/)
