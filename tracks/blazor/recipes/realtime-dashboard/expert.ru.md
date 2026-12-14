---
title: "Панель реального времени — масштаб и крайние случаи"
lang: ru
track: blazor
kind: recipe
doc: expert
slug: realtime-dashboard
part: 3
tags: [blazor, real-time, background-service, channels, invoke-async, signalr]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Панель реального времени — масштаб и крайние случаи

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## Под капотом

Изменение состояния компонента строит новое дерево рендеринга, а клиенту уходит только разница. У каждого соединения (circuit) свой контекст синхронизации: `InvokeAsync` ставит работу в него, поэтому код компонента не выполняется параллельно сам с собой.

## Несколько экземпляров сервера

Singleton живёт внутри процесса. На двух экземплярах производитель запустится дважды, а вкладки разных пользователей увидят разные данные. Варианты:

- общий источник (брокер сообщений, Redis Pub/Sub, поток изменений базы), на который подписан каждый экземпляр;
- один отдельный процесс-производитель, публикующий в этот источник;
- для клиентов WebAssembly и мобильных — хаб SignalR с общей шиной (backplane) или Azure SignalR Service.

Само соединение Blazor Server требует привязки клиента к экземпляру (sticky sessions).

## Справочник

| Задача | Средство |
|---|---|
| фоновая работа | `BackgroundService` |
| период без наложения запусков | `PeriodicTimer` |
| обновить из другого потока | `InvokeAsync` + `StateHasChanged` |
| передать исключение | `DispatchExceptionAsync` |
| ограниченная очередь | `Channel.CreateBounded` |
| поток значений | `IAsyncEnumerable<T>` |
| освободить подписку | `IDisposable`, `IAsyncDisposable` |
| только в интерактивном режиме | `RendererInfo.IsInteractive`, `OnAfterRender` |

## Подвохи

### Подвох: подписка при предварительном рендеринге

Статический рендеринг тоже вызывает `OnInitialized`. Подписываться там бессмысленно, отсюда проверка `IsInteractive`.

### Подвох: необработанное исключение в `ExecuteAsync`

По умолчанию оно останавливает весь хост (`BackgroundServiceExceptionBehavior.StopHost`). Ловите ожидаемые ошибки внутри цикла.

### Подвох: долгий подписчик события

Обработчик выполняется в потоке производителя. Всё долгое уводите в `InvokeAsync` или в очередь.

### Подвох: запятая в SVG

В культуре с десятичной запятой `@value` даст `1,5`, и график сломается без всякой ошибки.

## Компромиссы и альтернативы

- **Событие или канал.** Событие проще; канал изолирует скорости производителя и потребителя.
- **Push или опрос.** Опрос таймером переживает перезапуски без подписок и достаточен при редких изменениях.
- **Blazor Server или хаб SignalR.** Хаб отдаёт данные любым клиентам, но нужен код подключения и переподключения.

## Вопросы с собеседований

**1. Зачем `InvokeAsync`?**

<details><summary>Ответ</summary>

Чтобы выполнить код в контексте синхронизации компонента.

</details>

**2. Почему источник — singleton?**

<details><summary>Ответ</summary>

Он общий для всех соединений и живёт вместе с приложением.

</details>

**3. Чем опасна подписка без отписки?**

<details><summary>Ответ</summary>

Утечка памяти и обновления удалённого компонента.

</details>

**4. Что делает `DropOldest`?**

<details><summary>Ответ</summary>

При полной очереди выбрасывает самый старый элемент.

</details>

**5. Где начинать чтение потока и почему?**

<details><summary>Ответ</summary>

В `OnAfterRender`: он не вызывается при предварительном рендеринге.

</details>

**6. Чем `PeriodicTimer` удобнее `System.Threading.Timer`?**

<details><summary>Ответ</summary>

Ожидается через `await`, поэтому обработки не накладываются.

</details>

**7. Что будет на двух экземплярах?**

<details><summary>Ответ</summary>

Два независимых производителя и разные данные.

</details>

**8. Нужен ли свой хаб в Blazor Server?**

<details><summary>Ответ</summary>

Нет: соединение уже есть.

</details>

**9. Как ограничить частоту перерисовки?**

<details><summary>Ответ</summary>

Пауза в цикле чтения или троттлинг в обработчике.

</details>

**10. Что происходит с исключением в `ExecuteAsync`?**

<details><summary>Ответ</summary>

По умолчанию останавливается хост.

</details>

## Связанные материалы

- [17 · Interactive Server изнутри](../../modules/17-interactive-server-in-depth/expert.ru.md)
- [Дорожная карта](../../overview.ru.md)

## Источники

- [Blazor SignalR guidance](https://learn.microsoft.com/aspnet/core/blazor/fundamentals/signalr?view=aspnetcore-11.0)
- [SignalR scale-out](https://learn.microsoft.com/aspnet/core/signalr/scale?view=aspnetcore-11.0)
- [Background tasks with hosted services](https://learn.microsoft.com/aspnet/core/fundamentals/host/hosted-services?view=aspnetcore-11.0)
