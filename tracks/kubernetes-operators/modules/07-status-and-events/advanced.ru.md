---
title: "07 · Статус и события: продвинутая теория"
lang: ru
track: kubernetes-operators
kind: module
doc: advanced
slug: 07-status-and-events
part: 2
tags: [kubernetes, operator, status, conditions, events]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 07 · Статус и события: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~30 мин

## Какие условия заводить

Одно условие `Ready` отвечает на главный вопрос. Остальные добавляют, когда у состояния есть независимые стороны:

| Условие | Когда |
|---|---|
| `Ready` | итог: объектом можно пользоваться |
| `Progressing` | идёт изменение; полезно вместе с `Ready=True` при обновлении |
| `Degraded` | работает, но не полностью |
| `DatabaseReady`, `CertificateReady` | отдельная часть, сбой которой чинят отдельно |

Тип условия описывает состояние, а не действие: `Ready`, а не `CreateDeployment`. Условия выставляют на первом же проходе, даже если ответа ещё нет (`Unknown`): отсутствие записи неотличимо от неработающего оператора.

## Патч или обновление

| Способ | Поведение |
|---|---|
| `Status().Update` | отправляет статус целиком, проверяет `resourceVersion`, возможен конфликт |
| `Status().Patch` с `MergeFrom` | отправляет разницу, версию не проверяет; список условий заменяется целиком |
| `Status().Apply` | [Server-Side Apply](../05-reconcile-patterns/advanced.ru.md): у каждого поля свой владелец, условия сливаются по `type` |

Если статус пишет один контроллер, подходит любой способ. Когда условия добавляют несколько контроллеров, `MergeFrom` затрёт чужую запись: его список заменяет весь список. В этом случае используйте `Apply` или `MergeFromWithOptimisticLock`.

## Ошибки: повторять или нет

| Причина | Условие | Что вернуть |
|---|---|---|
| сервер временно недоступен | `ApplyFailed` | `err` |
| неверное значение в `spec` | `InvalidImage` | `reconcile.TerminalError(err)` |
| нет нужного `Secret` | `SecretNotFound` | `RequeueAfter` или наблюдение за `Secret` |
| ждём Pod | `Progressing` | `nil`: событие Deployment разбудит оператор |

Проверку, возможную в схеме CRD, лучше делать там ([модуль 03](../03-custom-resources/basics.ru.md)): пользователь получит отказ сразу, а не найдёт его в статусе.

## Диагностика чужого сбоя

Deployment не умеет сказать, почему Pod не стартует: он сообщает лишь о числе реплик. Полезный оператор переносит причину наверх: читает условие `Progressing` с причиной `ProgressDeadlineExceeded` или состояние контейнера `ImagePullBackOff` и кладёт короткую версию в своё сообщение. Плата — дополнительные права и кэш Pod.

## Связанные материалы

- [Первый оператор](../04-first-operator/overview.ru.md)
- [Шаблоны согласования](../05-reconcile-patterns/overview.ru.md)
- [Наблюдаемость в Kubernetes](../../../kubernetes/modules/16-observability/overview.ru.md)

## Источники

- [Conditions in API conventions](https://github.com/kubernetes/community/blob/master/contributors/devel/sig-architecture/api-conventions.md#typical-status-properties)
- [Deployment status](https://kubernetes.io/docs/concepts/workloads/controllers/deployment/#deployment-status)
- [reconcile.TerminalError](https://pkg.go.dev/sigs.k8s.io/controller-runtime@v0.25.3/pkg/reconcile#TerminalError)
