---
title: "07 · Статус и события: экспертная теория"
lang: ru
track: kubernetes-operators
kind: module
doc: expert
slug: 07-status-and-events
part: 2
tags: [kubernetes, operator, status, conditions, events]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 07 · Статус и события: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~30 мин

## Поля `metav1.Condition`

| Поле | Обязательно | Ограничения схемы |
|---|---|---|
| `type` | да | до 316 символов, формат имени метки |
| `status` | да | `True`, `False`, `Unknown` |
| `reason` | да | 1–1024 символа, начинается с буквы, без пробелов |
| `message` | да (можно пустую строку) | до 32768 символов |
| `lastTransitionTime` | да | дата и время |
| `observedGeneration` | нет | не меньше 0 |

Пустая `reason` не пройдёт проверку схемы, и запись статуса завершится ошибкой.

## Функции пакета `meta`

| Функция | Что делает |
|---|---|
| `SetStatusCondition` | добавляет или обновляет; возвращает, было ли изменение |
| `RemoveStatusCondition` | удаляет по типу |
| `FindStatusCondition` | указатель на запись или `nil` |
| `IsStatusConditionTrue`, `IsStatusConditionFalse` | проверка статуса; для отсутствующей записи обе дают `false` |

## События: старый и новый API

| | `record.EventRecorder` | `events.EventRecorder` |
|---|---|---|
| группа API | core `v1` | `events.k8s.io/v1` |
| получение в менеджере | `GetEventRecorderFor` (устарел) | `GetEventRecorder` |
| вызов | `Event(obj, type, reason, message)` | `Eventf(regarding, related, type, reason, action, note, args…)` |
| право RBAC | `events` в группе `""` | `events` в группе `events.k8s.io` |

Отправка события асинхронна и не возвращает ошибку: без права на запись событие потеряется, а проход завершится успешно.

## Подвохи

- `generation` растёт только при изменении `spec` (если включён подресурс `status`): запись статуса или метки его не меняет.
- `SetStatusCondition` сам ставит `lastTransitionTime`, если оно не задано; заданное вручную время попадёт в запись при смене статуса.
- Предикат `GenerationChangedPredicate` на `For` не мешает реагировать на Deployment: у `Owns` свои предикаты.
- `kubectl wait` по умолчанию ждёт 30 секунд; если условие `Ready=True` осталось от прошлого `spec`, команда вернётся сразу. Для своих ресурсов она сверяет `observedGeneration` условия, если оно заполнено, — ещё один довод его заполнять.
- Поле `readyReplicas` без `omitempty` показывает `0`, а с ним исчезает из вывода: столбец был бы пуст.

## Вопросы с собеседований

<details>
<summary>Чем условие отличается от события?</summary>


Условие — состояние сейчас, одно на тип. Событие — запись о происшествии, хранится недолго.


</details>

<details>
<summary>Зачем `observedGeneration`?</summary>


Чтобы понять, относится ли статус к текущему `spec`.


</details>

<details>
<summary>Когда меняется `lastTransitionTime`?</summary>


При смене `status`, но не `reason` или `message`.


</details>

<details>
<summary>Почему `phase` не советуют?</summary>


Одно слово не описывает независимые стороны, а новое значение ломает клиентов, которые перечислили все прежние.


</details>

<details>
<summary>Что вернуть при неверном `spec`?</summary>


Записать условие и вернуть `TerminalError`: повтор не поможет.


</details>

<details>
<summary>Почему статус нельзя писать на каждом проходе?</summary>


Запись порождает событие наблюдения и новый проход.


</details>

<details>
<summary>Можно ли строить логику на событиях Kubernetes?</summary>


Нет: они удаляются, склеиваются и могут потеряться.


</details>

<details>
<summary>Зачем подресурс `status`?</summary>


Он разделяет права и запись: пользователь меняет `spec`, контроллер — `status`.


</details>

<details>
<summary>Как дождаться готовности из скрипта?</summary>


`kubectl wait --for=condition=Ready`.


</details>

<details>
<summary>Как два контроллера пишут условия в один объект?</summary>


Каждый своё, через Server-Side Apply со списком `listType=map`.


</details>

## Чек-лист code review

- Каждая ошибка отражена в условии.
- Заполнен `observedGeneration`.
- Статус и события пишутся только при изменении.
- `reason` — из известного набора, без пробелов.
- В сообщениях нет секретов и меняющихся значений.
- Ошибки пользователя не повторяются бесконечно.

## Связанные материалы

- [Первый оператор](../04-first-operator/overview.ru.md)
- [Шаблоны согласования](../05-reconcile-patterns/overview.ru.md)
- [Наблюдаемость в Kubernetes](../../../kubernetes/modules/16-observability/overview.ru.md)

## Источники

- [Condition](https://pkg.go.dev/k8s.io/apimachinery/pkg/apis/meta/v1#Condition)
- [client-go: tools/events](https://pkg.go.dev/k8s.io/client-go/tools/events)
- [kubectl wait](https://kubernetes.io/docs/reference/kubectl/generated/kubectl_wait/)
