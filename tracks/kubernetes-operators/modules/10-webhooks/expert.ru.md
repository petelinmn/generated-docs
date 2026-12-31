---
title: "10 · Вебхуки и версии API: экспертная теория"
lang: ru
track: kubernetes-operators
kind: module
doc: expert
slug: 10-webhooks
part: 3
tags: [kubernetes, operator, webhooks, admission-control, crd-versioning]
versions: "Go 1.27, controller-runtime 0.25.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 10 · Вебхуки и версии API: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Путь запроса на запись

1. Аутентификация и авторизация.
2. Перевод в запрошенную версию, значения по умолчанию из схемы.
3. Изменяющий допуск: встроенные модули, `MutatingAdmissionPolicy`, вебхуки.
4. Проверка схемы и правил CEL в CRD.
5. Проверяющий допуск: `ValidatingAdmissionPolicy`, вебхуки (параллельно).
6. Перевод в хранимую версию и запись в etcd.

## Параметры маркера `webhook`

| Параметр | Смысл |
|---|---|
| `path` | адрес; для типа `v1` группы `shop.example.com` — `/validate-shop-example-com-v1-teashop` |
| `mutating` | изменяющий или проверяющий |
| `failurePolicy` | `fail` или `ignore` |
| `sideEffects` | `None` или `NoneOnDryRun`; других значений `v1` не принимает |
| `verbs` | `create`, `update`, `delete`, `connect` |
| `matchPolicy` | `Equivalent` (по умолчанию): вебхук получает и запросы к другим версиям типа |
| `timeoutSeconds` | от 1 до 30 |
| `admissionReviewVersions` | версии протокола, обычно `v1` |

## Возможности CEL-политики

| Элемент | Назначение |
|---|---|
| `object`, `oldObject`, `request` | новый и прежний объект, запрос |
| `paramKind`, `params` | настройки из отдельного объекта |
| `namespaceObject` | метки пространства имён |
| `authorizer` | проверка прав обращающегося |
| `variables` | общие подвыражения |
| `validationActions` | `Deny`, `Warn`, `Audit` |

## Подвохи

- Предел, посчитанный в вебхуке по списку, не строгий: два одновременных запроса увидят одно и то же число. Строгий предел даёт `ResourceQuota` для `count/teashops.shop.example.com`.
- Удаление проверяют методом `ValidateDelete`, но его нужно включить в маркере: `verbs=delete`.
- Отказ в `ValidateUpdate` может запереть объект: если старое значение стало недопустимым, оператор не снимет даже финализатор. Для объекта с `deletionTimestamp` возвращайте `nil`.
- Вебхук преобразования обязан сохранить `metadata.name`, `namespace` и `uid`; менять можно только метки и аннотации.
- Недоступный вебхук преобразования мешает не только записи, но и чтению, в том числе сборщику мусора и удалению пространства имён.
- Сервер зовёт преобразование и для `List`: на большом кластере это заметная нагрузка.

## Вопросы с собеседований

<details>
<summary>Чем изменяющий вебхук отличается от проверяющего?</summary>


Первый возвращает исправления к объекту, второй — только решение; он видит итоговый объект.


</details>

<details>
<summary>Когда вебхук не нужен?</summary>


Когда правило выражается схемой, CEL в CRD или `ValidatingAdmissionPolicy`.


</details>

<details>
<summary>Что произойдёт, если вебхук недоступен?</summary>


Зависит от `failurePolicy`: `Fail` отклонит запрос, `Ignore` пропустит без проверки.


</details>

<details>
<summary>Почему вебхук не должен создавать объекты?</summary>


Запрос могут отклонить позже или выполнить с `--dry-run`; побочный эффект останется.


</details>

<details>
<summary>Что такое hub?</summary>


Версия, через которую преобразуются остальные.


</details>

<details>
<summary>Сколько версий хранится в etcd?</summary>


Каждый объект — в одной, хранимой на момент последней записи; разные объекты могут лежать в разных.


</details>

<details>
<summary>Почему преобразование не должно терять данные?</summary>


Чтение в одной версии и запись обратно испортят объект.


</details>

<details>
<summary>Откуда вебхук берёт сертификат?</summary>


Обычно от cert-manager; корень подставляется в `caBundle`.


</details>

<details>
<summary>Как не сломать кластер вебхуком?</summary>


Узкие правила, исключение системных пространств, малый тайм-аут, несколько реплик.


</details>

<details>
<summary>Можно ли доверять проверке вебхука в операторе?</summary>


Нет: объект мог появиться до вебхука или при `Ignore`.


</details>

## Чек-лист code review

- Правило действительно требует вебхука.
- `failurePolicy`, тайм-аут и отборы выбраны осознанно.
- Изменяющий вебхук идемпотентен и не перебивает пользователя.
- Проверка не мешает удалению и снятию финализаторов.
- Есть тест круга преобразования для граничных значений.
- Нет побочных эффектов.

## Связанные материалы

- [Свои ресурсы (CRD)](../03-custom-resources/overview.ru.md)
- [Тестирование операторов](../09-testing/overview.ru.md)
- [cert-manager](../../../kubernetes/tools/cert-manager/overview.ru.md)
- [Безопасность Kubernetes](../../../kubernetes/modules/17-security/overview.ru.md)

## Источники

- [Admission webhook configuration](https://kubernetes.io/docs/reference/access-authn-authz/extensible-admission-controllers/#webhook-configuration)
- [Webhook markers](https://book.kubebuilder.io/reference/markers/webhook.html)
- [Webhook conversion](https://kubernetes.io/docs/tasks/extend-kubernetes/custom-resources/custom-resource-definition-versioning/#webhook-conversion)
