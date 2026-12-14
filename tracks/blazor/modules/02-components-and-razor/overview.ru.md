---
title: "Blazor: компоненты и Razor"
lang: ru
track: blazor
kind: module
doc: overview
slug: 02-components-and-razor
part: 1
levels: [1, 2, 3, 4, 5, 6]
tags: [blazor, razor-components, razor-syntax, component-parameters, render-fragment, css-isolation]
versions: ".NET 11; bUnit 2.15; xUnit v3"
status: draft
updated: 2026-12-14
---

# Blazor: компоненты и Razor

🌐 **Русский** · [English](overview.en.md)

## Коротко

Компонент — это кусок интерфейса со своей разметкой и поведением. Razor — синтаксис, в котором в HTML вставляется C# через символ `@`. Компоненты получают данные через параметры и принимают вложенную разметку от родителя.

## Ключевые идеи

- `@` переключает из HTML в C#: выражения, `@if`, `@foreach`, блок `@code`.
- Публичное свойство с `[Parameter]` — вход компонента; `[EditorRequired]` напоминает его задать.
- Вложенная разметка приходит в параметр `ChildContent` типа `RenderFragment`.
- Лишние атрибуты можно собрать (`CaptureUnmatchedValues`) и передать элементу через `@attributes`.
- Значения кодируются для HTML; сырой HTML вставляет только `MarkupString`.
- Свои параметры не изменяют: родитель перезапишет их.

## Минимальный пример

```razor
<div class="alert">
    <strong>@Title</strong>
    @ChildContent
</div>

@code {
    [Parameter, EditorRequired]
    public string Title { get; set; } = "";

    [Parameter]
    public RenderFragment? ChildContent { get; set; }
}
```

## Когда применять, а когда нет

- ✅ Выносить в компонент повторяющуюся разметку и самостоятельные части экрана.
- ✅ Делать компоненты с параметрами вместо копирования страниц.
- ❌ Не дробить на компоненты каждый `<div>`: у каждого есть своя цена при отрисовке и своё API, которое надо поддерживать.
- ❌ Не использовать `MarkupString` для данных от пользователя.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | синтаксис Razor, параметры, `ChildContent` |
| [2. Продвинутая теория](advanced.ru.md) | splatting, `MarkupString`, partial-классы, CSS isolation |
| [3. Экспертная теория](expert.ru.md) | как Razor компилируется, справочник директив, подвохи, собеседование |
| [4. Квиз](quiz.ru.md) и [упражнения](exercises.ru.md) | 10 вопросов и 4 задачи |
| [5. Запускаемые примеры](code/Examples/) | компоненты и [решения упражнений](code/Solutions/) |
| [6. Тесты](code/Tests/) | `dotnet test` в папке `code/` |

## Связанные материалы

- Пререквизиты: [01 · Первое приложение](../01-first-app/overview.ru.md)
- Дальше: [03 · Привязка данных и события](../03-data-binding-and-events/overview.ru.md)
- То же в других треках: [React](../../../react/overview.ru.md), [Angular](../../../angular/overview.ru.md)
