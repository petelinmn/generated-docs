---
title: "Квиз: маршрутизация"
lang: ru
track: aspnet-core
kind: module
doc: quiz
slug: 03-routing
part: 1
tags: [aspnet-core, routing, endpoints, link-generation]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Квиз: маршрутизация

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Есть `/users/{id}` и `/users/me`. Кто обработает `/users/me`?

- A) первый зарегистрированный
- B) `/users/{id}`
- C) `/users/me`
- D) будет ошибка

<details><summary>Ответ</summary>

**C.** Литерал конкретнее. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `DELETE /users`, а зарегистрированы только `GET` и `POST`. Код?

<details><summary>Ответ</summary>

`405 Method Not Allowed`. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что захватит `{**path}` для `/files/a/b.txt`?

<details><summary>Ответ</summary>

`a/b.txt`. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Что вернёт `/items/abc` при единственном маршруте `/items/{id:int}`?

<details><summary>Ответ</summary>

`404`. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Два маршрута `/a/{x}` и `/a/{y}`. Когда будет ошибка?

- A) при сборке
- B) при запуске
- C) при запросе

<details><summary>Ответ</summary>

**C.** `AmbiguousMatchException`. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Куда попадёт `tab` в `GetPathByName("GetOrder", new { id = 42, tab = "items" })`?

<details><summary>Ответ</summary>

В строку запроса: `/orders/42?tab=items`. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Найди ошибку

```csharp
app.MapGet("/age/{n:range(18,99)}", (int n) => ...);
```

<details><summary>Ответ</summary>

Ограничение используют для проверки ввода: неверное значение даст `404` вместо объяснения. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что возвращает `GetPathByName` для неизвестного имени?

<details><summary>Ответ</summary>

`null`. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Совпадёт ли `/REPORTS/DAILY/` с `/Reports/Daily`?

<details><summary>Ответ</summary>

Да. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что получит `{name}` из `/u/a%2Fb`?

<details><summary>Ответ</summary>

`a%2Fb`: косая черта не декодируется. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Чем опасен `ShortCircuit`?

<details><summary>Ответ</summary>

Пропускаются остальные middleware, в том числе защитные. → [Экспертная теория](expert.ru.md)

</details>
