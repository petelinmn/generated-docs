---
title: "02 · client-go: экспертная теория"
lang: ru
track: kubernetes-operators
kind: module
doc: expert
slug: 02-client-go
part: 1
tags: [kubernetes, client-go, informer, workqueue, controller, golang]
versions: "client-go 0.38, Kubernetes 1.38, Go 1.27"
status: draft
updated: 2026-12-30
---

# 02 · client-go: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Устройство informer

```mermaid
flowchart LR
  W["list / watch"] --> R["Reflector"] --> F["FIFO of deltas"] --> S["indexed store"]
  F --> H["event handlers"]
```

- **Reflector** читает список и поток изменений, восстанавливает watch.
- **Store** — кэш с индексами.
- Factory разделяет один informer на тип между всеми подписчиками.

## Ресинхронизация

Второй аргумент фабрики — период resync: обработчики повторно получают все объекты **из кэша**. Это не новый запрос к серверу и не средство от пропущенных событий; `0` отключает. Для проверки внешних систем ключ явно возвращают в очередь с задержкой (`AddAfter`).

## Подвохи

- Объекты из `Lister` общие для всех: изменение портит кэш.
- Обработчики событий вызываются последовательно; долгая работа в них задерживает остальные.
- `UpdateFunc` приходит и без изменения `spec`: сравнивают `generation`.
- Кэш отстаёт: после `Create` объект может ещё не быть виден в `Lister`.
- Очередь гарантирует, что один ключ не обрабатывается двумя рабочими одновременно.

## Вопросы с собеседований

<details>
<summary>Что такое informer?</summary>


Кэш объектов с подпиской на изменения поверх list и watch.


</details>

<details>
<summary>Почему в очереди ключи?</summary>


Чтобы объединять события и читать свежее состояние.


</details>

<details>
<summary>Что делает resync?</summary>


Повторно доставляет объекты из кэша.


</details>

<details>
<summary>Как ограничить повторы?</summary>


Rate limiter и счётчик `NumRequeues`.


</details>

<details>
<summary>Можно ли менять объект из кэша?</summary>


Только копию.


</details>

<details>
<summary>Зачем `Done`?</summary>


Разрешить повторную выдачу ключа.


</details>

<details>
<summary>Что такое `RetryOnConflict`?</summary>


Повтор цикла «прочитать, изменить, записать» при конфликте.


</details>

<details>
<summary>Чем dynamic-клиент отличается от типизированного?</summary>


Работает с неструктурированными объектами любого ресурса.


</details>

<details>
<summary>Что не проверяет fake-клиент?</summary>


Схему, admission, поведение сервера в деталях.


</details>

<details>
<summary>Как уменьшить память контроллера?</summary>


Фильтры, отдельные namespace, преобразование объектов перед кэшированием.


</details>

## Чек-лист code review

- Работа выполняется в воркерах, не в обработчиках.
- Есть `WaitForCacheSync`.
- `Done` и `Forget` вызываются правильно.
- Объекты кэша копируются перед изменением.
- Watch и кэш ограничены фильтрами.

## Связанные материалы

- [API и цикл согласования](../01-api-and-controllers/overview.ru.md)
- [Синхронизация и context](../../../golang/modules/10-synchronization-and-context/overview.ru.md)
- [Горутины и каналы](../../../golang/modules/09-goroutines-and-channels/overview.ru.md)
- [CRD и операторы](../../../kubernetes/modules/19-crd-and-operators/overview.ru.md)

## Источники

- [tools/cache](https://pkg.go.dev/k8s.io/client-go/tools/cache)
- [Writing controllers](https://github.com/kubernetes/community/blob/main/contributors/devel/sig-api-machinery/controllers.md)
- [sample-controller](https://github.com/kubernetes/sample-controller)
