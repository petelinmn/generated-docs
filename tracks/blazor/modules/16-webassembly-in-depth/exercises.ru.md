---
title: "Упражнения: Blazor WebAssembly"
lang: ru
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

# Упражнения: Blazor WebAssembly

🌐 **Русский** · [English](exercises.en.md)

> Код решений лежит в [code/solutions/](code/Solutions/); в приложении они открываются на странице `/solutions`.

## 1. 🟢 Индикатор сети

**Задача:** покажите, онлайн ли браузер, без своего JavaScript-файла.

**Ожидаемый результат:** после отключения сети кнопка «check» показывает `offline`.

<details><summary>Подсказка</summary>

`JSHost.GlobalThis` даёт доступ к объекту `navigator`.

</details>

<details><summary>Решение</summary>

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

Файл: [`S01_ConnectionStatus.razor`](code/Solutions/S01_ConnectionStatus.razor).

</details>

## 2. 🟢 Настройки из appsettings

**Задача:** выведите название и размер страницы из `wwwroot/appsettings.json`.

**Ожидаемый результат:** `Tea shop, page size 20`.

<details><summary>Подсказка</summary>

Внедрите `IConfiguration`; вложенные ключи пишутся через двоеточие.

</details>

<details><summary>Решение</summary>

```razor
@inject IConfiguration Configuration

<p id="settings">@Configuration["Shop:Title"], page size @Configuration["Shop:PageSize"]</p>
```

Файл: [`S02_Settings.razor`](code/Solutions/S02_Settings.razor).

</details>

## 3. 🟡 Счётчик визитов

**Задача:** храните число посещений в `localStorage` через `[JSImport]`.

**Ожидаемый результат:** после перезагрузки страницы число растёт.

<details><summary>Подсказка</summary>

Имя функции в `[JSImport]` может начинаться с `globalThis.`.

</details>

<details><summary>Решение</summary>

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

Файл: [`Storage.cs`](code/Solutions/Storage.cs), [`S03_Visits.razor`](code/Solutions/S03_Visits.razor).

</details>
