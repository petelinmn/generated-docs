---
title: "Blazor: компоненты и Razor — экспертная теория"
lang: ru
track: blazor
kind: module
doc: expert
slug: 02-components-and-razor
part: 1
tags: [blazor, razor-components, razor-syntax, component-parameters, render-fragment, css-isolation]
versions: ".NET 11; bUnit 2.15; xUnit v3"
status: draft
updated: 2026-12-14
---

# Blazor: компоненты и Razor — экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/) · [6. Тесты](code/Tests/)

## Под капотом

Razor-компилятор генерирует класс: имя — из имени файла, пространство имён — из корневого пространства проекта и папки (или из `@namespace`). Разметка превращается в вызовы `RenderTreeBuilder` внутри `BuildRenderTree`.

Когда параметры передаются, фреймворк вызывает `SetParametersAsync`: значения присваиваются свойствам по именам, затем идут `OnInitialized` (только в первый раз) и `OnParametersSet`.

```mermaid
flowchart LR
    P["parent renders"] --> Q{"parameters may have changed?"}
    Q -->|"no: only constant primitives"| S["child is not touched"]
    Q -->|yes| A["SetParametersAsync: assign ALL passed parameters"]
    A --> B["OnParametersSet"] --> R["child renders"]
```

## Справочник

### Директивы компонента

| Директива | Назначение |
|---|---|
| `@page "/path"` | сделать компонент страницей с маршрутом |
| `@rendermode` | режим отрисовки |
| `@using`, `@namespace` | пространства имён |
| `@inherits` | базовый класс |
| `@implements` | интерфейс, например `IDisposable` |
| `@inject Type Name` | сервис из DI |
| `@attribute [..]` | атрибут класса, например `[Authorize]` |
| `@layout` | макет страницы |
| `@typeparam T` | обобщённый компонент |
| `@code` | члены класса |

### Атрибуты-директивы

| Атрибут | Назначение |
|---|---|
| `@key` | идентичность элемента при сравнении деревьев |
| `@ref` | ссылка на компонент или элемент |
| `@attributes` | словарь атрибутов |
| `@on{event}` | обработчик события |
| `@on{event}:preventDefault`, `:stopPropagation` | управление событием DOM |
| `@bind`, `@bind:event`, `@bind:after`, `@bind:get`, `@bind:set` | привязка данных |

### Атрибуты свойств

| Атрибут | Назначение |
|---|---|
| `[Parameter]` | вход от родителя; свойство `public` |
| `[EditorRequired]` | предупреждение `RZ2012`, если не передан |
| `[Parameter(CaptureUnmatchedValues = true)]` | словарь остальных атрибутов; один на компонент |
| `[CascadingParameter]` | значение от предка (модуль 04) |
| `[Inject]` | сервис из DI |

`_Imports.razor` применяет директивы ко всем `.razor` в своей папке и вложенных.

## Подвохи

### Подвох: родитель перерисовался, а параметр «не сбросился»

**Код:** [`Ex06_Parent.razor`](code/Examples/Ex06_Parent.razor)

```razor
<Ex06_ParameterCopy Start="10" />
<Ex06_ParameterCopyWithNote Start="10" Note="@renders.ToString()" />
```

Нажали кнопку, меняющую `Start`, в обоих детях, затем перерисовали родителя:

```text
broken: 11
noted 1: 10
```

Первому ребёнку передаётся только константный примитив — Blazor видит, что измениться он не мог, и параметры не присваивает, поэтому изменение выживает. У второго меняется `Note`, и присваиваются **все** параметры, включая `Start=10`. Ошибка «мигает» в зависимости от посторонних параметров.

### Подвох: замыкание на переменной цикла `for`

```razor
@for (var i = 1; i <= Max; i++)
{
    var star = i;
    <button @onclick="() => value = star">…</button>
}
```

Без копии `star` все лямбды увидят конечное `i` (`Max + 1`). У `foreach` каждая итерация имеет свою переменную, копия не нужна.

### Подвох: опечатка в имени параметра компилируется

`<Ex02_Alert Titel="x" Title="t" />` не даёт предупреждения, а при отрисовке:

```text
InvalidOperationException: Object of type 'Examples.Ex02_Alert' does not have a property matching the name 'Titel'.
```

### Подвох: порядок `@attributes` решает, кто победит

