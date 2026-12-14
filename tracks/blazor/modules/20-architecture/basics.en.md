---
title: "Blazor: architecture — basics"
lang: en
track: blazor
kind: module
doc: basics
slug: 20-architecture
part: 3
tags: [blazor, architecture, mvvm, state-management, modularity, clean-architecture]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: architecture — basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

> Prerequisites: [dependency injection](../09-dependency-injection-and-state/basics.en.md).

## Why it matters

A component that reads the database, computes and draws is hard to check and impossible to move to another render mode.

## Who is responsible for what

| Part | Responsibility | What it does not have |
|---|---|---|
| Component | markup, events | SQL, business rules |
| Application service | scenarios, permissions | markup |
| Domain model | rules | knowledge of Blazor |
| Data access | database or API | knowledge of the screen |

## A contract between UI and data

**Code:** [`Ex01_Orders.cs`](code/Examples/Ex01_Orders.cs), [`Ex01_OrderList.razor`](code/Examples/Ex01_OrderList.razor)

```csharp
namespace Examples;

public sealed record Order(int Id, string Customer, decimal Total);

public interface IOrderSource
{
    // On the server this reads the database, in the browser it calls the API.
    Task<IReadOnlyList<Order>> GetAsync(CancellationToken cancellationToken = default);
}

public sealed class InMemoryOrderSource : IOrderSource
{
    public Task<IReadOnlyList<Order>> GetAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<Order>>([new(1, "Ann", 30), new(2, "Bob", 70)]);
}
```

```razor
@inject IOrderSource Source

@if (orders is null)
{
    <p>Loading…</p>
}
else
{
    <ul>
        @foreach (var order in orders)
        {
            <li @key="order.Id">@order.Customer: @order.Total</li>
        }
    </ul>
}

@code {
    private IReadOnlyList<Order>? orders;

    protected override async Task OnInitializedAsync() => orders = await Source.GetAsync();
}
```

`Ex01_OrderList` works the same on the server and in the browser: each host registers its own implementation.

```csharp
builder.Services.AddScoped<IOrderSource, InMemoryOrderSource>();
```

## Project structure

```text
Shop.sln
├── Shop            server: endpoints, data access, host
├── Shop.Client     WebAssembly components and API clients
└── Shop.Shared     contracts and DTOs used by both
```

Inside a project group by features (`Features/Orders/…`), not by kinds of files.

## Beginner mistakes

- A `DbContext` right in a component of an application that may move to WebAssembly.
- The same classes for the database and for the screen.
- A `Services` folder with a hundred unrelated classes.

## Related materials

- [Advanced](advanced.en.md)
- [C#: architecture](../../../csharp/modules/21-architecture/overview.en.md)

## Sources

- [Project structure](https://learn.microsoft.com/aspnet/core/blazor/project-structure?view=aspnetcore-11.0)
- [Call a web API](https://learn.microsoft.com/aspnet/core/blazor/call-web-api?view=aspnetcore-11.0)
