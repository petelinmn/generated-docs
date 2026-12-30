---
title: "gRPC-сервис: масштаб и грани"
lang: ru
track: csharp
kind: recipe
doc: expert
slug: grpc-service
part: 2
tags: [grpc, grpc-web, load-balancing, http2, protobuf, interview-questions]
versions: ".NET 11, C# 15; Grpc.AspNetCore 2.85.0, Grpc.Net.Client 2.85.0"
status: verified
updated: 2026-12-30
---

# gRPC-сервис: масштаб и грани

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Минимум](basics.ru.md) · [2. Production](advanced.ru.md) · **3. Масштаб и грани** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [минимум](basics.ru.md) и [production](advanced.ru.md). **Время:** ~30 мин.

## Масштаб

- **Балансировка нагрузки.** gRPC держит долгое HTTP/2-соединение и мультиплексирует вызовы: балансировщик уровня L4 «приклеивает» все вызовы клиента к одному серверу. Нужна L7-балансировка (прокси, понимающий HTTP/2) или клиентская балансировка (несколько адресов, round-robin).
- **Стримы и ресурсы.** Долгий стрим держит соединение и память; ограничивайте число одновременных стримов и таймауты простоя.
- **Размер сообщений.** По умолчанию лимиты на размер сообщения; большие данные передавайте стримом по частям.
- **Версионирование API.** Пакеты и сервисы с версией в имени (`package demo.v1`), обратная совместимость контракта.
- **Мониторинг.** Метрики по методам и статусам, трассировка через метаданные ([22](../../modules/22-observability/overview.ru.md)).

Клиентская балансировка включается адресом `static:///…` (или `dns:///…`), `StaticResolverFactory` и `RoundRobinConfig`: вызовы по очереди идут на разные серверы. Сообщение больше лимита приёма (по умолчанию 4 МБ, `MaxReceiveMessageSize`) отклоняется со статусом `ResourceExhausted`. gRPC-Web включают `app.UseGrpcWeb()` и `EnableGrpcWeb()`, а клиенту дают `GrpcWebHandler`; тогда вызовы проходят и по HTTP/1.1.

## Справочник

| Задача | Средство |
|---|---|
| Виды вызовов | унарный, серверный, клиентский и двусторонний поток |
| Ошибки | `RpcException`, `StatusCode`, `Trailers` |
| Срок и отмена | `deadline`, `context.CancellationToken` |
| Метаданные | `Metadata`, `context.RequestHeaders` |
| Сквозная логика | `Interceptor` |
| Аутентификация | `[Authorize]`, `CallCredentials` |
| Лимиты | `MaxReceiveMessageSize` (4 МБ), `MaxSendMessageSize` |
| Балансировка | `StaticResolverFactory`, `dns:///`, `RoundRobinConfig` |
| Браузер | `UseGrpcWeb`, `GrpcWebHandler` |

## Грани и подвохи

**1. HTTP/2 обязателен.** Без TLS сервер должен слушать именно HTTP/2 (в проверке — `HttpProtocols.Http2` на loopback); HTTP/1.1-порт gRPC не обслужит.

**2. Браузер не вызывает gRPC напрямую.** Нужен gRPC-Web (прокси/middleware) или REST-фасад (gRPC JSON transcoding).

**3. Динамический порт и `localhost`.** Для порта `0` Kestrel не разрешает `ListenLocalhost(0, …)` — нужно `Listen(IPAddress.Loopback, 0, …)` (проверено: `InvalidOperationException`).

**4. Исключение сервера → `Unknown`.** Необработанное исключение клиент видит как общий статус; используйте `RpcException` с нужным `StatusCode` (проверено на `InvalidArgument`).

**5. Незавершённый клиентский стрим.** Без `CompleteAsync()` сервер ждёт новых сообщений.

**6. Дедлайн не равен таймауту сокета.** Дедлайн — свойство вызова и распространяется на сервер; проверено: `DeadlineExceeded` при 200 мс.

**7. Номера полей.** Смена номера/типа ломает старых клиентов тихо — данные читаются как другие поля.

**8. Значения по умолчанию в proto3.** Отсутствующее поле и поле со значением по умолчанию (0, "") неразличимы; для «нет значения» — `optional`/обёртки (`google.protobuf.*Value`).

