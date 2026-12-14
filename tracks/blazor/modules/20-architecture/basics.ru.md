---
title: "Blazor: архитектура — базовая теория"
lang: ru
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

# Blazor: архитектура — базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

> Пререквизиты: [внедрение зависимостей](../09-dependency-injection-and-state/basics.ru.md).

## Зачем это нужно

Компонент, который сам ходит в базу, считает и рисует, трудно проверить и невозможно перенести в другой режим рендеринга.

## Что за что отвечает

| Часть | Обязанность | Чего в ней нет |
|---|---|---|
| Компонент | разметка, события | SQL, бизнес-правила |
| Сервис приложения | сценарии, права | разметка |
| Модель предметной области | правила | знание о Blazor |
| Доступ к данным | база или API | знание об экране |

## Контракт между интерфейсом и данными

**Код:** [`Ex01_Orders.cs`](code/Examples/Ex01_Orders.cs), [`Ex01_OrderList.razor`](code/Examples/Ex01_OrderList.razor)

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

`Ex01_OrderList` одинаково работает на сервере и в браузере: каждый хост регистрирует свою реализацию.

```csharp
builder.Services.AddScoped<IOrderSource, InMemoryOrderSource>();
```

## Структура проектов

```text
Shop.sln
├── Shop            server: endpoints, data access, host
├── Shop.Client     WebAssembly components and API clients
└── Shop.Shared     contracts and DTOs used by both
```

Внутри проекта группируйте по фичам (`Features/Orders/…`), а не по видам файлов.

## Ошибки новичка

- `DbContext` прямо в компоненте приложения, которое может перейти на WebAssembly.
- Одни и те же классы для базы и для экрана.
- Папка `Services` на сотню несвязанных классов.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [C#: архитектура](../../../csharp/modules/21-architecture/overview.ru.md)

## Источники

- [Project structure](https://learn.microsoft.com/aspnet/core/blazor/project-structure?view=aspnetcore-11.0)
- [Call a web API](https://learn.microsoft.com/aspnet/core/blazor/call-web-api?view=aspnetcore-11.0)
