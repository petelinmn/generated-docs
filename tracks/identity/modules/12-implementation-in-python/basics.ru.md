---
title: "Реализация на Python: базовая теория"
lang: ru
track: identity
kind: module
doc: basics
slug: 12-implementation-in-python
part: 3
tags: [python, pyjwt, authlib, fastapi, dependency-injection, token-validation, jwks, oidc-client]
versions: "Python 3.14, PyJWT 2.15, FastAPI 0.168, Authlib 1.9"
status: draft
updated: 2026-12-15
---

# Реализация на Python: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [токены и JWT](../04-tokens-and-jwt/basics.ru.md), [OAuth 2.0](../06-oauth2/basics.ru.md) · **Время:** ~1,5 ч

## Проверка токена в зависимости FastAPI

Проверено запуском (Python 3.14, PyJWT 2.15, FastAPI 0.168, `TestClient`):

```python
def current_claims(cred: HTTPAuthorizationCredentials | None = Depends(bearer)) -> dict:
    if cred is None:
        raise HTTPException(401, "missing token", headers={"WWW-Authenticate": "Bearer"})
    try:
        return jwt.decode(
            cred.credentials, KEY,
            algorithms=["HS256"],                      # allow-list, never taken from the token
            audience=AUD, issuer=ISS,
            leeway=30, options={"require": ["exp", "iss", "aud", "sub"]},
        )
    except jwt.PyJWTError as e:
        raise HTTPException(401, type(e).__name__, headers={"WWW-Authenticate": "Bearer"})

def require_scope(scope: str):
    def dep(claims: dict = Depends(current_claims)) -> dict:
        if scope not in claims.get("scope", "").split():
            raise HTTPException(403, "insufficient scope")
        return claims
    return dep

@app.get("/public")
def public(): return {"ok": True}

@app.get("/me")
def me(claims: dict = Depends(current_claims)): return {"sub": claims["sub"]}

@app.post("/orders")
def create(claims: dict = Depends(require_scope("orders:write"))): return {"created_by": claims["sub"]}
```

- `algorithms=["HS256"]` — белый список;
- `audience` и `issuer` включают проверки `aud` и `iss`;
- `leeway=30` — допуск 30 секунд;
- `options={"require": [...]}` — утверждения, без которых токен отвергается;
- ошибки библиотеки (`jwt.PyJWTError`) превращаются в 401.

Выпуск тестовых токенов:

```python
def token(sub="ada", scope="", aud=AUD, exp=900, alg="HS256", key=KEY, **extra):
    now = int(time.time())
    return jwt.encode({"iss": ISS, "sub": sub, "aud": aud, "iat": now, "exp": now + exp, "scope": scope, **extra}, key, algorithm=alg)
```

Результат запросов:

```text
public                     200 {'ok': True}
/me no token               401 missing token
/me valid                  200 {'sub': 'ada'}
/me wrong audience         401 InvalidAudienceError
/me expired                401 ExpiredSignatureError
/me within leeway          200 {'sub': 'ada'}
/me bad signature          401 InvalidSignatureError
/orders no scope           403 insufficient scope
/orders scope ok           200 {'created_by': 'ada'}
/me alg=none               401 InvalidAlgorithmError
```

Видно: подпись, получатель, срок и алгоритм проверяются; токен `alg=none` отвергается; допуск в 30 секунд принимает токен, просроченный на 10 секунд, а просроченный на 120 — нет.

## Ключи провайдера

При асимметричной подписи ключ берут из JWKS провайдера по `kid`:

```python
jwks = PyJWKClient("https://id.example/realms/learn/protocol/openid-connect/certs")   # keys are cached
signing_key = jwks.get_signing_key_from_jwt(token)                                      # chosen by the token's kid
claims = jwt.decode(token, signing_key.key, algorithms=["RS256"], audience=AUD, issuer=ISS)
```

> ⚠️ Проверить: фрагмент с `PyJWKClient` не запускался (нужен сервер ключей; в этой среде нет Docker). Остальной код выше проверен запуском. Регистрация клиента Authlib проверена только до создания объекта: сам вход через провайдера не выполнялся.

## Клиент OpenID Connect на Authlib

Для входа пользователей через провайдера используют Authlib: он читает метаданные провайдера, создаёт `state`, `nonce` и PKCE и разбирает ID-токен ([OpenID Connect](../07-openid-connect/basics.ru.md)).

```python
from authlib.oauth2.rfc7636 import create_s256_code_challenge
print(create_s256_code_challenge("dBjftJeZ4CVP-mB92K27uhbUJU1p1r_wW1gFWFOEjXk"))

from authlib.integrations.starlette_client import OAuth
oauth = OAuth()
oauth.register("kc", client_id="web", client_secret="...",       # the secret comes from configuration
               server_metadata_url="https://id.example/.well-known/openid-configuration",
               client_kwargs={"scope": "openid profile", "code_challenge_method": "S256"})
```

```text
E9Melhoa2OwvFrEMTJguCHaoeK1t8URWbuGJSstw-cM
StarletteOAuth2App
```

Функция PKCE совпала с контрольным вектором RFC 7636.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).
- [Токены и JWT](../04-tokens-and-jwt/basics.ru.md).

## Источники

- [PyJWT: Usage examples](https://pyjwt.readthedocs.io/en/stable/usage.html)
- [FastAPI: Security](https://fastapi.tiangolo.com/tutorial/security/)
- [Authlib: OAuth clients](https://docs.authlib.org/en/latest/client/index.html)
- [RFC 7636: PKCE](https://www.rfc-editor.org/rfc/rfc7636)
- [RFC 8725: JWT Best Current Practices](https://www.rfc-editor.org/rfc/rfc8725)
