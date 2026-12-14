---
title: "Razor Pages: экспертная теория"
lang: ru
track: aspnet-core
kind: module
doc: expert
slug: 20-razor-pages
part: 3
tags: [aspnet-core, razor-pages, razor, tag-helpers, forms]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Razor Pages: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

`.cshtml` компилируется в класс C# при сборке. Razor Pages построены на инфраструктуре MVC: маршрутизация по конечным точкам, привязка модели, фильтры.

```mermaid
flowchart LR
    R[Request] --> S[Select handler] --> B[Bind properties] --> V[Validate] --> H[OnPost] --> P[Render or redirect]
```

## Справочник

| Что | Как |
|---|---|
| параметр маршрута | `@page "{id:int}"` |
| именованный обработчик | `OnPostDelete` + `asp-page-handler="Delete"` |
| асинхронный | `OnGetAsync` |
| сообщение после перенаправления | `[TempData]` |
| фильтры | `IPageFilter`, `IAsyncPageFilter` |
| результаты | `Page()`, `RedirectToPage()`, `NotFound()` |

`TempData` по умолчанию хранится в cookie и удаляется после прочтения.

## Подвохи

- Атрибут `[Authorize]` действует на всю страницу (класс `PageModel`), а не на отдельный обработчик `OnPost`. Разные права для `GET` и `POST` проверяют в коде через `IAuthorizationService`.
- Неизвестный `handler` не даёт ошибку: выполняется страница без подходящего обработчика, поэтому не полагайся на это для защиты.
- Фильтры действий MVC (`IActionFilter`) на страницы не действуют — нужны `IPageFilter`.

## Компромиссы и альтернативы

- Razor Pages против MVC: всё для страницы рядом, меньше слоёв.
- Против [Blazor](../../../blazor/overview.ru.md): меньше интерактивности, зато нет постоянного соединения и большой загрузки на клиента.
- Против SPA: проще, но каждое действие — переход.

## Вопросы с собеседований

**1. Что такое `PageModel`?**

<details><summary>Ответ</summary>

Класс с данными и обработчиками страницы.

</details>

**2. Как получается адрес страницы?**

<details><summary>Ответ</summary>

Из пути файла внутри `Pages` и шаблона в `@page`.

</details>

**3. Зачем `[BindProperty]`?**

<details><summary>Ответ</summary>

Заполнять свойство из запроса.

</details>

**4. Что такое PRG?**

<details><summary>Ответ</summary>

Перенаправление после POST, чтобы не отправить форму повторно.

</details>

**5. Как защищены формы от CSRF?**

<details><summary>Ответ</summary>

Antiforgery-токен добавляется и проверяется автоматически.

</details>

**6. Как сделать две кнопки с разными действиями?**

<details><summary>Ответ</summary>

Именованные обработчики.

</details>

**7. Где хранится `TempData`?**

<details><summary>Ответ</summary>

По умолчанию в cookie.

</details>

**8. Чем Razor Pages отличаются от MVC?**

<details><summary>Ответ</summary>

Организацией вокруг страниц вместо контроллеров и действий.

</details>

**9. Защищает ли Razor от XSS?**

<details><summary>Ответ</summary>

Кодирует вывод `@`, но не `Html.Raw` и не любые контексты, например URL `javascript:`.

</details>

**10. Когда компилируются страницы?**

<details><summary>Ответ</summary>

При сборке.

</details>

## Шпаргалка

| Задача | Решение |
|---|---|
| новая страница | `.cshtml` с `@page` |
| форма | `[BindProperty]` + `asp-for` |
| после POST | `RedirectToPage()` |
| защита папки | `AuthorizeFolder` |

## Связанные материалы

- [10 · Авторизация](../10-authorization/overview.ru.md)

## Источники

- [ASP.NET Core: Razor Pages route and app conventions](https://learn.microsoft.com/en-us/aspnet/core/razor-pages/razor-pages-conventions?view=aspnetcore-11.0)
- [ASP.NET Core: Filter methods for Razor Pages](https://learn.microsoft.com/en-us/aspnet/core/razor-pages/filter?view=aspnetcore-11.0)
