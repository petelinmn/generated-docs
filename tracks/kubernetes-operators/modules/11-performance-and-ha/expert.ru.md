---
title: "11 · Производительность и отказоустойчивость: экспертная теория"
lang: ru
track: kubernetes-operators
kind: module
doc: expert
slug: 11-performance-and-ha
part: 3
tags: [kubernetes, operator, performance, caching, leader-election]
versions: "Go 1.27, controller-runtime 0.25.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 11 · Производительность и отказоустойчивость: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~30 мин

## Параметры контроллера

| Параметр | По умолчанию | Смысл |
|---|---|---|
| `MaxConcurrentReconciles` | 1 | число потоков |
| `CacheSyncTimeout` | 2 минуты | сколько ждать заполнения кэша |
| `ReconciliationTimeout` | нет | предел контекста одного прохода |
| `RecoverPanic` | `true` | паника прохода становится ошибкой |
| `NeedLeaderElection` | `true` | работать только на лидере |
| `UsePriorityQueue` | включена | изменения важнее начального списка |
| `EnableWarmup` | `false` | заполнить кэш до получения роли лидера |
| `RateLimiter` | экспоненциальная пауза | пауза после ошибок |

`GroupKindConcurrency` в настройках менеджера задаёт число потоков по типам без изменения кода контроллеров.

## Выбор лидера

| Параметр | По умолчанию | Смысл |
|---|---|---|
| `LeaseDuration` | 15 с | сколько ждут остальные после последнего продления |
| `RenewDeadline` | 10 с | сколько лидер пытается продлить, прежде чем сдаться |
| `RetryPeriod` | 2 с | пауза между попытками |

Должно выполняться `LeaseDuration > RenewDeadline > RetryPeriod`. Выбор лидера не даёт строгой гарантии: замерший процесс может проснуться и успеть отправить запрос после смены лидера. От порчи данных защищают `resourceVersion` и идемпотентность.

## Метрики

| Метрика | Вопрос |
|---|---|
| `controller_runtime_reconcile_total` | сколько проходов и с каким итогом |
| `controller_runtime_reconcile_errors_total` | сколько ошибок |
| `controller_runtime_terminal_reconcile_errors_total` | сколько ошибок без повтора |
| `controller_runtime_reconcile_time_seconds` | сколько длится проход |
| `controller_runtime_active_workers` | заняты ли все потоки |
| `workqueue_depth` | сколько ключей ждут |
| `workqueue_queue_duration_seconds` | сколько ждут |
| `rest_client_requests_total` | запросы к API по кодам ответа |

## Подвохи

- Первый `Get` нового типа в `Reconcile` создаёт информер и ждёт списка всех объектов: проход внезапно долгий, а прав `list` может не быть.
- `ReaderFailOnMissingInformer: true` превращает такое неявное создание в ошибку.
- Индекс по полю работает точным равенством; диапазонов и частичных совпадений нет.
- `SyncPeriod` (по умолчанию 10 часов) повторяет события из кэша, а не читает сервер заново.
- `UnsafeDisableDeepCopy` экономит память, но любое изменение прочитанного объекта портит кэш для всех.
- С `LeaderElectionReleaseOnCancel` код после `mgr.Start` работает уже без роли лидера: менять кластер там нельзя.

## Вопросы с собеседований

<details>
<summary>Почему прочитанное сразу после записи значение старое?</summary>


Чтение идёт из кэша, а он обновляется событием с задержкой.


</details>

<details>
<summary>Могут ли два потока обрабатывать один объект?</summary>


Нет: очередь не выдаёт ключ, пока он в работе; повторное событие ждёт.


</details>

<details>
<summary>Зачем две реплики, если работает одна?</summary>


Для быстрой замены: вторая уже запущена и ждёт аренды.


</details>

<details>
<summary>Как уменьшить память оператора?</summary>


Отбор по метке или пространству имён, удаление `managedFields`, только метаданные, отключение кэша для редкого типа.


</details>

<details>
<summary>Что произойдёт при потере аренды?</summary>


Менеджер вернёт ошибку, и процесс должен завершиться.


</details>

<details>
<summary>Чем индекс отличается от отбора по метке?</summary>


Метку знает сервер, индекс существует только в кэше.


</details>

<details>
<summary>Когда больше потоков не помогут?</summary>


Когда предел — внешняя служба, сервер или общий объект.


</details>

<details>
<summary>Что покажет, что оператор не успевает?</summary>


Растут `workqueue_depth` и время ожидания, `active_workers` равно пределу.


</details>

<details>
<summary>Зачем нужен `APIReader`?</summary>


Для точного чтения мимо кэша и до его запуска.


</details>

<details>
<summary>Гарантирует ли выбор лидера единственность?</summary>


Нет, только делает одновременную работу маловероятной; защищает проверка версий.


</details>

## Чек-лист code review

- Каждый читаемый тип оправдывает свой кэш.
- Нет чтения сразу после записи.
- Нет `time.Sleep` и ожиданий в проходе.
- Общие поля контроллера защищены.
- Частые поиски идут по индексу.
- Включён выбор лидера, срок замены известен.
- Есть оповещение о длине очереди и доле ошибок.

## Связанные материалы

- [client-go](../02-client-go/overview.ru.md)
- [Шаблоны согласования](../05-reconcile-patterns/overview.ru.md)
- [Статус и события](../07-status-and-events/overview.ru.md)
- [Производительность Go](../../../golang/modules/17-performance-and-profiling/overview.ru.md)

## Источники

- [controller.TypedOptions](https://pkg.go.dev/sigs.k8s.io/controller-runtime@v0.25.3/pkg/controller#TypedOptions)
- [manager.Options](https://pkg.go.dev/sigs.k8s.io/controller-runtime@v0.25.3/pkg/manager#Options)
- [client-go leaderelection](https://pkg.go.dev/k8s.io/client-go/tools/leaderelection)
