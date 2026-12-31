---
title: "Квиз: 05 · Ошибки и проверка входа"
lang: ru
track: rust-web
kind: module
doc: quiz
slug: 05-errors-and-validation
part: 2
tags: [rust, axum, error-handling, validation, problem-details]
versions: "Rust 1.101, axum 0.8, garde 0.23"
status: draft
updated: 2026-12-31
---

# Квиз: 05 · Ошибки и проверка входа

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какой трейт обязан реализовать тип ошибки обработчика?

- A) `Error`
- B) `Display`
- C) `IntoResponse`
- D) `Serialize`

<details>
<summary>Ответ</summary>


**C.** `Error` и `Display` полезны, но axum нужен ответ. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 База недоступна. Что отправить клиенту?

<details>
<summary>Ответ</summary>


Код 500 (или 503) и общий текст; подробности — в журнал. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Что позволяет писать `load(id)?`, если типы ошибок разные?

<details>
<summary>Ответ</summary>


Реализация `From`, которую создал `#[from]`. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Каким кодом axum отвечает на JSON без обязательного поля?

<details>
<summary>Ответ</summary>


422. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Почему заказ с количеством 0 был принят?

<details>
<summary>Ответ</summary>


Тип `u32` допускает ноль, правил не было. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Чем извлекатель `Valid<T>` лучше вызова `validate()` в обработчике?

<details>
<summary>Ответ</summary>


Проверку нельзя забыть, формат ошибок один. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Зачем `#[garde(skip)]`?

<details>
<summary>Ответ</summary>


Явно сказать, что правил у поля нет. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Где проверять, что имя не занято?

<details>
<summary>Ответ</summary>


В базе, ограничением уникальности. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 По какому полю Problem Details должен ветвиться клиент?

<details>
<summary>Ответ</summary>


По `type`. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Что делает `CatchPanicLayer` при `panic = "abort"`?

<details>
<summary>Ответ</summary>


Ничего: процесс завершается. → [Экспертная теория](expert.ru.md)


</details>
