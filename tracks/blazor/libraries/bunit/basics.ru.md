---
title: "bUnit — базовая теория"
lang: ru
track: blazor
kind: library
doc: basics
slug: bunit
part: 2
tags: [blazor, bunit, testing, test-doubles, semantic-comparison]
versions: ".NET 11, bUnit 2.15.2, xUnit v3 4.0.4"
status: draft
updated: 2026-12-14
---

# bUnit — базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

> Пререквизиты: [тестирование Blazor](../../modules/14-testing-bunit/basics.ru.md).

## Зачем это нужно

Компонент — это не только метод: у него есть параметры, каскады, шаблоны и жизненный цикл. bUnit даёт всё это в тесте без браузера.

## Установка

```bash
dotnet add package bunit
```

Тестовому проекту нужен `Microsoft.NET.Sdk.Razor`, если тесты пишутся в файлах `.razor`.

## Каскады и шаблоны

**Код:** [`PriceList.razor`](code/Examples/PriceList.razor), [`Ex01_TemplateTests.cs`](code/Examples/Ex01_TemplateTests.cs)

```razor
<ul class="@Theme">
    @foreach (var item in Items)
    {
        <li>@Row(item)</li>
    }
</ul>

@code {
    [CascadingParameter] public string Theme { get; set; } = "light";
    [Parameter, EditorRequired] public IReadOnlyList<decimal> Items { get; set; } = [];
    [Parameter, EditorRequired] public RenderFragment<decimal> Row { get; set; } = default!;
}
```

```csharp
namespace Examples;

public sealed class Ex01_TemplateTests : BunitContext
{
    [Fact]
    public void Renders_the_template_with_the_cascaded_theme()
    {
        var cut = Render<PriceList>(p => p
            .AddCascadingValue("dark")
            .Add(c => c.Items, [1m, 2m])
            .Add(c => c.Row, price => $"<b>{price} EUR</b>"));

        cut.MarkupMatches("""
            <ul class="dark">
              <li><b>1 EUR</b></li>
              <li><b>2 EUR</b></li>
            </ul>
            """);
    }
}
```

`AddCascadingValue` заменяет `CascadingValue` выше по дереву, а для `RenderFragment<T>` можно передать функцию, возвращающую разметку.

## Тест в синтаксисе Razor

**Код:** [`Ex02_RazorTests.razor`](code/Examples/Ex02_RazorTests.razor)

```razor
@inherits BunitContext

@code {
    [Fact]
    public void Markup_is_written_as_in_the_application()
    {
        var cut = Render(@<CascadingValue Value="@("dark")">
                              <PriceList Items="new[] { 5m }">
                                  <Row Context="price"><i>@price</i></Row>
                              </PriceList>
                          </CascadingValue>);

        cut.MarkupMatches(@<ul class="dark"><li><i>5</i></li></ul>);
    }
}
```

Разметка здесь такая же, как в приложении: вложенные компоненты, каскады и ожидаемый результат читаются без строк и построителей.

## Ошибки новичка

- Сравнивать разметку через `Assert.Equal` строк вместо `MarkupMatches`.
- Забыть обязательный параметр и получить непонятную ошибку рендеринга.
- Писать тесты `.razor` в проекте с `Microsoft.NET.Sdk`.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)

## Источники

- [Writing tests](https://bunit.dev/docs/getting-started/writing-tests.html)
- [Passing parameters](https://bunit.dev/docs/providing-input/passing-parameters-to-components.html)
