---
title: "Blazor: WebAssembly — advanced"
lang: en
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

# Blazor: WebAssembly — advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

## JSImport and JSExport

In WebAssembly C# and JavaScript work in one process, so there is direct interop. A source generator creates the wrappers at compile time; the project needs `AllowUnsafeBlocks`.

**Code:** [`Interop.cs`](code/Examples/Interop.cs)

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

A JavaScript module calls the exported method through `getAssemblyExports`:

**Code:** [`wwwroot/js/interop.js`](code/Examples/wwwroot/js/interop.js)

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

The module is loaded before the first call:

**Code:** [`Pages/InteropPage.razor`](code/Examples/Pages/InteropPage.razor)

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

The page shows the user agent string and `2 + 3 = 5`: the call went from C# to JavaScript and back into C#.

| | `IJSRuntime` | `[JSImport]` |
|---|---|---|
| Where it works | all interactive modes | in the browser only |
| Calls | asynchronous | synchronous and asynchronous |
| Types | through JSON | direct conversion, a limited set |

## Lazy loading

An assembly need not be downloaded at startup. It is listed in the project:

```xml
<ItemGroup>
  <BlazorWebAssemblyLazyLoad Include="Reports.wasm" />
</ItemGroup>
```

and loaded before routing:

**Code:** [`App.razor`](code/Examples/App.razor)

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

While the home page is open, the `Reports` file is not requested; it is downloaded on navigating to `/reports`. Types from such an assembly cannot be used in code that runs before the load, otherwise it is needed at once.

## Best practices

- Publish with trimming (it is on by default) and test the published application itself.
- Serve the ready compressed files (`.br`, `.gz`) that publishing creates.
- Load rarely used sections lazily.
- Split long computations into parts with `await` so that the UI responds.

## Common mistakes

- Reflection over types that trimming removed: works in development, not after publishing.
- A heavy loop without `await`: the tab freezes.
- `[JSImport]` in a component that also runs on the server during prerendering.

## Related materials

- [Expert](expert.en.md)
- [JavaScript interop](../11-js-interop/advanced.en.md)

## Sources

- [JSImport/JSExport interop](https://learn.microsoft.com/aspnet/core/blazor/javascript-interoperability/import-export-interop?view=aspnetcore-11.0)
- [Lazy load assemblies](https://learn.microsoft.com/aspnet/core/blazor/webassembly-lazy-load-assemblies?view=aspnetcore-11.0)
