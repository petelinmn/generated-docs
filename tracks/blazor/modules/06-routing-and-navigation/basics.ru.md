---
title: "Blazor: маршрутизация — базовая теория"
lang: ru
track: blazor
kind: module
doc: basics
slug: 06-routing-and-navigation
part: 1
tags: [blazor, routing, navigation, layouts, query-string]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: маршрутизация — базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

**Пререквизиты:** [02 · Компоненты и Razor](../02-components-and-razor/basics.ru.md) · **Время:** ~1,5 ч

## Зачем это нужно

Пользователь открывает ссылку, нажимает «Назад», делится адресом. Маршрутизация связывает адрес с тем, что на экране.

## Маршрутизатор и макет

**Код:** [`Ex01_Routes.razor`](code/Examples/Ex01_Routes.razor), [`Ex01_MainLayout.razor`](code/Examples/Ex01_MainLayout.razor)

```razor
<Router AppAssembly="typeof(Ex01_Routes).Assembly" NotFoundPage="typeof(Ex05_NotFound)">
    <Found Context="routeData">
        <RouteView RouteData="routeData" DefaultLayout="typeof(Ex01_MainLayout)" />
        <FocusOnNavigate RouteData="routeData" Selector="h1" />
    </Found>
</Router>
```

```razor
@inherits LayoutComponentBase

<nav>
    <NavLink href="" Match="NavLinkMatch.All">Home</NavLink>
    <NavLink href="products/1">Product</NavLink>
    <NavLink href="search">Search</NavLink>
</nav>

<main>@Body</main>
```

- `Router` ищет компоненты с `@page` в сборке `AppAssembly`.
- `RouteView` отрисовывает найденную страницу внутри `DefaultLayout`; страница может выбрать другой макет директивой `@layout`.
- `FocusOnNavigate` переносит фокус на заголовок после перехода — это помогает программам чтения с экрана.
- `NavLink` добавляет класс `active` и `aria-current="page"`, когда адрес совпадает. `Match="NavLinkMatch.All"` нужен корневой ссылке, иначе она активна всегда.

## Параметры маршрута

**Код:** [`Ex02_Product.razor`](code/Examples/Ex02_Product.razor)

```razor
@page "/products/{Id:int}"
@page "/products/{Id:int}/{Tab?}"

<h1>Product @Id, tab @(Tab ?? "info")</h1>

@code {
    [Parameter] public int Id { get; set; }
    [Parameter] public string? Tab { get; set; }
}
```

| Адрес | Результат |
|---|---|
| `/products/5` | `Product 5, tab info` |
| `/products/5/specs` | `Product 5, tab specs` |
| `/products/abc` | страница «не найдено» |

Имя свойства совпадает с именем в маршруте (без учёта регистра). `:int` — ограничение: значение, не являющееся числом, просто не подходит под маршрут. `?` делает сегмент необязательным.

## Ошибки новичка

- ❌ `@page "products"` без `/` → ✅ маршрут начинается с `/`.
- ❌ Ждать нового экземпляра при переходе `/products/1` → `/products/2` → ✅ экземпляр тот же, реагируйте в `OnParametersSet`.
- ❌ `NavLink href=""` без `Match="NavLinkMatch.All"` → ✅ задайте его.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [C#: Minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/overview.ru.md)

## Источники

- [Routing](https://learn.microsoft.com/aspnet/core/blazor/fundamentals/routing?view=aspnetcore-11.0)
- [Layouts](https://learn.microsoft.com/aspnet/core/blazor/components/layouts?view=aspnetcore-11.0)
