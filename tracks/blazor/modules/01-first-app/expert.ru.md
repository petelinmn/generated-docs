---
title: "Blazor: первое приложение — экспертная теория"
lang: ru
track: blazor
kind: module
doc: expert
slug: 01-first-app
part: 1
tags: [blazor, razor-components, render-modes, hosting-models, prerendering]
versions: ".NET 11; bUnit 2.15; xUnit v3"
status: draft
updated: 2026-12-14
---

# Blazor: первое приложение — экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/) · [6. Тесты](code/Tests/)

## Под капотом

Компилятор Razor превращает `.razor` в обычный класс C#, наследник `ComponentBase`. Разметка становится методом `BuildRenderTree`, который описывает UI как дерево кадров (render tree). **Renderer** сравнивает новое дерево с предыдущим и формирует пакет изменений.

```mermaid
flowchart LR
    R[".razor"] -->|Razor compiler| C["class : ComponentBase"]
    C -->|BuildRenderTree| T["render tree"]
    T -->|diff| B["render batch"]
    B -->|HtmlRenderer| H["HTML string"]
    B -->|SignalR| D1["DOM, Server"]
    B -->|JS interop| D2["DOM, WebAssembly"]
```

Компоненты одни и те же, меняется только renderer и способ доставки изменений в DOM. Поэтому режим отрисовки — свойство места использования, а не класса.

## Справочник

### Параметры `dotnet new blazor`

| Параметр | Значения, по умолчанию | Что делает |
|---|---|---|
| `-int`, `--interactivity` | `None`, `Server` (по умолчанию), `WebAssembly`, `Auto` | какие интерактивные режимы подключить |
| `-ai`, `--all-interactive` | `false` | применить режим ко всему приложению, а не по страницам |
| `-e`, `--empty` | `false` | без демонстрационных страниц и стилей |
| `-au`, `--auth` | `None` (по умолчанию), `Individual` | готовая аутентификация |
| `-uld`, `--use-local-db` | `false` | LocalDB вместо SQLite (с `Individual`) |
| `-f`, `--framework` | `net11.0` | целевая платформа (`net8.0`–`net11.0`) |

### Регистрация режимов

| Режим | В сервисах | В конвейере |
|---|---|---|
| Static SSR | `AddRazorComponents()` | `MapRazorComponents<App>()` |
| Server | `.AddInteractiveServerComponents()` | `.AddInteractiveServerRenderMode()` |
| WebAssembly | `.AddInteractiveWebAssemblyComponents()` | `.AddInteractiveWebAssemblyRenderMode()` |
| Auto | обе строки выше | обе строки выше |

### `RendererInfo` и `AssignedRenderMode`

| Где выполняется | `RendererInfo.Name` | `IsInteractive` |
|---|---|---|
| Static SSR и пререндеринг | `Static` | `false` |
| Interactive Server | `Server` | `true` |
| Interactive WebAssembly | `WebAssembly` | `true` |

`AssignedRenderMode` — режим, назначенный компоненту (`null` на статической странице). При пререндеринге он уже задан, хотя `IsInteractive` ещё `false`.

## Подвохи

Результаты получены в Edge на приложении из шаблона с `--interactivity Auto` на .NET 11.

### Подвох: сборка запущена напрямую, и ничего не кликается

```bash
dotnet bin/Debug/net11.0/app.dll      # Production environment
```

`GET /_framework/blazor.web.js` отвечает `500`, ни один компонент не становится интерактивным, а страницы при этом выглядят нормально. Статические веб-ресурсы фреймворка из неопубликованной сборки подключаются только в окружении Development. Используйте `dotnet run` (профиль из `launchSettings.json` задаёт Development) или запускайте результат `dotnet publish`.

### Подвох: OnInitialized выполняется дважды

```text
OnInitialized Probe: Static, interactive=False
OnInitialized Probe: Server, interactive=True
```

Два вывода на один визит — пререндеринг и интерактивный запуск. Это два разных экземпляра компонента: поле-счётчик в обоих равно 1.

### Подвох: делегат не пересекает границу режима

```razor
@* a static page *@
<Box @rendermode="InteractiveServer" Factory="() => 1" />
```

```text
InvalidOperationException: Cannot pass the parameter 'Factory' to component 'Box' with rendermode
'InteractiveServerRenderMode'. This is because the parameter is of the delegate type 'System.Func`1[System.Int32]',
which is arbitrary code and cannot be serialized.
```

Параметры на границе «статическое → интерактивное» сериализуются. Делегаты сериализовать нельзя.

### Подвох: ChildContent пересекает границу, но остаётся статичным

```razor
<Box @rendermode="InteractiveServer">
    <button @onclick="Hit">inner</button> <span>@hits</span>
