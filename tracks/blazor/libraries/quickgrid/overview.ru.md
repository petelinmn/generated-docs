---
title: "QuickGrid: таблица данных для Blazor"
lang: ru
track: blazor
kind: library
doc: overview
slug: quickgrid
part: 2
levels: [1, 2, 3, 4, 5]
tags: [blazor, quickgrid, data-grid, pagination, sorting, virtualization]
versions: ".NET 11, Microsoft.AspNetCore.Components.QuickGrid 11.0.0"
status: draft
updated: 2026-12-14
---

# QuickGrid: таблица данных для Blazor

🌐 **Русский** · [English](overview.en.md)

## Коротко

QuickGrid — компонент таблицы от команды ASP.NET Core в отдельном пакете `Microsoft.AspNetCore.Components.QuickGrid`. Он умеет колонки, сортировку, постраничный вывод и виртуализацию, но не пытается быть комбайном: редактирования, группировки и экспорта в нём нет.

## Ключевые идеи

- Данные дают через `Items` (`IQueryable<T>`) или `ItemsProvider`.
- Колонки: `PropertyColumn` и `TemplateColumn`.
- `Paginator` и `PaginationState` — страницы.
- `Virtualize="true"` — только видимые строки.
- В .NET 11 сортировка и страницы по умолчанию отражаются в URL и работают даже в static SSR.

## Минимальный пример

```razor
<QuickGrid Items="people">
    <PropertyColumn Property="@(p => p.Name)" Sortable="true" />
    <PropertyColumn Property="@(p => p.City)" />
</QuickGrid>
```

`people` — это ваш `IQueryable<Person>`.

## Когда применять, а когда нет

- ✅ Таблицы для чтения с сортировкой и страницами.
- ✅ Нужен лёгкий компонент без стороннего поставщика.
- ❌ Редактирование в ячейках, группировка, экспорт.
- ❌ Нужна готовая дизайн-система: посмотрите [MudBlazor](../mudblazor/overview.ru.md).

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | колонки, сортировка, страницы |
| [2. Продвинутая теория](advanced.ru.md) | шаблоны, серверные данные |
| [3. Экспертная теория](expert.ru.md) | справочник, URL, виртуализация, подвохи |
| [4. Квиз](quiz.ru.md) и [упражнения](exercises.ru.md) | 10 вопросов и 3 задачи |
| [5. Запускаемые примеры](code/Examples/) | компоненты и [решения](code/Solutions/) |
| 6. Тесты | `/learn blazor quickgrid level 6` |

## Связанные материалы

- [04 · Композиция компонентов](../../modules/04-component-composition/overview.ru.md)
- [15 · Производительность рендеринга](../../modules/15-rendering-performance/overview.ru.md)
- [C#: LINQ](../../../csharp/modules/07-linq/overview.ru.md)
- [Рецепт: таблица на 100 000 строк](../../recipes/data-grid-virtualization/overview.ru.md)
