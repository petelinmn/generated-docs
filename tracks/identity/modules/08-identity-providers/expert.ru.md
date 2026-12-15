---
title: "Провайдеры идентификации: экспертная теория"
lang: ru
track: identity
kind: module
doc: expert
slug: 08-identity-providers
part: 2
tags: [identity-provider, idp, keycloak, entra-id, auth0, realm, tenant, discovery, issuer, mix-up]
versions: "Keycloak 26.8, Microsoft Entra ID, Auth0, OIDC Discovery 1.0, Python 3.14"
status: draft
updated: 2026-12-15
---

# Провайдеры идентификации: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

**Что общего.** Любой IdP реализует: аутентификацию и сессию, выдачу токенов (код + PKCE, client credentials, refresh), публикацию метаданных и ключей, отзыв и интроспекцию, администрирование клиентов. Приложение зависит только от стандартных контрактов: документ обнаружения, JWKS, формат токенов.

**Что различается.** Терминология (realm / tenant), состав и имена утверждений, способы сопоставления ролей, лимиты, поддерживаемые потоки и расширения.

**Документ обнаружения.** Клиент запрашивает `<issuer>/.well-known/openid-configuration`; значение `issuer` в нём должно совпасть с запрошенным. Auth0 дополнительно отдаёт метаданные сервера авторизации по `/.well-known/oauth-authorization-server`.

## Справочник

| Параметр | Keycloak | Entra ID | Auth0 |
|---|---|---|---|
| Изоляция | realm | tenant | tenant |
| Издатель | `/realms/<realm>` | `login.microsoftonline.com/{tenant}/v2.0` | `https://{yourDomain}/` |
| Администрирование | консоль `/admin` | портал Entra | дашборд Auth0 |

## Подвохи

### Подвох 1. Привязка к одному провайдеру

Нестандартные утверждения и функции расползаются по коду. Изолируйте их в одном слое сопоставления.

### Подвох 2. `start-dev` в production

Режим `start-dev` предназначен для разработки; пароль `admin` из руководства — учебный.

### Подвох 3. `common` без проверки издателя

При `common` пользователь может прийти из любого арендатора; без проверки арендатора приложение пустит чужих.

### Подвох 4. Подмена издателя

Документ с другим `issuer` — признак mix-up; проверено: `issuer mismatch` отвергается.

### Подвох 5. Незащищённые адреса

Эндпойнты не по `https` отвергаются (проверено: `token_endpoint is not https`); исключение — локальная разработка.

### Подвох 6. Роль в токене устарела

Роли в токене актуальны на момент выдачи; изменения вступают в силу после обновления токена.

## Чек-лист code review

- [ ] Приложение зависит только от `issuer` и стандартных утверждений.
- [ ] `issuer` документа сверяется с запрошенным; эндпойнты — `https`.
- [ ] Для мультиарендных приложений проверяются `iss` и арендатор.
- [ ] Ключи кешируются, обновление при неизвестном `kid` ограничено.
- [ ] Сопоставление ролей — в одном месте.
- [ ] `start-dev` и учебные пароли не используются в production.
- [ ] Секреты клиентов не в репозитории.

## Вопросы с собеседований

**1. Что такое IdP и зачем он?**

<details><summary>Ответ</summary>

Сервис, который аутентифицирует пользователей и выдаёт токены; приложение не хранит пароли и использует стандартные протоколы.

</details>

**2. Чем realm отличается от tenant?**

<details><summary>Ответ</summary>

Это единицы изоляции в Keycloak и в Entra ID/Auth0 соответственно: пользователи, роли, клиенты и настройки раздельны.

</details>

**3. Какие значения `{tenant}` в Entra ID?**

<details><summary>Ответ</summary>

`common`, `organizations`, `consumers`, идентификатор или домен арендатора.

</details>

**4. Что делает приложение, зная только `issuer`?**

<details><summary>Ответ</summary>

Запрашивает документ обнаружения и берёт из него эндпойнты и `jwks_uri`.

</details>

**5. (Подвох) Что такое mix-up и как защититься?**

<details><summary>Ответ</summary>

Подмена ответа одного провайдера другим; сверка `issuer` и отдельные настройки на каждого провайдера.

</details>

**6. Зачем `redirect_uri` на стороне провайдера?**

<details><summary>Ответ</summary>

Провайдер перенаправляет только на зарегистрированные адреса, чтобы код и токены не попали злоумышленнику.

</details>

**7. (Подвох) Что опасно в `start-dev`?**

<details><summary>Ответ</summary>

Это режим разработки, не рассчитанный на production.

</details>

**8. Как не привязаться к провайдеру?**

<details><summary>Ответ</summary>

Опираться на стандартные утверждения и держать сопоставление ролей в одном слое.

</details>

**9. (Подвох) Что проверить для мультиарендного приложения?**

<details><summary>Ответ</summary>

Издателя и арендатора из токена; не принимать любого.

</details>

**10. Как обновлять ключи?**

<details><summary>Ответ</summary>

Кеш JWKS, обновление при неизвестном `kid` с ограничением частоты.

</details>

## Шпаргалка

```text
провайдер = хранит пользователей + выдаёт токены
приложение знает: issuer → discovery → jwks
realm (Keycloak) | tenant (Entra, Auth0)
проверять issuer, https, tenant; роли — в одном слое
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [OpenID Connect](../07-openid-connect/expert.ru.md)

## Источники

- [Keycloak: Getting started with Docker](https://www.keycloak.org/getting-started/getting-started-docker)
- [Keycloak: Server Administration Guide](https://www.keycloak.org/docs/latest/server_admin/index.html)
- [Microsoft identity platform and OpenID Connect](https://learn.microsoft.com/en-us/entra/identity-platform/v2-protocols-oidc)
- [Auth0: Configure applications with OIDC Discovery](https://auth0.com/docs/get-started/applications/configure-applications-with-oidc-discovery)
- [OpenID Connect Discovery 1.0](https://openid.net/specs/openid-connect-discovery-1_0.html)
