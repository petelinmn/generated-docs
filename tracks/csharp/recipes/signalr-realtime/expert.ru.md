---
title: "Real-time через SignalR: масштаб и грани"
lang: ru
track: csharp
kind: recipe
doc: expert
slug: signalr-realtime
part: 2
tags: [signalr, backplane, redis, scale-out, sticky-sessions, interview-questions]
versions: ".NET 11, C# 15; ASP.NET Core SignalR 11.0"
status: verified
updated: 2026-12-30
---

# Real-time через SignalR: масштаб и грани

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Минимум](basics.ru.md) · [2. Production](advanced.ru.md) · **3. Масштаб и грани** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [минимум](basics.ru.md) и [production](advanced.ru.md). **Время:** ~30 мин.

## Масштаб

- **Несколько серверов.** Соединение живёт на одном сервере: `Clients.All` на сервере A не достанет клиентов сервера B. Нужен **backplane** (Redis, Azure SignalR Service): серверы обмениваются сообщениями через общий слой.
- **Sticky sessions.** При использовании транспортов, отличных от WebSockets (SSE, Long Polling), и при согласовании соединения запросы одного клиента должны попадать на один сервер; при WebSockets-only и пропуске согласования (`SkipNegotiation`) требование снимается.
- **Лимит соединений.** Каждое соединение — дескриптор и память; считайте пределы на узел, настройте лимиты ОС и балансировщика.
- **Управляемый сервис.** Azure SignalR Service выносит удержание соединений из вашего приложения.
- **Источник событий.** Рассылка из бизнес-событий (шина, БД-триггер, фоновая задача) — отдельная ответственность ([Фоновые задачи](../background-jobs/overview.ru.md)).

