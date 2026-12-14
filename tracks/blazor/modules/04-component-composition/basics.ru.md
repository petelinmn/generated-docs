---
title: "Blazor: композиция компонентов — базовая теория"
lang: ru
track: blazor
kind: module
doc: basics
slug: 04-component-composition
part: 1
tags: [blazor, render-fragment, cascading-values, component-ref, generic-components, dynamic-component]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: композиция компонентов — базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

**Пререквизиты:** [02 · Компоненты и Razor](../02-components-and-razor/basics.ru.md) · **Время:** ~1,5 ч

## Зачем это нужно

Таблица, диалог или панель одинаковы по устройству, но различаются содержимым. Композиция позволяет написать устройство один раз.

## Шаблоны и обобщённые компоненты

**Код:** [`Ex01_Table.razor`](code/Examples/Ex01_Table.razor), [`Ex01_People.razor`](code/Examples/Ex01_People.razor)

```razor
@typeparam TItem

<table>
    <thead><tr>@Header</tr></thead>
    <tbody>
        @foreach (var item in Items)
        {
            <tr @key="item">@Row(item)</tr>
        }
    </tbody>
</table>

@code {
    [Parameter, EditorRequired] public IReadOnlyList<TItem> Items { get; set; } = [];
    [Parameter] public RenderFragment? Header { get; set; }
    [Parameter, EditorRequired] public RenderFragment<TItem> Row { get; set; } = default!;
}
```

```razor
<Ex01_Table Items="people">
    <Header><th>Name</th><th>Age</th></Header>
    <Row Context="person"><td>@person.Name</td><td>@person.Age</td></Row>
</Ex01_Table>

@code {
    private record Person(string Name, int Age);

    private readonly Person[] people = [new("Ann", 31), new("Bob", 45)];
}
```

- `RenderFragment` — кусок разметки; `RenderFragment<T>` — разметка, зависящая от значения `T`.
- Имя переменной шаблона задаёт `Context="person"` (по умолчанию `context`).
- `@typeparam TItem` объявляет параметр типа. Компилятор выводит его из `Items`; явно — `TItem="Person"`.

## Каскадные значения

**Код:** [`Theme.cs`](code/Examples/Theme.cs), [`Ex02_ThemeLabel.razor`](code/Examples/Ex02_ThemeLabel.razor)

```csharp
namespace Examples;

public sealed class Theme
{
    public string Name { get; set; } = "light";
}
```

```razor
<span class="theme">@(Theme?.Name ?? "none")</span>

@code {
    [CascadingParameter] public Theme? Theme { get; set; }
}
```

Предок оборачивает поддерево в `<CascadingValue Value="theme">`, и любой потомок на любой глубине получает значение свойством с `[CascadingParameter]`. Сопоставление идёт **по типу**; если значений одного типа несколько, им задают `Name`.

## Ссылка на компонент: `@ref`

**Код:** [`Ex04_Toast.razor`](code/Examples/Ex04_Toast.razor), [`Ex04_Parent.razor`](code/Examples/Ex04_Parent.razor)

```razor
@if (message is not null)
{
    <div class="toast">@message</div>
}

@code {
    private string? message;

    public void Show(string text)
    {
        message = text;
        // Nothing else tells this component that it has to render.
        StateHasChanged();
    }
}
```

```razor
<Ex04_Toast @ref="toast" />
<button @onclick='() => toast!.Show("saved")'>save</button>
<p id="log">@log</p>
<button id="report" @onclick="() => {}">report</button>

@code {
    private Ex04_Toast? toast;
    private string log = "";

    protected override void OnInitialized() => log += $"init:{toast is not null} ";

    protected override void OnAfterRender(bool firstRender)
    {
        if (firstRender)
        {
            log += $"rendered:{toast is not null}";
        }
    }
}
```

- Поле заполняется только после первой отрисовки: в `OnInitialized` оно `null`, в `OnAfterRender(firstRender: true)` — уже нет.
- Метод, вызванный снаружи, меняет состояние молча, поэтому сам вызывает `StateHasChanged`.

## Ошибки новичка

- ❌ Обращаться к `@ref` в `OnInitialized` → ✅ в `OnAfterRender`.
- ❌ Присваивать параметры через ссылку (`toast.Title = "x"`) → ✅ анализатор выдаёт `BL0005`; передавайте параметры разметкой.
- ❌ Два шаблона и общий `context` → ✅ задайте разные `Context`.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [C#: обобщения](../../../csharp/modules/06-collections-and-generics/overview.ru.md)

## Источники

- [Templated components](https://learn.microsoft.com/aspnet/core/blazor/components/templated-components?view=aspnetcore-11.0)
- [Cascading values and parameters](https://learn.microsoft.com/aspnet/core/blazor/components/cascading-values-and-parameters?view=aspnetcore-11.0)
