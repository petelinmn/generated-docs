---
title: "Blazor: тестирование — продвинутая теория"
lang: ru
track: blazor
kind: module
doc: advanced
slug: 14-testing-bunit
part: 2
tags: [blazor, testing, bunit, xunit, playwright, test-doubles]
versions: ".NET 11, bUnit 2.15.2, xUnit v3 4.0.4"
status: draft
updated: 2026-12-14
---

# Blazor: тестирование — продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## Сервисы и асинхронные состояния

Компонент, который грузит данные, имеет несколько состояний: загрузка, ошибка, пусто, данные.

**Код:** [`Product.cs`](code/Examples/Product.cs), [`ProductList.razor`](code/Examples/ProductList.razor)

```csharp
namespace Examples;

public record Product(int Id, string Name);

public interface IProductApi
{
    Task<IReadOnlyList<Product>> GetAsync(CancellationToken cancellationToken = default);
}
```

```razor
@inject IProductApi Api
@inject NavigationManager Navigation

@if (error is not null)
{
    <p class="error">@error</p>
}
else if (products is null)
{
    <p class="loading">Loading…</p>
}
else if (products.Count == 0)
{
    <p class="empty">Nothing found</p>
}
else
{
    <ul>
        @foreach (var product in products)
        {
            <li @key="product.Id"><button @onclick="() => Open(product)">@product.Name</button></li>
        }
    </ul>
}

@code {
    private IReadOnlyList<Product>? products;
    private string? error;

    protected override async Task OnInitializedAsync()
    {
        try
        {
            products = await Api.GetAsync();
        }
        catch (HttpRequestException)
        {
            error = "The catalogue is unavailable";
        }
    }

    private void Open(Product product) => Navigation.NavigateTo($"products/{product.Id}");
}
```

Подделку с `TaskCompletionSource` тест «отпускает» сам, поэтому состояние загрузки можно проверить без таймеров:

**Код:** [`Ex02_ProductListTests.cs`](code/Examples/Ex02_ProductListTests.cs)

```csharp
using Bunit.TestDoubles;
using Microsoft.Extensions.DependencyInjection;

namespace Examples;

public sealed class Ex02_ProductListTests : BunitContext
{
    private sealed class FakeApi : IProductApi
    {
        public TaskCompletionSource<IReadOnlyList<Product>> Response { get; } = new();
        public Task<IReadOnlyList<Product>> GetAsync(CancellationToken cancellationToken) => Response.Task;
    }

    private readonly FakeApi api = new();

    public Ex02_ProductListTests() => Services.AddSingleton<IProductApi>(api);

    [Fact]
    public void Shows_loading_and_then_data()
    {
        var cut = Render<ProductList>();
        cut.Find(".loading");

        // The test decides when the "server" answers.
        api.Response.SetResult([new Product(7, "Tea")]);

        cut.WaitForAssertion(() => Assert.Equal("Tea", cut.Find("li").TextContent));
    }

    [Fact]
    public void Shows_an_error_when_the_service_fails()
    {
        api.Response.SetException(new HttpRequestException("down"));

        var cut = Render<ProductList>();

        cut.WaitForElement(".error");
    }

    [Fact]
    public void Opens_the_product_page()
    {
        api.Response.SetResult([new Product(7, "Tea")]);
        var cut = Render<ProductList>();
        var navigation = Services.GetRequiredService<BunitNavigationManager>();

        cut.Find("li button").Click();

        Assert.EndsWith("/products/7", navigation.Uri);
    }
}
```

`WaitForAssertion` и `WaitForElement` повторяют проверку после каждого рендера, пока она не пройдёт или не истечёт тайм-аут (по умолчанию одна секунда). Навигацию проверяют через `BunitNavigationManager`.

## JavaScript

По умолчанию `JSInterop` работает в режиме `Strict`: любой незапланированный вызов — исключение.

**Код:** [`CopyLink.razor`](code/Examples/CopyLink.razor), [`Ex03_JsInteropTests.cs`](code/Examples/Ex03_JsInteropTests.cs)

