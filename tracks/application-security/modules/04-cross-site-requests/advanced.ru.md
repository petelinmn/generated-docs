---
title: "Межсайтовые запросы: продвинутая теория"
lang: ru
track: application-security
kind: module
doc: advanced
slug: 04-cross-site-requests
part: 1
tags: [security, application-security, csrf, cors, same-origin-policy, cookies, clickjacking]
versions: ".NET 11, Python 3.14, Edge 159"
status: draft
updated: 2026-12-14
---

# Межсайтовые запросы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Fetch Metadata

Современные браузеры сообщают в заголовке `Sec-Fetch-Site`, откуда пришёл запрос: `same-origin`, `same-site`, `cross-site` или `none` (пользователь сам ввёл адрес). Страница не может подделать этот заголовок. Сервер отклоняет межсайтовые запросы, меняющие состояние. Если заголовка нет, нужен запасной вариант — сравнение `Origin`.

## Что делает ASP.NET Core 11

В .NET 11 приложения на `WebApplication.CreateBuilder` получают автоматическую защиту от CSRF на основе этих заголовков. Проверка на приложении без какой-либо настройки (`/form` принимает поля формы, `/json` — тело JSON):

```text
form same-origin: 200
form cross-site: 400
form same-site: 400
form foreign Origin: 400
form no browser headers: 200
json cross-site: 200
```

Три вывода:

- `same-site` тоже отклоняется: соседний поддомен не считается своим.
- Запрос без `Sec-Fetch-Site` и `Origin` пропускается: это не браузер.
- Отказ действует там, где читается форма (MVC, привязка формы в minimal API, Blazor SSR). Конечная точка с JSON-телом сама не отклоняется.

Отключить для конечной точки можно через `DisableAntiforgery()`. Токены антифрод-системы `AddAntiforgery` и `UseAntiforgery` остаются доступны и нужны старым приложениям и дополнительному слою.

## Токены

| Схема | Как работает | Условие |
|---|---|---|
| synchronizer token | токен хранится в сессии сервера | есть состояние на сервере |
| signed double-submit cookie | токен в cookie и в запросе, подписан HMAC и привязан к сессии | без состояния |
| naive double-submit | сравнивают cookie и поле без подписи | не использовать: обходится, если атакующий может писать cookies |

```python
import hashlib, hmac, secrets

key = secrets.token_bytes(32)

def issue(session_id):
    nonce = secrets.token_hex(16)
    mac = hmac.new(key, f"{session_id}!{nonce}".encode(), hashlib.sha256).hexdigest()
    return f"{mac}.{nonce}"

def check(session_id, token):
    mac, _, nonce = token.partition(".")
    expected = hmac.new(key, f"{session_id}!{nonce}".encode(), hashlib.sha256).hexdigest()
    return hmac.compare_digest(mac.encode(), expected.encode())

t = issue("alice")
print(check("alice", t))
print(check("mallory", t))
print(check("alice", "0" * 64 + ".abc"))
```

```text
True
False
False
```

## CORS

CORS (cross-origin resource sharing) — это разрешение чужому origin читать ответ. Сервер отвечает заголовком `Access-Control-Allow-Origin`, а браузер решает, отдать ли ответ скрипту.

```csharp
builder.Services.AddCors(o => o.AddPolicy("front", p => p
    .WithOrigins("https://app.example").AllowCredentials().WithMethods("GET", "PUT").WithHeaders("Content-Type")));
```

Ответы на `GET /me` с разными `Origin`:

```text
https://app.example: 200, allow=https://app.example, body=secret
https://evil.example: 200, allow=-, body=secret
http://app.example: 200, allow=-, body=secret
```

Сервер выполнил все три запроса и отдал тело. Заголовка нет — значит браузер не покажет ответ скрипту, но действие на сервере уже произошло. CORS не защищает от CSRF и не заменяет авторизацию.

## Preflight

Перед «непростым» запросом браузер шлёт `OPTIONS`. Без preflight проходят только `GET`, `HEAD` и `POST` с разрешёнными заголовками и `Content-Type` `application/x-www-form-urlencoded`, `multipart/form-data` или `text/plain`. Именно поэтому в опыте выше запрос с `text/plain` дошёл до сервера, а вместо запроса с `application/json` пришёл только `OPTIONS`.

```text
preflight: 204
Access-Control-Allow-Credentials: true
Access-Control-Allow-Headers: Content-Type
Access-Control-Allow-Methods: GET,PUT
Access-Control-Allow-Origin: https://app.example
```

## Clickjacking

Чужая страница показывает твою в прозрачном фрейме, и пользователь нажимает невидимую кнопку. Запрети встраивание:

```text
Content-Security-Policy: frame-ancestors 'none'
X-Frame-Options: DENY
```

`frame-ancestors` — современный способ, `X-Frame-Options` — для старых браузеров. `SameSite` тоже помогает: во фрейме на чужом сайте cookie не прикладывается.

## Лучшие практики

- Cookie сессии: `__Host-`, `Secure`, `HttpOnly`, явный `SameSite`.
- В CORS — точный список origin; не отражай присланный `Origin`.
- Для критичных действий спрашивай пароль или второй фактор.
- Защищай и форму входа: атакующий может войти жертвой в свою учётную запись (login CSRF).

## Частые ошибки

- ❌ `SetIsOriginAllowed(_ => true)` вместе с `AllowCredentials()` → ✅ `WithOrigins(...)`.
- ❌ `origin.EndsWith("bank.example")` → ✅ точное сравнение.
- ❌ Разрешать origin `null` → ✅ его получают, например, песочницы и локальные файлы.

## Связанные материалы

- [Безопасность Blazor](../../../blazor/modules/18-security/overview.ru.md)
- [Безопасность Angular](../../../angular/modules/18-security/overview.ru.md)

## Источники

- [ASP.NET Core: anti-request forgery](https://learn.microsoft.com/en-us/aspnet/core/security/anti-request-forgery?view=aspnetcore-11.0)
- [ASP.NET Core: CORS](https://learn.microsoft.com/en-us/aspnet/core/security/cors?view=aspnetcore-11.0)
- [MDN: CORS](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/CORS)
