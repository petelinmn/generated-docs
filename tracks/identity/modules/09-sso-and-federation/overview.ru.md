---
title: "SSO и федерация"
lang: ru
track: identity
kind: module
doc: overview
slug: 09-sso-and-federation
part: 2
levels: [1, 2, 3, 4]
tags: [sso, saml, federation, scim, assertion, provisioning, idp-initiated, replay, signature-wrapping]
versions: "SAML 2.0, SCIM 2.0 (RFC 7643, RFC 7644), Python 3.14"
status: draft
updated: 2026-12-15
---

# SSO и федерация

🌐 **Русский** · [English](overview.en.md)

## Коротко

Единый вход (single sign-on, SSO) позволяет войти один раз и пользоваться многими приложениями: приложение (service provider, SP) доверяет подтверждению входа от провайдера идентификации. Подтверждение передаётся либо SAML-утверждением (XML, корпоративные системы), либо ID-токеном OpenID Connect. Федерация расширяет доверие на другие организации. SCIM решает смежную задачу — автоматическое создание, обновление и отключение учётных записей в приложениях.

## Ключевые идеи

- SSO = одно подтверждение входа, много приложений; у каждого приложения своя сессия.
- SAML 2.0: IdP выдаёт подписанное утверждение; привязки HTTP Redirect, POST, Artifact.
- SP обязан проверить подпись, издателя, получателя, окно действия и повтор.
- OIDC даёт то же с JWT; SAML встречается в корпоративных и старых системах.
- Федерация — доверие между организациями через обмен метаданными.
- SCIM 2.0 управляет жизненным циклом: `/Users`, `/Groups`, `application/scim+json`.
- Отключить пользователя нужно везде: SCIM и завершение сессий.

## Минимальный пример

```python
op = {"op": "replace", "path": "active", "value": False}
user = {"userName": "ada", "active": True}
user[op["path"]] = op["value"]
print(user["active"])
```

```text
False
```

## Когда применять, а когда нет

- ✅ Много приложений и один каталог сотрудников: SSO.
- ✅ Партнёры и клиенты со своими IdP: федерация.
- ✅ Нужно автоматически создавать и отключать учётные записи: SCIM.
- ❌ Принимать утверждение без проверки подписи и получателя.
- ❌ Считать отключение в IdP отключением во всех приложениях.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | SSO, SAML, привязки, SCIM |
| [2. Продвинутая](advanced.ru.md) | проверка утверждения, федерация, провижининг |
| [3. Экспертная](expert.ru.md) | атаки (повтор, обёртывание подписи), вопросы с собеседований |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- - Предыдущий модуль: [Провайдеры идентификации](../08-identity-providers/overview.ru.md)
- - Протокол: [OpenID Connect](../07-openid-connect/overview.ru.md)
- - Сессии: [Сессии и cookie](../03-sessions-and-cookies/overview.ru.md)
- - Безопасность XML: [Безопасность приложений · XML](../../../application-security/modules/08-deserialization-and-xml/overview.ru.md)
- - [Словарь трека](../../glossary.ru.md)
