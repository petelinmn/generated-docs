---
title: "Blazor: JavaScript interop — продвинутая теория"
lang: ru
track: blazor
kind: module
doc: advanced
slug: 11-js-interop
part: 2
tags: [blazor, js-interop, javascript-modules, element-reference, disposal]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: JavaScript interop — продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## Вызовы из JavaScript

**Код:** [`Ex03_Keys.razor`](code/Examples/Ex03_Keys.razor), [`wwwroot/keys.js`](code/Examples/wwwroot/keys.js)

```razor
@implements IAsyncDisposable
@inject IJSRuntime JS

<p id="keys">keys: @count, last: @last</p>

@code {
    private int count;
    private string last = "";
    private IJSObjectReference? module;
    private IJSObjectReference? listener;
    private DotNetObjectReference<Ex03_Keys>? self;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            module = await JS.InvokeAsync<IJSObjectReference>("import", "./_content/Examples/keys.js");
            self = DotNetObjectReference.Create(this);
            listener = await module.InvokeAsync<IJSObjectReference>("listen", self);
        }
    }

    [JSInvokable]
    public void OnKey(string key)
    {
        count++;
        last = key;
        StateHasChanged();
    }

    public async ValueTask DisposeAsync()
    {
        try
        {
            if (listener is not null)
            {
                await listener.InvokeVoidAsync("dispose");
                await listener.DisposeAsync();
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

```javascript
export function listen(dotNet) {
    const handler = (event) => dotNet.invokeMethodAsync('OnKey', event.key);
    document.addEventListener('keydown', handler);
    return { dispose: () => document.removeEventListener('keydown', handler) };
}
```

- `DotNetObjectReference.Create(this)` даёт JavaScript ссылку на объект; вызываются только методы с `[JSInvokable]`.
- Вызов приходит вне обработчика Blazor, поэтому нужен `StateHasChanged`.
- Модуль возвращает объект с `dispose`, чтобы подписку можно было снять.

## Порядок освобождения

1. Отписаться в JavaScript.
2. Освободить `IJSObjectReference`.
3. Освободить `DotNetObjectReference`.

`JSDisconnectedException` ловят: если circuit уже разорван, браузерной стороны нет. В проверке в браузере после удаления и повторного создания компонента одно нажатие считается один раз — старый обработчик снят.

## Лучшие практики

- Свой JavaScript — в модулях, а не в глобальных функциях.
- Оборачивайте interop в сервис с типами: компоненты не должны знать имён функций.
- Один вызов с данными лучше десяти мелких: в Interactive Server каждый — по сети.
- Элемент, которым управляет сторонняя библиотека, не заполняйте разметкой Blazor.

## Частые ошибки

- ❌ Не освободить `DotNetObjectReference` → ✅ компонент не соберётся GC.
- ❌ `addEventListener` без снятия → ✅ обработчики копятся.
- ❌ Строить вызов из пользовательского ввода (`eval`) → ✅ фиксированные функции.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [C#: память и GC](../../../csharp/modules/12-memory-and-gc/overview.ru.md)

## Источники

- [Call .NET methods from JavaScript](https://learn.microsoft.com/aspnet/core/blazor/javascript-interoperability/call-dotnet-from-javascript?view=aspnetcore-11.0)
- [Component disposal](https://learn.microsoft.com/aspnet/core/blazor/components/component-disposal?view=aspnetcore-11.0)
