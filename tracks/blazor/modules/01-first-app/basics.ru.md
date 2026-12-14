---
title: "Blazor: первое приложение — базовая теория"
lang: ru
track: blazor
kind: module
doc: basics
slug: 01-first-app
part: 1
tags: [blazor, razor-components, render-modes, hosting-models, prerendering]
versions: ".NET 11; bUnit 2.15; xUnit v3"
status: draft
updated: 2026-12-14
---

# Blazor: первое приложение — базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/) · [6. Тесты](code/Tests/)

**Пререквизиты:** C# (классы, свойства, лямбды), начальный [ASP.NET Core](../../../csharp/modules/14-aspnet-core-minimal-api/basics.ru.md), HTML · **Время:** ~1,5 ч

## Зачем это нужно

Обычное веб-приложение — это два мира: сервер на C# и интерфейс на JavaScript, между ними контракт, который надо поддерживать дважды. Blazor позволяет писать интерфейс на C#: те же типы, те же правила валидации, тот же отладчик.

## Создать и запустить

```bash
dotnet new blazor -o app    # Blazor Web App, interactivity: Server
cd app
dotnet run                  # the URL is printed in the console
```

Шаблон `blazor` создаёт **Blazor Web App** — приложение ASP.NET Core, которое отдаёт компоненты. Есть и отдельный шаблон `blazorwasm` — приложение, целиком работающее в браузере без своего сервера.

| Файл | Что в нём |
|---|---|
| `Program.cs` | регистрация сервисов и конвейер запросов |
| `Components/App.razor` | корневой компонент: `<html>`, `<head>`, скрипт `blazor.web.js` |
| `Components/Routes.razor` | маршрутизатор `<Router>` |
| `Components/Layout/` | макеты (layouts), меню |
| `Components/Pages/` | страницы — компоненты с директивой `@page` |
| `Components/_Imports.razor` | общие `@using` для компонентов |
| `wwwroot/` | статические файлы |

## Program.cs

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();      // services for circuits

var app = builder.Build();

app.MapStaticAssets();
app.MapRazorComponents<App>()               // endpoints for every @page
    .AddInteractiveServerRenderMode();      // allow @rendermode InteractiveServer

app.Run();
```

Это сокращённый `Program.cs` шаблона: без обработки ошибок и перенаправления на HTTPS.

## Первый компонент

**Код:** [`Ex01_Greeting.razor`](code/Examples/Ex01_Greeting.razor)

```razor
<h1>Hello, @Name!</h1>
<p>Clicked @count times</p>
<button @onclick="Increment">Click me</button>

@code {
    [Parameter]
    public string Name { get; set; } = "Blazor";

    private int count;

    private void Increment() => count++;
}
```

- `@Name` и `@count` — вывод значений C# в разметку; текст кодируется для HTML автоматически.
- `@onclick` — обработчик события на C#.
- `[Parameter]` — значение, которое задаёт родитель: `<Ex01_Greeting Name="Ann" />`.
- Имя файла становится именем класса, а тег компонента — это имя класса. Имя компонента начинается с заглавной буквы.

## Режимы отрисовки

Компонент не знает заранее, где будет работать. Это задаётся при использовании (`<Counter @rendermode="InteractiveServer" />`) или в самой странице (`@rendermode InteractiveServer`).

| Режим | Где выполняется C# | Реагирует на события | Что нужно |
|---|---|---|---|
| без режима (Static SSR) | на сервере, один раз на запрос | нет | ничего лишнего |
| `InteractiveServer` | на сервере | да, по SignalR (WebSocket) | постоянное соединение |
| `InteractiveWebAssembly` | в браузере | да | загрузка .NET runtime и сборок |
| `InteractiveAuto` | сначала сервер, потом браузер | да | оба варианта |

```razor
@page "/counter"
@rendermode InteractiveServer

<button @onclick="() => count++">Clicked @count times</button>

@code {
    private int count;
}
```

Уберите `@rendermode` — кнопка появится, но нажатие ничего не сделает. Это самая частая неожиданность в начале.

## Тест без браузера

bUnit отрисовывает компонент в памяти и позволяет нажимать кнопки:

```csharp
public sealed class ExamplesTests : BunitContext
{
    [Fact]
    public void Greeting_shows_the_parameter_and_counts_clicks()
    {
        var cut = Render<Ex01_Greeting>(p => p.Add(x => x.Name, "Ann"));

        cut.Find("button").Click();
        cut.Find("button").Click();

        Assert.Equal("Hello, Ann!", cut.Find("h1").TextContent);
        Assert.Equal("Clicked 2 times", cut.Find("p").TextContent);
    }
}
```

Запуск всех примеров модуля: `dotnet test` в папке `code/`.

## Ошибки новичка

- ❌ Кнопка «не работает», потому что не задан режим отрисовки → ✅ добавить `@rendermode` и убедиться, что он разрешён в `Program.cs`.
- ❌ Компонент с маленькой буквы (`counter.razor`) → ✅ имя компонента — с заглавной.
- ❌ `@onclick="Increment()"` — метод вызовется при отрисовке, а не по клику → ✅ `@onclick="Increment"` или лямбда `@onclick="() => Add(5)"`.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md), [02 · Компоненты и Razor](../02-components-and-razor/basics.ru.md)
- То же в других треках: компоненты и состояние в [React](../../../react/overview.ru.md) и [Angular](../../../angular/overview.ru.md)

## Источники

- [ASP.NET Core Blazor](https://learn.microsoft.com/aspnet/core/blazor/?view=aspnetcore-11.0)
- [Blazor project structure](https://learn.microsoft.com/aspnet/core/blazor/project-structure?view=aspnetcore-11.0)
- [Blazor render modes](https://learn.microsoft.com/aspnet/core/blazor/components/render-modes?view=aspnetcore-11.0)
