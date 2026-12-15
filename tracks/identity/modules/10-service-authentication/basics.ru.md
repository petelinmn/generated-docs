---
title: "Аутентификация API и сервисов: базовая теория"
lang: ru
track: identity
kind: module
doc: basics
slug: 10-service-authentication
part: 2
tags: [api-keys, mtls, service-accounts, token-exchange, workload-identity, client-credentials, certificate-bound-tokens, x5t-s256]
versions: "RFC 8693, RFC 8705, RFC 6749, Kubernetes projected service account tokens, Python 3.14"
status: draft
updated: 2026-12-15
---

# Аутентификация API и сервисов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [OAuth 2.0](../06-oauth2/basics.ru.md), [токены и JWT](../04-tokens-and-jwt/basics.ru.md) · **Время:** ~1,5 ч

## Ключи API

Ключ API — случайная строка, которую сервис предъявляет при вызове. Правила: достаточная длина и случайность; на сервере хранится **только хэш**; ключ показывают один раз при создании; сравнение — за постоянное время; у ключа есть владелец и срок.

Проверено запуском (Python 3.14):

```python
class ApiKeys:
    def __init__(self): self.db = {}
    def create(self, owner):
        key = "sk_" + secrets.token_urlsafe(32)
        self.db[hashlib.sha256(key.encode()).hexdigest()] = owner      # high-entropy key: a fast hash is enough
        return key
    def check(self, key):
        h = hashlib.sha256(key.encode()).hexdigest()
        for stored, owner in self.db.items():
            if hmac.compare_digest(stored, h): return owner
        return None
```

```text
key prefix: sk_ | len: 46 | check: billing-svc | wrong: None
stored value is a hash, not the key: True
```

Для случайных ключей высокой энтропии достаточно быстрого SHA-256: перебор нереален; медленные хэши ([хранение паролей](../../../cryptography/modules/04-password-storage/overview.ru.md)) нужны низкоэнтропийным паролям.

## Client credentials

Сервис получает токен у сервера авторизации по своему идентификатору и секрету ([OAuth 2.0](../06-oauth2/basics.ru.md)). Токен ограничен сроком, получателем (`aud`) и областью (`scope`) — это лучше статичного ключа.

## mTLS и токены, привязанные к сертификату

При взаимном TLS клиент тоже предъявляет сертификат и доказывает владение его закрытым ключом. Токен привязывают к сертификату: в нём утверждение `cnf` с членом `x5t#S256` — SHA-256-отпечаток сертификата (RFC 8705). Сервер ресурсов сверяет отпечаток предъявленного сертификата с тем, что в токене.

```python
thumb = b64(hashlib.sha256(der).digest())
def accept(claims, presented_der):
    return claims["cnf"]["x5t#S256"] == b64(hashlib.sha256(presented_der).digest())
```

Проверено (сертификат создан во временном ключе, `cryptography`):

```text
cnf: bd2jcqD09O... len 43
same cert accepted: True | stolen token with another cert: False
```

Украденный токен без закрытого ключа сертификата бесполезен.

## Обмен токенов (RFC 8693)

Сервис, получив токен пользователя, меняет его на токен для следующего сервиса: запрос к токен-эндпойнту с `grant_type=urn:ietf:params:oauth:grant-type:token-exchange`, `subject_token` (исходный токен), `subject_token_type`, опционально `audience`, `requested_token_type`, `actor_token`. Проверено: построенное тело запроса:

```text
grant_type=urn%3Aietf%3Aparams%3Aoauth%3Agrant-type%3Atoken-exchange&subject_token=%3Cuser-access-token%3E&subject_token_type=urn%3Aietf%3Aparams%3Aoauth%3Atoken-type%3Aaccess_token&audience=https%3A%2F%2Forders.example
```

Новый токен предназначен только следующему получателю и обычно уже по правам.

## Идентичность рабочей нагрузки

Платформа выдаёт сервису короткоживущий токен вместо секрета, который нужно хранить. В Kubernetes токен сервисной учётной записи подключается проецируемым томом:

```yaml
volumes:
  - name: api-token
    projected:
      sources:
        - serviceAccountToken:
            audience: api
            expirationSeconds: 3600
            path: token
```

`audience` — для кого токен (по умолчанию идентификатор API-сервера), `expirationSeconds` — срок (по умолчанию час, минимум 600 секунд). Получатель обязан проверить свой идентификатор в `aud`.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).
- [OAuth 2.0](../06-oauth2/basics.ru.md).

## Источники

- [RFC 8693: OAuth 2.0 Token Exchange](https://www.rfc-editor.org/rfc/rfc8693)
- [RFC 8705: OAuth 2.0 Mutual-TLS Client Authentication and Certificate-Bound Access Tokens](https://www.rfc-editor.org/rfc/rfc8705)
- [Kubernetes: Projected Volumes, serviceAccountToken](https://kubernetes.io/docs/concepts/storage/projected-volumes/#serviceaccounttoken)
- [OWASP: REST Security Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/REST_Security_Cheat_Sheet.html)
- [RFC 6749, раздел 4.4 / section 4.4: Client Credentials Grant](https://www.rfc-editor.org/rfc/rfc6749#section-4.4)
