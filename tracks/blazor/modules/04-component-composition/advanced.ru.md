---
title: "Blazor: композиция компонентов — продвинутая теория"
lang: ru
track: blazor
kind: module
doc: advanced
slug: 04-component-composition
part: 1
tags: [blazor, render-fragment, cascading-values, component-ref, generic-components, dynamic-component]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: композиция компонентов — продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## Контейнер и его дети: вкладки

Контейнер передаёт **себя** каскадным значением, а дети регистрируются в нём.

**Код:** [`Ex03_Tabs.razor`](code/Examples/Ex03_Tabs.razor), [`Ex03_Tab.razor`](code/Examples/Ex03_Tab.razor), [`Ex03_Demo.razor`](code/Examples/Ex03_Demo.razor)

```razor
<CascadingValue Value="this" IsFixed="true">
    <div role="tablist">
        @foreach (var tab in tabs)
        {
            <button role="tab" aria-selected="@(tab == active ? "true" : "false")"
                    @onclick="() => active = tab">@tab.Title</button>
        }
    </div>
    @ChildContent
    <div role="tabpanel">@active?.ChildContent</div>
</CascadingValue>

@code {
    [Parameter] public RenderFragment? ChildContent { get; set; }

    private readonly List<Ex03_Tab> tabs = [];
    private Ex03_Tab? active;

    internal void Add(Ex03_Tab tab)
    {
        tabs.Add(tab);
        active ??= tab;
        // The header was already rendered before the child registered itself.
        StateHasChanged();
    }
}
```

```razor
@code {
    [CascadingParameter] public Ex03_Tabs Parent { get; set; } = default!;
    [Parameter] public string Title { get; set; } = "";
    [Parameter] public RenderFragment? ChildContent { get; set; }

    protected override void OnInitialized() => Parent.Add(this);
}
```

```razor
<Ex03_Tabs>
    <Ex03_Tab Title="One"><p>first panel</p></Ex03_Tab>
    <Ex03_Tab Title="Two"><p>second panel</p></Ex03_Tab>
</Ex03_Tabs>
```

`IsFixed="true"` здесь уместен: ссылка `this` не меняется. `StateHasChanged` в `Add` нужен, потому что заголовки уже отрисованы к моменту регистрации ребёнка.

## Обновление потребителей и `IsFixed`

**Код:** [`Ex02_ThemePanel.razor`](code/Examples/Ex02_ThemePanel.razor)

```razor
<CascadingValue Value="theme" IsFixed="Fixed">
    <div><Ex02_ThemeLabel /></div>
</CascadingValue>

<button @onclick='() => theme.Name = "dark"'>dark</button>

@code {
    [Parameter] public bool Fixed { get; set; }

    private readonly Theme theme = new();
}
```

Кнопка меняет свойство того же объекта:

| `Fixed` | что показывает потомок после клика |
|---|---|
| `false` | `dark` |
| `true` | `light` |

При `IsFixed="false"` потребители подписываются на значение и перерисовываются вместе с поставщиком. `IsFixed="true"` отменяет подписку: дешевле, но изменения не доходят.

## `DynamicComponent`

**Код:** [`Ex05_Dynamic.razor`](code/Examples/Ex05_Dynamic.razor), [`Ex05_Greeting.razor`](code/Examples/Ex05_Greeting.razor)

```razor
<DynamicComponent Type="Widgets[Kind]" Parameters="ParametersFor(Kind)" />

@code {
    private static readonly Dictionary<string, Type> Widgets = new()
    {
        ["theme"] = typeof(Ex02_ThemeLabel),
        ["toast"] = typeof(Ex04_Toast),
        ["tabs"] = typeof(Ex03_Tab),
        ["people"] = typeof(Ex01_People),
        ["greeting"] = typeof(Ex05_Greeting),
    };

    [Parameter] public string Kind { get; set; } = "greeting";

    private static Dictionary<string, object> ParametersFor(string kind) =>
        kind == "greeting" ? new() { ["Name"] = "Ann" } : [];
}
```

```razor
<p>Hello, @Name!</p>

@code {
    [Parameter] public string Name { get; set; } = "";
}
```

Тип выбирается во время выполнения, параметры передаются словарём. Ошибка в имени ключа обнаружится только при отрисовке: `does not have a property matching the name 'Nam'`.

## Секции

**Код:** [`Ex06_Sections.razor`](code/Examples/Ex06_Sections.razor)

```razor
@using Microsoft.AspNetCore.Components.Sections

<header><SectionOutlet SectionName="title" /></header>
<main>
    @if (showPage)
    {
        <SectionContent SectionName="title">Orders</SectionContent>
    }
    <button @onclick="() => showPage = !showPage">toggle</button>
</main>

@code {
    private bool showPage = true;
}
```

`SectionOutlet` обычно стоит в макете, `SectionContent` — на странице. Когда `SectionContent` исчезает из дерева, область пустеет. Содержимого по умолчанию у `SectionOutlet` нет: вложенная в него разметка вызывает `InvalidOperationException`.

## Лучшие практики

- Шаблоны называйте по смыслу: `Header`, `Row`, `Empty`.
- Каскадным значением делайте то, что нужно многим и меняется редко.
- Для неизменных значений ставьте `IsFixed="true"`.
- Реестр типов для `DynamicComponent` держите явным словарём, не стройте `Type` из строки пользователя.

## Частые ошибки

- ❌ Изменить каскадный объект в потомке и ждать обновления соседей → ✅ уведомить поставщика (метод или событие).
- ❌ Два каскада типа `string` без `Name` → ✅ собственный тип или `Name`.
- ❌ `Type.GetType(input)` для `DynamicComponent` → ✅ словарь разрешённых компонентов.

## Сравнение с другими треками

| Задача | Blazor | React | Angular |
|---|---|---|---|
| Шаблон с аргументом | `RenderFragment<T>` | render prop | `ng-template` |
| Значение поддереву | `CascadingValue` | Context | DI по дереву |
| Ссылка на ребёнка | `@ref` | `ref` | `viewChild` |

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [React: context](../../../react/overview.ru.md)

## Источники

- [Dynamically-rendered components](https://learn.microsoft.com/aspnet/core/blazor/components/dynamiccomponent?view=aspnetcore-11.0)
- [Sections](https://learn.microsoft.com/aspnet/core/blazor/components/sections?view=aspnetcore-11.0)
- [Cascading values and parameters](https://learn.microsoft.com/aspnet/core/blazor/components/cascading-values-and-parameters?view=aspnetcore-11.0)
