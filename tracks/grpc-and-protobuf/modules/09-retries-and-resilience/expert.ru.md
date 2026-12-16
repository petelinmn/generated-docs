---
title: "Повторы и устойчивость: экспертная теория"
lang: ru
track: grpc-and-protobuf
kind: module
doc: expert
slug: 09-retries-and-resilience
part: 2
tags: [grpc, retry, hedging, health-check, idempotency]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Повторы и устойчивость: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Умножение повторов

Если три уровня сервисов делают по три попытки, нижний сервис получит до 27 запросов на один внешний. Повторяйте на одном уровне.

## Протокол здоровья

`grpc.health.v1.Health` имеет методы `Check` и `Watch`; имя сервиса пустое — состояние сервера целиком. Балансировщики и Kubernetes (проба `grpc`) умеют его вызывать.

## Keepalive

HTTP/2 ping обнаруживает мёртвые соединения (`KeepAlivePingDelay` в `SocketsHttpHandler`). Слишком частые ping сервер может считать нарушением и закрыть соединение.

## Справочник

| Поле `RetryPolicy` | Смысл |
|---|---|
| `MaxAttempts` | всего попыток, включая первую (в .NET клиент по умолчанию ограничивает 5) |
| `InitialBackoff`, `MaxBackoff` | задержки |
| `BackoffMultiplier` | рост задержки |
| `RetryableStatusCodes` | что повторять |

| Статус health | Значение |
|---|---|
| `Serving` | принимает |
| `NotServing` | не слать трафик |

## Подвохи

### Подвох 1. Повтор неидемпотентного метода

«Списать деньги» может выполниться дважды: ответ потерялся, а действие произошло.

### Подвох 2. Повторы на всех уровнях

Отказ превращается в лавину запросов.

### Подвох 3. Health всегда `Serving`

Если проверка ничего не проверяет, балансировщик шлёт трафик на неработающий экземпляр.

## Чек-лист code review

- [ ] Повторяются только временные коды
- [ ] Операции идемпотентны
- [ ] Есть общий deadline
- [ ] Повторы на одном уровне
- [ ] Health отражает реальную готовность
- [ ] Перегрузка отклоняется быстро

## Вопросы с собеседований

**1. Что такое retry policy?**

<details><summary>Ответ</summary>

Декларативные правила повторов клиента.

</details>

**2. Какой код обычно повторяют?**

<details><summary>Ответ</summary>

`Unavailable`.

</details>

**3. Зачем backoff и jitter?**

<details><summary>Ответ</summary>

Не бить по серверу синхронной волной.

</details>

**4. Что такое hedging?**

<details><summary>Ответ</summary>

Запасная копия запроса до отказа.

</details>

**5. Подвох: можно ли повторить вызов после получения заголовков?**

<details><summary>Ответ</summary>

Нет, он зафиксирован.

</details>

**6. Как сервер узнаёт номер попытки?**

<details><summary>Ответ</summary>

`grpc-previous-rpc-attempts`.

</details>

**7. Что такое retry storm?**

<details><summary>Ответ</summary>

Лавина повторов при отказе.

</details>

**8. Для чего health checking?**

<details><summary>Ответ</summary>

Направлять трафик только готовым.

</details>

**9. Liveness или readiness?**

<details><summary>Ответ</summary>

Готовность зависит от зависимостей, живость — нет; не путайте.

</details>

**10. Нужны ли повторы при `InvalidArgument`?**

<details><summary>Ответ</summary>

Нет.

</details>

## Шпаргалка

```text
ServiceConfig -> MethodConfig -> RetryPolicy on the channel
retry: transient codes + idempotent methods + deadline
health: grpc.health.v1.Health (Check, Watch)
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [gRPC: Retry](https://grpc.io/docs/guides/retry/)
- [gRPC: Request hedging](https://grpc.io/docs/guides/request-hedging/)
- [gRPC: Health checking](https://grpc.io/docs/guides/health-checking/)
- [Transient fault handling with gRPC retries (.NET)](https://learn.microsoft.com/en-us/aspnet/core/grpc/retries)
- [gRPC health checks in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/grpc/health-checks)
