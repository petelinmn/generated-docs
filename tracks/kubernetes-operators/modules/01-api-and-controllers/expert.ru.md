---
title: "01 · API и цикл согласования: экспертная теория"
lang: ru
track: kubernetes-operators
kind: module
doc: expert
slug: 01-api-and-controllers
part: 1
tags: [kubernetes, operator, controller, reconciliation, kubernetes-api]
versions: "Kubernetes 1.38, Go 1.27"
status: draft
updated: 2026-12-30
---

# 01 · API и цикл согласования: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Путь запроса

```mermaid
flowchart LR
  A["authentication"] --> B["authorization"] --> C["mutating admission"] --> D["schema validation"] --> E["validating admission"] --> F["etcd"]
```

`--dry-run=server` проходит весь путь, кроме записи, и показывает значения по умолчанию.

```bash
kubectl create deployment probe --image=nginx --dry-run=server -o jsonpath='strategy={.spec.strategy.type} revisions={.spec.revisionHistoryLimit}{"\n"}'
kubectl get deployment probe --ignore-not-found
kubectl auth can-i delete pods
kubectl auth can-i delete pods --as=system:serviceaccount:default:default
```

```text
strategy=RollingUpdate revisions=10
yes
no
```

## Watch и resourceVersion

- `list` возвращает объекты и версию списка; `watch` с этой версии присылает изменения.
- Сервер хранит историю ограниченное время: устаревшая версия даёт `410 Gone`, и клиент заново читает список.
- `resourceVersion` — непрозрачная строка для сравнения на равенство; строить на ней логику не следует.
- События `watch` могут объединяться по смыслу: важен итоговый объект.

## Группы и версии

| Путь | Что |
|---|---|
| `/api/v1` | основная группа: pods, services, configmaps |
| `/apis/<group>/<version>` | остальные, например `apps/v1` |

Одна версия ресурса хранится в etcd, остальные получаются преобразованием. Стадии `v1alpha1`, `v1beta1`, `v1` обещают разную стабильность.

## Подвохи

- Имя объекта после пересоздания то же, а `uid` другой.
- Пустой `status` не означает «всё плохо»: контроллер мог ещё не дойти.
- Удаление namespace выполняет контроллер; на сервере envtest namespace остаётся в `Terminating`.
- Два контроллера, спорящие за одно поле, бесконечно перезаписывают друг друга.

## Вопросы с собеседований

<details>
<summary>Что такое согласование?</summary>


Приведение действительного состояния к желаемому.


</details>

<details>
<summary>Уровневая и событийная модели?</summary>


Уровневая смотрит на текущее состояние и переживает пропуск событий.


</details>

<details>
<summary>Кто создаёт поды по Deployment?</summary>


Контроллеры Deployment и ReplicaSet; узел назначает планировщик, запускает kubelet.


</details>

<details>
<summary>Зачем `resourceVersion`?</summary>


Оптимистичная блокировка и продолжение watch.


</details>

<details>
<summary>Чем `generation` отличается от `resourceVersion`?</summary>


`generation` растёт с изменением желаемого состояния, `resourceVersion` — при любом изменении.


</details>

<details>
<summary>Зачем подресурс `status`?</summary>


Разделить права и не смешивать обновления.


</details>

<details>
<summary>Что делает финализатор?</summary>


Задерживает удаление до уборки.


</details>

<details>
<summary>Что такое server-side apply?</summary>


Слияние на сервере с учётом владельцев полей.


</details>

<details>
<summary>Где хранится состояние кластера?</summary>


В etcd, доступ — только через API-сервер.


</details>

<details>
<summary>Что будет, если контроллер остановить?</summary>


Объекты сохранятся, расхождения накопятся и исправятся после запуска.


</details>

## Чек-лист code review

- Согласование идемпотентно.
- Состояние читается из API, а не из памяти.
- Конфликт приводит к повтору, а не к потере изменения.
- `status` пишется через подресурс.
- Финализатор снимается и при ошибках, которые не исправятся.

## Связанные материалы

- [CRD и операторы](../../../kubernetes/modules/19-crd-and-operators/overview.ru.md)
- [Архитектура Kubernetes](../../../kubernetes/modules/02-architecture/overview.ru.md)
- [Deployment](../../../kubernetes/modules/05-deployments/overview.ru.md)
- [Синхронизация и context](../../../golang/modules/10-synchronization-and-context/overview.ru.md)

## Источники

- [API concepts](https://kubernetes.io/docs/reference/using-api/api-concepts/)
- [Admission controllers](https://kubernetes.io/docs/reference/access-authn-authz/admission-controllers/)
- [API versioning](https://kubernetes.io/docs/reference/using-api/#api-versioning)
