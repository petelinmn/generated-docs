---
title: "Blazor: тестирование — базовая теория"
lang: ru
track: blazor
kind: module
doc: basics
slug: 14-testing-bunit
part: 2
tags: [blazor, testing, bunit, xunit, playwright, test-doubles]
versions: ".NET 11, bUnit 2.15.2, xUnit v3 4.0.4"
status: draft
updated: 2026-12-14
---

# Blazor: тестирование — базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

> Пререквизиты: [компоненты](../02-components-and-razor/basics.ru.md), [C#: модульное тестирование](../../../csharp/modules/16-testing-unit/basics.ru.md).

## Зачем это нужно

Без тестов каждое изменение компонента проверяют руками: запустить приложение, дойти до нужной страницы, нажать, посмотреть. bUnit делает то же в коде, без сервера и браузера.

## Тестовый проект

Нужны тестовый фреймворк (здесь xUnit v3) и пакет `bunit`. Пример этого модуля — сам тестовый проект: компоненты и тесты лежат рядом и запускаются командой `dotnet test` из папки `code/`. В настоящем приложении компоненты и тесты держат в разных проектах.

## Компонент и первый тест

**Код:** [`Counter.razor`](code/Examples/Counter.razor), [`Ex01_CounterTests.cs`](code/Examples/Ex01_CounterTests.cs)

```razor
<p id="count">Count: @count</p>
<button @onclick="Increment">+@Step</button>

@code {
    [Parameter] public int Step { get; set; } = 1;
    [Parameter] public EventCallback<int> Changed { get; set; }

    private int count;

    private async Task Increment()
    {
        count += Step;
        await Changed.InvokeAsync(count);
    }
}
```

```csharp
namespace Examples;

public sealed class Ex01_CounterTests : BunitContext
{
    [Fact]
    public void Click_increments_the_value()
    {
        var cut = Render<Counter>();

        cut.Find("button").Click();

        cut.Find("#count").MarkupMatches("<p id=\"count\">Count: 1</p>");
    }

    [Fact]
    public void Parameters_and_callbacks()
    {
        var reported = new List<int>();
        var cut = Render<Counter>(p => p
            .Add(c => c.Step, 5)
            .Add(c => c.Changed, value => reported.Add(value)));

        cut.Find("button").Click();
        cut.Find("button").Click();

        Assert.Equal([5, 10], reported);
    }

    [Fact]
    public void New_parameters_keep_the_state()
    {
        var cut = Render<Counter>();
        cut.Find("button").Click();

        cut.Render(p => p.Add(c => c.Step, 10));
        cut.Find("button").Click();

        Assert.Equal("Count: 11", cut.Find("#count").TextContent);
    }
}
```

Что здесь происходит:

1. Класс теста наследует `BunitContext`: в нём есть DI, поддельный JavaScript и рендерер.
2. `Render<Counter>` отрисовывает компонент; результат принято называть `cut` (component under test).
3. `Find` принимает CSS-селектор.
4. `Click()` вызывает обработчик `@onclick`.
5. `MarkupMatches` сравнивает разметку по смыслу: пробелы и порядок атрибутов не важны.

## Параметры

Параметры задают строго типизированно: `p.Add(c => c.Step, 5)`. Для `EventCallback` передают обычную лямбду. Метод `cut.Render(…)` передаёт новые параметры уже отрисованному компоненту — состояние при этом сохраняется.

## Ошибки новичка

- Искать элемент по тексту, который меняется при переводе, вместо `id` или `data-testid`.
- Вызывать методы компонента напрямую вместо событий.
- Ставить `Thread.Sleep` в ожидании результата.
- Сравнивать всю разметку строкой.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [C#: модульное тестирование](../../../csharp/modules/16-testing-unit/overview.ru.md)

## Источники

- [Test Razor components](https://learn.microsoft.com/aspnet/core/blazor/test?view=aspnetcore-11.0)
- [bUnit: writing tests](https://bunit.dev/docs/getting-started/writing-tests.html)
