---
title: "Blazor"
lang: ru
track: blazor
kind: track
doc: overview
slug: blazor
tags: [blazor, razor-components, aspnet-core, webassembly, csharp]
versions: ".NET 11"
default_level: 6
status: draft
updated: 2026-12-28
---

# Blazor

🌐 **Русский** · [English](overview.en.md)

## Коротко

Blazor — часть ASP.NET Core для веб-интерфейсов на C#. Интерфейс собирается из компонентов Razor; один и тот же компонент может отрисовываться на сервере статически, работать интерактивно по соединению SignalR или выполняться в браузере на WebAssembly. Трек опирается на [трек C#](../csharp/overview.ru.md): язык, async/await и ASP.NET Core здесь не повторяются.

## Окружение

| Что | Инструмент |
|---|---|
| SDK | .NET 11 SDK |
| Редактор | Visual Studio, Rider или VS Code с C# Dev Kit |
| Новый проект | `dotnet new blazor` |
| Код модуля | `code/Code.slnx`: `Examples/` и `Solutions/` (Razor class libraries), `Tests/` (xUnit v3 и bUnit) |
| Запустить все тесты модуля | `dotnet test` в `code/` |
| Запустить один пример | `dotnet test --filter-method "*Имя*"` в `code/` |

Понятия трека собраны в [словаре](glossary.ru.md).

## Дорожная карта

Модули по умолчанию генерируются до уровня 6: теория, квиз, упражнения, код и тесты.

### Часть 1. Основы

- [01 · Первое приложение](modules/01-first-app/overview.ru.md) — шаблон проекта, структура, режимы отрисовки в двух словах
- [02 · Компоненты и Razor](modules/02-components-and-razor/overview.ru.md) — синтаксис Razor, параметры, `ChildContent`, CSS isolation
- [03 · Привязка данных и события](modules/03-data-binding-and-events/overview.ru.md) — `@bind`, `EventCallback`, async-обработчики
- [04 · Композиция компонентов](modules/04-component-composition/overview.ru.md) — шаблоны, каскадные значения, `@ref`, обобщённые компоненты
- [05 · Жизненный цикл](modules/05-lifecycle/overview.ru.md) — `OnInitialized`, `OnParametersSet`, `OnAfterRender`, освобождение ресурсов
- [06 · Маршрутизация и навигация](modules/06-routing-and-navigation/overview.ru.md) — `@page`, параметры маршрута и строки запроса, `NavigationManager`, макеты
- [07 · Формы и валидация](modules/07-forms-and-validation/overview.ru.md) — `EditForm`, поля ввода, `DataAnnotations`, формы при статической отрисовке

### Часть 2. Продвинутые темы

- [08 · Режимы отрисовки](modules/08-render-modes/overview.ru.md) — Static SSR, Interactive Server, WebAssembly, Auto, пререндеринг, границы
- [09 · DI и состояние](modules/09-dependency-injection-and-state/overview.ru.md) — времена жизни сервисов, общее состояние, сохранение при пререндеринге
- [10 · Данные и HTTP](modules/10-data-and-http/overview.ru.md) — `HttpClient`, потоковая отрисовка, EF Core, отмена
- [11 · JavaScript interop](modules/11-js-interop/overview.ru.md) — вызовы в обе стороны, модули, ссылки на элементы
- [12 · Аутентификация и авторизация](modules/12-authentication/overview.ru.md) — `AuthorizeView`, `[Authorize]`, Identity
- [13 · Ошибки и логирование](modules/13-error-handling-and-logging/overview.ru.md) — `ErrorBoundary`, диагностика circuit, метрики
- [14 · Тестирование с bUnit](modules/14-testing-bunit/overview.ru.md) — рендер, поиск, события, подмены, end-to-end с Playwright

### Часть 3. Темы для опытных

- [15 · Производительность отрисовки](modules/15-rendering-performance/overview.ru.md) — `ShouldRender`, `@key`, виртуализация, дерево отрисовки
- [16 · WebAssembly изнутри](modules/16-webassembly-in-depth/overview.ru.md) — загрузка, trimming, AOT, ленивые сборки, PWA
- [17 · Interactive Server изнутри](modules/17-interactive-server-in-depth/overview.ru.md) — circuit, переподключение, память, масштабирование SignalR
- [18 · Безопасность](modules/18-security/overview.ru.md) — XSS, CSRF, доверие к клиенту, CSP
- [19 · Развёртывание](modules/19-deployment/overview.ru.md) — публикация, контейнеры, статический хостинг, sticky sessions
- [20 · Архитектура приложения](modules/20-architecture/overview.ru.md) — структура решения, Razor class libraries, MAUI Blazor Hybrid

## Код-ревью

[Задачи на код-ревью](code-review/overview.ru.md) — изменения из PR с заложенными проблемами, темы перемешаны.

## Библиотеки

- [QuickGrid](libraries/quickgrid/overview.ru.md) — таблица данных от команды ASP.NET Core
- [MudBlazor](libraries/mudblazor/overview.ru.md) — набор компонентов в стиле Material Design
- [bUnit](libraries/bunit/overview.ru.md) — тестирование компонентов без браузера

## Рецепты

- [Таблица с виртуализацией](recipes/data-grid-virtualization/overview.ru.md) — постраничная загрузка и сортировка большого набора
- [Вход с ASP.NET Core Identity](recipes/identity-auth/overview.ru.md) — регистрация, роли, защищённые страницы
- [Панель реального времени](recipes/realtime-dashboard/overview.ru.md) — живые обновления из фонового сервиса

## Проекты

- [Доска задач](projects/task-board/overview.ru.md) — CRUD, авторизация, два режима отрисовки и тесты

## Связанные треки

- [C#](../csharp/overview.ru.md) — язык, ASP.NET Core, EF Core и тестирование
- [WPF](../wpf/overview.ru.md) — настольный интерфейс на C# и XAML
- [React](../react/overview.ru.md), [Angular](../angular/overview.ru.md) — те же идеи компонентов на TypeScript
- [Тестирование](../testing/overview.ru.md)

## Источники

- [Обзор ASP.NET Core Blazor](https://learn.microsoft.com/aspnet/core/blazor/?view=aspnetcore-11.0)
- [Режимы отрисовки](https://learn.microsoft.com/aspnet/core/blazor/components/render-modes?view=aspnetcore-11.0)
