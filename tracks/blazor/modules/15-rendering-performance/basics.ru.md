---
title: "Blazor: производительность — базовая теория"
lang: ru
track: blazor
kind: module
doc: basics
slug: 15-rendering-performance
part: 3
tags: [blazor, performance, rendering, virtualization, should-render, diffing]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: производительность — базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

> Пререквизиты: [жизненный цикл компонента](../05-lifecycle/basics.ru.md).

## Зачем это нужно

Один лишний рендер незаметен. Таблица на пять тысяч строк, которая перерисовывается на каждое нажатие клавиши, заметна сразу. Чтобы этого избежать, нужно понимать, что вызывает рендер.

## Когда компонент рендерится

- при первом появлении;
- когда родитель отрендерился и параметры могли измениться;
- после обработчика своего события;
- после `StateHasChanged`;
- при изменении каскадного значения, на которое он подписан.

## Какие дети обновляются вместе с родителем

Blazor сравнивает значения только простых неизменяемых типов (числа, строки, `DateTime` и подобные). Про изменяемый объект нельзя узнать, изменился ли он внутри, поэтому такой ребёнок обновляется всегда.

**Код:** [`Ex01_Badge.razor`](code/Examples/Ex01_Badge.razor), [`Ex01_User.cs`](code/Examples/Ex01_User.cs), [`Ex01_Parent.razor`](code/Examples/Ex01_Parent.razor)

```razor
<span class="badge">@Text @User?.Name (renders: @(++renders))</span>

@code {
    [Parameter] public string Text { get; set; } = "";
    [Parameter] public Ex01_User? User { get; set; }

    private int renders;
}
```

```csharp
namespace Examples;

public sealed class Ex01_User
{
    public string Name { get; set; } = "Ann";
}
```

```razor
<button @onclick="() => clicks++">render parent (@clicks)</button>

<div id="none"><Ex01_Badge /></div>
<div id="primitive"><Ex01_Badge Text="fixed" /></div>
<div id="reference"><Ex01_Badge User="user" /></div>

@code {
    private readonly Ex01_User user = new();
    private int clicks;
}
```

После двух нажатий:

| Ребёнок | Рендеров |
|---|---|
| без параметров | 1 |
| с неизменной строкой | 1 |
| с объектом `user` | 3 |

## Как измерять

- считайте рендеры (поле в компоненте, как выше) или `RenderCount` в [bUnit](../14-testing-bunit/basics.ru.md);
- смотрите профиль в инструментах разработчика браузера (для WebAssembly);
- используйте метрики `aspnetcore.components.render_diff.*` ([ошибки и логирование](../13-error-handling-and-logging/expert.ru.md)).

## Ошибки новичка

- Считать, что неизменившийся объект не вызовет рендер ребёнка.
- Вычислять тяжёлое прямо в разметке или в `get`-свойстве, читаемом из неё.
- Выводить тысячи строк обычным `@foreach`.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [C#: производительность](../../../csharp/modules/19-performance/overview.ru.md)

## Источники

- [Rendering](https://learn.microsoft.com/aspnet/core/blazor/components/rendering?view=aspnetcore-11.0)
- [Performance best practices](https://learn.microsoft.com/aspnet/core/blazor/performance/?view=aspnetcore-11.0)
