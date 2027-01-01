---
title: "Blazor: WebAssembly подробно"
lang: ru
track: blazor
kind: module
doc: overview
slug: 16-webassembly-in-depth
part: 3
levels: [1, 2, 3, 4, 5]
tags: [blazor, webassembly, js-interop, lazy-loading, aot, trimming]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: WebAssembly подробно

🌐 **Русский** · [English](overview.en.md)

## Коротко

Blazor WebAssembly выполняет .NET прямо в браузере. Приложение может быть просто набором статических файлов, но всё в нём видно пользователю, а первая загрузка требует скачать среду выполнения и сборки.

## Ключевые идеи

- Код исполняется в песочнице браузера, по умолчанию в одном потоке.
- `HttpClient` — обёртка над `fetch`: действуют правила CORS.
- `[JSImport]` и `[JSExport]` связывают C# и JavaScript без `IJSRuntime`.
- Ленивая загрузка откладывает сборки до первого перехода.
- Trimming уменьшает размер, AOT ускоряет вычисления ценой размера.
- Секретов в клиенте не бывает.

## Минимальный пример

```razor
<p>IsBrowser: @OperatingSystem.IsBrowser()</p>
<p>Renderer: @RendererInfo.Name</p>
```

В WebAssembly это `True` и `WebAssembly`.

## Когда применять, а когда нет

- ✅ Интерактивные приложения, которые должны работать без постоянного соединения.
- ✅ Хостинг статических файлов и публичный API.
- ❌ Страницы, где важна мгновенная первая загрузка на слабой сети.
- ❌ Логика, которую пользователь не должен видеть или менять.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | standalone-приложение, `HttpClient`, настройки |
| [2. Продвинутая теория](advanced.ru.md) | interop, ленивая загрузка |
| [3. Экспертная теория](expert.ru.md) | размер, AOT, потоки, подвохи |
| [4. Квиз](quiz.ru.md) и [упражнения](exercises.ru.md) | 10 вопросов и 3 задачи |
| [5. Запускаемые примеры](code/Examples/) | приложение (`dotnet run --project Examples`) и [решения](code/Solutions/) |
| 6. Тесты | `/learn blazor 16 level 6` |

## Связанные материалы

- Пререквизиты: [08 · Режимы рендеринга](../08-render-modes/overview.ru.md), [11 · JavaScript interop](../11-js-interop/overview.ru.md)
- Дальше: [17 · Interactive Server подробно](../17-interactive-server-in-depth/overview.ru.md)
- [JavaScript: модули](../../../javascript/overview.ru.md)
- [01 · Модель WebAssembly (Rust Wasm)](../../../rust-wasm/modules/01-wasm-model/overview.ru.md)
