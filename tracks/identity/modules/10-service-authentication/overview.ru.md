---
title: "Аутентификация API и сервисов"
lang: ru
track: identity
kind: module
doc: overview
slug: 10-service-authentication
part: 2
levels: [1, 2, 3, 4]
tags: [api-keys, mtls, service-accounts, token-exchange, workload-identity, client-credentials, certificate-bound-tokens, x5t-s256]
versions: "RFC 8693, RFC 8705, RFC 6749, Kubernetes projected service account tokens, Python 3.14"
status: draft
updated: 2026-12-15
---

# Аутентификация API и сервисов

🌐 **Русский** · [English](overview.en.md)

## Коротко

Когда один сервис вызывает другой, пользователя может не быть, и нужно доказать, какой именно сервис обращается и что ему разрешено. Способы: ключи API, client credentials по OAuth 2.0, взаимный TLS (mTLS) и токены, привязанные к сертификату, обмен токенов (RFC 8693) для передачи контекста по цепочке, идентичность рабочей нагрузки (короткоживущие токены от платформы вместо долгоживущих секретов). Общие правила: у каждого сервиса своя идентичность, минимальные права и срок, секреты не в коде.

## Ключевые идеи

- Сервис — тоже субъект: своя идентичность, минимальные права, срок.
- Ключ API — статичный секрет: храните хэш, показывайте один раз, ротируйте.
- mTLS доказывает владение закрытым ключом сертификата; токен можно привязать к сертификату (`cnf`, `x5t#S256`).
- Client credentials выдаёт токен самому приложению ([OAuth 2.0](../06-oauth2/overview.ru.md)).
- Обмен токенов (RFC 8693) меняет токен на токен для другого получателя, сужая права.
- Идентичность рабочей нагрузки заменяет долгоживущие секреты короткоживущими токенами платформы.
- Секреты не хранят в репозитории и образах.

## Минимальный пример

```python
import hashlib, secrets
key = "sk_" + secrets.token_urlsafe(32)
stored = hashlib.sha256(key.encode()).hexdigest()
print(key[:3], len(key), key != stored)
```

```text
sk_ 46 True
```

## Когда применять, а когда нет

- ✅ Сервис вызывает сервис без пользователя: client credentials или идентичность нагрузки.
- ✅ Нужна защита от кражи токена: mTLS и привязка.
- ✅ Цепочка сервисов, сохраняющая контекст пользователя: обмен токенов.
- ❌ Один общий ключ для всех сервисов.
- ❌ Долгоживущие секреты в образах и репозиториях.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | ключи API, client credentials, mTLS |
| [2. Продвинутая](advanced.ru.md) | привязанные токены, обмен токенов, идентичность нагрузки |
| [3. Экспертная](expert.ru.md) | ошибки, чек-лист, вопросы с собеседований |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- - Предыдущий модуль: [SSO и федерация](../09-sso-and-federation/overview.ru.md)
- - Протокол: [OAuth 2.0](../06-oauth2/overview.ru.md)
- - Токены: [Токены и JWT](../04-tokens-and-jwt/overview.ru.md)
- - Сертификаты и TLS: [Криптография · PKI](../../../cryptography/modules/08-pki-and-certificates/overview.ru.md)
- - Безопасность API: [Безопасность приложений · API](../../../application-security/modules/11-api-security/overview.ru.md)
- - Секреты: [Безопасность приложений · секреты](../../../application-security/modules/09-secrets-and-configuration/overview.ru.md)
- - [Словарь трека](../../glossary.ru.md)
- [Безопасность инфраструктуры: операции PKI и секреты](../../../infrastructure-security/modules/13-pki-operations/overview.ru.md)
