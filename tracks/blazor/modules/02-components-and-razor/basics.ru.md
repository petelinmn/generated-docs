---
title: "Blazor: компоненты и Razor — базовая теория"
lang: ru
track: blazor
kind: module
doc: basics
slug: 02-components-and-razor
part: 1
tags: [blazor, razor-components, razor-syntax, component-parameters, render-fragment, css-isolation]
versions: ".NET 11; bUnit 2.15; xUnit v3"
status: draft
updated: 2026-12-14
---

# Blazor: компоненты и Razor — базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/) · [6. Тесты](code/Tests/)

**Пререквизиты:** [01 · Первое приложение](../01-first-app/basics.ru.md) · **Время:** ~1,5 ч

## Зачем это нужно

Без компонентов страница — длинный файл, где разметка повторяется и всё зависит от всего. Компонент даёт имя куску интерфейса, явный вход (параметры) и место для вложенного содержимого.

## Синтаксис Razor

**Код:** [`Ex01_ProductList.razor`](code/Examples/Ex01_ProductList.razor)

```razor
<h2>Products (@Items.Count)</h2>

@if (Items.Count == 0)
{
    <p class="empty">Nothing here yet</p>
}
else
{
    <ul>
        @foreach (var item in Items)
        {
            <li @key="item.Id" class="@(item.InStock ? "available" : null)">
                @item.Name - @item.Price.ToString("0.00", CultureInfo.InvariantCulture)
            </li>
        }
    </ul>
}

<p>Total: @(Items.Sum(i => i.Price).ToString("0.00", CultureInfo.InvariantCulture)) (@@ is an at sign)</p>
```

| Запись | Значение |
|---|---|
| `@name`, `@item.Name` | вывести значение |
| `@(a + b)` | выражение с пробелами и операторами — в скобках |
| `@if`, `@foreach`, `@switch` | управление разметкой |
| `@@` | обычный символ `@` |
| `@* … *@` | комментарий Razor, в HTML не попадает |
| `@code { }` | члены класса компонента |

- Атрибут со значением `null` не выводится совсем — так удобно задавать класс по условию.
- `@key` связывает элемент списка с его данными: при перестановке Blazor переносит узлы DOM, а не переписывает их.
- `CultureInfo.InvariantCulture` фиксирует точку в числе; без него формат зависит от культуры потока. Для этого нужен `@using System.Globalization` в `_Imports.razor`.

## Параметры и вложенная разметка

**Код:** [`Ex02_Alert.razor`](code/Examples/Ex02_Alert.razor)

```razor
<div class="alert alert-@Level.ToString().ToLowerInvariant()" role="alert">
    <strong>@Title</strong>
    @ChildContent
</div>

@code {
    public enum Severity { Info, Warning, Error }

    [Parameter, EditorRequired]
    public string Title { get; set; } = "";

    [Parameter]
    public Severity Level { get; set; }

    [Parameter]
    public RenderFragment? ChildContent { get; set; }
}
```

Использование:

```razor
<Ex02_Alert Title="Careful" Level="Ex02_Alert.Severity.Warning">
    <em>low disk space</em>
</Ex02_Alert>
```

- Параметр — **публичное** свойство с `[Parameter]`.
- Всё между тегами компонента попадает в `ChildContent`. Имя параметра именно такое.
- `[EditorRequired]` даёт предупреждение `RZ2012`, если параметр не передан. Это не проверка во время выполнения.
- Значения не строковых параметров — выражения C#: `Level="Ex02_Alert.Severity.Warning"`.

## Ошибки новичка

- ❌ `[Parameter] private string Title` → ✅ свойство должно быть `public`.
- ❌ `class="alert-@Level"` и ожидать нижний регистр → ✅ у enum выводится имя как есть, преобразуйте явно.
- ❌ Опечатка в имени параметра (`Titel="x"`) → компиляция проходит, а при отрисовке — `InvalidOperationException: … does not have a property matching the name 'Titel'`. Ловится тестом.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [C#: LINQ](../../../csharp/modules/07-linq/overview.ru.md) — `Sum`, `Select` в разметке
- То же в других треках: [JSX и props в React](../../../react/modules/01-components-and-jsx/overview.ru.md)

## Источники

- [Razor syntax reference](https://learn.microsoft.com/aspnet/core/mvc/views/razor?view=aspnetcore-11.0)
- [Razor components](https://learn.microsoft.com/aspnet/core/blazor/components/?view=aspnetcore-11.0)
