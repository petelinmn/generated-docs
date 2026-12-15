---
title: "Провайдеры идентификации: продвинутая теория"
lang: ru
track: identity
kind: module
doc: advanced
slug: 08-identity-providers
part: 2
tags: [identity-provider, idp, keycloak, entra-id, auth0, realm, tenant, discovery, issuer, mix-up]
versions: "Keycloak 26.8, Microsoft Entra ID, Auth0, OIDC Discovery 1.0, Python 3.14"
status: draft
updated: 2026-12-15
---

# Провайдеры идентификации: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Выбор провайдера

| Критерий | Заметки |
|---|---|
| Эксплуатация | Keycloak вы обновляете, масштабируете и резервируете сами; облачные провайдеры берут это на себя |
| Стоимость | облачные — по числу пользователей/функций; Keycloak — стоимость инфраструктуры и людей |
| Контроль и размещение данных | у Keycloak полный; у облачных — по условиям провайдера |
| Интеграции | Entra ID глубоко встроен в Microsoft 365 и Azure; Auth0 — удобные SDK |
| Привязка | чем больше нестандартных функций, тем труднее сменить провайдера |

## Модель арендаторов

Одна организация может использовать несколько realm/tenant (например, разделение сред: dev, test, prod). Приложение, принимающее пользователей разных организаций (мультиарендное), должно проверять издателя: в Entra ID при `common` значение `iss` зависит от арендатора пользователя, и принимать любого арендатора без проверки нельзя.

## Роли, группы и утверждения

Утверждения в токене формируются настройкой провайдера. Хорошая практика: приложение читает **стандартные** утверждения (`sub`, `email`, `groups`/роли в согласованном формате) и сопоставляет их со своими правами в одном месте; тогда провайдера можно сменить, поменяв конфигурацию. Не помещайте в токен лишнего: размер растёт, данные устаревают.

## Mix-up и проверка издателя

Если приложение работает с несколькими провайдерами, атакующий может подсунуть ответ одного провайдера, как будто он от другого. Защита: у каждого провайдера — своя запись (издатель, ключи, `client_id`), `iss` токена сверяется с издателем, у которого он был запрошен, а документ обнаружения принимается только при `issuer` == адрес запроса. Проверено: `issuer mismatch` отвергается.

## Ключи и ротация

Провайдер ротирует подписывающие ключи; приложение берёт их из `jwks_uri`, кеширует и обновляет при неизвестном `kid`, но не чаще, чем разумно (иначе атакующий заставит запрашивать JWKS на каждый запрос).

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).
- [Токены и JWT](../04-tokens-and-jwt/advanced.ru.md).

## Источники

- [Keycloak: Getting started with Docker](https://www.keycloak.org/getting-started/getting-started-docker)
- [Keycloak: Server Administration Guide](https://www.keycloak.org/docs/latest/server_admin/index.html)
- [Microsoft identity platform and OpenID Connect](https://learn.microsoft.com/en-us/entra/identity-platform/v2-protocols-oidc)
- [Auth0: Configure applications with OIDC Discovery](https://auth0.com/docs/get-started/applications/configure-applications-with-oidc-discovery)
- [OpenID Connect Discovery 1.0](https://openid.net/specs/openid-connect-discovery-1_0.html)
