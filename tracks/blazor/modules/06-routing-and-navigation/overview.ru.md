---
title: "Blazor: маршрутизация и навигация"
lang: ru
track: blazor
kind: module
doc: overview
slug: 06-routing-and-navigation
part: 1
levels: [1, 2, 3, 4, 5]
tags: [blazor, routing, navigation, layouts, query-string]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: маршрутизация и навигация

🌐 **Русский** · [English](overview.en.md)

## Коротко

Страница — это компонент с директивой `@page`. Маршрутизатор по адресу находит страницу, заполняет её параметры и отрисовывает внутри макета. Переходами управляет `NavigationManager`.

## Ключевые идеи

- `@page "/products/{Id:int}"` — маршрут с параметром и ограничением.
- `Router` + `RouteView` + макет (`LayoutComponentBase`, `@Body`).
- `[SupplyParameterFromQuery]` — параметры строки запроса.
- `NavLink` подсвечивает активный пункт.
- `NavigationLock` не даёт уйти со страницы с несохранёнными изменениями.
- `NotFoundPage` и `Navigation.NotFound()` — для отсутствующего.

## Минимальный пример

```razor
@page "/products/{Id:int}"

<h1>Product @Id</h1>

@code {
    [Parameter] public int Id { get; set; }
}
```

## Когда применять, а когда нет

- ✅ Всё, чем должно быть можно поделиться ссылкой, кладите в адрес.
- ✅ Фильтры и номер страницы — в строку запроса.
- ❌ Секреты и персональные данные в адресе.
- ❌ Ограничения маршрута как замена проверке прав.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `@page`, параметры, макеты, `NavLink` |
| [2. Продвинутая теория](advanced.ru.md) | строка запроса, catch-all, блокировка перехода |
| [3. Экспертная теория](expert.ru.md) | «не найдено», события навигации, справочник, подвохи |
| [4. Квиз](quiz.ru.md) и [упражнения](exercises.ru.md) | 10 вопросов и 4 задачи |
| [5. Запускаемые примеры](code/Examples/) | компоненты и [решения](code/Solutions/) |
| 6. Тесты | `/learn blazor 06 level 6` |

## Связанные материалы

- Пререквизиты: [05 · Жизненный цикл](../05-lifecycle/overview.ru.md)
- Дальше: [07 · Формы и валидация](../07-forms-and-validation/overview.ru.md)
- [C#: Minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/overview.ru.md) — маршрутизация на сервере
- [React Router](../../../react/overview.ru.md)
