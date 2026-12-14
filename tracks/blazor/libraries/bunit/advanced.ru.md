---
title: "bUnit — продвинутая теория"
lang: ru
track: blazor
kind: library
doc: advanced
slug: bunit
part: 2
tags: [blazor, bunit, testing, test-doubles, semantic-comparison]
versions: ".NET 11, bUnit 2.15.2, xUnit v3 4.0.4"
status: draft
updated: 2026-12-14
---

# bUnit — продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## HTTP

Для `HttpClient` достаточно своего `HttpMessageHandler`:

**Код:** [`Rates.razor`](code/Examples/Rates.razor), [`Ex03_HttpTests.cs`](code/Examples/Ex03_HttpTests.cs)

```razor
@inject HttpClient Http

<p id="rate">@(rate?.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? "…")</p>

@code {
    private decimal? rate;

    protected override async Task OnInitializedAsync() =>
        rate = (await Http.GetFromJsonAsync<Rate>("rates/eur"))?.Value;

    public sealed record Rate(decimal Value);
}
```

```csharp
using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;

namespace Examples;

public sealed class Ex03_HttpTests : BunitContext
{
    private sealed class FakeHandler : HttpMessageHandler
    {
        public List<string> Requests { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Requests.Add(request.RequestUri!.PathAndQuery);
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = JsonContent.Create(new Rates.Rate(1.25m))
            });
        }
    }

    [Fact]
    public void Shows_the_rate_from_the_api()
    {
        var handler = new FakeHandler();
        Services.AddSingleton(new HttpClient(handler) { BaseAddress = new Uri("http://api/") });

        var cut = Render<Rates>();

        cut.WaitForAssertion(() => Assert.Equal("1.25", cut.Find("#rate").TextContent));
        Assert.Equal(["/rates/eur"], handler.Requests);
    }
}
```

Тест проверяет и результат на экране, и то, какой запрос ушёл.

## Сохранённое состояние

Компонент сохраняет состояние prerendering через `PersistentComponentState`:

**Код:** [`Visits.razor`](code/Examples/Visits.razor)

```razor
@implements IDisposable
@inject PersistentComponentState State

<p id="count">@count</p>

@code {
    private int count;
    private PersistingComponentStateSubscription subscription;

    protected override void OnInitialized()
    {
        count = State.TryTakeFromJson<int>("visits", out var saved) ? saved : 1;
        subscription = State.RegisterOnPersisting(() =>
        {
            State.PersistAsJson("visits", count);
            return Task.CompletedTask;
        });
    }

    public void Dispose() => subscription.Dispose();
}
```

Тест подкладывает сохранённое значение, а затем имитирует конец prerendering:

**Код:** [`Ex04_EnvironmentTests.cs`](code/Examples/Ex04_EnvironmentTests.cs), [`Disposable.razor`](code/Examples/Disposable.razor), [`Where.razor`](code/Examples/Where.razor)

```csharp
using Bunit.TestDoubles;
using Microsoft.AspNetCore.Components;

namespace Examples;

public sealed class Ex04_EnvironmentTests : BunitContext
{
    [Fact]
    public async Task Disposing_the_components_is_part_of_the_test()
    {
        // After disposal cut.Instance throws, so the reference is taken first.
        var component = Render<Disposable>().Instance;

        await DisposeComponentsAsync();

        Assert.True(component.Disposed);
    }

    [Fact]
    public void Persisted_state_can_be_supplied()
    {
        var state = AddBunitPersistentComponentState();
        state.Persist("visits", 42);

        var cut = Render<Visits>();

        Assert.Equal("42", cut.Find("#count").TextContent);

        // Play the end of prerendering and read what the component saved.
        state.TriggerOnPersisting();
        Assert.True(state.TryTake<int>("visits", out var saved));
        Assert.Equal(42, saved);
    }

    [Fact]
    public void The_renderer_info_is_set_by_the_test()
    {
        SetRendererInfo(new RendererInfo("Server", isInteractive: false));

        var cut = Render<Where>();

        cut.MarkupMatches("<p>static</p>");
    }
}
```

```razor
@implements IDisposable

@code {
    public bool Disposed { get; private set; }
    public void Dispose() => Disposed = true;
}
```

```razor
<p>@(RendererInfo.IsInteractive ? "interactive" : "static")</p>
```

`DisposeComponentsAsync` проверяет очистку, `SetRendererInfo` задаёт режим.

## Лучшие практики

- Общую настройку выносите в базовый класс теста ([упражнение 1](exercises.ru.md)).
- Проверяйте вызовы через `JSInterop.Invocations`.
- Нестабильные атрибуты игнорируйте точечно, а не всю разметку.

## Частые ошибки

- Обращение к `cut.Instance` после удаления компонента.
- Настоящий `HttpClient` в тесте.
- Один `BunitContext` на несколько тестов.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [Внедрение зависимостей](../../modules/09-dependency-injection-and-state/overview.ru.md)

## Источники

- [Mocking HttpClient](https://bunit.dev/docs/test-doubles/mocking-httpclient.html)
- [Awaiting async state](https://bunit.dev/docs/interaction/awaiting-async-state.html)
