---
title: "03 · Поле поиска с фокусом"
lang: ru
track: blazor
kind: code-review
doc: task
slug: 03-focus-search
part: 3
tags: [code-review]
versions: ".NET 11, bUnit 2, xUnit v3"
status: draft
updated: 2026-12-16
---


# 03 · Поле поиска с фокусом 🔴

🌐 **Русский** · [English](03-focus-search.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Поле поиска фокусируется скриптом `./focus.js`, который экспортирует функцию `focus(element)`. Приложение использует интерактивный серверный режим с предварительной отрисовкой (prerendering). Требования:

- После первой отрисовки поле получает фокус через `focus(element)`.
- До появления элемента на странице и во время предварительной отрисовки JavaScript не вызывается.
- Модуль скрипта освобождается, когда компонент удалён.
- Родитель получает текст через `OnSearch` **при каждом вводе символа**.

## Код

`FocusSearch.razor`:

```razor
@inject IJSRuntime Js

<input @ref="_input" @bind="_text" @bind:after="NotifyAsync" />

@code {
    private ElementReference _input;
    private string _text = "";

    [Parameter]
    public EventCallback<string> OnSearch { get; set; }

    protected override async Task OnInitializedAsync()
    {
        var module = await Js.InvokeAsync<IJSObjectReference>("import", "./focus.js");
        await module.InvokeVoidAsync("focus", _input);
    }

    private Task NotifyAsync() => OnSearch.InvokeAsync(_text);
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**3 проблемы:** 1 блокер и 2 важные. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 3 · важно · `@bind` слушает `onchange`, а не `oninput`**

По умолчанию значение обновляется, когда поле теряет фокус или нажат Enter, поэтому родитель не получает текст при вводе каждого символа. Нужно `@bind:event="oninput"`.

**Комментарий к PR:** «Нужен `@bind:event="oninput"`»

</details>

<details><summary>Проблема 2</summary>

**Строка 12 · блокер · JavaScript вызывается до отрисовки**

`OnInitializedAsync` выполняется до первой отрисовки, а при предварительной отрисовке на сервере вызов `IJSRuntime` вообще бросает исключение: браузера ещё нет. К тому же `_input` в этот момент пуст — элемента на странице нет, и фокусировать нечего. JavaScript вызывают в `OnAfterRenderAsync(bool firstRender)`, когда `ElementReference` уже заполнен.

**Комментарий к PR:** «Блокер: JS в `OnInitializedAsync`»

</details>

<details><summary>Проблема 3</summary>

**Строка 14 · важно · модуль не освобождается**

Каждый `IJSObjectReference` держит объект на стороне браузера и ссылку в цепи на сервере. Его нужно освободить: компонент реализует `IAsyncDisposable` и вызывает `DisposeAsync` модуля (с учётом того, что до первой отрисовки модуля нет).

**Комментарий к PR:** «Освободи модуль в `DisposeAsync`»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 18.** Метод возвращает `Task` из `EventCallback.InvokeAsync`, а `@bind:after` его ожидает. Это правильный способ: сбой в обработчике родителя не теряется. `async void` здесь не нужен.

</details>

<details><summary>Замечания вне счёта</summary>

Если фокус нужен на каждое появление поля, а не только на первое, используют атрибут `autofocus` или повторный вызов после смены состояния. Без ввода-вывода на сервере `@bind:event="oninput"` создаёт много сетевых обращений: стоит ограничить частоту (`debounce`).

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/Fixed/FocusSearch.razor](code/Fixed/FocusSearch.razor), [code/Tests/FocusSearchTests.cs](code/Tests/FocusSearchTests.cs).

```bash
cd tracks/blazor/code-review/code
dotnet test --filter "FullyQualifiedName~FocusSearchTests"
```

</details>

<details><summary>Связанные материалы</summary>

- [Blazor: JavaScript interop](../modules/11-js-interop/overview.ru.md)
- [Blazor: жизненный цикл компонента](../modules/05-lifecycle/overview.ru.md)
- [Blazor: режимы отрисовки](../modules/08-render-modes/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Call JavaScript functions from .NET methods](https://learn.microsoft.com/en-us/aspnet/core/blazor/js-interop/call-javascript-from-dotnet)
- [JavaScript interop: prerendering](https://learn.microsoft.com/en-us/aspnet/core/blazor/js-interop/#javascript-interop-in-prerendered-components)
- [ASP.NET Core Blazor data binding](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/data-binding)

</details>
