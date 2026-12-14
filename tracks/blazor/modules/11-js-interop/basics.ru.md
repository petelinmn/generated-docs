---
title: "Blazor: JavaScript interop — базовая теория"
lang: ru
track: blazor
kind: module
doc: basics
slug: 11-js-interop
part: 2
tags: [blazor, js-interop, javascript-modules, element-reference, disposal]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: JavaScript interop — базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

**Пререквизиты:** [05 · Жизненный цикл](../05-lifecycle/basics.ru.md) · **Время:** ~1,5 ч

## Зачем это нужно

Ширину элемента, буфер обмена или стороннюю библиотеку графиков из C# напрямую не получить.

## Вызов без своего файла

**Код:** [`Ex01_Title.razor`](code/Examples/Ex01_Title.razor)

```razor
@inject IJSRuntime JS

<button id="set" @onclick="SetAsync">set title</button>
<p id="title">@title</p>

@code {
    private string title = "";

    private async Task SetAsync()
    {
        await JS.SetValueAsync("document.title", "From .NET");           // .NET 10+
        title = await JS.GetValueAsync<string>("document.title");
    }
}
```

`InvokeAsync<T>` вызывает функцию и возвращает результат, `InvokeVoidAsync` — без результата. `SetValueAsync` и `GetValueAsync` читают и пишут свойства.

## Модуль рядом с компонентом

**Код:** [`Ex02_Measure.razor`](code/Examples/Ex02_Measure.razor), [`Ex02_Measure.razor.js`](code/Examples/Ex02_Measure.razor.js)

```razor
@implements IAsyncDisposable
@inject IJSRuntime JS

<div @ref="box" style="width: 320px">measure me</div>
<p id="width">@width</p>

@code {
    private ElementReference box;
    private IJSObjectReference? module;
    private double width;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            module = await JS.InvokeAsync<IJSObjectReference>(
                "import", "./_content/Examples/Ex02_Measure.razor.js");
            width = await module.InvokeAsync<double>("getWidth", box);
            StateHasChanged();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (module is null)
        {
            return;
        }

        try
        {
            await module.DisposeAsync();
        }
        catch (JSDisconnectedException)
        {
            // The circuit is gone, so is everything on the browser side.
        }
    }
}
```

```javascript
export function getWidth(element) {
    return element.getBoundingClientRect().width;
}
```

- Файл `Ex02_Measure.razor.js` лежит рядом с компонентом. Из библиотеки компонентов он доступен по адресу `./_content/<Сборка>/…`.
- Вызывать можно только из `OnAfterRenderAsync` и обработчиков: раньше элемента нет.
- `ElementReference` приходит в функцию настоящим DOM-элементом.

В браузере этот пример показывает `320`.

## Ошибки новичка

- ❌ Вызвать JavaScript в `OnInitializedAsync` → ✅ `OnAfterRenderAsync(firstRender)`.
- ❌ Не вызвать `StateHasChanged` после получения значения в `OnAfterRender` → ✅ вызвать.
- ❌ `<script>` внутри разметки компонента → ✅ модуль `.js`.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [JavaScript](../../../javascript/overview.ru.md)

## Источники

- [Call JavaScript functions from .NET](https://learn.microsoft.com/aspnet/core/blazor/javascript-interoperability/call-javascript-from-dotnet?view=aspnetcore-11.0)
- [JavaScript location](https://learn.microsoft.com/aspnet/core/blazor/javascript-interoperability/location-of-javascript?view=aspnetcore-11.0)
