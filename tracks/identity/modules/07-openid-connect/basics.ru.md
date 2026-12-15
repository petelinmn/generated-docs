---
title: "OpenID Connect: базовая теория"
lang: ru
track: identity
kind: module
doc: basics
slug: 07-openid-connect
part: 2
tags: [openid-connect, oidc, id-token, nonce, userinfo, discovery, claims, at-hash, sso]
versions: "OpenID Connect Core 1.0, .NET 11, Microsoft.IdentityModel.JsonWebTokens 8.x, Python 3.14"
status: draft
updated: 2026-12-15
---

# OpenID Connect: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [OAuth 2.0](../06-oauth2/basics.ru.md), [токены и JWT](../04-tokens-and-jwt/basics.ru.md) · **Время:** ~1,5 ч

## Чем OIDC отличается от OAuth

OAuth выдаёт токен для доступа к API и ничего не говорит о пользователе. OIDC добавляет **ID-токен** — подписанное утверждение «такой-то пользователь вошёл таким-то способом в такое-то время для этого приложения». Поток тот же — код авторизации с PKCE; отличие: в запрос добавляют область `openid`, а токен-эндпойнт, кроме `access_token`, возвращает `id_token`.

## Что в ID-токене

| Утверждение | Смысл |
|---|---|
| `iss` | издатель (провайдер) |
| `sub` | стабильный идентификатор пользователя у этого издателя |
| `aud` | для кого токен: `client_id` приложения |
| `exp`, `iat` | срок и время выдачи |
| `nonce` | значение из запроса входа |
| `auth_time` | когда пользователь аутентифицировался |
| `acr`, `amr` | уровень и способы аутентификации |
| `azp` | сторона, которой выдан токен (если несколько получателей) |
| `at_hash` | хэш access-токена, выданного вместе с ним |

Профиль приложение получает запросом областей: `profile`, `email`, `address`, `phone` — группы стандартных утверждений. Эти данные возвращаются в ID-токене или на `userinfo`-эндпойнте (обращение с access-токеном).

## Документ обнаружения

Провайдер публикует настройки по адресу `<issuer>/.well-known/openid-configuration`: адреса `authorization_endpoint`, `token_endpoint`, `userinfo_endpoint`, `jwks_uri` (ключи для проверки подписи), поддерживаемые алгоритмы и потоки. Клиенту достаточно знать `issuer`; значение `issuer` в документе должно совпадать с тем, по которому документ запрошен, и с `iss` токенов.

## Проверка ID-токена

Проверено запуском (Python 3.14; для краткости подпись HS256, у реальных провайдеров обычно `RS256` и ключи из `jwks_uri`). Вычисление `at_hash` — левая половина SHA-256 access-токена в Base64url — на примере из спецификации:

```python
def half_hash(value: str) -> str:
    """at_hash / c_hash: left half of SHA-256, Base64url (alg RS256/HS256)."""
    d = hashlib.sha256(value.encode("ascii")).digest()
    return b64(d[: len(d) // 2])

# OpenID Connect Core 1.0 example access token
print("at_hash:", half_hash("jHkWEdUXMU1BwAsC4vtUsZwnNvTIxEl0z9K3vx5KF0Y"))
```

Проверка токена:

```python
def validate_id_token(token, *, nonce, now, access_token=None, max_age=None):
    h, p, s = token.split(".")
    if json.loads(unb64(h))["alg"] != "HS256": raise IdTokenError("alg")
    if not hmac.compare_digest(hmac.new(KEY, f"{h}.{p}".encode(), hashlib.sha256).digest(), unb64(s)):
        raise IdTokenError("signature")
    c = json.loads(unb64(p))
    if c.get("iss") != ISS: raise IdTokenError("iss")
    aud = [c["aud"]] if isinstance(c.get("aud"), str) else c.get("aud", [])
    if CLIENT not in aud: raise IdTokenError("aud")                    # the client's own ID must be in aud
    if len(aud) > 1 and c.get("azp") != CLIENT: raise IdTokenError("azp")
    if now >= c["exp"]: raise IdTokenError("expired")
    if c.get("nonce") != nonce: raise IdTokenError("nonce")            # binds the token to this login attempt
    if access_token and c.get("at_hash") != half_hash(access_token): raise IdTokenError("at_hash")
    if max_age is not None and now - c["auth_time"] > max_age: raise IdTokenError("auth_time too old")
    return c
```

Результат:

```text
at_hash: 77QmUPtjPfzWtF2AnpK9RQ
valid          OK sub=u-42
replayed nonce rejected: nonce
expired        rejected: expired
wrong aud      rejected: aud
other issuer   rejected: iss
swapped AT     rejected: at_hash
max_age        rejected: auth_time too old
multi aud no azp rejected: azp
discovery URL: https://id.example/.well-known/openid-configuration | issuer matches: True
```

- `nonce` не совпал — токен от другой попытки входа (перехват и повтор);
- `aud` без нашего `client_id` — токен выдан другому приложению;
- `at_hash` не совпал — access-токен подменён;
- `auth_time` слишком старый — требуется повторный вход, если приложению нужна свежая аутентификация.

## Проверка в .NET

Проверено (.NET 11):

```csharp
// Reading claims does NOT validate the token
var jwt = new JsonWebToken(idToken);
Console.WriteLine($"read: sub={jwt.GetPayloadValue<string>("sub")} nonce={jwt.GetPayloadValue<string>("nonce")}");

var result = await handler.ValidateTokenAsync(idToken, new TokenValidationParameters
{
    ValidIssuer = "https://id.example", ValidAudience = "web-app", IssuerSigningKey = key,
    ValidAlgorithms = [SecurityAlgorithms.HmacSha256], ClockSkew = TimeSpan.FromSeconds(30),
});
Console.WriteLine($"valid={result.IsValid}, nonce matches: {(string)result.Claims["nonce"] == "n-1"}");
```

```text
read: sub=u-42 nonce=n-1
valid=True, nonce matches: True
```

Подвох: библиотека проверяет подпись, издателя, получателя и срок, но **`nonce` проверяет приложение**; чтение утверждений (`JsonWebToken`) ничего не валидирует.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).
- [OAuth 2.0](../06-oauth2/basics.ru.md).

## Источники

- [OpenID Connect Core 1.0](https://openid.net/specs/openid-connect-core-1_0.html)
- [OpenID Connect Discovery 1.0](https://openid.net/specs/openid-connect-discovery-1_0.html)
