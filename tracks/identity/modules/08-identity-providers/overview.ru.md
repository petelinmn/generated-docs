---
title: "Провайдеры идентификации"
lang: ru
track: identity
kind: module
doc: overview
slug: 08-identity-providers
part: 2
levels: [1, 2, 3, 4]
tags: [identity-provider, idp, keycloak, entra-id, auth0, realm, tenant, discovery, issuer, mix-up]
versions: "Keycloak 26.8, Microsoft Entra ID, Auth0, OIDC Discovery 1.0, Python 3.14"
status: draft
updated: 2026-12-15
---

# Провайдеры идентификации

🌐 **Русский** · [English](overview.en.md)

## Коротко

Провайдер идентификации (identity provider, IdP) — сервис, который хранит учётные записи, аутентифицирует пользователей и выдаёт токены по OAuth 2.0 / OpenID Connect. Писать его самому не нужно и опасно: берут готовый — Keycloak (открытый, разворачивается у себя), Microsoft Entra ID (облако Microsoft), Auth0 (облачный сервис) и др. Для приложения все они выглядят одинаково: адрес издателя, документ обнаружения, ключи и токены. Различаются терминология, модель арендаторов и администрирование.

## Ключевые идеи

- Приложение не хранит пароли: вход делегирован IdP по стандартным протоколам.
- Приложение знает только адрес издателя (`issuer`); остальное берёт из документа обнаружения.
- Keycloak: единица изоляции — realm (область); Entra ID — tenant (арендатор); Auth0 — tenant с собственным доменом.
- Настройка клиента: тип (публичный/конфиденциальный), точные `redirect_uri`, области, роли и утверждения.
- Утверждения в токене настраиваются (в Keycloak — protocol mappers); роли и группы приходят как утверждения.
- Выбор «разворачивать самим или купить» — это компромисс эксплуатации, стоимости и контроля.
- Не доверяйте произвольному издателю: сверяйте `issuer` документа с ожидаемым (защита от mix-up).

## Минимальный пример

```python
issuer = "https://id.example/realms/learn"
print(issuer.rstrip("/") + "/.well-known/openid-configuration")
```

```text
https://id.example/realms/learn/.well-known/openid-configuration
```

## Когда применять, а когда нет

- ✅ Нужен вход, SSO, MFA, управление пользователями без собственной реализации.
- ✅ Keycloak: нужен контроль и размещение у себя; Entra ID: компания живёт в Microsoft 365/Azure; Auth0: быстрый старт для продукта.
- ❌ Хранить пароли и писать протоколы самому без причины.
- ❌ Привязывать код приложения к особенностям одного провайдера (используйте стандартные утверждения).

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | что делает IdP, термины Keycloak/Entra/Auth0 |
| [2. Продвинутая](advanced.ru.md) | настройка клиента, адреса, выбор провайдера |
| [3. Экспертная](expert.ru.md) | проверка документа обнаружения, mix-up, вопросы с собеседований |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- - Предыдущий модуль: [OpenID Connect](../07-openid-connect/overview.ru.md)
- - Протокол: [OAuth 2.0](../06-oauth2/overview.ru.md)
- - Облако: [Cloud](../../../cloud/overview.ru.md)
- - В ASP.NET Core: [Аутентификация](../../../aspnet-core/modules/09-authentication/overview.ru.md)
- - [Словарь трека](../../glossary.ru.md)
