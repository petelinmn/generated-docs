---
title: "Blazor: жизненный цикл компонента"
lang: ru
track: blazor
kind: module
doc: overview
slug: 05-lifecycle
part: 1
levels: [1, 2, 3, 4, 5]
tags: [blazor, component-lifecycle, async-await, disposal, rendering]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: жизненный цикл компонента

🌐 **Русский** · [English](overview.en.md)

## Коротко

Компонент получает параметры, инициализируется, отрисовывается, перерисовывается и в конце освобождается. У каждого этапа есть свой метод, и ошибки в выборе метода — самые частые ошибки Blazor.

## Ключевые идеи

- `OnInitialized[Async]` — один раз на экземпляр.
- `OnParametersSet[Async]` — после каждого получения параметров.
- `OnAfterRender[Async]` — когда DOM уже есть; при статической отрисовке не вызывается.
- Пока асинхронная инициализация не завершена, компонент уже отрисован — нужно состояние загрузки.
- `IDisposable`/`IAsyncDisposable` — для таймеров, подписок и отмены.
- `ShouldRender` позволяет пропустить перерисовку.

## Минимальный пример

```razor
@if (items is null)
{
    <p>Loading...</p>
}

@code {
    private string[]? items;

    protected override async Task OnInitializedAsync() => items = await LoadAsync();
}
```

## Когда применять, а когда нет

- ✅ Загрузка данных — в `OnInitializedAsync` или `OnParametersSetAsync`.
- ✅ Всё, что требует DOM или JavaScript, — в `OnAfterRenderAsync`.
- ❌ `ShouldRender` без измеренной проблемы с производительностью.
- ❌ Переопределять `SetParametersAsync` ради обычной реакции на параметры.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | порядок методов, состояние загрузки |
| [2. Продвинутая теория](advanced.ru.md) | смена параметров и отмена, `OnAfterRender`, освобождение |
| [3. Экспертная теория](expert.ru.md) | `SetParametersAsync`, статическая отрисовка, `ShouldRender`, подвохи |
| [4. Квиз](quiz.ru.md) и [упражнения](exercises.ru.md) | 10 вопросов и 4 задачи |
| [5. Запускаемые примеры](code/Examples/) | компоненты и [решения](code/Solutions/) |
| 6. Тесты | `/learn blazor 05 level 6` |

## Связанные материалы

- Пререквизиты: [04 · Композиция компонентов](../04-component-composition/overview.ru.md)
- Дальше: [06 · Маршрутизация и навигация](../06-routing-and-navigation/overview.ru.md)
- [C#: async/await](../../../csharp/modules/10-async-await/overview.ru.md), [C#: память и GC](../../../csharp/modules/12-memory-and-gc/overview.ru.md)
- [React: эффекты](../../../react/overview.ru.md)
- [13 · Ошибки и логирование](../13-error-handling-and-logging/overview.ru.md)
- [15 · Производительность рендеринга в Blazor](../15-rendering-performance/overview.ru.md)
- [Рецепт: панель реального времени](../../recipes/realtime-dashboard/overview.ru.md)
