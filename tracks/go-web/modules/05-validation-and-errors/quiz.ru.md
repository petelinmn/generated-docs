---
title: "Квиз: 05 · Валидация и ошибки"
lang: ru
track: go-web
kind: module
doc: quiz
slug: 05-validation-and-errors
part: 2
tags: [golang, validation, error-handling, problem-details, json]
versions: "Go 1.27; validator 10.30"
status: draft
updated: 2026-12-31
---

# Квиз: 05 · Валидация и ошибки

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Тело — обрезанный JSON. Статус?

<details>
<summary>Ответ</summary>


400. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Что ловит `DisallowUnknownFields`?

<details>
<summary>Ответ</summary>


Лишние и опечатанные поля. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Что отдать при неизвестной ошибке?

- A) `err.Error()`
- B) 500 с общим текстом, детали в журнал
- C) 200 с полем `error`
- D) разорвать соединение

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Чем считать длину имени?

<details>
<summary>Ответ</summary>


`utf8.RuneCountInString`. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟡 Что делает `dive`?

<details>
<summary>Ответ</summary>


Проверяет элементы среза. → [Продвинутая теория](advanced.ru.md)


</details>

## 6. 🟡 Как получить имена полей JSON в ошибках?

<details>
<summary>Ответ</summary>


`RegisterTagNameFunc`. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Где проверять остаток на складе?

<details>
<summary>Ответ</summary>


В предметной области и базе. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🔴 `{"price":null}` в поле `*int`:

<details>
<summary>Ответ</summary>


`nil`, как при отсутствии. → [Экспертная теория](expert.ru.md)


</details>

## 9. 🔴 Заполнит ли `{"NAME":"x"}` поле `Name`?

<details>
<summary>Ответ</summary>


Да. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 `required` на `int` и значение 0:

<details>
<summary>Ответ</summary>


Ошибка. → [Экспертная теория](expert.ru.md)


</details>
