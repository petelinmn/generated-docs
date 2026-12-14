---
title: "Blazor: первое приложение — продвинутая теория"
lang: ru
track: blazor
kind: module
doc: advanced
slug: 01-first-app
part: 1
tags: [blazor, razor-components, render-modes, hosting-models, prerendering]
versions: ".NET 11; bUnit 2.15; xUnit v3"
status: draft
updated: 2026-12-14
---

# Blazor: первое приложение — продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/) · [6. Тесты](code/Tests/)

## Что сервер отдаёт браузеру

Хост из примера отдаёт две страницы с одним и тем же компонентом: `/static` без режима и `/server` с `InteractiveServer`.

**Код:** [`Ex04_RenderModeHost.cs`](code/Examples/Ex04_RenderModeHost.cs), [`Ex03_RenderInfo.razor`](code/Examples/Ex03_RenderInfo.razor)

```razor
<p id="info">renderer=@RendererInfo.Name interactive=@RendererInfo.IsInteractive</p>

<button disabled="@(!RendererInfo.IsInteractive)" @onclick="() => count++">+</button>
<span id="count">@count</span>

@code {
    private int count;
}
```

Тело ответа `/static`:

```html
<body><p id="info">renderer=Static interactive=False</p>

<button disabled>&#x2B;</button>
<span id="count">0</span>
    <script src="_framework/blazor.web.js"></script></body>
```

Ответ `/server` содержит ту же разметку, но компонент обёрнут в HTML-комментарии `<!--Blazor:{"type":"server",...}-->`. По ним скрипт `blazor.web.js` понимает, что нужно открыть circuit — соединение SignalR, по которому идут события и изменения DOM.

## Пререндеринг

Интерактивный компонент по умолчанию отрисовывается дважды:

1. **Пререндеринг** — статически на сервере: пользователь сразу видит HTML. `RendererInfo.IsInteractive` равно `false`, события не работают.
2. **Интерактивный запуск** — в circuit или в WebAssembly создаётся **новый** экземпляр компонента.

Поэтому `OnInitialized` выполняется дважды, а состояние, накопленное при пререндеринге, не переносится само. Как сохранить его (`[PersistentState]`) — в модуле о жизненном цикле и данных.

Пока компонент не стал интерактивным, элементы управления лучше отключать или показывать заглушку:

```razor
<button disabled="@(!RendererInfo.IsInteractive)" @onclick="Save">Save</button>
```

Пререндеринг можно выключить: `@rendermode="new InteractiveServerRenderMode(prerender: false)"`.

## Как выбрать режим

| Критерий | Static SSR | Server | WebAssembly | Auto |
|---|---|---|---|---|
| Первая загрузка | быстрая | быстрая | тяжёлая (runtime) | быстрая, потом кэш |
| Задержка событий | полная загрузка страницы | сеть на каждое событие | локально | как у активного режима |
| Ресурсы сервера | на запрос | память на каждого пользователя | только API | оба |
| Доступ к БД из компонента | да | да | нет, только через API | нужен общий интерфейс |
| Секреты в коде компонента | безопасно | безопасно | видны пользователю | видны пользователю |

В режиме Auto при первом визите компонент работает как Server, а сборки WebAssembly скачиваются в фоне; при следующих визитах он запускается уже в браузере. Поэтому код компонента должен работать в обоих местах.

Для режимов WebAssembly и Auto шаблон добавляет второй проект `*.Client`: компоненты, которые выполняются в браузере, должны лежать в нём.

## HTML из компонента без веб-сервера

`HtmlRenderer` отрисовывает компонент в строку — для писем, отчётов, тестов.

**Код:** [`Ex02_HtmlRendering.cs`](code/Examples/Ex02_HtmlRendering.cs)

```csharp
await using var services = new ServiceCollection().AddLogging().BuildServiceProvider();
await using var renderer = new HtmlRenderer(services, services.GetRequiredService<ILoggerFactory>());

var html = await renderer.Dispatcher.InvokeAsync(async () =>
{
    var output = await renderer.RenderComponentAsync<Ex01_Greeting>(ParameterView.Empty);
    return output.ToHtmlString();
});
```

```html
<h1>Hello, Blazor!</h1>
<p>Clicked 0 times</p>
<button>Click me</button>
```

Атрибута `onclick` в результате нет: это чистая разметка.

## Лучшие практики

- Начинайте со Static SSR и делайте интерактивными только те компоненты, которым это нужно.
- Учитывайте двойную инициализацию: не делайте в `OnInitialized` неидемпотентных действий (отправку писем, запись в БД).
- Решайте режим на уровне страницы или крупного блока, а не каждой кнопки.
- Для Auto и WebAssembly прячьте доступ к данным за интерфейсом: на сервере его реализует репозиторий, в браузере — HTTP-клиент.

## Частые ошибки

- ❌ Считать, что `InteractiveServer` «выполняется в браузере» → ✅ весь C# на сервере, в браузере только DOM и тонкий скрипт.
- ❌ Класть строку подключения в компонент проекта `*.Client` → ✅ всё из этого проекта скачивается пользователю.
- ❌ Проверять интерактивность по «первой отрисовке» → ✅ использовать `RendererInfo.IsInteractive`.

## Сравнение с другими треками

| | Blazor | React / Angular |
|---|---|---|
| Язык | C# | TypeScript |
| Серверный рендеринг | встроен (Static SSR, prerender) | через фреймворк или отдельную настройку |
| Выполнение логики UI | сервер или браузер (WebAssembly) | браузер (плюс сервер при SSR) |

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [SignalR: уведомления в реальном времени](../../../csharp/recipes/signalr-realtime/overview.ru.md) — транспорт, на котором работает Interactive Server
- [React: серверный рендеринг](../../../react/overview.ru.md)

## Источники

- [Blazor render modes](https://learn.microsoft.com/aspnet/core/blazor/components/render-modes?view=aspnetcore-11.0)
- [Prerender Razor components](https://learn.microsoft.com/aspnet/core/blazor/components/prerender?view=aspnetcore-11.0)
- [Render Razor components outside of ASP.NET Core](https://learn.microsoft.com/aspnet/core/blazor/components/render-components-outside-of-aspnetcore?view=aspnetcore-11.0)
