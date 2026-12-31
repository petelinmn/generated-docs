---
title: "04 · Первый оператор: экспертная теория"
lang: ru
track: kubernetes-operators
kind: module
doc: expert
slug: 04-first-operator
part: 1
tags: [kubernetes, operator, kubebuilder, controller-runtime, reconcile]
versions: "Go 1.27, Kubebuilder 4.16, controller-runtime 0.25, controller-gen 0.22, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 04 · Первый оператор: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~30 мин

## Маркеры, нужные чаще всего

| Маркер | Что даёт |
|---|---|
| `+kubebuilder:object:root=true` | тип является объектом API |
| `+kubebuilder:subresource:status` | отдельный `status` |
| `+kubebuilder:resource:shortName=ts` | короткое имя |
| `+kubebuilder:printcolumn` | столбец `kubectl get` |
| `+kubebuilder:default` | значение по умолчанию |
| `+kubebuilder:validation:Minimum`, `Enum`, `MinLength` | проверки схемы |
| `+kubebuilder:validation:XValidation` | правило CEL |
| `+optional`, `+required` | обязательность поля |

## Подвохи

- Изменили типы и не запустили генерацию — в кластере старая схема, новое поле отсекается.
- `zz_generated.deepcopy.go` не правят руками.
- `Selector` у Deployment неизменяем: заполняйте его только при создании.
- Необязательное число без указателя неотличимо от нуля (модуль 03): поэтому `Replicas *int32`.
- `make run` использует ваш kubeconfig и его права, а не `ServiceAccount` оператора.
- Под Windows `controller-gen` с `paths=./...` завершался ошибкой `no Go files`; с путями пакетов работал.

## Вопросы с собеседований

<details>
<summary>Что такое оператор?</summary>


CRD вместе с контроллером, реализующим знание об эксплуатации.


</details>

<details>
<summary>Что получает `Reconcile`?</summary>


Только `namespace` и имя.


</details>

<details>
<summary>Почему он должен быть идемпотентным?</summary>


Его вызывают повторно и после объединённых событий.


</details>

<details>
<summary>Зачем `Owns`?</summary>


Чтобы изменения дочерних объектов запускали сверку владельца.


</details>

<details>
<summary>Откуда берётся CRD?</summary>


Из типов Go и маркеров.


</details>

<details>
<summary>Почему чтение может быть устаревшим?</summary>


Оно идёт из кэша.


</details>

<details>
<summary>Что сделать, если объект не найден?</summary>


Вернуть успех.


</details>

<details>
<summary>Как обновить статус?</summary>


`r.Status().Update` или `Patch`.


</details>

<details>
<summary>Что делает `CreateOrUpdate`?</summary>


Читает объект, применяет изменения и создаёт или обновляет его при необходимости.


</details>

<details>
<summary>Как запустить несколько копий оператора?</summary>


С выбором лидера.


</details>

## Чек-лист code review

- `Reconcile` не зависит от вида события.
- Меняются только свои поля дочерних объектов.
- Установлена ссылка на владельца.
- Маркеры RBAC соответствуют вызовам.
- Сгенерированные файлы обновлены.

## Связанные материалы

- [Свои ресурсы](../03-custom-resources/overview.ru.md)
- [Шаблоны согласования](../05-reconcile-patterns/overview.ru.md)
- [Kubernetes](../../../kubernetes/overview.ru.md)
- [Go](../../../golang/overview.ru.md)

## Источники

- [CRD validation markers](https://book.kubebuilder.io/reference/markers/crd-validation.html)
- [Good practices](https://book.kubebuilder.io/reference/good-practices.html)
- [reconcile](https://pkg.go.dev/sigs.k8s.io/controller-runtime@v0.25.0/pkg/reconcile)
