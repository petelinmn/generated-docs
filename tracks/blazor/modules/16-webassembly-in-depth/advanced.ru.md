---
title: "Blazor: WebAssembly — продвинутая теория"
lang: ru
track: blazor
kind: module
doc: advanced
slug: 16-webassembly-in-depth
part: 3
tags: [blazor, webassembly, js-interop, lazy-loading, aot, trimming]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: WebAssembly — продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## JSImport и JSExport

В WebAssembly C# и JavaScript работают в одном процессе, поэтому есть прямой interop. Генератор кода создаёт обёртки на этапе компиляции; проекту нужно `AllowUnsafeBlocks`.

**Код:** [`Interop.cs`](code/Examples/Interop.cs)

```csharp
using System.Runtime.InteropServices.JavaScript;
using System.Runtime.Versioning;

namespace Examples;

[SupportedOSPlatform("browser")]
public static partial class Interop
{
    // JavaScript -> .NET
    [JSImport("getUserAgent", "interop")]
    public static partial string GetUserAgent();

    [JSImport("callDotNet", "interop")]
    public static partial Task<int> CallDotNetAsync(int a, int b);

    // Called from JavaScript through getAssemblyExports.
    [JSExport]
    public static int Add(int a, int b) => a + b;
}
```

JavaScript-модуль вызывает экспортированный метод через `getAssemblyExports`:

**Код:** [`wwwroot/js/interop.js`](code/Examples/wwwroot/js/interop.js)

```javascript
export function getUserAgent() {
    return navigator.userAgent;
}

export async function callDotNet(a, b) {
    const { getAssemblyExports } = await globalThis.getDotnetRuntime(0);
    const exports = await getAssemblyExports("Examples.dll");
    return exports.Examples.Interop.Add(a, b);
}
```

Модуль загружают до первого вызова:

**Код:** [`Pages/InteropPage.razor`](code/Examples/Pages/InteropPage.razor)

```razor
@page "/interop"
@using System.Runtime.Versioning
@attribute [SupportedOSPlatform("browser")]

<h1>Ex03: JSImport and JSExport</h1>
<p id="agent">@agent</p>
<p id="sum">@sum</p>

@code {
    private string agent = "";
    private string sum = "";

    protected override async Task OnInitializedAsync()
    {
        // The path is relative to the _framework folder.
        await JSHost.ImportAsync("interop", "../js/interop.js");
        agent = Interop.GetUserAgent();
        sum = $"2 + 3 = {await Interop.CallDotNetAsync(2, 3)}";
    }
}
```

Страница показывает строку user agent и `2 + 3 = 5`: вызов прошёл из C# в JavaScript и обратно в C#.

| | `IJSRuntime` | `[JSImport]` |
|---|---|---|
| Где работает | все интерактивные режимы | только в браузере |
| Вызовы | асинхронные | синхронные и асинхронные |
| Типы | через JSON | прямое преобразование, набор ограничен |

## Ленивая загрузка

Сборку можно не скачивать при старте. Её перечисляют в проекте:

```xml
<ItemGroup>
  <BlazorWebAssemblyLazyLoad Include="Reports.wasm" />
</ItemGroup>
```

и загружают перед маршрутизацией:

**Код:** [`App.razor`](code/Examples/App.razor)

```razor
@using System.Reflection
@inject LazyAssemblyLoader Loader

<Router AppAssembly="typeof(App).Assembly" AdditionalAssemblies="lazy"
        OnNavigateAsync="LoadAsync" NotFoundPage="typeof(Pages.NotFound)">
    <Navigating><p id="loading">Loading…</p></Navigating>
    <Found Context="routeData">
        <nav>
            <a href="">home</a> <a href="data">data</a>
            <a href="interop">interop</a> <a href="reports">reports</a>
            <a href="solutions">solutions</a>
        </nav>
        <RouteView RouteData="routeData" />
    </Found>
</Router>

@code {
    private readonly List<Assembly> lazy = [];

    private async Task LoadAsync(NavigationContext context)
    {
        if (context.Path == "reports" && lazy.Count == 0)
        {
            lazy.AddRange(await Loader.LoadAssembliesAsync(["Reports.wasm"]));
        }
    }
}
```

Пока открыта главная страница, файл `Reports` не запрашивается; он скачивается при переходе на `/reports`. Типы из такой сборки нельзя использовать в коде, который выполняется до загрузки, — иначе она понадобится сразу.

## Лучшие практики

- Публикуйте с trimming (он включён по умолчанию) и проверяйте именно опубликованное приложение.
- Отдавайте готовые сжатые файлы (`.br`, `.gz`), которые создаёт публикация.
- Лениво загружайте редко используемые разделы.
- Долгие вычисления разбивайте на части с `await`, чтобы интерфейс отвечал.

## Частые ошибки

- Отражение по типам, которые trimming удалил: в разработке работает, после публикации нет.
- Тяжёлый цикл без `await`: вкладка замирает.
- `[JSImport]` в компоненте, который выполняется и на сервере при prerendering.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [JavaScript interop](../11-js-interop/advanced.ru.md)

## Источники

- [JSImport/JSExport interop](https://learn.microsoft.com/aspnet/core/blazor/javascript-interoperability/import-export-interop?view=aspnetcore-11.0)
- [Lazy load assemblies](https://learn.microsoft.com/aspnet/core/blazor/webassembly-lazy-load-assemblies?view=aspnetcore-11.0)
