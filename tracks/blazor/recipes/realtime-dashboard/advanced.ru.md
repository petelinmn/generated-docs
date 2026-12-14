---
title: "Панель реального времени — готовое к работе решение"
lang: ru
track: blazor
kind: recipe
doc: advanced
slug: realtime-dashboard
part: 3
tags: [blazor, real-time, background-service, channels, invoke-async, signalr]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Панель реального времени — готовое к работе решение

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## Чего не хватает событию

Событие вызывает подписчиков по очереди в потоке производителя, а каждое уведомление ставит в очередь компонента ещё один рендеринг. Если данные идут быстрее, чем клиент успевает, очередь растёт.

Решение — своя ограниченная очередь на подписчика и чтение в собственном темпе.

## Очередь на подписчика

**Код:** [`Ex04_ChannelFeed.cs`](code/Examples/Ex04_ChannelFeed.cs)

```csharp
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Threading.Channels;

namespace Examples;

public sealed class Ex04_ChannelFeed
{
    private readonly ConcurrentDictionary<Channel<Sample>, byte> subscribers = new();

    public int Subscribers => subscribers.Count;

    public void Publish(Sample sample)
    {
        foreach (var channel in subscribers.Keys)
        {
            // Never blocks: a full queue drops its oldest item.
            channel.Writer.TryWrite(sample);
        }
    }

    public async IAsyncEnumerable<Sample> SubscribeAsync(
        int capacity = 1,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var channel = Channel.CreateBounded<Sample>(
            new BoundedChannelOptions(capacity) { FullMode = BoundedChannelFullMode.DropOldest });
        subscribers.TryAdd(channel, 0);
        try
        {
            await foreach (var sample in channel.Reader.ReadAllAsync(cancellationToken))
            {
                yield return sample;
            }
        }
        finally
        {
            subscribers.TryRemove(channel, out _);
        }
    }
}
```

`DropOldest` при ёмкости 1 оставляет только самое новое значение: панели нужно состояние сейчас, а не каждый замер. Если нужен каждый, увеличьте ёмкость и решите, что делать при переполнении.

## Страница с графиком

**Код:** [`Components/Pages/Ex05_StreamDashboard.razor`](code/Examples/Components/Pages/Ex05_StreamDashboard.razor)

```razor
@page "/stream"
@rendermode InteractiveServer
@implements IAsyncDisposable
@inject Ex04_ChannelFeed Feed
@inject TimeProvider Time

<h1>Last @Capacity values</h1>
<svg viewBox="0 0 300 100" width="600" height="200" role="img" aria-label="Recent values">
    <polyline points="@Points" fill="none" stroke="currentColor" />
</svg>
<p id="count">@history.Count</p>

@code {
    private const int Capacity = 30;
    private readonly Queue<Sample> history = new();
    private readonly CancellationTokenSource stop = new();
    private Task reading = Task.CompletedTask;

    // SVG needs a dot as the decimal separator, whatever the culture of the user.
    private string Points => string.Join(' ', history.Select((s, i) =>
        string.Create(CultureInfo.InvariantCulture, $"{i * 10},{100 - s.Value:F1}")));

    protected override void OnAfterRender(bool firstRender)
    {
        if (firstRender)
        {
            reading = ReadAsync(stop.Token);
        }
    }

    private async Task ReadAsync(CancellationToken cancellationToken)
    {
        try
        {
            await foreach (var sample in Feed.SubscribeAsync(cancellationToken: cancellationToken))
            {
                history.Enqueue(sample);
                if (history.Count > Capacity)
                {
                    history.Dequeue();
                }

                StateHasChanged();

                // At most four renders a second; newer samples replace older ones in the queue.
                await Task.Delay(TimeSpan.FromMilliseconds(250), Time, cancellationToken);
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
        }
        catch (Exception exception)
        {
            await DispatchExceptionAsync(exception);
        }
    }

    public async ValueTask DisposeAsync()
    {
        await stop.CancelAsync();
        await reading;
        stop.Dispose();
    }
}
```

Что здесь важно:

- чтение начинается в `OnAfterRender`, то есть только в интерактивном режиме;
- цикл выполняется в контексте компонента, поэтому `InvokeAsync` не нужен;
- `DisposeAsync` отменяет чтение и дожидается его конца;
- неожиданное исключение передаётся через `DispatchExceptionAsync` и попадает в обычную обработку ошибок.

При периоде производителя 100 мс за 3 секунды график перерисовался 11 раз вместо 30.

## Лучшие практики

- Один производитель на приложение, а не на пользователя.
- Ограничивайте историю, которую хранит компонент: она умножается на число вкладок.
- Числа в атрибутах SVG и CSS форматируйте с `CultureInfo.InvariantCulture`.
- Показывайте время последнего обновления, чтобы замершая панель была заметна.

## Частые ошибки

- Неограниченная очередь (`CreateUnbounded`) для медленных клиентов.
- `async void` в обработчике события: исключение уронит процесс или потеряется.
- Отмена без ожидания задачи: цикл обращается к уже удалённым ресурсам.

## Связанные материалы

- [Экспертное решение](expert.ru.md)
- [15 · Производительность рендеринга](../../modules/15-rendering-performance/advanced.ru.md)

## Источники

- [Channels](https://learn.microsoft.com/dotnet/core/extensions/channels)
- [Component disposal](https://learn.microsoft.com/aspnet/core/blazor/components/component-disposal?view=aspnetcore-11.0)
- [Component rendering](https://learn.microsoft.com/aspnet/core/blazor/components/rendering?view=aspnetcore-11.0)
