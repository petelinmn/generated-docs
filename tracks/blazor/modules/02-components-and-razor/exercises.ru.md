---
title: "Упражнения: компоненты и Razor"
lang: ru
track: blazor
kind: module
doc: exercises
slug: 02-components-and-razor
part: 1
tags: [blazor, razor-components, razor-syntax, component-parameters, render-fragment, css-isolation]
versions: ".NET 11; bUnit 2.15; xUnit v3"
status: draft
updated: 2026-12-14
---

# Упражнения: компоненты и Razor

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами, они же лежат в [code/solutions/](code/Solutions/), тесты к ним — в [code/tests/](code/Tests/).

## 1. 🟢 Карточка пользователя

**Задача:** компонент с обязательным `Name`, необязательным `Email` и флагом `Online`. Ссылку `mailto:` показывать только когда e-mail задан.

**Ожидаемый результат:** класс `user online` или `user offline`; без e-mail ссылки нет.

<details><summary>Подсказка</summary>

`class="user @(…)"` и `@if`.

</details>

<details><summary>Решение</summary>

```razor
<article class="user @(Online ? "online" : "offline")">
    <h3>@Name</h3>
    @if (!string.IsNullOrWhiteSpace(Email))
    {
        <a href="mailto:@Email">@Email</a>
    }
</article>

@code {
    [Parameter, EditorRequired] public string Name { get; set; } = "";
    [Parameter] public string? Email { get; set; }
    [Parameter] public bool Online { get; set; }
}
```

Файл: [`S01_UserCard.razor`](code/Solutions/S01_UserCard.razor).

</details>

## 2. 🟡 Панель

**Задача:** панель с заголовком и вложенной разметкой. Если содержимого нет — не выводить ничего. Лишние атрибуты передавать элементу `section`.

**Ожидаемый результат:**

```html
<section id="p1"><h2>T</h2><p>body</p></section>
```

<details><summary>Подсказка</summary>

`ChildContent is not null` и `CaptureUnmatchedValues`.

</details>

<details><summary>Решение</summary>

```razor
@if (ChildContent is not null)
{
    <section @attributes="Extra">
        <h2>@Title</h2>
        @ChildContent
    </section>
}

@code {
    [Parameter] public string Title { get; set; } = "";
    [Parameter] public RenderFragment? ChildContent { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public IDictionary<string, object>? Extra { get; set; }
}
```

Файл: [`S02_Panel.razor`](code/Solutions/S02_Panel.razor).

</details>

## 3. 🔴 Подсветка поиска без MarkupString

**Задача:** вывести `Text`, обернув все вхождения `Term` (без учёта регистра) в `<mark>`. Пользовательский текст должен оставаться закодированным.

**Ожидаемый результат:** для `a <b> c` и `<b>`:

```html
a <mark>&lt;b&gt;</mark> c
```

<details><summary>Подсказка</summary>

Разрежьте строку на части с признаком совпадения и выводите каждую через `@`.

</details>

<details><summary>Решение</summary>

```razor
@foreach (var (part, match) in Split())
{
    if (match)
    {
        <mark>@part</mark>
    }
    else
    {
        @part
    }
}

@code {
    [Parameter] public string Text { get; set; } = "";
    [Parameter] public string Term { get; set; } = "";

    private IEnumerable<(string Part, bool Match)> Split()
    {
        var start = 0;
        while (Term.Length > 0)
        {
            var at = Text.IndexOf(Term, start, StringComparison.OrdinalIgnoreCase);
            if (at < 0) break;
            if (at > start) yield return (Text[start..at], false);
            yield return (Text.Substring(at, Term.Length), true);
            start = at + Term.Length;
        }
        if (start < Text.Length) yield return (Text[start..], false);
    }
}
```

Склеивать строку с тегами и отдавать через `MarkupString` было бы XSS. Файл: [`S03_Highlight.razor`](code/Solutions/S03_Highlight.razor).

</details>

## 4. 🟡 Рейтинг звёздами

**Задача:** компонент с параметрами `Initial` и `Max`; клик по звезде меняет оценку.

**Ожидаемый результат:** при `Initial=2` — `★★☆☆☆`, после клика по четвёртой — `★★★★☆`.

<details><summary>Подсказка</summary>

Своё состояние в поле, копия переменной цикла.

</details>

<details><summary>Решение</summary>

```razor
<div class="rating">
    @for (var i = 1; i <= Max; i++)
    {
        var star = i;
        <button @onclick="() => value = star">@(star <= value ? "★" : "☆")</button>
    }
</div>

@code {
    [Parameter] public int Initial { get; set; }
    [Parameter] public int Max { get; set; } = 5;

    private int value;

    protected override void OnInitialized() => value = Initial;
}
```

Файл: [`S04_Rating.razor`](code/Solutions/S04_Rating.razor).

</details>
