---
title: "Blazor: режимы отрисовки — продвинутая теория"
lang: ru
track: blazor
kind: module
doc: advanced
slug: 08-render-modes
part: 2
tags: [blazor, render-modes, prerendering, interactive-server, webassembly, static-ssr]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: режимы отрисовки — продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## Острова на статической странице

**Код:** [`Ex03_IslandPage.razor`](code/Examples/Ex03_IslandPage.razor)

```razor
@page "/island"

<h1>Static page</h1>
<Ex01_Info />
<Ex02_Counter Start="5" @rendermode="InteractiveServer" />
<Ex01_Info @rendermode="InteractiveServer" />
```

В HTML такой страницы:

```text
<p class="info">Static interactive=False assigned=none</p>
<!--Blazor:{"type":"server",…}--><button disabled>count: 5</button><!--Blazor:{…}-->
<!--Blazor:{"type":"server",…}--><p class="info">Static interactive=False assigned=InteractiveServerRenderMode</p><!--Blazor:{…}-->
```

Комментарии `<!--Blazor:…-->` — метки, по которым скрипт запускает интерактивные компоненты. `AssignedRenderMode` уже известен при пререндеринге, а `IsInteractive` ещё `false`.

## Без пререндеринга

**Код:** [`Ex03_NoPrerender.razor`](code/Examples/Ex03_NoPrerender.razor)

```razor
@page "/no-prerender"
@rendermode @(new InteractiveServerRenderMode(prerender: false))

<h1>Rendered only when the circuit is ready</h1>
<Ex01_Info />
```

Сервер отдаёт только метку: ни заголовка, ни текста до подключения. Это убирает двойную инициализацию, но ухудшает первое отображение и индексацию.

## Сервер для примеров

**Код:** [`Ex06_App.razor`](code/Examples/Ex06_App.razor), [`Ex06_Host.cs`](code/Examples/Ex06_Host.cs)

```razor
<!DOCTYPE html>
<html lang="en">
<body>
    <Router AppAssembly="typeof(Ex06_App).Assembly">
        <Found Context="routeData">
            <RouteView RouteData="routeData" />
        </Found>
    </Router>
    <script src="_framework/blazor.web.js"></script>
</body>
</html>
```

```csharp
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Examples;

public static class Ex06_Host
{
    public static async Task<(WebApplication App, Uri Address)> StartAsync()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Logging.ClearProviders();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Services.AddRazorComponents()
            .AddInteractiveServerComponents();

        var app = builder.Build();
        app.MapRazorComponents<Ex06_App>()
            .AddInteractiveServerRenderMode();
        await app.StartAsync();

        var address = app.Services.GetRequiredService<IServer>()
            .Features.Get<IServerAddressesFeature>()!.Addresses.First();
        return (app, new Uri(address));
    }
}
```

## Выбор режима

| Задача | Режим |
|---|---|
| Контент, формы с отправкой | Static SSR |
| Внутренние инструменты, быстрый старт, доступ к серверу | Interactive Server |
| Офлайн, мало нагрузки на сервер, работа без постоянной связи | WebAssembly |
| Быстрый первый визит и работа в браузере потом | Auto |

## Лучшие практики

- Начинайте со статики и добавляйте интерактивность островами.
- Делайте интерактивные компоненты листьями дерева.
- Учитывайте двойную инициализацию при пререндеринге (модуль 09).
- Для Auto и WebAssembly держите компоненты в клиентском проекте и не обращайтесь из них к серверным сервисам напрямую.

## Частые ошибки

- ❌ Глобальная интерактивность ради одной кнопки → ✅ остров.
- ❌ `HttpContext` в интерактивном компоненте → ✅ он доступен только при статической отрисовке.
- ❌ Отключать пререндеринг, чтобы «починить» двойной запрос → ✅ сохраняйте состояние.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [C#: Minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/overview.ru.md)

## Источники

- [Render modes](https://learn.microsoft.com/aspnet/core/blazor/components/render-modes?view=aspnetcore-11.0)
- [Prerendering](https://learn.microsoft.com/aspnet/core/blazor/components/prerender?view=aspnetcore-11.0)
