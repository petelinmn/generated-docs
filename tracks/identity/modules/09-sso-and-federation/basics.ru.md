---
title: "SSO и федерация: базовая теория"
lang: ru
track: identity
kind: module
doc: basics
slug: 09-sso-and-federation
part: 2
tags: [sso, saml, federation, scim, assertion, provisioning, idp-initiated, replay, signature-wrapping]
versions: "SAML 2.0, SCIM 2.0 (RFC 7643, RFC 7644), Python 3.14"
status: draft
updated: 2026-12-15
---

# SSO и федерация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [провайдеры идентификации](../08-identity-providers/basics.ru.md), [OpenID Connect](../07-openid-connect/basics.ru.md) · **Время:** ~1,5 ч

## Идея SSO

Без SSO у каждого приложения свои пароли. С SSO пользователь аутентифицируется у IdP, а приложения доверяют его подтверждению. Приложение после проверки создаёт собственную сессию ([сессии и cookie](../03-sessions-and-cookies/basics.ru.md)).

```mermaid
sequenceDiagram
    participant U as Браузер
    participant SP as Приложение (SP)
    participant IdP as Провайдер (IdP)
    U->>SP: открыть приложение
    SP-->>U: перенаправление к IdP с запросом
    U->>IdP: запрос входа
    IdP-->>U: вход, подписанное подтверждение
    U->>SP: подтверждение
    SP-->>U: сессия приложения
```

## SAML 2.0

SAML — XML-протокол. Роли: принципал (пользователь), IdP, SP. IdP выдаёт **утверждение** с утверждениями об аутентификации, атрибутами (например, роль) и решениями об авторизации. Передача через браузер — привязками HTTP Redirect (GET), HTTP POST и HTTP Artifact.

Проверено запуском (Python 3.14, стандартная библиотека). Разбор и проверки утверждения: издатель, окно действия, получатель, повтор:

```python
NS = {"saml": "urn:oasis:names:tc:SAML:2.0:assertion"}
ASSERTION = """<saml:Assertion xmlns:saml="urn:oasis:names:tc:SAML:2.0:assertion" ID="_a1" Version="2.0">
  <saml:Issuer>https://idp.example</saml:Issuer>
  <saml:Subject><saml:NameID>ada@example.com</saml:NameID></saml:Subject>
  <saml:Conditions NotBefore="2026-01-01T12:00:00Z" NotOnOrAfter="2026-01-01T12:05:00Z">
    <saml:AudienceRestriction><saml:Audience>https://sp.example</saml:Audience></saml:AudienceRestriction>
  </saml:Conditions>
  <saml:AttributeStatement><saml:Attribute Name="role"><saml:AttributeValue>admin</saml:AttributeValue></saml:Attribute></saml:AttributeStatement>
</saml:Assertion>"""
seen_ids = set()

def check_assertion(xml, *, sp, idp, now):
    a = ET.fromstring(xml)                                  # signature must be verified BEFORE this in real code
    if a.findtext("saml:Issuer", namespaces=NS) != idp: return "wrong issuer"
    c = a.find("saml:Conditions", NS)
    iso = lambda s: datetime.fromisoformat(s.replace("Z", "+00:00"))
    if now < iso(c.get("NotBefore")) or now >= iso(c.get("NotOnOrAfter")): return "outside validity window"
    if a.findtext("saml:Conditions/saml:AudienceRestriction/saml:Audience", namespaces=NS) != sp: return "wrong audience"
    if a.get("ID") in seen_ids: return "replayed assertion"
    seen_ids.add(a.get("ID"))
    return "OK " + a.findtext("saml:Subject/saml:NameID", namespaces=NS)
```

Результат (четыре вызова: валидный, повтор, вне окна, чужой получатель):

```text
OK ada@example.com
replayed assertion
outside validity window
wrong audience
```

> В реальном коде подпись IdP проверяют **до** разбора и использования содержимого, проверенной библиотекой; модель показывает остальные проверки.

## SCIM — жизненный цикл учётных записей

SCIM 2.0 (RFC 7643, 7644): IdP создаёт, обновляет и отключает пользователей в приложении. Ресурсы — `User` и `Group` по путям `/Users` и `/Groups`, медиатип `application/scim+json`. Изменения — через PATCH с операциями `add`, `remove`, `replace`.

```python
import json
user = {"schemas": ["urn:ietf:params:scim:schemas:core:2.0:User"], "id": "u1", "userName": "ada", "active": True,
        "emails": [{"value": "ada@example.com", "primary": True}]}
def patch(res, ops):
    for op in ops:
        o = op["op"].lower()
        if o == "replace": res[op["path"]] = op["value"]
        elif o == "remove": res.pop(op["path"], None)
        elif o == "add": res[op["path"]] = op["value"]
        else: raise ValueError("bad op")
    return res
```

Отключение пользователя:

```text
deprovision -> False
```

То есть `active` стало `False`: приложение перестаёт пускать пользователя. Без такого канала отключение в IdP не доходит до приложений.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).
- [OpenID Connect](../07-openid-connect/basics.ru.md).

## Источники

- [RFC 7644: SCIM Protocol](https://www.rfc-editor.org/rfc/rfc7644)
- [RFC 7643: SCIM Core Schema](https://www.rfc-editor.org/rfc/rfc7643)
- [SAML 2.0 (OASIS specifications)](https://docs.oasis-open.org/security/saml/v2.0/)
- [OWASP: SAML Security Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/SAML_Security_Cheat_Sheet.html)
- [OpenID Connect Core 1.0](https://openid.net/specs/openid-connect-core-1_0.html)
