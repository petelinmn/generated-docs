---
title: "Токены и JWT: базовая теория"
lang: ru
track: identity
kind: module
doc: basics
slug: 04-tokens-and-jwt
part: 1
tags: [jwt, jws, access-token, refresh-token, token-validation, alg-none, jwks, revocation, clock-skew]
versions: ".NET 11, Microsoft.IdentityModel.JsonWebTokens 8.x, Python 3.14, RFC 7519, RFC 7515, RFC 8725, RFC 9068"
status: draft
updated: 2026-12-15
---

# Токены и JWT: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [сессии и cookie](../03-sessions-and-cookies/basics.ru.md), [хэши и MAC](../../../cryptography/modules/02-hashes-and-mac/basics.ru.md) · **Время:** ~1,5 ч

## Из чего состоит JWT

JWT (RFC 7519) — строка из трёх частей через точку:

```text
BASE64URL(заголовок) . BASE64URL(нагрузка) . BASE64URL(подпись)
```

- **Заголовок** — метаданные: алгоритм (`alg`), тип (`typ`), идентификатор ключа (`kid`).
- **Нагрузка** — утверждения (claims): кто (`sub`), кто выдал (`iss`), для кого (`aud`), до какого времени (`exp`), плюс свои.
- **Подпись** — результат подписи над `заголовок.нагрузка`.

Это форма JWS (RFC 7515, подпись) в компактной записи. Важно: Base64url — это **кодирование, а не шифрование**. Нагрузку прочитает любой.

| Утверждение | Смысл (RFC 7519) |
|---|---|
| `iss` | кто выдал токен |
| `sub` | о ком токен |
| `aud` | для кого токен предназначен |
| `exp` | момент, после которого токен недействителен |
| `nbf` | момент, до которого токен недействителен |
| `iat` | момент выдачи |
| `jti` | уникальный идентификатор токена |

## Выдача и проверка

Проверено запуском (Python 3.14, только стандартная библиотека; HS256 — HMAC-SHA256):

```python
def verify(token, key, *, iss, aud, now, leeway=0):
    h, p, s = token.split(".")
    header = json.loads(unb64(h))
    if header.get("alg") != "HS256":                      # allow-list, never trust the header's choice
        raise Invalid(f"alg {header.get('alg')!r} not allowed")
    expected = hmac.new(key, f"{h}.{p}".encode(), hashlib.sha256).digest()
    if not hmac.compare_digest(expected, unb64(s)):       # constant-time comparison
        raise Invalid("bad signature")
    c = json.loads(unb64(p))
    if c.get("iss") != iss: raise Invalid("bad iss")
    if aud not in ([c["aud"]] if isinstance(c.get("aud"), str) else c.get("aud", [])): raise Invalid("bad aud")
    if "exp" not in c or now > c["exp"] + leeway: raise Invalid("expired")
    if "nbf" in c and now < c["nbf"] - leeway: raise Invalid("not yet valid")
    return c
```

Результат (`now=1500`, токен выдан с `exp=1900`):

```text
2 dots; 180 chars
{'alg': 'HS256', 'typ': 'JWT'} ada
ok: ada
expired      rejected: expired
expired+leeway ACCEPTED
wrong aud    rejected: bad aud
wrong iss    rejected: bad iss
tampered     rejected: bad signature
alg=none     rejected: alg 'none' not allowed
payload visible without key: {'iss': 'https://id.example', 'sub': 'ada', 'aud': 'api', 'iat': 1000, 'exp': 1900}
wrong key    rejected: bad signature
```

Что здесь важно:

- `alg` проверяется по **белому списку**, а не берётся из заголовка вслепую;
- подписи сравниваются за постоянное время (`hmac.compare_digest`);
- проверяются `iss`, `aud` и срок; `exp` обязателен;
- допуск по времени (`leeway`) компенсирует расхождение часов, но делает токен «живее» срока: `expired+leeway  ACCEPTED`.

Подмена нагрузки без ключа ломает подпись (`tampered`), но сама нагрузка видна без ключа: подпись не скрывает данные.

## Access- и refresh-токены

- **Access-токен** предъявляют API; живёт минуты (например, 5–15). Его компрометация ограничена сроком.
- **Refresh-токен** нужен, чтобы получить новый access-токен без повторного входа; хранится и проверяется на сервере, живёт дольше и **ротируется**: каждое обновление выдаёт новый refresh-токен, а старый становится недействительным.

Про выдачу этих токенов по протоколу — в модуле OAuth 2.0.

## Проверка в .NET

Проверено запуском (.NET 11, `Microsoft.IdentityModel.JsonWebTokens` 8.x):

```csharp
var handler = new JsonWebTokenHandler();

// "at" fixes the validation time so the output is reproducible
TokenValidationParameters Rules(DateTime at, TimeSpan skew) => new()
{
    ValidIssuer = "https://id.example",
    ValidAudience = "api",
    IssuerSigningKey = key,
    ValidAlgorithms = [SecurityAlgorithms.HmacSha256],      // allow-list of algorithms
    LifetimeValidator = (nbf, exp, _, _) => at <= exp!.Value + skew && at >= nbf!.Value - skew,
};

var r = await handler.ValidateTokenAsync(token, Rules(issued.AddMinutes(16), TimeSpan.Zero));
```

```text
fresh        : valid, sub=ada
expired      : SecurityTokenInvalidLifetimeException
expired, skew: valid, sub=ada
wrong aud    : SecurityTokenInvalidAudienceException
swapped body : SecurityTokenSignatureKeyNotFoundException
default ClockSkew: 00:05:00
```

Подвох: значение `ClockSkew` по умолчанию — 5 минут, то есть просроченный токен принимается ещё 5 минут. Задайте его явно.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).
- [Криптография · цифровые подписи](../../../cryptography/modules/06-digital-signatures/basics.ru.md).

## Источники

- [RFC 7519: JSON Web Token (JWT)](https://www.rfc-editor.org/rfc/rfc7519)
- [RFC 7515: JSON Web Signature (JWS)](https://www.rfc-editor.org/rfc/rfc7515)
- [RFC 8725: JSON Web Token Best Current Practices](https://www.rfc-editor.org/rfc/rfc8725)
