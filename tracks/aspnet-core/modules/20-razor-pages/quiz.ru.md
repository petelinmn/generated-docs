---
title: "Квиз: Razor Pages"
lang: ru
track: aspnet-core
kind: module
doc: quiz
slug: 20-razor-pages
part: 3
tags: [aspnet-core, razor-pages, razor, tag-helpers, forms]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Квиз: Razor Pages

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что делает `.cshtml` страницей Razor Pages?

<details><summary>Ответ</summary>

Директива `@page`. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какой адрес у `Pages/Admin/Users.cshtml`?

<details><summary>Ответ</summary>

`/Admin/Users`. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Какой метод обрабатывает отправку формы?

- A) `OnGet`
- B) `OnPost`
- C) `OnSubmit`

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Что вернуть, если модель невалидна?

<details><summary>Ответ</summary>

`Page()`, чтобы показать ошибки. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Что вернуть после успешного изменения?

<details><summary>Ответ</summary>

Перенаправление. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Найди ошибку

```cshtml
<div>@Html.Raw(Model.Comment)</div>
```

<details><summary>Ответ</summary>

Пользовательский HTML выполняется: XSS. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Работает ли `[BindProperty]` для GET по умолчанию?

<details><summary>Ответ</summary>

Нет. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что получит `POST` без antiforgery-токена?

<details><summary>Ответ</summary>

`400`. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Можно ли закрыть только `OnPost` атрибутом `[Authorize]`?

<details><summary>Ответ</summary>

Нет, атрибут действует на страницу. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Как называется обработчик для `asp-page-handler="Delete"`?

<details><summary>Ответ</summary>

`OnPostDelete`. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Какие фильтры работают на страницах?

<details><summary>Ответ</summary>

`IPageFilter` / `IAsyncPageFilter`. → [Экспертная теория](expert.ru.md)

</details>
