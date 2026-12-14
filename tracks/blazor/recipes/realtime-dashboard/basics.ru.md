---
title: "Панель реального времени — минимальное решение"
lang: ru
track: blazor
kind: recipe
doc: basics
slug: realtime-dashboard
part: 3
tags: [blazor, real-time, background-service, channels, invoke-async, signalr]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Панель реального времени — минимальное решение

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

> Пререквизиты: [жизненный цикл](../../modules/05-lifecycle/basics.ru.md).

## Из чего состоит

```mermaid
flowchart LR
    P["BackgroundService"] --> F["Singleton feed"]
    F --> C1["Component, tab 1"]
    F --> C2["Component, tab 2"]
    C1 --> B1["Browser"]
    C2 --> B2["Browser"]
```

Запуск из папки `code/Examples`: `dotnet run`, страницы `/` и `/stream`.

## Источник

**Код:** [`Ex01_MetricsFeed.cs`](code/Examples/Ex01_MetricsFeed.cs)

```csharp
namespace Examples;

public sealed record Sample(long Tick, double Value);

public sealed class Ex01_MetricsFeed(ILogger<Ex01_MetricsFeed> logger)
{
    public event Action<Sample>? Published;

    public Sample? Latest { get; private set; }

    public int Subscribers => Published?.GetInvocationList().Length ?? 0;

    public void Publish(Sample sample)
    {
        Latest = sample;

        // One failing subscriber must not stop the others, nor the producer.
        foreach (var handler in Delegate.EnumerateInvocationList(Published))
        {
            try
            {
                handler(sample);
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "A subscriber failed");
            }
        }
    }
}
```

## Производитель

**Код:** [`Ex02_Producer.cs`](code/Examples/Ex02_Producer.cs)

```csharp
namespace Examples;

public sealed class Ex02_Producer(
    Ex01_MetricsFeed feed,
    Ex04_ChannelFeed channels,
    TimeProvider time,
    IConfiguration configuration) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var period = TimeSpan.FromMilliseconds(configuration.GetValue("PeriodMilliseconds", 1000));
        using var timer = new PeriodicTimer(period, time);
        for (long tick = 1; await timer.WaitForNextTickAsync(stoppingToken); tick++)
        {
            // A wave instead of real measurements keeps the example predictable.
            var sample = new Sample(tick, 50 + 40 * Math.Sin(tick / 5.0));
            feed.Publish(sample);
            channels.Publish(sample);
        }
    }
}
```

## Страница

**Код:** [`Components/Pages/Ex03_EventDashboard.razor`](code/Examples/Components/Pages/Ex03_EventDashboard.razor)

```razor
@page "/"
@rendermode InteractiveServer
@implements IDisposable
@inject Ex01_MetricsFeed Feed

<h1>Live value</h1>
<p id="value">@(sample is null ? "waiting" : sample.Value.ToString("F1", CultureInfo.InvariantCulture))</p>
<p id="tick">@sample?.Tick</p>

@code {
    private Sample? sample;

    protected override void OnInitialized()
    {
        sample = Feed.Latest;

        // During prerendering there is nobody to update.
        if (RendererInfo.IsInteractive)
        {
            Feed.Published += OnSample;
        }
    }

    private void OnSample(Sample next) =>
        _ = InvokeAsync(() =>
        {
            sample = next;
            StateHasChanged();
        });

    public void Dispose() => Feed.Published -= OnSample;
}
```

## Приложение

**Код:** [`Program.cs`](code/Examples/Program.cs)

```csharp
using Examples;
using Examples.Components;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<Ex01_MetricsFeed>();
builder.Services.AddSingleton<Ex04_ChannelFeed>();
builder.Services.AddHostedService<Ex02_Producer>();

var app = builder.Build();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
// Shows that subscriptions are released when pages are closed.
app.MapGet("/stats", (Ex01_MetricsFeed events, Ex04_ChannelFeed channels) =>
    new { events = events.Subscribers, channels = channels.Subscribers });
app.Run();
```

## Что происходит

| Действие | Наблюдение (период 100 мс) |
|---|---|
| предварительный рендеринг (prerendering) | показано последнее значение, подписок нет |
| две вкладки | оба значения совпадают, `/stats` показывает 2 подписки |
| вкладки закрыты | подписок 0 |

## Ошибки новичка

- `StateHasChanged` прямо из обработчика: вызов идёт не из контекста компонента, и будет исключение.
- Нет отписки: singleton держит компонент в памяти.
- Производитель внутри компонента: свой таймер на каждую вкладку.

## Связанные материалы

- [Продвинутое решение](advanced.ru.md)

## Источники

- [Synchronization context](https://learn.microsoft.com/aspnet/core/blazor/components/synchronization-context?view=aspnetcore-11.0)
- [Background tasks with hosted services](https://learn.microsoft.com/aspnet/core/fundamentals/host/hosted-services?view=aspnetcore-11.0)
