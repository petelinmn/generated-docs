---
title: "Blazor: композиция компонентов"
lang: ru
track: blazor
kind: module
doc: overview
slug: 04-component-composition
part: 1
levels: [1, 2, 3, 4, 5]
tags: [blazor, render-fragment, cascading-values, component-ref, generic-components, dynamic-component]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: композиция компонентов

🌐 **Русский** · [English](overview.en.md)

## Коротко

Когда одного `ChildContent` мало, компоненты принимают несколько шаблонов, получают значения от далёких предков, вызывают методы друг друга и создаются по типу во время выполнения.

## Ключевые идеи

- `RenderFragment<T>` — шаблон с аргументом: компонент решает, когда рисовать, вызывающий — что.
- `@typeparam` делает компонент обобщённым.
- `CascadingValue` передаёт значение всему поддереву без параметров на каждом уровне.
- `@ref` даёт ссылку на дочерний компонент после первой отрисовки.
- `DynamicComponent` создаёт компонент по `Type`; секции (`SectionOutlet`/`SectionContent`) заполняют область макета из страницы.

## Минимальный пример

```razor
<CascadingValue Value="theme">
    <Toolbar />
</CascadingValue>
```

```razor
@code {
    [CascadingParameter] public Theme? Theme { get; set; }
}
```

## Когда применять, а когда нет

- ✅ Шаблоны — для таблиц, списков, диалогов.
- ✅ Каскадные значения — для темы, пользователя, контейнера вроде вкладок.
- ❌ Каскадные значения вместо обычных параметров: зависимость становится неявной.
- ❌ `@ref` для передачи данных: для этого есть параметры.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | шаблоны, обобщённые компоненты, каскады, `@ref` |
| [2. Продвинутая теория](advanced.ru.md) | вкладки, `IsFixed`, `DynamicComponent`, секции |
| [3. Экспертная теория](expert.ru.md) | корневые каскадные значения, подвохи, собеседование |
| [4. Квиз](quiz.ru.md) и [упражнения](exercises.ru.md) | 10 вопросов и 4 задачи |
| [5. Запускаемые примеры](code/Examples/) | компоненты и [решения](code/Solutions/) |
| 6. Тесты | `/learn blazor 04 level 6` |

## Связанные материалы

- Пререквизиты: [03 · Привязка данных и события](../03-data-binding-and-events/overview.ru.md)
- Дальше: [05 · Жизненный цикл](../05-lifecycle/overview.ru.md)
- [C#: коллекции и обобщения](../../../csharp/modules/06-collections-and-generics/overview.ru.md)
- [React: props и композиция](../../../react/modules/02-props-and-composition/overview.ru.md)
- [QuickGrid](../../libraries/quickgrid/overview.ru.md)