</Box>
```

В .NET 11 это работает без ошибки (раньше — `InvalidOperationException`): фрагмент отрисовывается на сервере и передаётся как готовая разметка. Кнопка внутри `Box` самого компонента работает, а переданная снаружи `inner` — нет: `hits` остаётся `0`, потому что её обработчик принадлежит статической странице.

### Подвох: WebAssembly внутри Server

Страница пререндерится, но потом circuit падает:

```text
System.NotSupportedException: Cannot create a component of type 'Box' because its render mode
'Microsoft.AspNetCore.Components.Web.InteractiveWebAssemblyRenderMode' is not supported by interactive
server-side rendering.
```

Внутри интерактивного компонента нельзя переключить режим: дочерние наследуют его.

## Компромиссы и альтернативы

| Подход | Когда лучше Blazor | Когда хуже |
|---|---|---|
| Razor Pages / MVC | нужна интерактивность без ручного JavaScript | чисто серверные формы и контент |
| React, Angular | команда на C#, общий код с сервером | нужна их экосистема, минимальный бандл |
| Blazor Hybrid (MAUI) | настольное или мобильное приложение с теми же компонентами | это не веб |

## Вопросы с собеседований

**1. Чем Blazor Web App отличается от Blazor WebAssembly Standalone?**

<details><summary>Ответ</summary>

Web App — приложение ASP.NET Core: сервер отрисовывает компоненты и может выбирать режим для каждого. Standalone — статические файлы, всё выполняется в браузере, своего сервера нет; режимов отрисовки по компонентам тоже нет.

</details>

**2. Почему кнопка на странице не реагирует на клик?**

<details><summary>Ответ</summary>

Нет интерактивного режима отрисовки, либо он не зарегистрирован, либо скрипт `blazor.web.js` не загрузился. Проверяются `@rendermode`, `Program.cs` и вкладка Network.

</details>

**3. Что такое circuit?**

<details><summary>Ответ</summary>

Состояние одного подключённого пользователя в Interactive Server: экземпляры компонентов и scoped-сервисы на сервере плюс соединение SignalR с браузером.

</details>

**4. Сколько раз выполнится `OnInitialized` в интерактивной странице?**

<details><summary>Ответ</summary>

По умолчанию дважды: при пререндеринге и при интерактивном запуске, на двух разных экземплярах. При `prerender: false` — один раз.

</details>

**5. Где выполняется код компонента в режиме Auto?**

<details><summary>Ответ</summary>

При первом визите — на сервере, пока сборки WebAssembly скачиваются; позже — в браузере. Код обязан работать в обоих местах.

</details>

**6. Можно ли обращаться к DbContext из компонента?**

<details><summary>Ответ</summary>

В Static SSR и Server — да (с учётом времени жизни в circuit). В WebAssembly — нет: браузер не подключается к базе, нужен API.

</details>

**7. Можно ли вложить WebAssembly-компонент в Server-компонент?**

<details><summary>Ответ</summary>

Нет: внутри интерактивного поддерева режим нельзя сменить. Оба режима могут быть рядом на статической странице.

</details>

**8. Что такое render tree и зачем он нужен?**

<details><summary>Ответ</summary>

Описание UI, которое строит компонент. Renderer сравнивает новое описание с прошлым и отправляет в DOM только изменения — так не нужно перерисовывать всю страницу.

</details>

**9. Что попадает в браузер в режиме Server?**

<details><summary>Ответ</summary>

HTML и скрипт `blazor.web.js`; дальше события уходят на сервер, а обратно приходят пакеты изменений DOM. Сборки приложения в браузер не скачиваются.

</details>

**10. Как получить HTML из компонента для письма?**

<details><summary>Ответ</summary>

`HtmlRenderer`: `RenderComponentAsync<T>` внутри `Dispatcher.InvokeAsync`, затем `ToHtmlString()`. Обработчики событий в результат не попадают.

</details>

## Шпаргалка

| Задача | Команда или код |
|---|---|
| Новый проект | `dotnet new blazor -o app` |
| Выбрать режимы | `--interactivity None\|Server\|WebAssembly\|Auto` |
| Интерактивная страница | `@rendermode InteractiveServer` |
| Интерактивный компонент | `<X @rendermode="InteractiveServer" />` |
| Без пререндеринга | `new InteractiveServerRenderMode(prerender: false)` |
| Узнать, где выполняется | `RendererInfo.Name`, `RendererInfo.IsInteractive` |
| HTML в строку | `HtmlRenderer` |

## Связанные материалы

- Дальше: [02 · Компоненты и Razor](../02-components-and-razor/expert.ru.md)
- [C#: ASP.NET Core Minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/expert.ru.md) — конвейер, на котором работает Blazor Web App

## Источники

- [Blazor render modes](https://learn.microsoft.com/aspnet/core/blazor/components/render-modes?view=aspnetcore-11.0)
- [ASP.NET Core Blazor tooling and templates](https://learn.microsoft.com/aspnet/core/blazor/tooling?view=aspnetcore-11.0)
- [What's new in ASP.NET Core in .NET 11 Preview 5](https://github.com/dotnet/core/blob/main/release-notes/11.0/preview/preview5/aspnetcore.md) — передача `RenderFragment` через границу режима
