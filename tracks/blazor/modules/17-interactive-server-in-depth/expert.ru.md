---
title: "Blazor: Interactive Server — экспертная теория"
lang: ru
track: blazor
kind: module
doc: expert
slug: 17-interactive-server-in-depth
part: 3
tags: [blazor, interactive-server, circuit, signalr, scaling, persistent-state]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: Interactive Server — экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## Под капотом

У каждого circuit-а есть свой контекст синхронизации: код его компонентов выполняется по очереди, но в разных потоках пула. Сервер отправляет пакеты изменений и ждёт подтверждений; неподтверждённых может накопиться не больше заданного числа, дальше рендеринг приостанавливается. Входящие сообщения — события и вызовы из JavaScript — проходят через цепочку `CircuitHandler`:

**Код:** [`Ex04_ActivityTimer.cs`](code/Examples/Ex04_ActivityTimer.cs)

```csharp
using System.Diagnostics;
using Microsoft.AspNetCore.Components.Server.Circuits;
using Microsoft.Extensions.Logging;

namespace Examples;

public sealed class Ex04_ActivityTimer(ILogger<Ex04_ActivityTimer> logger) : CircuitHandler
{
    public override Func<CircuitInboundActivityContext, Task> CreateInboundActivityHandler(
        Func<CircuitInboundActivityContext, Task> next) => async context =>
    {
        var started = Stopwatch.GetTimestamp();
        await next(context);
        var elapsed = Stopwatch.GetElapsedTime(started);
        if (elapsed > TimeSpan.FromMilliseconds(100))
        {
            logger.LogWarning("Slow activity in circuit {CircuitId}: {Elapsed}", context.Circuit.Id, elapsed);
        }
    };
}
```

## Пауза и возобновление

Circuit можно приостановить из JavaScript: состояние сохраняется, а память сервера освобождается.

```javascript
await Blazor.pauseCircuit();
// later
await Blazor.resumeCircuit();
```

После возобновления создаётся новый circuit, инициализированный сохранённым состоянием: восстанавливаются свойства с `[PersistentState]` и зарегистрированные сервисы. Восстановление не гарантировано, а полная перезагрузка страницы состояние теряет. В .NET 11 паузу скрытой вкладки может включать пакет `Microsoft.AspNetCore.Components.Server.AutoPause` (`AddAutoPause`, задержка по умолчанию 2 минуты).

## Справочник

Значения по умолчанию в .NET 11:

| Настройка `CircuitOptions` | Значение |
|---|---|
| `DisconnectedCircuitRetentionPeriod` | 3 минуты |
| `DisconnectedCircuitMaxRetained` | 100 |
| `JSInteropDefaultCallTimeout` | 1 минута |
| `MaxBufferedUnacknowledgedRenderBatches` | 10 |
| `PersistedCircuitInMemoryMaxRetained` | 1000 |
| `PersistedCircuitInMemoryRetentionPeriod` | 2 часа |
| `PersistedCircuitDistributedRetentionPeriod` | 8 часов |

| Настройка SignalR | Значение |
|---|---|
| `MaximumReceiveMessageSize` | 32 КБ |
| `ClientTimeoutInterval` | 30 секунд |
| `KeepAliveInterval` | 15 секунд |
| `HandshakeTimeout` | 15 секунд |

Интервал ожидания должен быть не меньше двух интервалов keep-alive.

## Подвохи

### Подвох: большое значение из JavaScript

Одно входящее сообщение ограничено 32 КБ. Большие данные из JavaScript передавайте потоком (`IJSStreamReference`), а не строкой.

### Подвох: тяжёлый обработчик блокирует вкладку

Пока обработчик занят синхронной работой, остальные события этого circuit-а ждут в очереди.

### Подвох: `[PersistentState]` и файловое поле

Привязка `<input type="file">` к такому свойству приводит к ошибке, завершающей circuit; сохраняйте имя файла отдельным свойством.

### Подвох: scoped — это не «на запрос»

Scoped-сервис живёт весь circuit. `DbContext`, созданный так, будет использоваться очень долго: берите `IDbContextFactory<TContext>`.

## Компромиссы и альтернативы

- **Долгое хранение отключённых circuit-ов** удобно пользователю, но держит память.
- **Пауза** экономит память ценой пересоздания компонентов.
- **WebAssembly или Auto** снимают нагрузку с сервера, но требуют API.

## Вопросы с собеседований

**1. Что такое circuit?**

<details><summary>Ответ</summary>

Состояние одной интерактивной вкладки на сервере и её соединение.

</details>

**2. Сколько ждёт отключённый circuit?**

<details><summary>Ответ</summary>

По умолчанию 3 минуты (и не более 100 таких).

</details>

**3. Что переживает паузу?**

<details><summary>Ответ</summary>

Только сохранённое: `[PersistentState]` и зарегистрированные сервисы.

</details>

**4. Зачем sticky sessions?**

<details><summary>Ответ</summary>

Circuit существует на конкретном сервере.

</details>

**5. Как обновить компонент из фонового события?**

<details><summary>Ответ</summary>

Через `InvokeAsync` и `StateHasChanged`.

</details>

**6. Почему `DbContext` как scoped — проблема?**

<details><summary>Ответ</summary>

Он живёт весь circuit и может использоваться параллельно.

</details>

**7. Как посчитать активные сеансы?**

<details><summary>Ответ</summary>

`CircuitHandler` или метрики circuit-ов.

</details>

**8. Что ограничивает `MaximumReceiveMessageSize`?**

<details><summary>Ответ</summary>

Размер одного входящего сообщения hub-а; по умолчанию 32 КБ.

</details>

**9. Выполняются ли два обработчика одного circuit-а параллельно?**

<details><summary>Ответ</summary>

Нет в смысле потоков: но между `await` они могут чередоваться.

</details>

**10. Что происходит с singleton-подпиской после закрытия вкладки?**

<details><summary>Ответ</summary>

Без отписки компонент и его состояние остаются в памяти.

</details>

## Связанные материалы

- Дальше: 18 · Безопасность — в [дорожной карте](../../overview.ru.md)
- [C#: многопоточность](../../../csharp/modules/18-concurrency/expert.ru.md)

## Источники

- [SignalR guidance](https://learn.microsoft.com/aspnet/core/blazor/fundamentals/signalr?view=aspnetcore-11.0)
- [Server-side state management](https://learn.microsoft.com/aspnet/core/blazor/state-management/server?view=aspnetcore-11.0)
- [`CircuitOptions`](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.server.circuitoptions)
