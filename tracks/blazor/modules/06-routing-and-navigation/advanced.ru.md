---
title: "Blazor: маршрутизация — продвинутая теория"
lang: ru
track: blazor
kind: module
doc: advanced
slug: 06-routing-and-navigation
part: 1
tags: [blazor, routing, navigation, layouts, query-string]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: маршрутизация — продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## Catch-all

**Код:** [`Ex02_Docs.razor`](code/Examples/Ex02_Docs.razor)

```razor
@page "/docs/{*Path}"

<h1>Docs: @(Path ?? "index")</h1>

@code {
    [Parameter] public string? Path { get; set; }
}
```

`/docs/a/b` даёт `Path = "a/b"`, `/docs` — `null`.

## Строка запроса

**Код:** [`Ex03_Search.razor`](code/Examples/Ex03_Search.razor)

```razor
@page "/search"
@inject NavigationManager Navigation

<h1>Search: @(Query ?? "-"), page @(PageNumber ?? 1)</h1>

<button id="next" @onclick="Next">next page</button>

@code {
    [SupplyParameterFromQuery(Name = "q")] public string? Query { get; set; }
    [SupplyParameterFromQuery(Name = "page")] public int? PageNumber { get; set; }

    private void Next() => Navigation.NavigateTo(
        Navigation.GetUriWithQueryParameter("page", (PageNumber ?? 1) + 1));
}
```

- `[SupplyParameterFromQuery]` заполняет свойство из адреса; имя задаётся `Name`.
- `GetUriWithQueryParameter` меняет один параметр и сохраняет остальные; значения кодируются: `q=a%20b`.
- Переход на тот же компонент с другой строкой запроса снова вызывает `OnParametersSet`.

## Программная навигация

```csharp
Navigation.NavigateTo("products/5");                    // new history entry
Navigation.NavigateTo("search?q=x", replace: true);     // replaces the current one
Navigation.NavigateTo("/login", forceLoad: true);       // full page load from the server
```

Относительные адреса разрешаются от `<base href>`.

## Защита несохранённых изменений

**Код:** [`Ex04_Guard.razor`](code/Examples/Ex04_Guard.razor)

```razor
@page "/edit"

<h1>Edit</h1>
<input @bind="text" />
<p id="blocked">blocked: @blocked</p>

<NavigationLock OnBeforeInternalNavigation="Check" ConfirmExternalNavigation="Dirty" />

@code {
    private string text = "";
    private int blocked;

    private bool Dirty => text.Length > 0;

    private void Check(LocationChangingContext context)
    {
        if (Dirty)
        {
            blocked++;
            context.PreventNavigation();
        }
    }
}
```

`OnBeforeInternalNavigation` перехватывает переходы внутри приложения и может их отменить; `ConfirmExternalNavigation` включает стандартный вопрос браузера при закрытии вкладки или уходе на внешний сайт. Обработчик может быть асинхронным — например, показать диалог. Требуется интерактивный режим.

## Лучшие практики

- Состояние фильтров держите в адресе, а не только в полях.
- Значения из адреса проверяйте: это ввод пользователя.
- При переключении вкладок используйте `replace: true`, чтобы не засорять историю.
- Блокируйте уход только когда действительно есть что терять.

## Частые ошибки

- ❌ Склеивать URL строками → ✅ `GetUriWithQueryParameter(s)`.
- ❌ Читать параметры запроса только в `OnInitialized` → ✅ `OnParametersSet`.
- ❌ Два маршрута, подходящие под один адрес → ✅ это ошибка неоднозначности во время выполнения.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [React Router](../../../react/overview.ru.md)

## Источники

- [Navigation](https://learn.microsoft.com/aspnet/core/blazor/fundamentals/navigation?view=aspnetcore-11.0)
- [Query strings](https://learn.microsoft.com/aspnet/core/blazor/fundamentals/navigation?view=aspnetcore-11.0#query-strings)
