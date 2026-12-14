---
title: "Blazor: WebAssembly — экспертная теория"
lang: ru
track: blazor
kind: module
doc: expert
slug: 16-webassembly-in-depth
part: 3
tags: [blazor, webassembly, js-interop, lazy-loading, aot, trimming]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: WebAssembly — экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## Под капотом

Браузер скачивает `blazor.webassembly.js`, среду выполнения `dotnet.native.wasm` и сборки приложения. Сборки упакованы в формат Webcil с расширением `.wasm`, чтобы их не блокировали сетевые фильтры. По умолчанию код сборок выполняет интерпретатор (с частичной компиляцией горячих участков); AOT заранее компилирует его в WebAssembly.

## Размер

Публикация примера этого модуля без рабочей нагрузки `wasm-tools` даёт около 7 МБ файлов `.wasm` и около 3 МБ в сжатом Brotli виде. Публикация предупреждает, что без `wasm-tools` не выполняются дополнительные оптимизации среды выполнения.

| Средство | Действие |
|---|---|
| `wasm-tools` (`dotnet workload install wasm-tools`) | пересборка среды выполнения под приложение, доступ к AOT |
| `RunAOTCompilation` | быстрее вычисления, заметно больше загрузка |
| `InvariantGlobalization` | убирает данные локализации |
| `BlazorWebAssemblyLazyLoad` | отложенные сборки |
| Trimming | удаляет неиспользуемый код при публикации |

## Потоки

По умолчанию всё выполняется в одном потоке интерфейса: `Task.Run` не переносит работу в фон. Тяжёлые вычисления разбивают на части с `await Task.Yield()` или выносят в Web Worker — в .NET 11 для этого есть шаблон `blazorwebworker`.

## Справочник

| Средство | Назначение |
|---|---|
| `WebAssemblyHostBuilder` | настройка приложения |
| `IWebAssemblyHostEnvironment` | окружение и базовый адрес |
| `OperatingSystem.IsBrowser()` | проверка платформы |
| `RendererInfo` | где и как рендерится компонент |
| `[JSImport]`, `[JSExport]`, `JSHost` | прямой interop |
| `LazyAssemblyLoader` | загрузка отложенных сборок |
| `[SupportedOSPlatform("browser")]` | пометка кода только для браузера |

## Подвохи

### Подвох: в Development всё работает, после публикации — нет

Публикация включает trimming. Код, найденный только отражением, может быть удалён; сериализуйте через генератор `System.Text.Json`.

### Подвох: `Task.Run` не освобождает интерфейс

Поток один, задача выполнится в нём же.

### Подвох: клиент в Blazor Web App выполняется и на сервере

При prerendering компонент из проекта `.Client` рендерится на сервере, где `[JSImport]` недоступен, а сервисы должны быть зарегистрированы и там.

### Подвох: путь в `ImportAsync`

Относительный путь считается от папки `_framework`, поэтому в примере `../js/interop.js`.

## Компромиссы и альтернативы

- **WebAssembly или Server.** Нет задержки сети на каждое действие против быстрой первой загрузки и кода на сервере.
- **Auto.** Первый визит через сервер, следующие — в браузере; приложение должно работать в обоих режимах.
- **AOT или интерпретатор.** Только измерение покажет, окупает ли скорость размер.

## Вопросы с собеседований

**1. Где выполняется код Blazor WebAssembly?**

<details><summary>Ответ</summary>

В браузере, в среде выполнения .NET, скомпилированной в WebAssembly.

</details>

**2. Почему нельзя хранить секреты в клиенте?**

<details><summary>Ответ</summary>

Пользователь может скачать и прочитать все файлы.

</details>

**3. Чем `[JSImport]` отличается от `IJSRuntime`?**

<details><summary>Ответ</summary>

Работает только в браузере, умеет синхронные вызовы и не проходит через JSON.

</details>

**4. Что такое trimming и чем он опасен?**

<details><summary>Ответ</summary>

Удаление неиспользуемого кода; может удалить то, что вызывается только отражением.

</details>

**5. Когда включать AOT?**

<details><summary>Ответ</summary>

При тяжёлых вычислениях, если увеличение загрузки приемлемо.

</details>

**6. Как отложить загрузку сборки?**

<details><summary>Ответ</summary>

`BlazorWebAssemblyLazyLoad` и `LazyAssemblyLoader` в `OnNavigateAsync`.

</details>

**7. Почему `Task.Run` не помогает?**

<details><summary>Ответ</summary>

Выполнение однопоточное.

</details>

**8. Что такое Webcil?**

<details><summary>Ответ</summary>

Формат упаковки сборок в файлы `.wasm`.

</details>

**9. Откуда берётся `IConfiguration` в standalone?**

<details><summary>Ответ</summary>

Из `wwwroot/appsettings.json` и файлов окружения, доступных всем.

</details>

**10. Почему API на другом домене не отвечает приложению?**

<details><summary>Ответ</summary>

Браузер требует разрешения CORS от API.

</details>

## Связанные материалы

- Дальше: [17 · Interactive Server подробно](../17-interactive-server-in-depth/expert.ru.md)
- [Производительность рендеринга](../15-rendering-performance/expert.ru.md)

## Источники

- [WebAssembly build tools and AOT](https://learn.microsoft.com/aspnet/core/blazor/webassembly-build-tools-and-aot?view=aspnetcore-11.0)
- [Performance: app download size](https://learn.microsoft.com/aspnet/core/blazor/performance/app-download-size?view=aspnetcore-11.0)
- [ASP.NET Core 11 release notes](https://learn.microsoft.com/aspnet/core/release-notes/aspnetcore-11)