**9. Один канал — много вызовов.** Создание канала на каждый вызов — лишние соединения; канал потокобезопасен и долгоживущий.

## Компромиссы и альтернативы

| Подход | Плюсы | Минусы |
|---|---|---|
| gRPC | контракт, бинарный формат, стримы, кодогенерация | не для браузера «из коробки», отладка сложнее |
| REST/JSON | универсально, просто отлаживать | нет строгого контракта «из коробки», тяжелее |
| GraphQL | гибкие выборки клиента | сложность сервера |
| SignalR | двусторонний real-time для браузера | .NET-центричный протокол |
| Брокер сообщений | асинхронность, надёжность | не синхронный RPC |

## Чек-лист code review

- Номера удалённых полей зарезервированы, типы и номера существующих не менялись.
- У каждого вызова есть deadline, а сервер передаёт токен отмены дальше.
- Ошибки возвращаются осмысленным `StatusCode`, внутренние детали не уходят клиенту.
- Канал создаётся один раз и переиспользуется.
- Клиентские потоки завершаются `CompleteAsync`, большие данные передаются потоком.
- Учтена балансировка долгоживущих соединений HTTP/2.

## Вопросы с собеседований

<details><summary>1. Что такое gRPC и чем он отличается от REST?</summary>

RPC-фреймворк поверх HTTP/2 с контрактом в Protocol Buffers: бинарная сериализация, кодогенерация, стримы; REST — ресурсы и JSON поверх HTTP.

</details>

<details><summary>2. Какие виды вызовов есть в gRPC?</summary>

Унарный, серверный стрим, клиентский стрим, двунаправленный. Все четыре проверены на примере.

</details>

<details><summary>3. Почему номера полей в `.proto` нельзя менять?</summary>

По сети передаются номера, а не имена; смена номера или типа тихо ломает совместимость.

</details>

<details><summary>4. Как сообщить клиенту об ошибке?</summary>

`RpcException` со `StatusCode` и описанием (проверено: `InvalidArgument`).

</details>

<details><summary>5. Зачем нужен дедлайн?</summary>

Ограничивает время вызова, распространяется на сервер, освобождает ресурсы; проверено: `DeadlineExceeded`.

</details>

<details><summary>6. Как передать трассировочный идентификатор или токен?</summary>

В метаданных (`Metadata`), на сервере — `context.RequestHeaders` (проверено).

</details>

<details><summary>7. Почему балансировщик L4 плохо подходит для gRPC?</summary>

Долгое мультиплексированное HTTP/2-соединение привязывает все вызовы клиента к одному серверу; нужна L7- или клиентская балансировка.

</details>

<details><summary>8. Как вызвать gRPC из браузера?</summary>

Через gRPC-Web или JSON-транскодирование; браузер не управляет HTTP/2-фреймами напрямую.

</details>

<details><summary>9. Подвох: клиентский стрим «зависает» на сервере. Причина?</summary>

Клиент не вызвал `RequestStream.CompleteAsync()` — сервер ждёт следующих сообщений.

</details>

<details><summary>10. Подвох: поле `int32 age` пришло как 0 — пользователь ввёл 0 или не указал?</summary>

В proto3 это неразличимо; используйте `optional int32 age` или обёртку `Int32Value`.

</details>

## Связанные материалы

- Назад: [production](advanced.ru.md). Проверьте себя: [квиз](quiz.ru.md) и [упражнения](exercises.ru.md).
- [21 · Архитектура приложения](../../modules/21-architecture/overview.ru.md) — границы сервисов.
- [Kubernetes](../../../kubernetes/overview.ru.md) — L7-балансировка и ingress для gRPC.
- [Real-time через SignalR](../signalr-realtime/overview.ru.md) — альтернатива для браузера.

## Источники

- [gRPC on .NET: load balancing](https://learn.microsoft.com/aspnet/core/grpc/loadbalancing)
- [gRPC-Web in ASP.NET Core](https://learn.microsoft.com/aspnet/core/grpc/grpcweb)
- [Protocol Buffers: field presence](https://protobuf.dev/programming-guides/field_presence/)
