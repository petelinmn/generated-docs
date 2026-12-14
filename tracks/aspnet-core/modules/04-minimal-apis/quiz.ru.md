---
title: "Квиз: Minimal API"
lang: ru
track: aspnet-core
kind: module
doc: quiz
slug: 04-minimal-apis
part: 1
tags: [aspnet-core, minimal-api, parameter-binding, endpoint-filters]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Квиз: Minimal API

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Откуда возьмётся `string? q` в `MapGet("/items/{id}", (int id, string? q) => ...)`?

- A) из маршрута
- B) из строки запроса
- C) из тела

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что вернёт запрос без обязательного `int page`?

<details><summary>Ответ</summary>

`400`. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 С каким `Content-Type` уходит `() => "plain"`?

<details><summary>Ответ</summary>

`text/plain`. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Что выведет `Find(2).Result.GetType().Name` из примера с `TypedResults`?

<details><summary>Ответ</summary>

`NotFound`. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Что видит фильтр, но не видит middleware?

- A) заголовки
- B) привязанные аргументы обработчика
- C) статус ответа

<details><summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Найди ошибку

```csharp
var repo = app.Services.GetRequiredService<OrderRepository>(); // scoped
app.MapGet("/orders", () => repo.All());
```

<details><summary>Ответ</summary>

Scoped-сервис взят из корневого провайдера и захвачен на всё время работы. Нужен параметр обработчика. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Как сделать свой тип параметром из строки запроса?

<details><summary>Ответ</summary>

Добавить статический `TryParse`. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что делает `[AsParameters]`?

<details><summary>Ответ</summary>

Привязывает свойства типа как отдельные параметры. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что ответит конечная точка с двумя параметрами из тела?

<details><summary>Ответ</summary>

`500`. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Код ответа на тело с `Content-Type: text/plain`, когда ждут JSON?

<details><summary>Ответ</summary>

`415`. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Где union-типы C# не поддерживаются?

<details><summary>Ответ</summary>

В привязке из маршрута, строки запроса, заголовков и форм. → [Экспертная теория](expert.ru.md)

</details>
