---
title: "Квиз: MudBlazor"
lang: ru
track: blazor
kind: library
doc: quiz
slug: mudblazor
part: 2
tags: [blazor, mudblazor, material-design, component-library, forms, data-grid]
versions: ".NET 11, MudBlazor 9.15.0"
status: draft
updated: 2026-12-14
---

# Квиз: MudBlazor

🌐 **Русский** · [English](quiz.en.md)

> 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md)

## 1. 🟢 Что регистрирует `AddMudServices`?

<details><summary>Ответ</summary>

Сервисы библиотеки, в том числе диалогов и уведомлений. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Где ставят провайдеры?

<details><summary>Ответ</summary>

В layout, по одному. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что делает `Immediate="true"`?

<details><summary>Ответ</summary>

Значение обновляется при каждом нажатии. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что нужно подключить в `App.razor`? A. Только пакет B. CSS и скрипт библиотеки C. jQuery

<details><summary>Ответ</summary>

B. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Атрибуты модели не проверяются в `MudForm`. Что забыто?

<details><summary>Ответ</summary>

`For` у поля. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Как получить ответ диалога?

<details><summary>Ответ</summary>

`await dialog.Result`. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что верно? (несколько) A. `EditForm` работает с компонентами MudBlazor. B. Диалогу нужен провайдер. C. `MudDataGrid` не умеет серверные данные.

<details><summary>Ответ</summary>

A и B. Есть `ServerData`. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Поменяли `Primary`, а верхняя панель не изменилась. Почему?

<details><summary>Ответ</summary>

У неё свой `AppbarBackground`. → [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Что означает ошибка про второго подписчика секции?

<details><summary>Ответ</summary>

Два `MudPopoverProvider`. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что нужно тесту, кроме сервисов?

<details><summary>Ответ</summary>

Нестрогий JSInterop и провайдер всплывающих элементов. → [Экспертная теория](expert.ru.md)

</details>
