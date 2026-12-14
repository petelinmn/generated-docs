---
title: "Blazor: первое приложение и режимы отрисовки"
lang: ru
track: blazor
kind: module
doc: overview
slug: 01-first-app
part: 1
levels: [1, 2, 3, 4, 5, 6]
tags: [blazor, razor-components, render-modes, hosting-models, prerendering]
versions: ".NET 11; bUnit 2.15; xUnit v3"
status: draft
updated: 2026-12-14
---

# Blazor: первое приложение и режимы отрисовки

🌐 **Русский** · [English](overview.en.md)

## Коротко

Blazor — это UI-фреймворк из состава ASP.NET Core: интерфейс описывается компонентами на Razor (HTML и C#) вместо JavaScript. Один и тот же компонент может отрисовываться на сервере в готовый HTML, выполняться на сервере с обновлениями по SignalR или работать в браузере на WebAssembly. Где он выполняется, задаёт режим отрисовки (render mode).

## Ключевые идеи

- Компонент — файл `.razor`: разметка плюс блок `@code` с состоянием, параметрами и методами.
- После обработчика события Blazor сам перерисовывает компонент и меняет в DOM только отличия.
- Без режима отрисовки страница статическая (Static SSR): HTML есть, обработчики `@onclick` не работают.
- `@rendermode` делает компонент интерактивным: `InteractiveServer`, `InteractiveWebAssembly` или `InteractiveAuto`.
- Интерактивные компоненты по умолчанию сначала пререндерятся на сервере, поэтому инициализируются дважды.
- Компоненты тестируются без браузера библиотекой bUnit.

## Минимальный пример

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

## Когда применять, а когда нет

- ✅ Команда пишет на C#, нужен интерактивный веб-интерфейс и общие с сервером типы и валидация.
- ✅ Внутренние приложения, панели администрирования, формы поверх существующего ASP.NET Core.
- ❌ Нужна богатая экосистема JavaScript-библиотек — проще [React](../../../react/overview.ru.md) или [Angular](../../../angular/overview.ru.md).
- ❌ Публичный сайт, где важен минимальный объём первой загрузки и почти нет интерактивности: хватит Static SSR или обычного HTML.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | создание проекта, структура, первый компонент, режимы отрисовки |
| [2. Продвинутая теория](advanced.ru.md) | что сервер отдаёт браузеру, пререндеринг, выбор режима, `HtmlRenderer` |
| [3. Экспертная теория](expert.ru.md) | как устроено, справочник шаблона и API, подвохи, собеседование |
| [4. Квиз](quiz.ru.md) и [упражнения](exercises.ru.md) | 10 вопросов и 4 задачи |
| [5. Запускаемые примеры](code/Examples/) | компоненты и хост, а также [решения упражнений](code/Solutions/) |
| [6. Тесты](code/Tests/) | `dotnet test` в папке `code/` |

## Связанные материалы

- Пререквизиты: [C#: ASP.NET Core Minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/overview.ru.md), [C#: DI и конфигурация](../../../csharp/modules/13-di-config-logging/overview.ru.md)
- Дальше: [02 · Компоненты и Razor](../02-components-and-razor/overview.ru.md)
- То же в других треках: [React](../../../react/overview.ru.md), [Angular](../../../angular/overview.ru.md)
