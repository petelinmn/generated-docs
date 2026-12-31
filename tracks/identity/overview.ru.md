---
title: "Идентичность: аутентификация и авторизация"
lang: ru
track: identity
kind: track
doc: overview
slug: identity
tags: [identity, authentication, authorization, oauth2, openid-connect, jwt]
versions: "OAuth 2.0 (RFC 6749), OpenID Connect Core 1.0, RFC 9700"
default_level: 4
status: draft
updated: 2026-12-28
---

# Идентичность: аутентификация и авторизация

🌐 **Русский** · [English](overview.en.md)

## Коротко

Идентичность отвечает на два вопроса: кто это (аутентификация, authentication) и что ему разрешено (авторизация, authorization). Трек даёт общую теорию — сессии, токены, OAuth 2.0, OpenID Connect, SSO — и показывает, как это реализуется в C# и Python. Хеширование паролей и TLS остаются в [Криптографии](../cryptography/overview.ru.md), конкретные уязвимости — в [Безопасности приложений](../application-security/overview.ru.md).

**Пререквизиты:** [Безопасность приложений](../application-security/overview.ru.md) (модули 01–05), [Криптография](../cryptography/overview.ru.md) (хеши, подписи); примеры на [C#](../csharp/overview.ru.md) и [Python](../python/overview.ru.md).

## Окружение

| Что | Инструмент |
|---|---|
| Языки примеров | C# (.NET 11), Python 3.14 |
| Провайдер идентичности | Keycloak в контейнере |
| Код модуля | уровни 1–4 без `code/`; примеры внутри документов |

## Дорожная карта

Уровень детализации модулей по умолчанию — **4** (теория и самопроверка, без кода), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Аутентификация и авторизация](modules/01-authn-vs-authz/overview.ru.md) — понятия, факторы, субъекты и ресурсы, сессия против токена
- [02 · Пароли и многофакторная аутентификация](modules/02-passwords-and-mfa/overview.ru.md) — политики паролей, TOTP, WebAuthn и passkeys, восстановление доступа
- [03 · Сессии и cookie](modules/03-sessions-and-cookies/overview.ru.md) — серверные сессии, атрибуты cookie, фиксация сессии, выход
- [04 · Токены и JWT](modules/04-tokens-and-jwt/overview.ru.md) — структура, подпись, проверка, типичные ошибки, отзыв
- [05 · Модели авторизации](modules/05-authorization-models/overview.ru.md) — ACL, RBAC, ABAC, ReBAC, политики

### Часть 2. Продвинутые темы

- [06 · OAuth 2.0](modules/06-oauth2/overview.ru.md) — роли, authorization code с PKCE, client credentials, scope
- [07 · OpenID Connect](modules/07-openid-connect/overview.ru.md) — ID token, userinfo, discovery, claims
- [08 · Провайдеры идентичности](modules/08-identity-providers/overview.ru.md) — Keycloak, Microsoft Entra ID, Auth0: выбор и развёртывание
- [09 · SSO и федерация](modules/09-sso-and-federation/overview.ru.md) — SAML, федерация OIDC, SCIM
- [10 · Аутентификация API и сервисов](modules/10-service-authentication/overview.ru.md) — API-ключи, mTLS, service accounts, token exchange, workload identity

### Часть 3. Темы для опытных

- [11 · Реализация на .NET](modules/11-implementation-in-dotnet/overview.ru.md) — ASP.NET Core Identity, JWT bearer, политики, OIDC-клиент
- [12 · Реализация на Python](modules/12-implementation-in-python/overview.ru.md) — проверка токенов, Authlib, зависимости в веб-фреймворке
- [13 · Атаки на OAuth и защита](modules/13-oauth-attacks-and-defences/overview.ru.md) — `state`, `redirect_uri`, перехват кода, утечки токенов, рекомендации RFC 9700
- [14 · Zero Trust и авторизация в масштабе](modules/14-zero-trust-and-authz-at-scale/overview.ru.md) — движки политик (OPA, Cedar), системы в стиле Zanzibar, непрерывная проверка
- [15 · Жизненный цикл идентичности](modules/15-identity-lifecycle/overview.ru.md) — provisioning, привилегированный доступ, аудит, соответствие требованиям

## Связанные треки

- [Микросервисы](../microservices/modules/10-security/overview.ru.md) — безопасность сервисов (токены, нулевое доверие, mTLS)
- [Безопасность приложений](../application-security/overview.ru.md) — контроль доступа, CSRF, API
- [Криптография](../cryptography/overview.ru.md) — хеширование паролей, подписи, TLS
- [ASP.NET Core](../aspnet-core/overview.ru.md) — аутентификация и авторизация в веб-приложении
- [Облака](../cloud/overview.ru.md) — управление доступом в Azure
- [Безопасность инфраструктуры](../infrastructure-security/overview.ru.md) — секреты, mTLS, доступ к кластеру
- [Словарь](glossary.ru.md) — краткие объяснения понятий трека
- [gRPC и Protocol Buffers](../grpc-and-protobuf/overview.ru.md)
- [06 · Аутентификация и права (Django)](../django/modules/06-auth-and-permissions/overview.ru.md)

## Источники

- [RFC 6749: The OAuth 2.0 Authorization Framework](https://datatracker.ietf.org/doc/html/rfc6749)
- [RFC 9700: Best Current Practice for OAuth 2.0 Security](https://datatracker.ietf.org/doc/html/rfc9700)
- [OpenID Connect Core 1.0](https://openid.net/specs/openid-connect-core-1_0.html)
- [OWASP Authentication Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Authentication_Cheat_Sheet.html)
