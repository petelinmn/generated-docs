---
title: "OAuth 2.0: базовая теория"
lang: ru
track: identity
kind: module
doc: basics
slug: 06-oauth2
part: 2
tags: [oauth2, authorization-code, pkce, client-credentials, scopes, redirect-uri, state, refresh-token, rfc-9700]
versions: "RFC 6749, RFC 6750, RFC 7636, RFC 9700, .NET 11, Python 3.14"
status: draft
updated: 2026-12-15
---

# OAuth 2.0: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [токены и JWT](../04-tokens-and-jwt/basics.ru.md), [сессии и cookie](../03-sessions-and-cookies/basics.ru.md) · **Время:** ~2 ч

## Роли

| Роль | Кто |
|---|---|
| владелец ресурса | пользователь, чьи данные нужны |
| клиент | приложение, просящее доступ |
| сервер авторизации | выдаёт токены после согласия |
| сервер ресурсов | API, принимающий токен |

Токен предъявляют в заголовке `Authorization: Bearer <token>` (RFC 6750); кто его предъявил, тот и получает доступ, поэтому токен хранят и передают только по защищённому каналу.

## Код авторизации с PKCE

1. Клиент создаёт случайный `code_verifier` и вычисляет `code_challenge = BASE64URL(SHA256(verifier))`.
2. Браузер отправляется на сервер авторизации с `client_id`, `redirect_uri`, `scope`, `state`, `code_challenge`, `code_challenge_method=S256`.
3. Пользователь входит и соглашается; сервер возвращает браузер на `redirect_uri` с `code` и `state`.
4. Клиент проверяет `state`, отправляет на токен-эндпойнт `code` и `code_verifier`.
5. Сервер сверяет `SHA256(verifier)` с сохранённым `challenge` и выдаёт токен.

Проверено запуском (Python 3.14): вычисление challenge — на контрольном примере RFC 7636 (приложение B):

```python
def b64(b): return base64.urlsafe_b64encode(b).rstrip(b"=").decode()
def s256(verifier): return b64(hashlib.sha256(verifier.encode("ascii")).digest())
```

```text
S256 challenge: E9Melhoa2OwvFrEMTJguCHaoeK1t8URWbuGJSstw-cM
```

Результат совпал с вектором из RFC. Тот же расчёт на C# (.NET 11):

```csharp
static string Challenge(string verifier) =>
    Base64Url.EncodeToString(SHA256.HashData(Encoding.ASCII.GetBytes(verifier)));
```

```text
E9Melhoa2OwvFrEMTJguCHaoeK1t8URWbuGJSstw-cM
verifier: 43 chars
```

`code_verifier` — 43–128 символов из безопасного алфавита (RFC 7636); 32 случайных байта дают 43 символа.

## Модель сервера авторизации

Минимальный сервер в памяти: выдаёт одноразовый код и проверяет PKCE.

```python
class AuthServer:
    """Authorization code flow with PKCE, in memory."""
    def __init__(self):
        self.clients = {"web": {"redirect_uris": {"https://app.example/cb"}, "secret": None}}
        self.codes = {}

    def authorize(self, client_id, redirect_uri, state, challenge, method, user, scope):
        c = self.clients.get(client_id)
        if c is None or redirect_uri not in c["redirect_uris"]:        # exact match, never a prefix or pattern
            raise PermissionError("invalid redirect_uri")              # do NOT redirect to an unregistered URI
        if method != "S256": raise PermissionError("S256 required")
        code = secrets.token_urlsafe(24)
        self.codes[code] = dict(client_id=client_id, redirect_uri=redirect_uri, challenge=challenge,
                                user=user, scope=scope, exp=time.time() + 60)
        return redirect_uri + "?" + urlencode({"code": code, "state": state})

    def token(self, grant_type, code, client_id, redirect_uri, code_verifier):
        rec = self.codes.pop(code, None)                              # single use: removed on first try
        if rec is None or rec["exp"] < time.time(): raise PermissionError("invalid_grant")
        if rec["client_id"] != client_id or rec["redirect_uri"] != redirect_uri: raise PermissionError("invalid_grant")
        if s256(code_verifier) != rec["challenge"]: raise PermissionError("invalid_grant: PKCE mismatch")
        return {"access_token": secrets.token_urlsafe(16), "token_type": "Bearer", "expires_in": 900, "scope": rec["scope"]}
```

Запуск:

```text
S256 challenge: E9Melhoa2OwvFrEMTJguCHaoeK1t8URWbuGJSstw-cM
state echoed: True | verifier length: 43
token: Bearer 900 read
thief without verifier: invalid_grant: PKCE mismatch
second use: invalid_grant
redirect https://app.example/cb/evil -> invalid redirect_uri
redirect https://app.example.evil.com/cb -> invalid redirect_uri
redirect https://app.example/cb?x=1 -> invalid redirect_uri
```

Что показывает прогон: `state` возвращается без изменений (клиент сверяет его); код без верного `code_verifier` бесполезен; код одноразовый; `redirect_uri` сверяется по точному совпадению (путь, домен-двойник и лишний параметр — отказ).

## Client credentials

Приложение получает токен от своего имени: `POST /token` с `grant_type=client_credentials`, идентификатором и секретом клиента (или другим способом аутентификации клиента). Нет пользователя, нет refresh-токена. Используется между сервисами.

## Область (scope)

`scope` — список прав, которые запрашивает клиент и которые выдаёт сервер (например, `read`, `orders:write`). Сервер ресурсов проверяет, что в токене есть нужная область, и что токен выдан для него (`aud`).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).
- [Токены и JWT](../04-tokens-and-jwt/basics.ru.md).

## Источники

- [RFC 6749: The OAuth 2.0 Authorization Framework](https://www.rfc-editor.org/rfc/rfc6749)
- [RFC 7636: Proof Key for Code Exchange (PKCE)](https://www.rfc-editor.org/rfc/rfc7636)
- [RFC 6750: Bearer Token Usage](https://www.rfc-editor.org/rfc/rfc6750)
- [RFC 9700: Best Current Practice for OAuth 2.0 Security](https://www.rfc-editor.org/rfc/rfc9700)
