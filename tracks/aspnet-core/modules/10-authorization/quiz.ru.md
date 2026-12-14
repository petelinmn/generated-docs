---
title: "Квиз: авторизации"
lang: ru
track: aspnet-core
kind: module
doc: quiz
slug: 10-authorization
part: 2
tags: [aspnet-core, authorization, policies, access-control]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Квиз: авторизации

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Закрыта ли конечная точка без правил?

<details><summary>Ответ</summary>

Нет, если не задана запасная политика. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Вошедший без нужной роли получает

- A) `401`
- B) `403`
- C) `404`

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как открыть конечную точку внутри защищённой группы?

<details><summary>Ответ</summary>

`AllowAnonymous()`. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Где проверять владельца документа?

<details><summary>Ответ</summary>

После загрузки документа или прямо в запросе к данным. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Что должен сделать обработчик, если условие не выполнено?

<details><summary>Ответ</summary>

Обычно ничего: не вызывать `Succeed`. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Найди ошибку

```csharp
app.MapGet("/orders/{id}", (int id, Db db) => db.Orders.Find(id)).RequireAuthorization();
```

<details><summary>Ответ</summary>

Любой вошедший читает чужие заказы (IDOR). → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 К чему применяется fallback policy?

<details><summary>Ответ</summary>

К конечным точкам без метаданных авторизации. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Откуда брать идентификатор текущего пользователя?

<details><summary>Ответ</summary>

Из claims. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что выиграет: `[Authorize]` на конечной точке или `AllowAnonymous` на группе?

<details><summary>Ответ</summary>

`AllowAnonymous`. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Два обработчика: `Succeed` и `Fail`. Итог?

<details><summary>Ответ</summary>

Отказ. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Что значит `Roles = "a,b"`?

<details><summary>Ответ</summary>

Достаточно любой из ролей. → [Экспертная теория](expert.ru.md)

</details>
