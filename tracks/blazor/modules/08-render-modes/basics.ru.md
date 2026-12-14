---
title: "Blazor: режимы отрисовки — базовая теория"
lang: ru
track: blazor
kind: module
doc: basics
slug: 08-render-modes
part: 2
tags: [blazor, render-modes, prerendering, interactive-server, webassembly, static-ssr]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: режимы отрисовки — базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

**Пререквизиты:** [01 · Первое приложение](../01-first-app/basics.ru.md) · **Время:** ~1,5 ч

## Зачем это нужно

Страница с текстом не нуждается в соединении и WebAssembly, а редактору они нужны. Режим выбирают под задачу.

## Четыре режима

| Режим | Где выполняется | Обработчики | Что нужно |
|---|---|---|---|
| Static SSR | сервер, один раз на запрос | нет | ничего |
| `InteractiveServer` | сервер, по SignalR | да | постоянное соединение |
| `InteractiveWebAssembly` | браузер | да | загрузка runtime и сборок, клиентский проект |
| `InteractiveAuto` | сначала сервер, потом браузер | да | то и другое |

## Где задают режим

```razor
@rendermode InteractiveServer                        @* in the component definition *@

<Ex02_Counter @rendermode="InteractiveServer" />     @* on an instance *@

<Routes @rendermode="InteractiveServer" />           @* for the whole application *@
```

На сервере режим нужно подключить: `AddInteractiveServerComponents()` и `AddInteractiveServerRenderMode()`.

## Что компонент знает о себе

**Код:** [`Ex01_Info.razor`](code/Examples/Ex01_Info.razor), [`Ex02_Counter.razor`](code/Examples/Ex02_Counter.razor)

```razor
<p class="info">@RendererInfo.Name interactive=@RendererInfo.IsInteractive assigned=@(AssignedRenderMode?.GetType().Name ?? "none")</p>
```

```razor
<button disabled="@(!RendererInfo.IsInteractive)" @onclick="() => count++">count: @count</button>

@code {
    [Parameter] public int Start { get; set; }

    private int count;

    protected override void OnInitialized() => count = Start;
}
```

При пререндеринге `RendererInfo.IsInteractive` равен `false`: кнопка отключена, пока обработчик не заработает. Без этого клик пользователя просто пропадёт.

## Ошибки новичка

- ❌ Добавить `@onclick` на статическую страницу → ✅ задайте интерактивный режим.
- ❌ Ждать, что пререндеренная кнопка уже работает → ✅ отключайте до интерактивности.
- ❌ Задать режим, не подключив его в `Program.cs` → ✅ обе регистрации.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [C#: SignalR](../../../csharp/recipes/signalr-realtime/overview.ru.md)

## Источники

- [Render modes](https://learn.microsoft.com/aspnet/core/blazor/components/render-modes?view=aspnetcore-11.0)
- [Prerendering](https://learn.microsoft.com/aspnet/core/blazor/components/prerender?view=aspnetcore-11.0)
