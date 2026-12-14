---
title: "Blazor: безопасность — экспертная теория"
lang: ru
track: blazor
kind: module
doc: expert
slug: 18-security
part: 3
tags: [blazor, security, xss, csrf, content-security-policy, authorization]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: безопасность — экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## Под капотом

Razor записывает строку как текстовый узел, поэтому браузер не разбирает её как HTML; `MarkupString` и `AddMarkupContent` создают разметку. В Interactive Server браузер присылает номера обработчиков событий: сервер выполняет только существующие обработчики, но не верит тому, что кнопка была доступна, — ограничения проверяют внутри обработчика.

## Заголовки ответа

**Код:** [`Ex05_SecurityHeaders.cs`](code/Examples/Ex05_SecurityHeaders.cs)

```csharp
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace Examples;

public static class Ex05_SecurityHeaders
{
    public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder app) =>
        app.Use((context, next) =>
        {
            var headers = context.Response.Headers;
            headers.XContentTypeOptions = "nosniff";
            headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
            // Directives that do not restrict scripts, so the framework keeps working.
            headers.Append("Content-Security-Policy", "base-uri 'self'; object-src 'none'");
            return next(context);
        });
}
```

```csharp
app.UseSecurityHeaders();
```

Приложение на Blazor Web App с интерактивным серверным режимом уже отправляет `Content-Security-Policy: frame-ancestors 'self'`, поэтому в ответе будет два заголовка CSP — браузер применяет оба.

## Content Security Policy

Политика содержимого (Content Security Policy, CSP) запрещает загружать и выполнять постороннее. Ориентир из документации для серверных приложений:

```text
base-uri 'self'; default-src 'self'; img-src data: https:; object-src 'none';
script-src 'self' 'wasm-unsafe-eval'; style-src https:; connect-src 'self' http: ws: wss:;
upgrade-insecure-requests;
```

- Компонент `ImportMap` выводит встроенный скрипт: ему нужны nonce или хеш в `script-src`.
- WebAssembly требует `'wasm-unsafe-eval'`.
- Начинайте с `Content-Security-Policy-Report-Only` и смотрите на нарушения.
- `frame-ancestors` не работает в `<meta>`; в Blazor его меняют опцией `ContentSecurityFrameAncestorsPolicy`.

## Справочник

| Угроза | Защита в Blazor |
|---|---|
| XSS | кодирование Razor, отказ от `MarkupString`, CSP |
| Опасные схемы в ссылках | список разрешённых схем |
| Open redirect | только локальные адреса возврата |
| CSRF | встроенная защита форм |
| Overposting | отдельная модель ввода |
| Обход прав | проверка в сервисе или обработчике |
| Исчерпание ресурсов | ограничения размеров и частоты, виртуализация |
| Clickjacking | `frame-ancestors` |
| Утечка подробностей | выключенный `DetailedErrors` |

## Подвохи

### Подвох: проверка только в разметке

`@if (isAdmin)` скрывает кнопку, но метод сервиса должен проверять права сам: он может быть вызван и из другого места.

### Подвох: `[JSInvokable]` — это публичная точка входа

Любой скрипт на странице может вызвать такой метод с любыми аргументами.

### Подвох: circuit помнит старые права

Отозванная роль действует, пока состояние не перепроверено ([аутентификация](../12-authentication/expert.ru.md)).

### Подвох: CSP ломает приложение молча

Заблокированный скрипт виден только в консоли браузера. Проверяйте политику в настоящем браузере.

## Компромиссы и альтернативы

- **Строгая CSP** надёжнее, но требует следить за хешами и nonce.
- **Очистка HTML библиотекой** позволяет принимать форматированный текст; Markdown с отключённым HTML проще.
- **WAF и rate limiting** на входе дополняют, но не заменяют проверки в коде.

## Вопросы с собеседований

**1. Как Blazor защищает от XSS?**

<details><summary>Ответ</summary>

Выводит строки как текст; `MarkupString` эту защиту отключает.

</details>

**2. Защищает ли кодирование от `javascript:` в `href`?**

<details><summary>Ответ</summary>

Нет, нужна проверка схемы.

</details>

**3. Что такое open redirect?**

<details><summary>Ответ</summary>

Перенаправление на адрес из ввода, который может вести на чужой сайт.

</details>

**4. Что такое overposting?**

<details><summary>Ответ</summary>

Заполнение поддельным запросом полей, не предназначенных для ввода.

</details>

**5. Где проверять права?**

<details><summary>Ответ</summary>

Там, где меняются или читаются данные, на сервере.

</details>

**6. Почему `[JSInvokable]` опасен?**

<details><summary>Ответ</summary>

Вызвать его может любой скрипт страницы.

</details>

**7. Зачем CSP, если код пишется правильно?**

<details><summary>Ответ</summary>

Это вторая линия защиты на случай ошибки или стороннего скрипта.

</details>

**8. Что требует `ImportMap` при строгой CSP?**

<details><summary>Ответ</summary>

Nonce или хеш в `script-src`.

</details>

**9. Нужна ли проверка на сервере при WebAssembly?**

<details><summary>Ответ</summary>

Обязательно: клиентский код полностью под контролем пользователя.

</details>

**10. Чем опасно большое значение в форме или вызове JavaScript?**

<details><summary>Ответ</summary>

Исчерпанием памяти и процессора; задавайте пределы.

</details>

## Связанные материалы

- Дальше: 19 · Развёртывание — в [дорожной карте](../../overview.ru.md)
- [Аутентификация и авторизация](../12-authentication/expert.ru.md)

## Источники

- [Content Security Policy](https://learn.microsoft.com/aspnet/core/blazor/security/content-security-policy?view=aspnetcore-11.0)
- [Threat mitigation](https://learn.microsoft.com/aspnet/core/blazor/security/interactive-server-side-rendering?view=aspnetcore-11.0)
