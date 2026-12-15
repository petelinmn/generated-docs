---
title: "SSO и федерация: продвинутая теория"
lang: ru
track: identity
kind: module
doc: advanced
slug: 09-sso-and-federation
part: 2
tags: [sso, saml, federation, scim, assertion, provisioning, idp-initiated, replay, signature-wrapping]
versions: "SAML 2.0, SCIM 2.0 (RFC 7643, RFC 7644), Python 3.14"
status: draft
updated: 2026-12-15
---

# SSO и федерация: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## SAML или OIDC

| Критерий | SAML | OIDC |
|---|---|---|
| Новое приложение, SPA, мобильное | редко | предпочтительно |
| Корпоративная система, требующая SAML | да | нет |
| Размер и простота | тяжёлый XML | компактный JWT |

Выбор часто диктует приложение-потребитель: многие корпоративные продукты умеют только SAML. IdP обычно поддерживает оба.

## Потоки: SP-initiated и IdP-initiated

- **SP-initiated**: пользователь открывает приложение, оно отправляет запрос к IdP и потом сверяет ответ с запросом (`InResponseTo`).
- **IdP-initiated**: пользователь начинает с портала IdP, ответ приходит без запроса. Нет привязки к запросу, поэтому выше риск подставленного ответа; многие рекомендации советуют по возможности предпочитать SP-initiated.

## Атаки

- **Повтор**: хранить `ID` утверждения до конца окна (проверено: `replayed assertion`).
- **Подмена получателя**: проверять `Audience` и адрес получения (проверено: `wrong audience`).
- **Обёртывание подписи**: подпись валидна, но читается другой элемент; использовать зрелую библиотеку и брать данные только из подписанного фрагмента.
- **Небезопасный разбор XML**: внешние сущности (XXE); отключить в парсере ([безопасность XML](../../../application-security/modules/08-deserialization-and-xml/advanced.ru.md)).

## Выход

Единый выход (single logout) требует, чтобы IdP известил все приложения; на практике ненадёжно. Минимум: приложение завершает свою сессию и перенаправляет на выход IdP; для критичных приложений — короткие сессии и повторная аутентификация.

## Провижининг и деприсижининг

SCIM автоматизирует: создание при найме, обновление атрибутов и групп, отключение при увольнении. Принцип «отключили в каталоге → отключилось везде»; также завершить активные сессии и отозвать токены ([токены](../04-tokens-and-jwt/advanced.ru.md)). Подробнее — в модуле о жизненном цикле идентичности.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).
- [Безопасность приложений · XML](../../../application-security/modules/08-deserialization-and-xml/basics.ru.md).

## Источники

- [RFC 7644: SCIM Protocol](https://www.rfc-editor.org/rfc/rfc7644)
- [RFC 7643: SCIM Core Schema](https://www.rfc-editor.org/rfc/rfc7643)
- [SAML 2.0 (OASIS specifications)](https://docs.oasis-open.org/security/saml/v2.0/)
- [OWASP: SAML Security Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/SAML_Security_Cheat_Sheet.html)
- [OpenID Connect Core 1.0](https://openid.net/specs/openid-connect-core-1_0.html)
