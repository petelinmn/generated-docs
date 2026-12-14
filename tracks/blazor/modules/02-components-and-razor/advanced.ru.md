---
title: "Blazor: компоненты и Razor — продвинутая теория"
lang: ru
track: blazor
kind: module
doc: advanced
slug: 02-components-and-razor
part: 1
tags: [blazor, razor-components, razor-syntax, component-parameters, render-fragment, css-isolation]
versions: ".NET 11; bUnit 2.15; xUnit v3"
status: draft
updated: 2026-12-14
---

# Blazor: компоненты и Razor — продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/) · [6. Тесты](code/Tests/)

## Splatting атрибутов

Компонент-обёртка над `<input>` не должен объявлять параметр на каждый HTML-атрибут.

**Код:** [`Ex03_TextInput.razor`](code/Examples/Ex03_TextInput.razor)

```razor
<input class="form-control" @attributes="Extra" data-owner="Ex03" />

@code {
    [Parameter(CaptureUnmatchedValues = true)]
    public IDictionary<string, object>? Extra { get; set; }
}
```

Приоритет задаётся порядком: атрибут **после** `@attributes` побеждает переданный снаружи, атрибут **до** него — переопределяется. Если передать `class="mine"`, `placeholder="Name"`, `data-owner="caller"`, получится `class="mine"`, `placeholder="Name"`, `data-owner="Ex03"`.

## Кодирование и MarkupString

**Код:** [`Ex04_Content.razor`](code/Examples/Ex04_Content.razor)

```razor
<div id="safe">@Text</div>
<div id="raw">@((MarkupString)Text)</div>
```

Для `Text = "<b>hi</b>"`:

```html
<div id="safe">&lt;b&gt;hi&lt;/b&gt;</div>
<div id="raw"><b>hi</b></div>
```

`MarkupString` отключает защиту от XSS. Применяйте только к разметке, которую сформировали сами или очистили санитайзером.

## Разметка и код в разных файлах

`Name.razor` и `Name.razor.cs` — две части одного `partial`-класса.

**Код:** [`Ex05_Clock.razor`](code/Examples/Ex05_Clock.razor), [`Ex05_Clock.razor.cs`](code/Examples/Ex05_Clock.razor.cs)

```csharp
public partial class Ex05_Clock
{
    [Inject]
    private TimeProvider Time { get; set; } = default!;

    [Parameter]
    public string Label { get; set; } = "UTC";

    private string Now { get; set; } = "";

    protected override void OnInitialized() => Refresh();

    private void Refresh() =>
        Now = Time.GetUtcNow().ToString("HH:mm:ss", CultureInfo.InvariantCulture);
}
```

`[Inject]` берёт сервис из DI-контейнера (в разметке то же делает директива `@inject`). `TimeProvider` регистрируется в приложении: `builder.Services.AddSingleton(TimeProvider.System)`; в тесте его заменяют на фиксированный.

## CSS isolation

Файл `Name.razor.css` действует только на свой компонент.

**Код:** [`Ex07_Card.razor`](code/Examples/Ex07_Card.razor), [`Ex07_Card.razor.css`](code/Examples/Ex07_Card.razor.css)

```css
.card {
    border: 1px solid #ccc;
}

.card ::deep h4 {
    color: teal;
}
```

При сборке получается:

```css
.card[b-yde1wxc045] {
    border: 1px solid #ccc;
}

.card[b-yde1wxc045]  h4 {
    color: teal;
}
```

А элементы компонента получают тот же атрибут: `<div class="card" b-yde1wxc045>`. `::deep` убирает атрибут у следующей части селектора, поэтому правило достаёт до разметки дочерних компонентов.

## Не изменяйте свои параметры

**Код:** [`Ex06_ParameterCopy.razor`](code/Examples/Ex06_ParameterCopy.razor)

```razor
<button @onclick="() => Start++">broken: @Start</button>
<button @onclick="() => current++">fixed: @current</button>

@code {
    [Parameter]
    public int Start { get; set; }

    private int current;

    protected override void OnInitialized() => current = Start;
}
```

Когда родитель перерисовывается и передаёт параметры заново, изменённое `Start` затирается. Свою изменяемую копию держат в поле. Если изменение должен увидеть родитель — сообщают ему событием (`EventCallback`, модуль 03).

## Лучшие практики

- Параметры — только вход; состояние — в полях.
- `[EditorRequired]` на обязательных параметрах, а предупреждения считать ошибками в CI.
- `@key` для списков, которые переставляются или удаляются в середине.
- Крупную логику — в `.razor.cs`, а лучше в обычный сервис, который тестируется без UI.

## Частые ошибки

- ❌ `@key="index"` по номеру в списке → ✅ по устойчивому идентификатору: иначе при удалении состояние «переедет» к соседу.
- ❌ CSS isolation без `::deep` для стилей дочернего компонента → ✅ `::deep` от элемента своего компонента.
- ❌ `MarkupString` от пользовательского ввода → ✅ обычный вывод `@text`.

## Сравнение с другими треками

| | Blazor | React | Angular |
|---|---|---|---|
| Вход компонента | `[Parameter]` | props | `input()` |
| Вложенная разметка | `ChildContent` (`RenderFragment`) | `children` | `ng-content` |
| Изоляция стилей | `.razor.css` | CSS Modules и аналоги | стили компонента |

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [C#: partial-классы и ООП](../../../csharp/modules/04-oop-basics/overview.ru.md)

## Источники

- [Splat attributes and arbitrary parameters](https://learn.microsoft.com/aspnet/core/blazor/components/splat-attributes-and-arbitrary-parameters?view=aspnetcore-11.0)
- [CSS isolation](https://learn.microsoft.com/aspnet/core/blazor/components/css-isolation?view=aspnetcore-11.0)
- [Avoid overwriting parameters](https://learn.microsoft.com/aspnet/core/blazor/components/overwriting-parameters?view=aspnetcore-11.0)
