---
title: "Квиз: конвейер middleware"
lang: ru
track: aspnet-core
kind: module
doc: quiz
slug: 02-middleware
part: 1
tags: [aspnet-core, middleware, pipeline]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Квиз: конвейер middleware

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Звенья A и B вызывают `next`. Порядок вывода?

- A) A before, B before, B after, A after
- B) A before, A after, B before, B after
- C) B before, A before, A after, B after

<details><summary>Ответ</summary>

**A.** → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что происходит, если не вызвать `next`?

<details><summary>Ответ</summary>

Следующие звенья и конечная точка не выполняются. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Какой метод создаёт терминальное звено?

- A) `Use`
- B) `Run`
- C) `UseWhen`

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Найди ошибку

```csharp
class Audit(RequestDelegate next, AppDbContext db) { /* db is scoped */ }
```

<details><summary>Ответ</summary>

Scoped-сервис в конструкторе middleware, живущего всё время работы. Его получают параметром `InvokeAsync`. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Что содержит `Request.Path` внутри `Map("/admin", ...)` для `/admin/users`?

<details><summary>Ответ</summary>

`/users`; префикс уходит в `PathBase`. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 После какого метода запрос вернётся в основной конвейер?

- A) `Map`
- B) `MapWhen`
- C) `UseWhen`

<details><summary>Ответ</summary>

**C.** → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Можно ли добавить заголовок после отправки тела?

<details><summary>Ответ</summary>

Нет; используй `OnStarting` или ставь заголовок раньше. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Когда создаётся middleware с `IMiddleware`?

<details><summary>Ответ</summary>

На каждый запрос из контейнера DI. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему CORS ставят до аутентификации?

<details><summary>Ответ</summary>

Preflight приходит без учётных данных и должен получить ответ. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что вернёт `app.Run(...)`, зарегистрированный до `MapGet("/")`, на запрос `/`?

<details><summary>Ответ</summary>

Ответ из `Run`: до выполнения конечной точки запрос не дойдёт. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Что удалено в .NET 11?

<details><summary>Ответ</summary>

Middleware `ConcurrencyLimiter`. → [Экспертная теория](expert.ru.md)

</details>
