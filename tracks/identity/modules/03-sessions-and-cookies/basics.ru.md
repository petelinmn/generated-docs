---
title: "Сессии и cookie: базовая теория"
lang: ru
track: identity
kind: module
doc: basics
slug: 03-sessions-and-cookies
part: 1
tags: [sessions, cookies, session-fixation, samesite, httponly, secure-cookie, logout, timeouts]
versions: ".NET 11, Python 3.14, RFC 6265bis (draft), OWASP Session Management Cheat Sheet"
status: draft
updated: 2026-12-15
---

# Сессии и cookie: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [аутентификация и авторизация](../01-authn-vs-authz/basics.ru.md), HTTP-заголовки · **Время:** ~1,5 ч

## Как работает серверная сессия

1. Пользователь входит (пароль, MFA).
2. Сервер создаёт запись в хранилище: идентификатор, пользователь, время создания и последней активности.
3. Идентификатор передаётся клиенту в заголовке `Set-Cookie`.
4. Браузер добавляет cookie к каждому запросу; сервер находит запись и узнаёт пользователя.

Проверено запуском (Python 3.14):

```python
class SessionStore:
    def create(self, user=None):
        sid = secrets.token_urlsafe(32)                       # 256 random bits from the OS CSPRNG
        self.data[sid] = {"user": user, "created": self.now, "seen": self.now}
        return sid

    def get(self, sid):
        s = self.data.get(sid)
        if s is None:
            return None                                       # never accept an ID we did not issue
        if self.now - s["seen"] > self.idle or self.now - s["created"] > self.absolute:
            del self.data[sid]
            return None
        s["seen"] = self.now
        return s
```

Идентификатор — 32 случайных байта (`token_urlsafe(32)`): 43 символа, 256 бит. По рекомендации OWASP идентификатор должен иметь не менее 64 бит энтропии, а при самостоятельной генерации — брать криптографически стойкий генератор размером не менее 128 бит. Идентификатор должен быть непрозрачным: никаких имён пользователей и временных меток внутри.

## Атрибуты cookie

Проверено: Python (`http.cookies`) выдаёт для сессионной cookie

```text
Set-Cookie: __Host-sid=...; HttpOnly; Max-Age=28800; Path=/; SameSite=Lax; Secure
```

| Атрибут | Что делает |
|---|---|
| `Secure` | cookie отправляется только по защищённому каналу |
| `HttpOnly` | cookie недоступна скрипту (`document.cookie`): кража через XSS затруднена |
| `SameSite` | `Strict`, `Lax` или `None`: когда cookie уходит в межсайтовых запросах |
| `Max-Age`, `Expires` | срок жизни; при наличии обоих приоритет у `Max-Age` |
| `Domain` | если не указан, cookie возвращается только исходному узлу (без поддоменов) |
| `Path` | область пути; на безопасность полагаться нельзя |

`Secure` и `HttpOnly` независимы друг от друга. `__Host-` в имени — префикс: браузер примет такую cookie, только если она установлена с `Secure`, `Path=/` и без `Domain`.

## Cookie в ASP.NET Core

Проверено запуском (ASP.NET Core 11, `TestServer`):

```csharp
c.Response.Cookies.Append("__Host-sid", "abc123", new CookieOptions
{
    HttpOnly = true, Secure = true, SameSite = SameSiteMode.Lax, Path = "/", MaxAge = TimeSpan.FromHours(8),
});
```

```text
/login:   __Host-sid=abc123; max-age=28800; path=/; secure; samesite=lax; httponly
/logout:  __Host-sid=; expires=Thu, 01 Jan 1970 00:00:00 GMT; path=/; secure
/default: theme=dark; path=/
```

Последняя строка — подвох: `CookieOptions` по умолчанию не добавляет ни `Secure`, ни `HttpOnly`, ни `SameSite`. Атрибуты задают явно. Выход (`Cookies.Delete`) ставит cookie в прошлое; `Path` и `Secure` должны совпадать с исходными.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).
- [Безопасность приложений · межсайтовые запросы](../../../application-security/modules/04-cross-site-requests/basics.ru.md).

## Источники

- [OWASP: Session Management Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Session_Management_Cheat_Sheet.html)
- [Cookies: HTTP State Management Mechanism (проект RFC 6265bis)](https://httpwg.org/http-extensions/draft-ietf-httpbis-rfc6265bis.html)
- [ASP.NET Core: CookieOptions](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.http.cookieoptions)
