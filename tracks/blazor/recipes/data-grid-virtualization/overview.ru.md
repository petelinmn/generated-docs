---
title: "Рецепт: таблица на 100 000 строк"
lang: ru
track: blazor
kind: recipe
doc: overview
slug: data-grid-virtualization
part: 3
levels: [1, 2, 3, 4, 5]
tags: [blazor, virtualization, quickgrid, server-paging, debounce, keyset-pagination]
versions: ".NET 11, Microsoft.AspNetCore.Components.QuickGrid 11.0.0"
status: draft
updated: 2026-12-14
---

# Рецепт: таблица на 100 000 строк

🌐 **Русский** · [English](overview.en.md)

## Коротко

Показать большой набор с прокруткой, поиском и сортировкой, не отправляя его целиком ни в браузер, ни в память компонента. Решение: виртуализация плюс поставщик, который запрашивает только видимое окно.

## Ключевые идеи

- `Virtualize` (или `QuickGrid` с `Virtualize="true"`) рисует только видимые строки.
- Поставщик получает начальный индекс и количество.
- Сортирует и фильтрует источник данных.
- Поиск откладывают (debounce) и отменяют устаревшие запросы.

## Минимальный пример

```razor
<div style="height: 400px; overflow-y: auto">
    <Virtualize ItemsProvider="LoadAsync" Context="product" ItemSize="30">
        <div style="height: 30px" @key="product.Id">@product.Name</div>
    </Virtualize>
</div>
```

`LoadAsync` — ваш метод, возвращающий окно данных.

## Когда применять, а когда нет

- ✅ Тысячи строк и прокрутка как способ просмотра.
- ✅ Данные умеют отдавать произвольный диапазон.
- ❌ Десятки строк: обычный `@foreach` проще.
- ❌ Нужно искать по странице средствами браузера или печатать всё.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | минимальное решение |
| [2. Продвинутая теория](advanced.ru.md) | таблица с сортировкой и поиском |
| [3. Экспертная теория](expert.ru.md) | база данных, масштаб, подвохи |
| [4. Квиз](quiz.ru.md) и [упражнения](exercises.ru.md) | 10 вопросов и 3 задачи |
| [5. Запускаемые примеры](code/Examples/) | компоненты и [решения](code/Solutions/) |
| 6. Тесты | `/learn blazor data-grid-virtualization level 6` |

## Связанные материалы

- [QuickGrid](../../libraries/quickgrid/overview.ru.md)
- [15 · Производительность рендеринга](../../modules/15-rendering-performance/overview.ru.md)
- [PostgreSQL](../../../postgresql/overview.ru.md)
