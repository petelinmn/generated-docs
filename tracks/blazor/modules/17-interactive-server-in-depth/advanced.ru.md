---
title: "Blazor: Interactive Server — продвинутая теория"
lang: ru
track: blazor
kind: module
doc: advanced
slug: 17-interactive-server-in-depth
part: 3
tags: [blazor, interactive-server, circuit, signalr, scaling, persistent-state]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: Interactive Server — продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## Общие данные и чужой поток

Singleton-сервис виден всем circuit-ам, поэтому через него удобно рассылать обновления:

**Код:** [`Ex02_Announcer.cs`](code/Examples/Ex02_Announcer.cs), [`Ex02_Board.razor`](code/Examples/Ex02_Board.razor)

```csharp
namespace Examples;

public sealed class Ex02_Announcer
{
    public event Action<string>? Announced;

    public void Announce(string message) => Announced?.Invoke(message);
}
```

```razor
@implements IDisposable
@inject Ex02_Announcer Announcer

<input id="text" @bind="text" />
<button id="send" @onclick="() => Announcer.Announce(text)">send to everyone</button>
<p id="last">@last</p>

@code {
    private string text = "";
    private string last = "";

    protected override void OnInitialized() => Announcer.Announced += OnAnnounced;

    // The event arrives on the sender's thread: switch to this circuit first.
    private void OnAnnounced(string message) => _ = InvokeAsync(() =>
    {
        last = message;
        StateHasChanged();
    });

    public void Dispose() => Announcer.Announced -= OnAnnounced;
}
```

Сообщение, отправленное из одной вкладки, появляется в другой. Три правила:

- событие приходит в потоке отправителя — переключайтесь через `InvokeAsync`;
- отписывайтесь в `Dispose`, иначе singleton удерживает компонент;
- данные в singleton делайте потокобезопасными.

## CircuitHandler

Обработчик получает события жизни circuit-а:

**Код:** [`Ex03_CircuitCounter.cs`](code/Examples/Ex03_CircuitCounter.cs)

```csharp
using Microsoft.AspNetCore.Components.Server.Circuits;

namespace Examples;

public sealed class CircuitStats
{
    private int open;
    private int connected;

    public int Open => open;
    public int Connected => connected;

    public void AddOpen(int delta) => Interlocked.Add(ref open, delta);
    public void AddConnected(int delta) => Interlocked.Add(ref connected, delta);
}

public sealed class Ex03_CircuitCounter(CircuitStats stats) : CircuitHandler
{
    public override Task OnCircuitOpenedAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        stats.AddOpen(1);
        return Task.CompletedTask;
    }

    public override Task OnConnectionUpAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        stats.AddConnected(1);
        return Task.CompletedTask;
    }

    public override Task OnConnectionDownAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        stats.AddConnected(-1);
        return Task.CompletedTask;
    }

    public override Task OnCircuitClosedAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        stats.AddOpen(-1);
        return Task.CompletedTask;
    }
}
```

```csharp
builder.Services.AddSingleton<CircuitStats>();
builder.Services.AddScoped<CircuitHandler, Ex03_CircuitCounter>();
```

Обработчик регистрируют как scoped, если ему нужно состояние на один circuit, и как singleton для общего. Исключение в его методах фатально для circuit-а.

## Масштабирование

- Состояние circuit-а есть только на том сервере, где он создан: при нескольких серверах нужна привязка сессии.
- Azure SignalR Service не обязателен, но берёт на себя соединения.
- Память растёт с числом вкладок: держите в компонентах только нужное для экрана.
- Нагрузочное тестирование проводите с настоящими соединениями, а не только с HTTP-запросами страницы.

## Лучшие практики

- Большие данные читайте порциями, не храните целые таблицы в полях.
- Долгие операции выполняйте вне circuit-а и присылайте результат событием.
- Метрики `aspnetcore.components.circuit.*` показывают, сколько circuit-ов открыто.

## Частые ошибки

- `StateHasChanged` из чужого потока без `InvokeAsync`.
- Подписка на singleton без отписки.
- Балансировщик без sticky sessions.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [Метрики Blazor](../13-error-handling-and-logging/expert.ru.md)

## Источники

- [Server-side hosting](https://learn.microsoft.com/aspnet/core/blazor/host-and-deploy/server?view=aspnetcore-11.0)
- [Synchronization context](https://learn.microsoft.com/aspnet/core/blazor/components/synchronization-context?view=aspnetcore-11.0)
