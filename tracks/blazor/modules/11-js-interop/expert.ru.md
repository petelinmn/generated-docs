---
title: "Blazor: JavaScript interop — экспертная теория"
lang: ru
track: blazor
kind: module
doc: expert
slug: 11-js-interop
part: 2
tags: [blazor, js-interop, javascript-modules, element-reference, disposal]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: JavaScript interop — экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## Под капотом

Аргументы и результаты сериализуются в JSON (`System.Text.Json`, имена в camelCase). `ElementReference`, `DotNetObjectReference` и `IJSObjectReference` передаются как ссылки. В Interactive Server вызов идёт по circuit-у и имеет таймаут; в WebAssembly он остаётся в браузере и дополнительно доступен синхронный `IJSInProcessRuntime`.

## Ошибки

**Код:** [`Ex04_Errors.razor`](code/Examples/Ex04_Errors.razor)

```razor
@inject IJSRuntime JS

<button id="fail" @onclick="FailAsync">call a missing function</button>
<p id="error">@error</p>

@code {
    private string error = "";

    private async Task FailAsync()
    {
        try
        {
            await JS.InvokeVoidAsync("noSuchFunction");
        }
        catch (JSException ex)
        {
            error = ex.Message.Split('\n')[0];
        }
    }
}
```

Исключение из JavaScript приходит как `JSException`; здесь текст начинается с `The value 'noSuchFunction' is not a function.`

## Справочник

| Средство | Назначение |
|---|---|
| `InvokeAsync<T>`, `InvokeVoidAsync` | вызвать функцию |
| `InvokeConstructorAsync` (.NET 10+) | создать JS-объект |
| `GetValueAsync`, `SetValueAsync` (.NET 10+) | читать и писать свойства |
| `IJSObjectReference` | модуль или объект |
| `ElementReference`, `FocusAsync` | элемент |
| `DotNetObjectReference<T>`, `[JSInvokable]` | вызовы в .NET |
| `[JSImport]`, `[JSExport]` | быстрый interop только для WebAssembly |

## Подвохи

### Подвох: статическая отрисовка

Во время пререндеринга вызов interop бросает `InvalidOperationException`: браузера ещё нет.

### Подвох: Blazor и библиотека меняют один DOM

Если библиотека переставит узлы, следующая отрисовка Blazor применит разницу не туда. Отдайте библиотеке пустой контейнер.

### Подвох: большие объёмы данных

Сообщения circuit-а ограничены по размеру; крупные данные передают потоками (`IJSStreamReference`, `DotNetStreamReference`).

### Подвох: не в том потоке

Обратный вызов из JavaScript уже выполняется на диспетчере, а вот таймеры и события .NET — нет ([модуль 03](../03-data-binding-and-events/expert.ru.md)).

## Компромиссы и альтернативы

- **`IJSRuntime` или `[JSImport]`.** Первый работает во всех режимах; второй быстрее, но только в WebAssembly.
- **Готовая обёртка или свой interop.** Пакеты экономят время, но добавляют зависимость.

## Вопросы с собеседований

**1. Когда можно вызывать JavaScript?**

<details><summary>Ответ</summary>

После отрисовки: `OnAfterRenderAsync` и обработчики.

</details>

**2. Как передать элемент?**

<details><summary>Ответ</summary>

`ElementReference` через `@ref`.

</details>

**3. Как вызвать метод экземпляра из JavaScript?**

<details><summary>Ответ</summary>

`DotNetObjectReference` и `[JSInvokable]`.

</details>

**4. Зачем освобождать ссылки?**

<details><summary>Ответ</summary>

Иначе объекты удерживаются на обеих сторонах.

</details>

**5. Что такое collocated JavaScript?**

<details><summary>Ответ</summary>

Файл `Name.razor.js` рядом с компонентом, загружаемый как модуль.

</details>

**6. Что такое `JSDisconnectedException`?**

<details><summary>Ответ</summary>

Вызов после разрыва circuit-а.

</details>

**7. Как сериализуются объекты?**

<details><summary>Ответ</summary>

JSON, camelCase.

</details>

**8. Можно ли вызывать синхронно?**

<details><summary>Ответ</summary>

Только в WebAssembly.

</details>

**9. Почему нельзя менять DOM Blazor?**

<details><summary>Ответ</summary>

Рендерер рассчитывает на известную ему структуру.

</details>

**10. Что дорого в Interactive Server?**

<details><summary>Ответ</summary>

Частые мелкие вызовы.

</details>

## Связанные материалы

- Дальше: [12 · Аутентификация и авторизация](../12-authentication/expert.ru.md)
- [JavaScript](../../../javascript/overview.ru.md)

## Источники

- [JavaScript interoperability](https://learn.microsoft.com/aspnet/core/blazor/javascript-interoperability/?view=aspnetcore-11.0)
- [JSImport/JSExport](https://learn.microsoft.com/aspnet/core/blazor/javascript-interoperability/import-export-interop?view=aspnetcore-11.0)
