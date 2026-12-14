---
title: "Квиз: bUnit"
lang: ru
track: blazor
kind: library
doc: quiz
slug: bunit
part: 2
tags: [blazor, bunit, testing, test-doubles, semantic-comparison]
versions: ".NET 11, bUnit 2.15.2, xUnit v3 4.0.4"
status: draft
updated: 2026-12-14
---

# Квиз: bUnit

🌐 **Русский** · [English](quiz.en.md)

> 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md)

## 1. 🟢 Как передать каскадное значение в тесте на C#?

<details><summary>Ответ</summary>

`AddCascadingValue`. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какой SDK нужен тестам в `.razor`?

<details><summary>Ответ</summary>

`Microsoft.NET.Sdk.Razor`. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что передают для `RenderFragment<T>`?

<details><summary>Ответ</summary>

Функцию от `T`, возвращающую разметку. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что лучше для разметки? A. `Assert.Equal` строк B. `MarkupMatches` C. `Contains`

<details><summary>Ответ</summary>

B: сравнение по смыслу. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Как проверить, какой HTTP-запрос отправил компонент?

<details><summary>Ответ</summary>

Записывать запросы в своём `HttpMessageHandler`. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что делает `TriggerOnPersisting`?

<details><summary>Ответ</summary>

Имитирует конец prerendering: вызывает сохранение состояния. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что верно? (несколько) A. Общую настройку удобно делать базовым классом. B. Один контекст на все тесты быстрее и правильнее. C. Вызовы JavaScript записываются.

<details><summary>Ответ</summary>

A и C. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Что делает `diff:ignoreChildren`?

<details><summary>Ответ</summary>

Не сравнивает содержимое элемента. → [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 `cut.Instance` бросает исключение после `DisposeComponentsAsync`. Что делать?

<details><summary>Ответ</summary>

Взять экземпляр заранее. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Чем `TestContext` из старых примеров заменён в bUnit 2?

<details><summary>Ответ</summary>

`BunitContext`. → [Экспертная теория](expert.ru.md)

</details>
