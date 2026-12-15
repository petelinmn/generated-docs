---
title: "Провайдеры идентификации: базовая теория"
lang: ru
track: identity
kind: module
doc: basics
slug: 08-identity-providers
part: 2
tags: [identity-provider, idp, keycloak, entra-id, auth0, realm, tenant, discovery, issuer, mix-up]
versions: "Keycloak 26.8, Microsoft Entra ID, Auth0, OIDC Discovery 1.0, Python 3.14"
status: draft
updated: 2026-12-15
---

# Провайдеры идентификации: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [OpenID Connect](../07-openid-connect/basics.ru.md) · **Время:** ~1,5 ч

## Что делает провайдер идентификации

- хранит учётные записи и учётные данные (или федерирует их из другого каталога);
- аутентифицирует: пароль, MFA, passkeys ([модуль 02](../02-passwords-and-mfa/overview.ru.md));
- ведёт сессию входа и SSO;
- выдаёт ID-, access- и refresh-токены, публикует ключи (JWKS);
- предоставляет администрирование: клиенты, роли, группы, политики.

## Три популярных провайдера

| | Keycloak | Microsoft Entra ID | Auth0 |
|---|---|---|---|
| Модель | открытый, разворачивается у себя | облако Microsoft | облачный сервис |
| Изоляция | realm — «набор пользователей, учётных данных, ролей и групп», изолированный от других | tenant (арендатор) | tenant с доменом `{yourDomain}` |
| Адрес издателя | `http(s)://<хост>/realms/<realm>` | `https://login.microsoftonline.com/{tenant}/v2.0` | `https://{yourDomain}/` |

Для Entra ID вместо `{tenant}` подставляют `common` (личные и рабочие учётные записи), `organizations` (только рабочие или учебные), `consumers` (только личные) либо идентификатор или домен конкретного арендатора. Для Auth0 документ обнаружения доступен по `https://{yourDomain}/.well-known/openid-configuration`.

> ⚠️ Проверить: адрес документа обнаружения Keycloak (`/realms/<realm>/.well-known/openid-configuration`) не удалось сверить с текстом документации; запуск сервера в этой среде невозможен (нет Docker).

## Запуск Keycloak для обучения

```bash
# WARNING: a disposable dev instance with a throwaway admin password; never use start-dev in production
docker run -p 127.0.0.1:8080:8080 -e KC_BOOTSTRAP_ADMIN_USERNAME=admin -e KC_BOOTSTRAP_ADMIN_PASSWORD=admin quay.io/keycloak/keycloak:26.8.2 start-dev
```

Команда взята из руководства Keycloak (образ `quay.io/keycloak/keycloak:26.8.2`); консоль администрирования — `http://localhost:8080/admin`. `start-dev` — режим разработки: только для одноразовой среды, пароль `admin` — учебный.

## Что настраивают для приложения

1. **Клиент** (приложение): тип — публичный (SPA, мобильное) или конфиденциальный (сервер); точные `redirect_uri`; поток — код авторизации с PKCE ([OAuth 2.0](../06-oauth2/basics.ru.md)).
2. **Области и утверждения**: что попадёт в токены. В Keycloak для клиента задают «protocol mappers» и сопоставления ролей с областями; они определяют утверждения в OIDC-токене или SAML-утверждении.
3. **Роли и группы**: приходят в токене как утверждения; приложение сопоставляет их со своими правами ([модели авторизации](../05-authorization-models/basics.ru.md)).

## Подключение приложения

Приложению достаточно адреса издателя. Проверено запуском (Python 3.14): построение адреса документа и проверка полученного документа.

```python
def discovery_url(issuer: str) -> str:
    return issuer.rstrip("/") + "/.well-known/openid-configuration"

REQUIRED = ["issuer", "authorization_endpoint", "token_endpoint", "jwks_uri", "response_types_supported"]

def check_discovery(requested_issuer: str, doc: dict) -> list[str]:
    problems = [f"missing {k}" for k in REQUIRED if k not in doc]
    if doc.get("issuer") != requested_issuer:                 # the issuer must equal the one we asked for
        problems.append(f"issuer mismatch: {doc.get('issuer')!r}")
    for k in ("authorization_endpoint", "token_endpoint", "jwks_uri"):
        if k in doc and not doc[k].startswith("https://"):
            problems.append(f"{k} is not https")
    if "code" not in doc.get("response_types_supported", []): problems.append("no code flow")
    return problems
```

Запуск:

```text
Keycloak  http://localhost:8080/realms/learn/.well-known/openid-configuration
Entra ID  https://login.microsoftonline.com/{tenant}/v2.0/.well-known/openid-configuration
Auth0     https://{domain}/.well-known/openid-configuration
good: []
mix-up: ["issuer mismatch: 'https://evil.example'"]
http: ['token_endpoint is not https']
```

Три адреса — по шаблонам из документации провайдеров. Проверка документа: пропущенные поля, несовпадение `issuer` (признак подмены провайдера, mix-up) и небезопасный адрес эндпойнта отвергаются.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).
- [OpenID Connect](../07-openid-connect/basics.ru.md).

## Источники

- [Keycloak: Getting started with Docker](https://www.keycloak.org/getting-started/getting-started-docker)
- [Keycloak: Server Administration Guide](https://www.keycloak.org/docs/latest/server_admin/index.html)
- [Microsoft identity platform and OpenID Connect](https://learn.microsoft.com/en-us/entra/identity-platform/v2-protocols-oidc)
- [Auth0: Configure applications with OIDC Discovery](https://auth0.com/docs/get-started/applications/configure-applications-with-oidc-discovery)
- [OpenID Connect Discovery 1.0](https://openid.net/specs/openid-connect-discovery-1_0.html)
