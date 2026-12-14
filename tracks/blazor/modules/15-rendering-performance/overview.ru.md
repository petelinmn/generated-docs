---
title: "Blazor: производительность рендеринга"
lang: ru
track: blazor
kind: module
doc: overview
slug: 15-rendering-performance
part: 3
levels: [1, 2, 3, 4, 5]
tags: [blazor, performance, rendering, virtualization, should-render, diffing]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: производительность рендеринга

🌐 **Русский** · [English](overview.en.md)

## Коротко

Blazor быстр, пока компоненты рендерятся редко и рисуют мало. Тормоза появляются, когда на экране тысячи элементов, когда родитель без нужды обновляет всё поддерево или когда событие срабатывает десятки раз в секунду.

## Ключевые идеи

- Рендер строит дерево и сравнивает его с предыдущим; в DOM уходят только различия, но само построение не бесплатно.
- Дочерний компонент со сложным параметром обновляется при каждом рендере родителя.
- `ShouldRender` позволяет пропустить рендер.
- `@key` привязывает элемент списка к данным.
- `Virtualize` рисует только видимые строки.
- Сначала измерить, потом оптимизировать.

## Минимальный пример

```razor
<div style="height: 400px; overflow-y: auto">
    <Virtualize Items="orders" Context="order">
        <div @key="order.Id">@order.Number</div>
    </Virtualize>
</div>
```

`orders` здесь — ваша коллекция.

## Когда применять, а когда нет

- ✅ Виртуализация для длинных списков.
- ✅ `ShouldRender` для многократно повторяющихся компонентов.
- ❌ `ShouldRender` на каждом компоненте «на всякий случай».
- ❌ Оптимизация без измерения.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | когда компоненты рендерятся |
| [2. Продвинутая теория](advanced.ru.md) | `ShouldRender`, `@key`, `Virtualize` |
| [3. Экспертная теория](expert.ru.md) | события, дерево рендеринга, подвохи |
| [4. Квиз](quiz.ru.md) и [упражнения](exercises.ru.md) | 10 вопросов и 3 задачи |
| [5. Запускаемые примеры](code/Examples/) | компоненты и [решения](code/Solutions/) |
| 6. Тесты | `/learn blazor 15 level 6` |

## Связанные материалы

- Пререквизиты: [05 · Жизненный цикл](../05-lifecycle/overview.ru.md), [04 · Композиция компонентов](../04-component-composition/overview.ru.md)
- Дальше: [16 · WebAssembly подробно](../16-webassembly-in-depth/overview.ru.md)
- [C#: производительность](../../../csharp/modules/19-performance/overview.ru.md)
- [QuickGrid](../../libraries/quickgrid/overview.ru.md)
- [Рецепт: таблица на 100 000 строк](../../recipes/data-grid-virtualization/overview.ru.md)
- [Рецепт: панель реального времени](../../recipes/realtime-dashboard/overview.ru.md)
