---
title: "03 · Свои ресурсы: экспертная теория"
lang: ru
track: kubernetes-operators
kind: module
doc: expert
slug: 03-custom-resources
part: 1
tags: [kubernetes, crd, openapi-schema, cel, api-versioning]
versions: "Kubernetes 1.38"
status: draft
updated: 2026-12-30
---

# 03 · Свои ресурсы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Возможности схемы

| Ключ | Действие |
|---|---|
| `required`, `enum`, `minimum`, `maxLength`, `pattern` | ограничения |
| `default` | значение при отсутствии |
| `nullable` | разрешить `null` |
| `x-kubernetes-preserve-unknown-fields` | не отсекать поля в этом узле |
| `x-kubernetes-int-or-string` | число или строка |
| `x-kubernetes-list-type`, `x-kubernetes-list-map-keys` | как объединять списки при apply |
| `x-kubernetes-validations` | правила CEL |

## Отсечение и строгая проверка

Сервер отсекает поля, не описанные в структурной схеме. Отдельно у записи есть режим проверки полей (`fieldValidation`: `Strict`, `Warn`, `Ignore`), которым пользуется `kubectl --validate`. Клиент на client-go по умолчанию не строг: опечатка в манифесте, записанном программой, пропадёт.

## Преобразование версий

```mermaid
flowchart LR
  C1["client v1alpha1"] --> API["API server"]
  API <--> W["conversion webhook"]
  API --> E["etcd: storage version"]
```

Преобразование должно быть обратимым без потерь: поля, которых нет в другой версии, сохраняют, например, в аннотации.

## Подвохи

- Удаление CRD удаляет все его объекты.
- Новое правило не проверяет уже сохранённые объекты, пока их не изменят; неизменённые неверные поля могут проходить обновление благодаря ratcheting.
- Правила CEL ограничены по вычислительной стоимости: для списков и строк задают `maxItems` и `maxLength`.
- `default` применяется и при чтении старых объектов.
- Ужесточение схемы — несовместимое изменение API.

## Вопросы с собеседований

<details>
<summary>Что такое CRD и CR?</summary>


Описание типа и объект этого типа.


</details>

<details>
<summary>Что такое структурная схема?</summary>


Схема, где у каждого поля задан тип; она нужна для отсечения и умолчаний.


</details>

<details>
<summary>Что происходит с неизвестным полем?</summary>


Отсекается или вызывает ошибку в строгом режиме.


</details>

<details>
<summary>Зачем подресурс `status`?</summary>


Разные права и независимые обновления.


</details>

<details>
<summary>Как сделать поле неизменяемым?</summary>


Правило `self == oldSelf`.


</details>

<details>
<summary>Что такое storage version?</summary>


Версия, в которой объекты лежат в etcd.


</details>

<details>
<summary>Когда нужен conversion webhook?</summary>


Когда схемы версий различаются структурно.


</details>

<details>
<summary>Что удалится вместе с CRD?</summary>


Все объекты этого типа.


</details>

<details>
<summary>CEL или validating webhook?</summary>


CEL — для правил в пределах объекта; webhook — для внешних данных.


</details>

<details>
<summary>Как включить `kubectl scale`?</summary>


Подресурс `scale`.


</details>

## Чек-лист code review

- Схема полна: типы, ограничения, `required`.
- Значения по умолчанию заданы на сервере.
- Изменения версии совместимы.
- Списки и строки ограничены.
- Права на `status` отдельно от прав на объект.

## Связанные материалы

- [API и цикл согласования](../01-api-and-controllers/overview.ru.md)
- [client-go](../02-client-go/overview.ru.md)
- [CRD и операторы](../../../kubernetes/modules/19-crd-and-operators/overview.ru.md)
- [Namespaces и RBAC](../../../kubernetes/modules/10-namespaces-and-rbac/overview.ru.md)

## Источники

- [Field validation](https://kubernetes.io/docs/reference/using-api/api-concepts/#field-validation)
- [CRD validation ratcheting](https://kubernetes.io/docs/tasks/extend-kubernetes/custom-resources/custom-resource-definitions/#validation-ratcheting)
- [API change guidelines](https://github.com/kubernetes/community/blob/main/contributors/devel/sig-architecture/api_changes.md)
