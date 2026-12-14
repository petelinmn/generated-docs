---
title: "Exercises: Blazor WebAssembly"
lang: en
track: blazor
kind: module
doc: exercises
slug: 16-webassembly-in-depth
part: 3
tags: [blazor, webassembly, js-interop, lazy-loading, aot, trimming]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Exercises: Blazor WebAssembly

🌐 [Русский](exercises.ru.md) · **English**

> The solution code is in [code/solutions/](code/Solutions/); in the application they open on the `/solutions` page.

## 1. 🟢 A network indicator

**Task:** show whether the browser is online without a JavaScript file of your own.

**Expected result:** after the network is turned off the "check" button shows `offline`.

<details><summary>Hint</summary>

`JSHost.GlobalThis` gives access to the `navigator` object.

</details>

<details><summary>Solution</summary>

```razor
@using System.Runtime.InteropServices.JavaScript
@using System.Runtime.Versioning
@attribute [SupportedOSPlatform("browser")]

<p id="online">@(online ? "online" : "offline")</p>
<button id="check" @onclick="Check">check</button>

@code {
    private bool online;

    protected override void OnInitialized() => Check();

    private void Check() =>
        online = JSHost.GlobalThis.GetPropertyAsJSObject("navigator")!.GetPropertyAsBoolean("onLine");
}
```

File: [`S01_ConnectionStatus.razor`](code/Solutions/S01_ConnectionStatus.razor).

</details>

## 2. 🟢 Settings from appsettings

**Task:** print the title and page size from `wwwroot/appsettings.json`.

**Expected result:** `Tea shop, page size 20`.

<details><summary>Hint</summary>

Inject `IConfiguration`; nested keys are written with a colon.

</details>

<details><summary>Solution</summary>

```razor
@inject IConfiguration Configuration

<p id="settings">@Configuration["Shop:Title"], page size @Configuration["Shop:PageSize"]</p>
```

File: [`S02_Settings.razor`](code/Solutions/S02_Settings.razor).

</details>

## 3. 🟡 A visit counter

**Task:** keep the number of visits in `localStorage` through `[JSImport]`.

**Expected result:** the number grows after a page reload.

<details><summary>Hint</summary>

The function name in `[JSImport]` may start with `globalThis.`.

</details>

<details><summary>Solution</summary>

```csharp
using System.Runtime.InteropServices.JavaScript;
using System.Runtime.Versioning;

namespace Solutions;

[SupportedOSPlatform("browser")]
public static partial class Storage
{
    [JSImport("globalThis.localStorage.getItem")]
    public static partial string? GetItem(string key);

    [JSImport("globalThis.localStorage.setItem")]
    public static partial void SetItem(string key, string value);
}
```

```razor
@using System.Runtime.Versioning
@attribute [SupportedOSPlatform("browser")]

<p id="visits">visits: @visits</p>

@code {
    private int visits;

    protected override void OnInitialized()
    {
        visits = int.TryParse(Storage.GetItem("visits"), out var saved) ? saved + 1 : 1;
        Storage.SetItem("visits", visits.ToString());
    }
}
```

File: [`Storage.cs`](code/Solutions/Storage.cs), [`S03_Visits.razor`](code/Solutions/S03_Visits.razor).

</details>
