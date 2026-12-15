---
title: "Атаки на OAuth и защита: базовая теория"
lang: ru
track: identity
kind: module
doc: basics
slug: 13-oauth-attacks-and-defences
part: 3
tags: [oauth-attacks, redirect-uri, code-interception, pkce-downgrade, login-csrf, mix-up, token-leakage, rfc-9700, rfc-9207, sender-constrained-tokens]
versions: "RFC 9700, RFC 9207, RFC 7636, Python 3.14"
status: draft
updated: 2026-12-15
---

# Атаки на OAuth и защита: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [OAuth 2.0](../06-oauth2/basics.ru.md), [OpenID Connect](../07-openid-connect/basics.ru.md) · **Время:** ~2 ч

Все прогоны ниже сделаны на одной модели (Python 3.14): сервер авторизации, у которого защиты включаются флагами, поэтому видно и успех атаки, и блокировку.

```python
class Server:
    """Authorization server with switchable defences, to compare vulnerable and fixed behaviour."""
    def __init__(self, *, exact_redirect, require_pkce):
        self.exact, self.pkce = exact_redirect, require_pkce
        self.registered = "https://app.example/cb"
        self.codes = {}

    def redirect_ok(self, uri):
        return uri == self.registered if self.exact else uri.startswith(self.registered)

    def authorize(self, uri, challenge, user="ada", state=""):
        if not self.redirect_ok(uri): raise PermissionError("redirect_uri not allowed")
        if self.pkce and not challenge: raise PermissionError("PKCE required")
        code = secrets.token_urlsafe(16)
        self.codes[code] = (challenge, user)
        return uri + ("&" if "?" in uri else "?") + urlencode({"code": code, "state": state})

    def token(self, code, verifier=None):
        challenge, user = self.codes.pop(code)
        if challenge and (verifier is None or s256(verifier) != challenge): raise PermissionError("PKCE mismatch")
        return f"token-for-{user}"
```

## 1. Подмена `redirect_uri`

Если сервер сверяет адрес по префиксу, атакующий находит адрес с тем же началом, на который будет отправлен код.

```text
prefix match, redirect to https://app.example/cb/../../evil ATTACK SUCCEEDS -> https://app.example/cb/../../evil?code=<issued>&state=
exact match, redirect to https://app.example/cb/../../evil blocked: redirect_uri not allowed
```

Защита: точное совпадение строки. Не используйте шаблоны и «разрешённые префиксы», в том числе в консоли провайдера.

## 2. Перехват кода

Код может утечь через журналы, расширение браузера или схему URL мобильного приложения. Без PKCE вор обменивает код на токен; с PKCE — нет.

```text
PKCE off, thief exchanges the code           ATTACK SUCCEEDS -> token-for-ada
PKCE required, thief exchanges the code      blocked: PKCE mismatch
```

## 3. Понижение PKCE

Если сервер принимает запрос и без `code_challenge`, атакующий просто убирает его из запроса, и защита снимается.

```text
server requires PKCE: False                  ATTACK SUCCEEDS -> https://app.example/cb?code=<issued>&state=
server requires PKCE: True                   blocked: PKCE required
```

Защита: сервер **требует** PKCE и отвергает обмен кода с верификатором, если в запросе не было `code_challenge`.

## 4. Login CSRF

Атакующий входит у провайдера под собой, получает код и заставляет браузер жертвы отправить его на `redirect_uri` приложения: жертва оказывается в чужой учётной записи. Защита — `state`: приложение создаёт случайное значение, хранит в сессии и сверяет при возврате.

```text
client without state check                   ATTACK SUCCEEDS -> victim logged in as attacker
client with state check                      blocked: state mismatch
```

## Что ещё

- **Mix-up** и параметр `iss` — [модуль о провайдерах](../08-identity-providers/advanced.ru.md).
- **Токены в адресе**: не использовать implicit; код обменивают на сервере.
- **Утечка токена**: короткий срок, ограничение `aud`, привязка к сертификату ([сервисная аутентификация](../10-service-authentication/basics.ru.md)).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).
- [OAuth 2.0](../06-oauth2/basics.ru.md).

## Источники

- [RFC 9700: Best Current Practice for OAuth 2.0 Security](https://www.rfc-editor.org/rfc/rfc9700)
- [RFC 9207: OAuth 2.0 Authorization Server Issuer Identification](https://www.rfc-editor.org/rfc/rfc9207)
- [RFC 7636: Proof Key for Code Exchange](https://www.rfc-editor.org/rfc/rfc7636)
- [RFC 6819: OAuth 2.0 Threat Model and Security Considerations](https://www.rfc-editor.org/rfc/rfc6819)
- [OWASP: OAuth 2.0 Protocol Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/OAuth2_Cheat_Sheet.html)
