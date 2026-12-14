---
title: "Упражнения: маршрутизация"
lang: ru
track: blazor
kind: module
doc: exercises
slug: 06-routing-and-navigation
part: 1
tags: [blazor, routing, navigation, layouts, query-string]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Упражнения: маршрутизация

🌐 **Русский** · [English](exercises.en.md)

> Код решений лежит в [code/solutions/](code/Solutions/).

## 1. 🟡 Хлебные крошки

**Задача:** построить цепочку ссылок по текущему адресу.

**Ожидаемый результат:** для `a/b` — `home`, `a` → `a`, `b` → `a/b`.

<details><summary>Подсказка</summary>

`ToBaseRelativePath` и `LocationChanged`.

</details>

<details><summary>Решение</summary>

```razor
@implements IDisposable
@inject NavigationManager Navigation

<ol>
    <li><a href="">home</a></li>
    @foreach (var (text, href) in Parts())
    {
        <li><a href="@href">@text</a></li>
    }
</ol>

@code {
    protected override void OnInitialized() => Navigation.LocationChanged += Changed;

    private IEnumerable<(string Text, string Href)> Parts()
    {
        var path = Navigation.ToBaseRelativePath(Navigation.Uri).Split('?', '#')[0];
        var segments = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
        for (var i = 0; i < segments.Length; i++)
        {
            yield return (Uri.UnescapeDataString(segments[i]), string.Join('/', segments[..(i + 1)]));
        }
    }

    private void Changed(object? sender, LocationChangedEventArgs e) => _ = InvokeAsync(StateHasChanged);

    public void Dispose() => Navigation.LocationChanged -= Changed;
}
```

Файл: [`S01_Breadcrumbs.razor`](code/Solutions/S01_Breadcrumbs.razor).

</details>

## 2. 🟢 Пагинатор

**Задача:** ссылки «назад» и «вперёд», сохраняющие остальные параметры запроса.

**Ожидаемый результат:** из `list?q=1&page=2` получается `list?q=1&page=3`.

<details><summary>Подсказка</summary>

`GetUriWithQueryParameter`.

</details>

<details><summary>Решение</summary>

```razor
@inject NavigationManager Navigation

<a href="@Link(Math.Max(1, Current - 1))">prev</a>
<span>@Current / @Total</span>
<a href="@Link(Math.Min(Total, Current + 1))">next</a>

@code {
    [Parameter] public int Current { get; set; } = 1;
    [Parameter] public int Total { get; set; } = 1;

    private string Link(int page) => Navigation.GetUriWithQueryParameter("page", page);
}
```

Файл: [`S02_Pager.razor`](code/Solutions/S02_Pager.razor).

</details>

## 3. 🟡 Несохранённая форма

**Задача:** при тексте в поле спрашивать разрешение на переход.

**Ожидаемый результат:** при отказе адрес не меняется.

<details><summary>Подсказка</summary>

Асинхронный обработчик `OnBeforeInternalNavigation`.

</details>

<details><summary>Решение</summary>

```razor
<textarea @bind="text"></textarea>
<NavigationLock OnBeforeInternalNavigation="Check" ConfirmExternalNavigation="@(text.Length > 0)" />

@code {
    [Parameter, EditorRequired] public Func<Task<bool>> ConfirmLeave { get; set; } = default!;

    private string text = "";

    private async Task Check(LocationChangingContext context)
    {
        if (text.Length > 0 && !await ConfirmLeave())
        {
            context.PreventNavigation();
        }
    }
}
```

Файл: [`S03_UnsavedForm.razor`](code/Solutions/S03_UnsavedForm.razor).

</details>

## 4. 🟢 Вкладка из адреса

**Задача:** выбранная вкладка хранится в `?tab=`.

**Ожидаемый результат:** неизвестное значение даёт первую вкладку.

<details><summary>Подсказка</summary>

`[SupplyParameterFromQuery]` и `replace: true`.

</details>

<details><summary>Решение</summary>

```razor
@inject NavigationManager Navigation

@foreach (var name in Names)
{
    <button aria-selected="@(name == Selected ? "true" : "false")"
            @onclick="() => Select(name)">@name</button>
}

@code {
    private static readonly string[] Names = ["info", "reviews"];

    [SupplyParameterFromQuery(Name = "tab")] public string? Tab { get; set; }

    // An unknown value in the address falls back to the first tab.
    private string Selected => Names.Contains(Tab) ? Tab! : Names[0];

    private void Select(string name) =>
        Navigation.NavigateTo(Navigation.GetUriWithQueryParameter("tab", name), replace: true);
}
```

Файл: [`S04_Tabs.razor`](code/Solutions/S04_Tabs.razor).

</details>