```razor
@implements IAsyncDisposable
@inject IJSRuntime JS

<button @onclick="CopyAsync">@label</button>

@code {
    [Parameter, EditorRequired] public string Url { get; set; } = "";

    private IJSObjectReference? module;
    private string label = "Copy";

    private async Task CopyAsync()
    {
        module ??= await JS.InvokeAsync<IJSObjectReference>("import", "./clipboard.js");
        label = await module.InvokeAsync<bool>("copy", Url) ? "Copied" : "Failed";
    }

    public async ValueTask DisposeAsync()
    {
        if (module is not null)
        {
            await module.DisposeAsync();
        }
    }
}
```

```csharp
namespace Examples;

public sealed class Ex03_JsInteropTests : BunitContext
{
    [Fact]
    public void Copies_through_the_module()
    {
        var module = JSInterop.SetupModule("./clipboard.js");
        module.Setup<bool>("copy", "https://example.com").SetResult(true);

        var cut = Render<CopyLink>(p => p.Add(c => c.Url, "https://example.com"));
        cut.Find("button").Click();

        cut.WaitForAssertion(() => Assert.Equal("Copied", cut.Find("button").TextContent));
        module.VerifyInvoke("copy");
    }
}
```

`JSInterop.Mode = JSRuntimeMode.Loose` разрешает незапланированные вызовы и возвращает значения по умолчанию. Это удобно, но скрывает ошибки: в примере выше кнопка покажет `Failed`.

## Авторизация и заглушки компонентов

**Код:** [`AdminPanel.razor`](code/Examples/AdminPanel.razor), [`Dashboard.razor`](code/Examples/Dashboard.razor), [`Chart.razor`](code/Examples/Chart.razor), [`Ex04_DoublesTests.cs`](code/Examples/Ex04_DoublesTests.cs)

```razor
<AuthorizeView Roles="admin">
    <Authorized><button>Delete all</button></Authorized>
    <NotAuthorized><p>Read only</p></NotAuthorized>
</AuthorizeView>
```

```razor
<h1>Sales</h1>
<Chart Title="Revenue" />
```

```razor
@inject IJSRuntime JS

<canvas></canvas>

@code {
    [Parameter] public string Title { get; set; } = "";

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            await JS.InvokeVoidAsync("chart.draw", Title);
        }
    }
}
```

```csharp
using Bunit.TestDoubles;

namespace Examples;

public sealed class Ex04_DoublesTests : BunitContext
{
    [Fact]
    public void An_admin_sees_the_button()
    {
        var auth = AddAuthorization();
        auth.SetAuthorized("alice");
        auth.SetRoles("admin");

        var cut = RenderPanel();

        cut.Find("button");
    }

    [Fact]
    public void A_guest_sees_text_only()
    {
        AddAuthorization();

        var cut = RenderPanel();

        Assert.Empty(cut.FindAll("button"));
    }

    [Fact]
    public void The_chart_is_replaced_by_a_stub()
    {
        ComponentFactories.AddStub<Chart>();

        var cut = Render<Dashboard>();

        var chart = cut.FindComponent<Stub<Chart>>();
        Assert.Equal("Revenue", chart.Instance.Parameters.Get(c => c.Title));
    }

    private IRenderedComponent<AdminPanel> RenderPanel() => Render<AdminPanel>();
}
```

- `AddAuthorization()` подменяет службы авторизации; `SetAuthorized`, `SetRoles`, `SetPolicies`, `SetClaims` задают пользователя.
- `ComponentFactories.AddStub<Chart>()` заменяет дочерний компонент пустышкой и сохраняет переданные ему параметры.

## Лучшие практики

- Проверяйте поведение, которое видит пользователь, а не приватные поля.
- Один тест — один сценарий.
- Время подменяйте через `TimeProvider` (см. [упражнение 2](exercises.ru.md)).
- Подделку, нужную многим тестам, регистрируйте в конструкторе класса.

## Частые ошибки

- Регистрировать сервис после первого `Render`: после него контейнер зафиксирован.
- Проверять асинхронный результат обычным `Assert` сразу после клика.
- Оставить `Loose` на весь набор тестов.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [Заглушки и моки в C#](../../../csharp/modules/16-testing-unit/advanced.ru.md)

## Источники

- [bUnit: services](https://bunit.dev/docs/providing-input/inject-services-into-components.html)
- [bUnit: JSInterop](https://bunit.dev/docs/test-doubles/emulating-ijsruntime.html)
- [bUnit: authentication and authorization](https://bunit.dev/docs/test-doubles/auth.html)
- [bUnit: component stubs](https://bunit.dev/docs/providing-input/substituting-components.html)
