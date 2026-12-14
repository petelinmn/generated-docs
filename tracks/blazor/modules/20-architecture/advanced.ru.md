---
title: "Blazor: архитектура — продвинутая теория"
lang: ru
track: blazor
kind: module
doc: advanced
slug: 20-architecture
part: 3
tags: [blazor, architecture, mvvm, state-management, modularity, clean-architecture]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: архитектура — продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## Модель представления

Модель представления (view model) держит состояние экрана и его расчёты в обычном классе:

**Код:** [`Ex02_OrdersViewModel.cs`](code/Examples/Ex02_OrdersViewModel.cs), [`Ex02_OrdersScreen.razor`](code/Examples/Ex02_OrdersScreen.razor)

```csharp
namespace Examples;

public sealed class Ex02_OrdersViewModel(IOrderSource source)
{
    private IReadOnlyList<Order> all = [];

    public decimal Minimum { get; set; }
    public IEnumerable<Order> Visible => all.Where(o => o.Total >= Minimum);
    public decimal VisibleTotal => Visible.Sum(o => o.Total);

    public async Task LoadAsync(CancellationToken cancellationToken = default) =>
        all = await source.GetAsync(cancellationToken);
}
```

```razor
@inject Ex02_OrdersViewModel Model

<input id="minimum" type="number" @bind="Model.Minimum" />
<p id="total">Total: @Model.VisibleTotal</p>
<ul>
    @foreach (var order in Model.Visible)
    {
        <li @key="order.Id">@order.Customer</li>
    }
</ul>

@code {
    protected override Task OnInitializedAsync() => Model.LoadAsync();
}
```

Её проверяют обычным модульным тестом без рендерера. Регистрируйте как transient: scoped-экземпляр жил бы весь circuit и показывал старые фильтры.

## Однонаправленный поток

Когда одно состояние меняют из многих мест, полезно свести изменения к действиям:

**Код:** [`Ex03_Store.cs`](code/Examples/Ex03_Store.cs), [`Ex03_Cart.razor`](code/Examples/Ex03_Cart.razor)

```csharp
namespace Examples;

public sealed record CartState(IReadOnlyList<string> Items)
{
    public static readonly CartState Empty = new([]);
}

public abstract record CartAction;
public sealed record Add(string Item) : CartAction;
public sealed record Clear : CartAction;

public sealed class CartStore
{
    public CartState State { get; private set; } = CartState.Empty;
    public event Action? Changed;

    public void Dispatch(CartAction action)
    {
        var next = Reduce(State, action);
        if (!ReferenceEquals(next, State))
        {
            State = next;
            Changed?.Invoke();
        }
    }

    // A pure function: the same state and action always give the same result.
    public static CartState Reduce(CartState state, CartAction action) => action switch
    {
        Add add => new([.. state.Items, add.Item]),
        Clear when state.Items.Count > 0 => CartState.Empty,
        _ => state
    };
}
```

```razor
@implements IDisposable
@inject CartStore Store

<button id="add" @onclick='() => Store.Dispatch(new Add("tea"))'>add tea</button>
<button id="clear" @onclick="() => Store.Dispatch(new Clear())">clear</button>
<p id="count">items: @Store.State.Items.Count</p>

@code {
    protected override void OnInitialized() => Store.Changed += StateHasChanged;

    public void Dispose() => Store.Changed -= StateHasChanged;
}
```

- состояние неизменяемо, поэтому изменение видно по новой ссылке;
- `Reduce` — чистая функция, её легко проверять;
- компонент подписывается на `Changed` и отписывается в `Dispose`.

`Changed` здесь вызывается в потоке того, кто отправил действие. Если действие приходит из фоновой задачи, подписчик должен переключиться через `InvokeAsync`.

## Что выбрать

| Подход | Когда |
|---|---|
| Поля компонента | состояние одного экрана |
| Контейнер состояния с событием | несколько компонентов, мало операций |
| Действия и reducer | много источников изменений, нужна история |
| Готовая библиотека (Fluxor и другие) | большой проект с договорённостями команды |

## Лучшие практики

- Зависимости направляйте внутрь: интерфейс знает о сервисах, сервисы не знают об интерфейсе.
- Права проверяйте в сервисе ([безопасность](../18-security/advanced.ru.md)).
- Для `DbContext` на сервере используйте фабрику.

## Частые ошибки

- View model, ссылающаяся на компонент.
- Изменяемое состояние в хранилище: компоненты не замечают изменений.
- Статические поля для состояния пользователя.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [Состояние](../09-dependency-injection-and-state/advanced.ru.md)

## Источники

- [State management](https://learn.microsoft.com/aspnet/core/blazor/state-management/?view=aspnetcore-11.0)
- [Dependency injection](https://learn.microsoft.com/aspnet/core/blazor/fundamentals/dependency-injection?view=aspnetcore-11.0)