`<input @attributes="Extra" type="text">` не даст вызывающему сменить `type`, а `<input type="text" @attributes="Extra">` — даст.

## Компромиссы и альтернативы

- **Компонент или `RenderFragment`-метод.** Для повторяющейся разметки внутри одного файла достаточно фрагмента в `@code`; отдельный компонент нужен, когда есть состояние, параметры или повторное использование.
- **`.razor.cs` или `@code`.** Code-behind удобен для ревью и анализаторов; `@code` держит всё рядом.
- **CSS isolation или глобальные стили.** Изоляция не даёт стилям протечь, но темизацию удобнее делать CSS-переменными.
- **Ручной `BuildRenderTree`.** Возможен для динамической разметки, но номера последовательности должны быть константами в коде, а не счётчиком.

## Вопросы с собеседований

**1. Чем `.razor` отличается от `.cshtml`?**

<details><summary>Ответ</summary>

`.razor` — компонент Blazor с состоянием и повторной отрисовкой; `.cshtml` — представление MVC или Razor Pages, выполняется один раз на запрос.

</details>

**2. Что такое `RenderFragment`?**

<details><summary>Ответ</summary>

Делегат, который записывает кусок разметки в `RenderTreeBuilder`. Так передают вложенную разметку и шаблоны.

</details>

**3. Почему параметр должен быть `public`?**

<details><summary>Ответ</summary>

Это часть открытого API компонента: фреймворк и вызывающая разметка присваивают его снаружи. Анализатор сообщает о непубличном параметре.

</details>

**4. Когда Blazor заново присваивает параметры ребёнку?**

<details><summary>Ответ</summary>

Когда родитель перерисовывается и хотя бы один параметр мог измениться: для ссылочных типов, делегатов и фрагментов так считается всегда, для примитивов сравниваются значения.

</details>

**5. Что делает `@key`?**

<details><summary>Ответ</summary>

Задаёт идентичность элемента или компонента среди соседей: состояние и узлы DOM следуют за ключом, а не за позицией.

</details>

**6. Как передать компоненту произвольные HTML-атрибуты?**

<details><summary>Ответ</summary>

Параметр-словарь с `CaptureUnmatchedValues = true` и `@attributes` на элементе.

</details>

**7. Как работает CSS isolation?**

<details><summary>Ответ</summary>

Сборка добавляет элементам компонента уникальный атрибут и дописывает его в селекторы; стили собираются в один файл `Project.styles.css`.

</details>

**8. Защищён ли Blazor от XSS?**

<details><summary>Ответ</summary>

Значения через `@` кодируются. Защиту отключают `MarkupString` и небезопасный JavaScript через interop; ссылки из пользовательских данных тоже надо проверять.

</details>

**9. Можно ли изменить параметр внутри компонента?**

<details><summary>Ответ</summary>

Синтаксически да, но родитель может перезаписать значение в любой момент. Копируйте в поле и сообщайте об изменениях через `EventCallback`.

</details>

**10. Как сделать обобщённый компонент?**

<details><summary>Ответ</summary>

`@typeparam TItem` и параметры этого типа; тип обычно выводится из переданных значений.

</details>

## Шпаргалка

| Задача | Код |
|---|---|
| Параметр | `[Parameter] public string X { get; set; }` |
| Обязательный | `[Parameter, EditorRequired]` |
| Вложенная разметка | `[Parameter] public RenderFragment? ChildContent` |
| Остальные атрибуты | `CaptureUnmatchedValues` и `@attributes` |
| Сырой HTML | `@((MarkupString)html)` |
| Стили компонента | `Name.razor.css`, `::deep` |

## Связанные материалы

- Дальше: [03 · Привязка данных и события](../03-data-binding-and-events/expert.ru.md)
- [C#: делегаты и замыкания](../../../csharp/modules/09-delegates-events-lambdas/overview.ru.md)

## Источники

- [Razor components](https://learn.microsoft.com/aspnet/core/blazor/components/?view=aspnetcore-11.0)
- [Retain element, component, and model relationships with @key](https://learn.microsoft.com/aspnet/core/blazor/components/element-component-model-relationships?view=aspnetcore-11.0)
- [Blazor performance: avoid unnecessary rendering](https://learn.microsoft.com/aspnet/core/blazor/performance/rendering?view=aspnetcore-11.0)