Redis-backplane подключается строкой `AddSignalR().AddStackExchangeRedis(connectionString)`: `Clients.All` на одном сервере доходит до клиентов другого. При `SkipNegotiation = true` (только WebSockets) `ConnectionId` на клиенте равен `null`. Про sticky sessions и Azure SignalR Service: [масштабирование SignalR](https://learn.microsoft.com/en-us/aspnet/core/signalr/scale).

## Справочник

| Задача | Средство |
|---|---|
| Кому отправить | `Clients.All`, `Caller`, `Others`, `Client`, `Group`, `User` |
| Группы | `Groups.AddToGroupAsync`, `RemoveFromGroupAsync` |
| Жизненный цикл | `OnConnectedAsync`, `OnDisconnectedAsync` |
| Вне хаба | `IHubContext<THub>` |
| Потоки | `IAsyncEnumerable<T>`, `ChannelReader<T>` |
| Транспорты | WebSockets, Server-Sent Events, Long Polling |
| Переподключение | `WithAutomaticReconnect`, `Reconnecting`, `Reconnected`, `Closed` |
| Токен | `AccessTokenProvider`, `access_token` в `OnMessageReceived` |
| Несколько серверов | `AddStackExchangeRedis` |

## Грани и подвохи

**1. Хаб создаётся заново на каждый вызов.** Поля хаба не сохраняют состояние; общие данные — в singleton/БД.

**2. `Clients.All` — это всем на этом сервере.** Без backplane при нескольких экземплярах получат только клиенты текущего.

**3. Исключения скрыты.** Проверено: обычное исключение даёт общее сообщение, `HubException` — доходит текстом ([production](advanced.ru.md#ошибки-хаба)).

**4. После переподключения — новое соединение.** При автоматическом переподключении `ConnectionId` новый, а членство в группах привязано к соединению и пропадает: после возвращения сервера сообщения в прежнюю группу клиенту не приходят.

**5. Сообщения не гарантированно доставлены.** Это не очередь: клиент в оффлайне сообщение пропустит. Нужна история (БД) и «догрузка» после переподключения.

**6. Порядок и параллельность.** Сообщения одного соединения обрабатываются последовательно по умолчанию; тяжёлая работа в хабе блокирует остальные вызовы этого соединения — выносите её в фон.

**7. Ограничения транспорта.** Прокси может резать WebSockets; SignalR откатится на SSE/Long Polling (проверено: все три транспорта подключаются) — но с другим профилем нагрузки.

**8. Токен в строке запроса.** Токен попадает в логи доступа прокси; используйте короткоживущие токены.

**9. Безопасность групп.** Пользователь не должен произвольно вступать в чужие группы: проверяйте права в `Join`.

## Компромиссы и альтернативы

| Подход | Плюсы | Минусы |
|---|---|---|
| SignalR | абстракция, группы, переподключение | своё соединение на сервере, scale-out |
| Чистые WebSockets | полный контроль | всё самому: группы, переподключения |
| Server-Sent Events | просто, односторонний поток | только сервер → клиент |
| Long polling / короткий опрос | работает везде | нагрузка и задержка |
| Push-уведомления (FCM/APNs) | доходят при закрытом приложении | внешний сервис |
| Брокер (MQTT и др.) | устройства/IoT | отдельная инфраструктура |

## Чек-лист code review

- Пользователь берётся из `Context.User`, а не из параметров клиента; вход в группу проверяет права.
- Состояние не хранится в полях хаба.
- Клиент восстанавливает подписки после `Reconnected` и догоняет пропущенное из хранилища.
- Для клиента бросается `HubException`, `EnableDetailedErrors` выключен.
- При нескольких экземплярах настроены backplane и, если нужно, sticky sessions.
- Токен в строке запроса короткоживущий и не попадает в логи.

## Вопросы с собеседований

<details><summary>1. Что такое SignalR и зачем он нужен?</summary>

Библиотека ASP.NET Core для двусторонней связи в реальном времени: сервер может вызывать методы клиентов, а клиенты — методы хаба; транспорт выбирается автоматически.

</details>

<details><summary>2. Какие транспорты поддерживает SignalR?</summary>

WebSockets, Server-Sent Events, Long Polling; выбирается лучший доступный. Проверено: соединение работает на каждом.

</details>

<details><summary>3. Как отправить сообщение клиентам не из хаба?</summary>

Внедрить `IHubContext<THub>` и использовать `Clients`/`Groups` (проверено: POST-эндпоинт доставил уведомление нужному пользователю).

</details>

<details><summary>4. Как отправить сообщение конкретному пользователю с несколькими вкладками?</summary>

Добавлять каждое соединение в группу пользователя при подключении и слать в группу (или `Clients.User` при настроенном идентификаторе пользователя).

</details>

<details><summary>5. Что видит клиент, если метод хаба бросил исключение?</summary>

Общее сообщение без деталей; для видимых ошибок — `HubException` (проверено). `EnableDetailedErrors` — только для разработки.

</details>

<details><summary>6. Как масштабировать SignalR на несколько серверов?</summary>

Backplane (Redis) или Azure SignalR Service, sticky sessions там, где нужно согласование соединения.

</details>

<details><summary>7. Гарантирует ли SignalR доставку?</summary>

Нет. Оффлайн-клиент теряет сообщения; нужна история и догрузка после переподключения.

</details>

<details><summary>8. Как работает автоматическое переподключение?</summary>

`WithAutomaticReconnect()`: события `Reconnecting`/`Reconnected`/`Closed`; `ConnectionId` после переподключения новый.

</details>

<details><summary>9. Подвох: в поле хаба хранится счётчик подключённых. Что не так?</summary>

Экземпляр хаба создаётся на каждый вызов — счётчик сбрасывается; нужен singleton-сервис/БД (и backplane при нескольких серверах).

</details>

<details><summary>10. Подвох: `Clients.All` не доходит до части пользователей в продакшне, хотя локально работает. Причина?</summary>

Несколько экземпляров без backplane: `All` относится к соединениям текущего сервера.

</details>

## Связанные материалы

- Назад: [production](advanced.ru.md). Проверьте себя: [квиз](quiz.ru.md) и [упражнения](exercises.ru.md).
- [21 · Архитектура приложения](../../modules/21-architecture/overview.ru.md) — события и границы.
- [Kubernetes](../../../kubernetes/overview.ru.md) — ingress и WebSockets, sticky sessions.
- [Фоновые задачи](../background-jobs/overview.ru.md) — генерация событий.

## Источники

- [SignalR scale-out with Redis](https://learn.microsoft.com/aspnet/core/signalr/redis-backplane)
- [Host and scale SignalR](https://learn.microsoft.com/aspnet/core/signalr/scale)
- [Azure SignalR Service](https://learn.microsoft.com/azure/azure-signalr/signalr-overview)
