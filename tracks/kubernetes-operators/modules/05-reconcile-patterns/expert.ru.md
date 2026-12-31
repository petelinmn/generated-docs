---
title: "05 · Шаблоны согласования: экспертная теория"
lang: ru
track: kubernetes-operators
kind: module
doc: expert
slug: 05-reconcile-patterns
part: 2
tags: [kubernetes, operator, idempotency, optimistic-concurrency, server-side-apply]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 05 · Шаблоны согласования: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~30 мин

## Способы записи

| Способ | Конфликт при чужой правке | Что отправляется |
|---|---|---|
| `Update` | да | объект целиком |
| `Patch` с `MergeFrom` | нет, если не включена оптимистичная блокировка | разница; списки заменяются целиком |
| `Patch` с `StrategicMergeFrom` | так же | разница с объединением списков (только встроенные типы) |
| `Apply` | по полям, между владельцами | только свои поля |

## Подвохи

- `MergeFrom` без `MergeFromWithOptimisticLock` молча перезапишет чужое изменение того же поля.
- `RequeueAfter` вместе с ошибкой: пауза игнорируется, действует повтор по ошибке.
- `Result.Requeue` объявлен устаревшим; используйте `RequeueAfter` или ошибку.
- Ограничитель очереди объединяет экспоненциальную паузу по ключу и общий лимит частоты.
- Чтение из кэша сразу после записи может вернуть старую версию.
- Время или случайное значение в дочернем объекте вызывает запись на каждом проходе.

## Вопросы с собеседований

<details>
<summary>Что такое идемпотентность?</summary>


Повтор не меняет результат.


</details>

<details>
<summary>Как сервер замечает устаревшую запись?</summary>


По `resourceVersion`.


</details>

<details>
<summary>Что делать при конфликте?</summary>


Прочитать заново и повторить.


</details>

<details>
<summary>Чем `RequeueAfter` отличается от ошибки?</summary>


Фиксированная пауза против растущей; ошибка попадает в журнал и метрики.


</details>

<details>
<summary>Что такое `TerminalError`?</summary>


Ошибка без повтора.


</details>

<details>
<summary>Зачем SSA?</summary>


Несколько участников меняют разные поля одного объекта без взаимного затирания.


</details>

<details>
<summary>Что такое `managedFields`?</summary>


Учёт владельцев полей.


</details>

<details>
<summary>Когда опасен `GenerationChangedPredicate`?</summary>


Когда нужны изменения `status`, меток или аннотаций.


</details>

<details>
<summary>Почему нельзя хранить состояние в памяти?</summary>


Оператор перезапускают, а копий может быть несколько.


</details>

<details>
<summary>Что будет, если проход всегда что-то пишет?</summary>


Бесконечный цикл событий.


</details>

## Чек-лист code review

- Повторный проход ничего не пишет.
- Объект читается внутри повтора при конфликте.
- Имена дочерних объектов детерминированы.
- В apply только управляемые поля.
- Предикаты не отсекают нужные события.

## Связанные материалы

- [Первый оператор](../04-first-operator/overview.ru.md)
- [Владение и финализаторы](../06-ownership-and-finalizers/overview.ru.md)
- [client-go](../02-client-go/overview.ru.md)

## Источники

- [client.Patch](https://pkg.go.dev/sigs.k8s.io/controller-runtime@v0.25.0/pkg/client)
- [reconcile.Result](https://pkg.go.dev/sigs.k8s.io/controller-runtime@v0.25.0/pkg/reconcile)
- [workqueue](https://pkg.go.dev/k8s.io/client-go/util/workqueue)
