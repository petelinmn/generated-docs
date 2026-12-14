---
title: "Квиз: обработке ошибок"
lang: ru
track: aspnet-core
kind: module
doc: quiz
slug: 08-error-handling
part: 2
tags: [aspnet-core, error-handling, problem-details, exception-handler]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Квиз: обработке ошибок

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что видит клиент при `UseExceptionHandler` и `AddProblemDetails`?

- A) стек вызовов
- B) `500` с общим описанием
- C) `200`

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как вернуть «не найдено»?

<details><summary>Ответ</summary>

`Results.NotFound()`, без исключения. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Зачем `UseStatusCodePages`?

<details><summary>Ответ</summary>

Дать тело пустым ответам с кодом ошибки. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Что должен вернуть `TryHandleAsync`, если исключение не его?

<details><summary>Ответ</summary>

`false`. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 В каком порядке вызываются несколько обработчиков?

<details><summary>Ответ</summary>

В порядке регистрации. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Найди ошибку

```csharp
try { await repo.Save(order, ct); }
catch (Exception e) { logger.LogError(e, "save failed"); throw e; }
```

<details><summary>Ответ</summary>

`throw e` теряет стек; нужно `throw;`. И не стоит логировать одно исключение на каждом уровне. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что означает срабатывание токена запроса?

<details><summary>Ответ</summary>

Клиент прервал запрос. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Куда добавить `traceId` во все ответы об ошибках?

<details><summary>Ответ</summary>

`CustomizeProblemDetails`. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Какой код получит клиент, если исключение брошено после отправки части тела?

<details><summary>Ответ</summary>

Уже отправленный `200`, затем обрыв. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Сколько ошибок попадёт в лог в примере с `Swallow`?

<details><summary>Ответ</summary>

Ноль. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Что ловит фильтр исключений MVC по сравнению с middleware?

<details><summary>Ответ</summary>

Только исключения внутри MVC. → [Экспертная теория](expert.ru.md)

</details>
