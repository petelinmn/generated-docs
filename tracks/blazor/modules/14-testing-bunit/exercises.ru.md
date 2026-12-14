---
title: "Упражнения: тестирование Blazor"
lang: ru
track: blazor
kind: module
doc: exercises
slug: 14-testing-bunit
part: 2
tags: [blazor, testing, bunit, xunit, playwright, test-doubles]
versions: ".NET 11, bUnit 2.15.2, xUnit v3 4.0.4"
status: draft
updated: 2026-12-14
---

# Упражнения: тестирование Blazor

🌐 **Русский** · [English](exercises.en.md)

> Код решений лежит в [code/solutions/](code/Solutions/).

## 1. 🟢 Список дел

**Задача:** напишите тесты для компонента с полем и кнопкой «add».

```razor
<input @bind="text" />
<button @onclick="Add" disabled="@string.IsNullOrWhiteSpace(text)">add</button>
<ul>
    @foreach (var item in items)
    {
        <li>@item</li>
    }
</ul>

@code {
    private readonly List<string> items = [];
    private string text = "";

    private void Add()
    {
        items.Add(text.Trim());
        text = "";
    }
}
```

Файл: [`TodoList.razor`](code/Solutions/TodoList.razor).

**Ожидаемый результат:** тест проверяет добавление обрезанного текста, очистку поля и отключённую кнопку для пустой строки.

<details><summary>Подсказка</summary>

`Change` задаёт значение `@bind`; наличие `disabled` проверяют через `HasAttribute`.

</details>

<details><summary>Решение</summary>

```csharp
namespace Solutions;

public sealed class S01_TodoTests : BunitContext
{
    [Fact]
    public void Adds_a_trimmed_item_and_clears_the_input()
    {
        var cut = Render<TodoList>();

        cut.Find("input").Change("  milk  ");
        cut.Find("button").Click();

        Assert.Equal("milk", cut.Find("li").TextContent);
        Assert.Equal("", cut.Find("input").GetAttribute("value"));
    }

    [Fact]
    public void The_button_is_disabled_for_blank_text()
    {
        var cut = Render<TodoList>();

        cut.Find("input").Change("   ");

        Assert.True(cut.Find("button").HasAttribute("disabled"));
    }
}
```

Файл: [`S01_TodoTests.cs`](code/Solutions/S01_TodoTests.cs).

</details>

## 2. 🟡 Debounce без ожидания

**Задача:** проверьте поле поиска, которое сообщает значение через 300 мс после последнего ввода.

```razor
@implements IDisposable
@inject TimeProvider Time

<input @oninput="OnInput" />

@code {
    [Parameter] public EventCallback<string> Search { get; set; }

    private CancellationTokenSource? pending;

    private async Task OnInput(ChangeEventArgs e)
    {
        pending?.Cancel();
        pending = new CancellationTokenSource();
        var token = pending.Token;
        try
        {
            await Task.Delay(TimeSpan.FromMilliseconds(300), Time, token);
        }
        catch (OperationCanceledException)
        {
            return;
        }
        await Search.InvokeAsync(e.Value?.ToString() ?? "");
    }

    public void Dispose() => pending?.Cancel();
}
```

Файл: [`SearchBox.razor`](code/Solutions/SearchBox.razor).

**Ожидаемый результат:** после двух вводов подряд сообщается только второе значение, и тест не ждёт реального времени.

<details><summary>Подсказка</summary>

Пакет `Microsoft.Extensions.TimeProvider.Testing` даёт `FakeTimeProvider` с методом `Advance`.

</details>

<details><summary>Решение</summary>

```csharp
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;

namespace Solutions;

public sealed class S02_SearchTests : BunitContext
{
    [Fact]
    public void Only_the_last_input_is_reported_after_a_pause()
    {
        var time = new FakeTimeProvider();
        Services.AddSingleton<TimeProvider>(time);
        var searched = new List<string>();
        var cut = Render<SearchBox>(p => p.Add(c => c.Search, value => searched.Add(value)));

        cut.Find("input").Input("te");
        time.Advance(TimeSpan.FromMilliseconds(200));
        cut.Find("input").Input("tea");
        time.Advance(TimeSpan.FromMilliseconds(299));
        Assert.Empty(searched);

        time.Advance(TimeSpan.FromMilliseconds(1));

        cut.WaitForAssertion(() => Assert.Equal(["tea"], searched));
    }
}
```

Файл: [`S02_SearchTests.cs`](code/Solutions/S02_SearchTests.cs).

</details>

## 3. 🟢 Порядок элементов

**Задача:** добавьте две записи и проверьте, что они идут в порядке добавления.

**Ожидаемый результат:** список `milk`, `bread`.

<details><summary>Подсказка</summary>

Вызывайте `FindAll` после всех изменений.

</details>

<details><summary>Решение</summary>

```csharp
namespace Solutions;

public sealed class S03_TodoOrderTests : BunitContext
{
    [Fact]
    public void Items_appear_in_the_order_of_adding()
    {
        var cut = Render<TodoList>();

        foreach (var text in new[] { "milk", "bread" })
        {
            cut.Find("input").Change(text);
            cut.Find("button").Click();
        }

        // FindAll is a snapshot, so it is called after all changes.
        var items = cut.FindAll("li").Select(li => li.TextContent);
        Assert.Equal(["milk", "bread"], items);
    }
}
```

Файл: [`S03_TodoOrderTests.cs`](code/Solutions/S03_TodoOrderTests.cs).

</details>
