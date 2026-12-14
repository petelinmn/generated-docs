---
title: "Квиз: тестирование Blazor"
lang: ru
track: blazor
kind: module
doc: quiz
slug: 14-testing-bunit
part: 2
tags: [blazor, testing, bunit, xunit, playwright, test-doubles]
versions: ".NET 11, bUnit 2.15.2, xUnit v3 4.0.4"
status: draft
updated: 2026-12-14
---

# Квиз: тестирование Blazor

🌐 **Русский** · [English](quiz.en.md)

> 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md)

## 1. 🟢 Что такое `cut`?

<details><summary>Ответ</summary>

Отрисованный проверяемый компонент (component under test). → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что принимает `Find`?

<details><summary>Ответ</summary>

CSS-селектор. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Сохранится ли состояние после `cut.Render(p => …)`?

<details><summary>Ответ</summary>

Да: это новые параметры для того же экземпляра. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что игнорирует `MarkupMatches`? A. Пробелы и порядок атрибутов B. Текст C. Имена тегов

<details><summary>Ответ</summary>

A: сравнение смысловое, а текст и теги важны. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Найдите ошибку: после клика сразу `Assert.Equal("Copied", …)` для асинхронного обработчика.

<details><summary>Ответ</summary>

Результат может ещё не отрисоваться; нужен `WaitForAssertion`. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что произойдёт при незапланированном вызове JavaScript в режиме по умолчанию?

<details><summary>Ответ</summary>

`JSRuntimeUnhandledInvocationException`. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что верно? (несколько) A. `AddStub<T>` сохраняет параметры. B. Сервисы можно добавлять после `Render`. C. `AddAuthorization` позволяет задать роли.

<details><summary>Ответ</summary>

A и C. После первого рендера контейнер зафиксирован. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Что сделает `Click()` по кнопке с атрибутом `disabled`?

<details><summary>Ответ</summary>

Вызовет обработчик. → [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Обновляются ли элементы из `FindAll`?

<details><summary>Ответ</summary>

Нет, это снимок. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Зачем `UseKestrel` в сквозном тесте?

<details><summary>Ответ</summary>

Браузеру нужен настоящий порт, а тестовый сервер по умолчанию работает в памяти. → [Экспертная теория](expert.ru.md)

</details>
