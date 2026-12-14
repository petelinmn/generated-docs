---
title: "Квиз: Blazor WebAssembly"
lang: ru
track: blazor
kind: module
doc: quiz
slug: 16-webassembly-in-depth
part: 3
tags: [blazor, webassembly, js-interop, lazy-loading, aot, trimming]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Квиз: Blazor WebAssembly

🌐 **Русский** · [English](quiz.en.md)

> 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md)

## 1. 🟢 Где появится `Logger.LogInformation` в standalone-приложении?

<details><summary>Ответ</summary>

В консоли разработчика браузера. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Можно ли положить ключ API в `wwwroot/appsettings.json`?

<details><summary>Ответ</summary>

Нет: файл открывается по URL. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Чем выполняется `HttpClient` в браузере?

<details><summary>Ответ</summary>

Функцией `fetch`, поэтому действует CORS. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что нужно standalone-приложению от сервера? A. Только раздавать статические файлы B. SignalR C. Среду .NET

<details><summary>Ответ</summary>

A. SignalR нужен Interactive Server, а .NET выполняется в браузере. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что требует `[JSImport]` от проекта?

<details><summary>Ответ</summary>

`AllowUnsafeBlocks`. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Когда скачается лениво загружаемая сборка?

<details><summary>Ответ</summary>

При вызове `LoadAssembliesAsync`, в примере — при переходе на `/reports`. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что верно? (несколько) A. `[JSExport]` делает метод вызываемым из JavaScript. B. `[JSImport]` работает и в Interactive Server. C. Trimming включён при публикации.

<details><summary>Ответ</summary>

A и C. `[JSImport]` есть только в браузере. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Что делает `Task.Run` с тяжёлым циклом в WebAssembly по умолчанию?

<details><summary>Ответ</summary>

Выполняет его в том же потоке; интерфейс замирает. → [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Что даёт AOT и чем за это платят?

<details><summary>Ответ</summary>

Быстрее вычисления, больше загрузка. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Приложение работает локально, но падает после публикации на сериализации. Что проверить?

<details><summary>Ответ</summary>

Trimming удалил типы, найденные отражением; используйте генератор сериализации. → [Экспертная теория](expert.ru.md)

</details>
