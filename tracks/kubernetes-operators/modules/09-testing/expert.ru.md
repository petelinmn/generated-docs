---
title: "09 · Тестирование операторов: экспертная теория"
lang: ru
track: kubernetes-operators
kind: module
doc: expert
slug: 09-testing
part: 2
tags: [kubernetes, operator, testing, envtest, fake-client]
versions: "Go 1.27, controller-runtime 0.25.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 09 · Тестирование операторов: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~30 мин

## Построитель подставного клиента

| Метод | Назначение |
|---|---|
| `WithScheme` | известные типы |
| `WithObjects`, `WithLists`, `WithRuntimeObjects` | исходные объекты |
| `WithStatusSubresource` | типы с подресурсом `status` |
| `WithIndex` | индекс для `MatchingFields` ([модуль 11](../11-performance-and-ha/overview.ru.md)) |
| `WithInterceptorFuncs` | подмена запросов |
| `WithRESTMapper` | соответствие видов и ресурсов |

## Сравнение поведения

| Поведение | Подставной клиент | envtest | kind |
|---|---|---|---|
| проверка схемы CRD | нет | да | да |
| значения по умолчанию | нет | да | да |
| конфликт `resourceVersion` | да | да | да |
| финализаторы и `deletionTimestamp` | да | да | да |
| RBAC | нет | да, для отдельного пользователя | да |
| вебхуки | нет | да | да |
| удаление по ссылке на владельца | нет | нет | да |
| статус Deployment, запуск Pod | нет | нет | да |

## Параметры envtest

| Параметр | Смысл |
|---|---|
| `KUBEBUILDER_ASSETS`, `BinaryAssetsDirectory` | папка с `etcd`, `kube-apiserver`, `kubectl` |
| `CRDDirectoryPaths`, `ErrorIfCRDPathMissing` | какие CRD установить и падать ли, если их нет |
| `WebhookInstallOptions` | манифесты вебхуков; сертификаты создаются сами |
| `UseExistingCluster` | использовать текущий кластер — осторожно: тесты изменят его |

## Подвохи

- Подставной клиент не вызывает наблюдателей контроллера: `Owns` и предикаты проверяет только envtest.
- `newShop(…)`, переданный и в `WithObjects`, и в тест, — один указатель; клиент хранит копию, а локальный объект устаревает.
- `t.Cleanup` выполняется в обратном порядке: сначала остановите менеджер, потом сервер, иначе остановка затянется.
- Проверка «Deployment отсутствует» сразу после создания магазина проходит случайно: оператор мог не успеть. Ждите признака, что проход завершён, — например, `observedGeneration`.
- Опрос, чья функция возвращает ошибку `NotFound`, прекращается сразу: верните `false, nil`.

## Вопросы с собеседований

<details>
<summary>Чем envtest отличается от kind?</summary>


В envtest только API-сервер и etcd: нет узлов и встроенных контроллеров, Pod не запускаются.


</details>

<details>
<summary>Когда хватает подставного клиента?</summary>


Для ветвлений `Reconcile` и сбоев, не зависящих от схемы и наблюдения.


</details>

<details>
<summary>Как проверить реакцию на ошибку сервера?</summary>


Перехватчик `interceptor.Funcs` возвращает нужную ошибку.


</details>

<details>
<summary>Почему тест иногда падает, если читать клиентом менеджера?</summary>


Он читает кэш, который обновляется с задержкой.


</details>

<details>
<summary>Как проверить, что Deployment удаляется вместе с магазином?</summary>


В envtest — наличие правильной ссылки на владельца; само удаление — только в кластере.


</details>

<details>
<summary>Что проверять: вызовы или состояние?</summary>


Состояние: реализация может меняться.


</details>

<details>
<summary>Как проверить права оператора?</summary>


envtest с отдельным пользователем и сгенерированной ролью.


</details>

<details>
<summary>Как проверить `RequeueAfter`?</summary>


По значению `Result`, а срок — подставными часами.


</details>

<details>
<summary>Зачем проверять несколько версий Kubernetes?</summary>


Поведение API и поля отличаются между версиями; envtest скачивает нужную.


</details>

<details>
<summary>Как проверить, что оператор ничего не сделал?</summary>


Дождаться признака завершённого прохода и сравнить `resourceVersion`.


</details>

## Чек-лист code review

- У каждой причины условия есть тест.
- Нет `time.Sleep`, есть опрос с тайм-аутом.
- Проверяется состояние, а не вызовы.
- Есть тест повторного прохода и сбоя посередине.
- Пропуск envtest в CI невозможен незаметно.
- Права проверяются отдельным пользователем.

## Связанные материалы

- [Статус и события](../07-status-and-events/overview.ru.md)
- [Права и безопасность](../08-rbac-and-security/overview.ru.md)
- [Тестирование в Go](../../../golang/modules/07-testing/overview.ru.md)

## Источники

- [Testing with envtest](https://book.kubebuilder.io/reference/envtest.html)
- [fake.ClientBuilder](https://pkg.go.dev/sigs.k8s.io/controller-runtime@v0.25.3/pkg/client/fake#ClientBuilder)
- [Testing in kubebuilder: e2e](https://book.kubebuilder.io/reference/kind.html)
