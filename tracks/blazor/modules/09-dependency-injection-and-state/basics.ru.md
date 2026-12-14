---
title: "Blazor: DI и состояние — базовая теория"
lang: ru
track: blazor
kind: module
doc: basics
slug: 09-dependency-injection-and-state
part: 2
tags: [blazor, dependency-injection, state-management, persistent-state, prerendering]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: DI и состояние — базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

**Пререквизиты:** [05 · Жизненный цикл](../05-lifecycle/basics.ru.md) · **Время:** ~1,5 ч

## Зачем это нужно

Корзину в шапке и кнопку «добавить» на странице разделяют много уровней дерева. Передавать состояние параметрами неудобно.

## Внедрение

```razor
@inject CartState Cart
```

```csharp
builder.Services.AddScoped<CartState>();
```

## Времена жизни

| Регистрация | Static SSR | Interactive Server | WebAssembly |
|---|---|---|---|
| `Singleton` | общий на сервер | общий на сервер | один на вкладку |
| `Scoped` | на HTTP-запрос | на circuit (вкладку) | один на вкладку |
| `Transient` | на каждое получение | на каждое получение | на каждое получение |

## Контейнер состояния

**Код:** [`CartState.cs`](code/Examples/CartState.cs), [`Ex01_CartBadge.razor`](code/Examples/Ex01_CartBadge.razor), [`Ex01_AddButton.razor`](code/Examples/Ex01_AddButton.razor)

```csharp
namespace Examples;

public sealed class CartState
{
    private readonly List<string> items = [];

    public IReadOnlyList<string> Items => items;

    public event Action? Changed;

    public void Add(string item)
    {
        items.Add(item);
        Changed?.Invoke();
    }
}
```

```razor
@implements IDisposable
@inject CartState Cart

<span class="badge">@Cart.Items.Count</span>

@code {
    protected override void OnInitialized() => Cart.Changed += Refresh;

    // The change may come from any thread, so go through the dispatcher.
    private void Refresh() => _ = InvokeAsync(StateHasChanged);

    public void Dispose() => Cart.Changed -= Refresh;
}
```

```razor
@inject CartState Cart

<button @onclick="() => Cart.Add(Item)">add @Item</button>

@code {
    [Parameter, EditorRequired] public string Item { get; set; } = "";
}
```

Сервис хранит данные и сообщает об изменениях. Подписчик перерисовывается и обязательно отписывается в `Dispose`.

## Ошибки новичка

- ❌ `AddSingleton<CartState>()` на сервере → ✅ корзина станет общей для всех посетителей: `AddScoped`.
- ❌ Подписаться и не отписаться → ✅ `IDisposable`.
- ❌ Менять список и ждать перерисовки других компонентов → ✅ событие.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [C#: DI](../../../csharp/modules/13-di-config-logging/overview.ru.md)

## Источники

- [Dependency injection](https://learn.microsoft.com/aspnet/core/blazor/fundamentals/dependency-injection?view=aspnetcore-11.0)
- [State management](https://learn.microsoft.com/aspnet/core/blazor/state-management/?view=aspnetcore-11.0)
