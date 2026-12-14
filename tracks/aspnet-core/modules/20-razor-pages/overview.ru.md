---
title: "Razor Pages"
lang: ru
track: aspnet-core
kind: module
doc: overview
slug: 20-razor-pages
part: 3
levels: [1, 2, 3, 4]
tags: [aspnet-core, razor-pages, razor, tag-helpers, forms]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Razor Pages

🌐 **Русский** · [English](overview.en.md)

## Коротко

Razor Pages — это способ делать HTML-страницы на сервере: каждая страница состоит из разметки `.cshtml` и класса `PageModel` с обработчиками. Он проще MVC, когда приложение строится вокруг страниц и форм.

## Ключевые идеи

- Путь к файлу в `Pages/` задаёт адрес.
- `OnGet`, `OnPost` — обработчики методов HTTP.
- `[BindProperty]` связывает поля формы со свойствами.
- Формы защищены antiforgery-токеном автоматически.
- После успешного POST делают перенаправление.

## Минимальный пример

```cshtml
@page
@model IndexModel
<h1>@Model.Title</h1>
```

## Когда применять, а когда нет

- ✅ Административные панели, сайты с формами, страницы с отрисовкой на сервере.
- ❌ Богатый интерактивный интерфейс: [Blazor](../../../blazor/overview.ru.md) или клиентский фреймворк.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | страница и модель, маршруты |
| [2. Продвинутая теория](advanced.ru.md) | формы, привязка, валидация, PRG |
| [3. Экспертная теория](expert.ru.md) | обработчики, фильтры, безопасность, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn aspnet-core 20-razor-pages level 5` |
| 6. Тесты | ещё не создан — `/learn aspnet-core 20-razor-pages level 6` |

## Связанные материалы

- Пререквизиты: [05 · Контроллеры и MVC](../05-controllers-and-mvc/overview.ru.md)
- Безопасность: [XSS](../../../application-security/modules/03-xss/overview.ru.md), [CSRF](../../../application-security/modules/04-cross-site-requests/overview.ru.md)
- Интерактивный интерфейс: [Blazor](../../../blazor/overview.ru.md)
