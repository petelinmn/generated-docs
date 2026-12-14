---
title: "Blazor: режимы отрисовки — экспертная теория"
lang: ru
track: blazor
kind: module
doc: expert
slug: 08-render-modes
part: 2
tags: [blazor, render-modes, prerendering, interactive-server, webassembly, static-ssr]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: режимы отрисовки — экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## Под капотом

Интерактивный компонент на статической странице становится **корневым** для своего интерактивного рендерера. Сервер записывает в HTML его тип и сериализованные параметры (для Interactive Server — защищённые от подмены), а скрипт по этим меткам создаёт новый экземпляр. Поэтому через границу проходит только то, что можно сериализовать в JSON.

## Что проходит через границу

| Что | Проходит |
|---|---|
| Числа, строки, сериализуемые объекты | да |
| `Action`, `Func`, `EventCallback` | нет |
| `RenderFragment` | кроме `ChildContent` — нет |
| `ChildContent` (.NET 11) | да, но остаётся статичным |
| Каскадные значения | нет |

## Подвохи

### Подвох: делегат через границу

**Код:** [`Ex04_BadBoundary.razor`](code/Examples/Ex04_BadBoundary.razor), [`Ex04_Callback.razor`](code/Examples/Ex04_Callback.razor)

```razor
@page "/bad-boundary"

<Ex04_Callback OnDone="Done" @rendermode="InteractiveServer" />

@code {
    private void Done() { }
}
```

```razor
<button @onclick="() => OnDone?.Invoke()">done</button>

@code {
    [Parameter] public Action? OnDone { get; set; }
}
```

Запрос `/bad-boundary` завершается ответом 500: делегат нельзя сериализовать. Решение — сделать интерактивной обёртку, тогда делегат не выходит за границу:

**Код:** [`Ex05_Wrapper.razor`](code/Examples/Ex05_Wrapper.razor), [`Ex05_GoodBoundary.razor`](code/Examples/Ex05_GoodBoundary.razor)

```razor
<p id="done">done: @done</p>
<Ex04_Callback OnDone="() => done++" />

@code {
    private int done;
}
```

```razor
@page "/good-boundary"

<Ex05_Wrapper @rendermode="InteractiveServer" />
```

### Подвох: смешивать интерактивные режимы

Компонент в `InteractiveWebAssembly` внутри дерева `InteractiveServer` (или наоборот) вызывает `NotSupportedException`: режим потомка не может отличаться от режима интерактивного предка.

### Подвох: `ChildContent` не оживает

Кнопка, переданная через `ChildContent` в интерактивный компонент со статической страницы, отобразится, но её обработчик не будет работать: разметка отрисована на сервере один раз.

### Подвох: Auto — это два окружения

Один и тот же компонент при первом визите выполняется на сервере, при следующих — в браузере. Зависимость от серверного сервиса проявится не сразу: регистрируйте реализации в обоих проектах за общим интерфейсом.

## Справочник

| Средство | Назначение |
|---|---|
| `@rendermode` (директива и атрибут) | задать режим |
| `InteractiveServer`, `InteractiveWebAssembly`, `InteractiveAuto` | готовые значения (`@using static …RenderMode`) |
| `new InteractiveServerRenderMode(prerender: false)` | без пререндеринга |
| `RendererInfo.Name`, `IsInteractive` | где выполняется сейчас |
| `AssignedRenderMode` | назначенный режим или `null` |
| `[ExcludeFromInteractiveRouting]` | оставить страницу статической при глобальной интерактивности |

## Компромиссы и альтернативы

- **Глобально или по страницам.** Глобальный режим проще для состояния и переходов; постраничный дешевле и доступнее для контента.
- **Server или WebAssembly.** Server — быстрый старт и секреты на сервере, но память и задержка; WebAssembly — наоборот.

## Вопросы с собеседований

**1. Что такое режим отрисовки?**

<details><summary>Ответ</summary>

Место и способ выполнения компонента: статически, на сервере интерактивно, в браузере или Auto.

</details>

**2. Как понять, что идёт пререндеринг?**

<details><summary>Ответ</summary>

`RendererInfo.IsInteractive` равен `false`, а `AssignedRenderMode` не `null`.

</details>

**3. Почему `OnInitialized` выполняется дважды?**

<details><summary>Ответ</summary>

Пререндеринг и интерактивный рендер создают разные экземпляры.

</details>

**4. Что нельзя передать через границу?**

<details><summary>Ответ</summary>

Делегаты, шаблоны (кроме статичного `ChildContent`), каскадные значения, несериализуемые объекты.

</details>

**5. Как работает Auto?**

<details><summary>Ответ</summary>

Сначала Interactive Server, параллельно загружается WebAssembly; при следующих визитах компонент идёт в браузере.

</details>

**6. Можно ли вложить WebAssembly в Server?**

<details><summary>Ответ</summary>

Нет.

</details>

**7. Где доступен `HttpContext`?**

<details><summary>Ответ</summary>

При статической отрисовке на сервере.

</details>

**8. Что отдаёт сервер без пререндеринга?**

<details><summary>Ответ</summary>

Только метку компонента; содержимое появится после подключения.

</details>

**9. Зачем отключать кнопки при пререндеринге?**

<details><summary>Ответ</summary>

Клики до интерактивности теряются.

</details>

**10. Что выбрать для публичного сайта с редкими интерактивными блоками?**

<details><summary>Ответ</summary>

Static SSR с островами.

</details>

## Связанные материалы

- Дальше: [09 · DI и состояние](../09-dependency-injection-and-state/expert.ru.md)
- [Angular: SSR](../../../angular/overview.ru.md)

## Источники

- [Render modes](https://learn.microsoft.com/aspnet/core/blazor/components/render-modes?view=aspnetcore-11.0)
