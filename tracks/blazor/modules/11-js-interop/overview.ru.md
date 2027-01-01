---
title: "Blazor: JavaScript interop"
lang: ru
track: blazor
kind: module
doc: overview
slug: 11-js-interop
part: 2
levels: [1, 2, 3, 4, 5]
tags: [blazor, js-interop, javascript-modules, element-reference, disposal]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: JavaScript interop

🌐 **Русский** · [English](overview.en.md)

## Коротко

Blazor не заменяет всё API браузера, поэтому C# умеет вызывать JavaScript, а JavaScript — C#. Вызовы асинхронны и доступны только после того, как компонент отрисован в браузере.

## Ключевые идеи

- `IJSRuntime.InvokeVoidAsync` / `InvokeAsync<T>`.
- `.NET 10+`: `GetValueAsync`, `SetValueAsync`.
- Модуль рядом с компонентом: `Name.razor.js` и `import`.
- `ElementReference` передаёт элемент в JavaScript.
- `DotNetObjectReference` и `[JSInvokable]` — обратные вызовы.
- Всё, что получено из JavaScript, освобождают в `DisposeAsync`.

## Минимальный пример

```razor
@inject IJSRuntime JS

<button @onclick='() => JS.InvokeVoidAsync("alert", "Hi")'>alert</button>
```

## Когда применять, а когда нет

- ✅ Буфер обмена, хранилище, наблюдатели, сторонние библиотеки.
- ✅ Частые события DOM — обрабатывать в JavaScript.
- ❌ Менять DOM, которым управляет Blazor.
- ❌ Вызывать JavaScript во время статической отрисовки.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | вызовы, модули, `ElementReference` |
| [2. Продвинутая теория](advanced.ru.md) | вызовы из JavaScript, освобождение |
| [3. Экспертная теория](expert.ru.md) | ошибки, режимы, справочник, подвохи |
| [4. Квиз](quiz.ru.md) и [упражнения](exercises.ru.md) | 10 вопросов и 3 задачи |
| [5. Запускаемые примеры](code/Examples/) | компоненты, модули и [решения](code/Solutions/) |
| 6. Тесты | `/learn blazor 11 level 6` |

## Связанные материалы

- Пререквизиты: [05 · Жизненный цикл](../05-lifecycle/overview.ru.md)
- Дальше: [12 · Аутентификация и авторизация](../12-authentication/overview.ru.md)
- [JavaScript](../../../javascript/overview.ru.md)
- [14 · Тестирование компонентов Blazor](../14-testing-bunit/overview.ru.md)
- [16 · Blazor WebAssembly подробно](../16-webassembly-in-depth/overview.ru.md)
- [03 · wasm-bindgen (Rust Wasm)](../../../rust-wasm/modules/03-wasm-bindgen/overview.ru.md)
