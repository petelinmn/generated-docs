---
title: "Упражнения: JavaScript interop"
lang: ru
track: blazor
kind: module
doc: exercises
slug: 11-js-interop
part: 2
tags: [blazor, js-interop, javascript-modules, element-reference, disposal]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Упражнения: JavaScript interop

🌐 **Русский** · [English](exercises.en.md)

> Код решений лежит в [code/solutions/](code/Solutions/).

## 1. 🟢 Типизированное хранилище

**Задача:** сервис над `localStorage` для любых типов.

**Ожидаемый результат:** массив `[1,2]` сохраняется и читается обратно.

<details><summary>Подсказка</summary>

`JsonSerializer` и два вызова.

</details>

<details><summary>Решение</summary>

```csharp
using System.Text.Json;
using Microsoft.JSInterop;

namespace Solutions;

public sealed class BrowserStorage(IJSRuntime js)
{
    public ValueTask SetAsync<T>(string key, T value) =>
        js.InvokeVoidAsync("localStorage.setItem", key, JsonSerializer.Serialize(value));

    public async ValueTask<T?> GetAsync<T>(string key)
    {
        var json = await js.InvokeAsync<string?>("localStorage.getItem", key);
        return json is null ? default : JsonSerializer.Deserialize<T>(json);
    }
}
```

Файл: [`BrowserStorage.cs`](code/Solutions/BrowserStorage.cs).

</details>

## 2. 🟢 Кнопка копирования

**Задача:** копировать текст и сообщать результат.

**Ожидаемый результат:** надпись `Copied` или `Failed`.

<details><summary>Подсказка</summary>

`navigator.clipboard.writeText` и `JSException`.

</details>

<details><summary>Решение</summary>

```razor
@inject IJSRuntime JS

<button @onclick="CopyAsync">@label</button>

@code {
    [Parameter, EditorRequired] public string Text { get; set; } = "";

    private string label = "Copy";

    private async Task CopyAsync()
    {
        try
        {
            await JS.InvokeVoidAsync("navigator.clipboard.writeText", Text);
            label = "Copied";
        }
        catch (JSException)
        {
            label = "Failed";       // no permission or an insecure context
        }
    }
}
```

Файл: [`S02_CopyButton.razor`](code/Solutions/S02_CopyButton.razor).

</details>

## 3. 🔴 Элемент стал видимым

**Задача:** вызвать событие, когда блок появился на экране, и всё освободить.

**Ожидаемый результат:** событие происходит после прокрутки, один раз.

<details><summary>Подсказка</summary>

`IntersectionObserver` и `DotNetObjectReference`.

</details>

<details><summary>Решение</summary>

```razor
@implements IAsyncDisposable
@inject IJSRuntime JS

<div @ref="element">@ChildContent</div>

@code {
    [Parameter] public RenderFragment? ChildContent { get; set; }
    [Parameter] public EventCallback OnVisible { get; set; }

    private ElementReference element;
    private IJSObjectReference? module;
    private IJSObjectReference? observer;
    private DotNetObjectReference<S03_Visible>? self;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            module = await JS.InvokeAsync<IJSObjectReference>("import", "./_content/Solutions/visible.js");
            self = DotNetObjectReference.Create(this);
            observer = await module.InvokeAsync<IJSObjectReference>("observe", element, self);
        }
    }

    [JSInvokable]
    public Task Visible() => OnVisible.InvokeAsync();

    public async ValueTask DisposeAsync()
    {
        try
        {
            if (observer is not null)
            {
                await observer.InvokeVoidAsync("disconnect");
                await observer.DisposeAsync();
            }

            if (module is not null)
            {
                await module.DisposeAsync();
            }
        }
        catch (JSDisconnectedException)
        {
        }
        finally
        {
            self?.Dispose();
        }
    }
}
```

Файл: [`S03_Visible.razor`](code/Solutions/S03_Visible.razor).

</details>
