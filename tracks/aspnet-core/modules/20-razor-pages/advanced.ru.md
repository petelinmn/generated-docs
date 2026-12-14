---
title: "Razor Pages: продвинутая теория"
lang: ru
track: aspnet-core
kind: module
doc: advanced
slug: 20-razor-pages
part: 3
tags: [aspnet-core, razor-pages, razor, tag-helpers, forms]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Razor Pages: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Отправка формы

Запросы к приложению из примера выше (токен берётся из HTML страницы):

```text
token in form: True
400
200 True
302 -> /
<li>&lt;b&gt;learn&lt;/b&gt;</li>
```

Что здесь видно:

1. Форма получила скрытое поле с antiforgery-токеном.
2. `POST` без токена отклонён с `400`.
3. Пустой `Title` вернул ту же страницу (`200`) с сообщением об ошибке.
4. Верные данные дали `302`: это Post/Redirect/Get, обновление страницы не отправит форму повторно.
5. Введённый HTML выведен как текст: Razor кодирует значения.

## Привязка

`[BindProperty]` по умолчанию действует только для `POST`; для `GET` нужно `SupportsGet = true`. Не привязывай сущности базы: клиент может прислать лишние поля.

## Макеты и частичные представления

Общую разметку кладут в `Pages/Shared/_Layout.cshtml`, повторяющиеся куски — в partial views или view components.

## Лучшие практики

- Отдельный класс для входных данных.
- Бизнес-логика в сервисах, не в `PageModel`.
- Авторизация на страницы и папки: `options.Conventions.AuthorizeFolder("/Admin")`.

## Частые ошибки

- ❌ `return Page()` после успешного изменения → повторная отправка при обновлении.
- ❌ `Html.Raw` на пользовательских данных → [XSS](../../../application-security/modules/03-xss/overview.ru.md).

## Связанные материалы

- [06 · Привязка и валидация](../06-binding-and-validation/overview.ru.md)

## Источники

- [ASP.NET Core: Razor Pages with forms](https://learn.microsoft.com/en-us/aspnet/core/razor-pages/?view=aspnetcore-11.0)
- [ASP.NET Core: Razor Pages authorization conventions](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/razor-pages-authorization?view=aspnetcore-11.0)
