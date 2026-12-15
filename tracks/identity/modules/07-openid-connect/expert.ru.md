---
title: "OpenID Connect: экспертная теория"
lang: ru
track: identity
kind: module
doc: expert
slug: 07-openid-connect
part: 2
tags: [openid-connect, oidc, id-token, nonce, userinfo, discovery, claims, at-hash, sso]
versions: "OpenID Connect Core 1.0, .NET 11, Microsoft.IdentityModel.JsonWebTokens 8.x, Python 3.14"
status: draft
updated: 2026-12-15
---

# OpenID Connect: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

**Слои.** OIDC не меняет OAuth, а определяет (1) область `openid`, (2) ID-токен — JWT с обязательными `iss`, `sub`, `aud`, `exp`, `iat`, (3) `userinfo`-эндпойнт, (4) стандартные утверждения и области, (5) обнаружение и регистрацию клиентов.

**Правила проверки ID-токена (OIDC Core).** Подпись проверяется ключами издателя (JWKS по `jwks_uri`) и алгоритмом, ожидаемым клиентом; `iss` совпадает с издателем; `aud` содержит `client_id`; при нескольких `aud` присутствует `azp` с `client_id`; токен не просрочен; `nonce` совпадает с отправленным; при запросе `max_age` проверяется `auth_time`. Все эти проверки воспроизведены на модели.

**`at_hash`.** Левая половина хэша access-токена, закодированная Base64url; алгоритм хэширования — по `alg` токена (для `RS256` — SHA-256). Проверено на примере из спецификации: `77QmUPtjPfzWtF2AnpK9RQ`.

**Библиотеки и `nonce`.** Обработчик JWT в .NET проверяет подпись, `iss`, `aud`, срок, но не `nonce`; в ASP.NET Core обработчик OpenID Connect дополнительно сам создаёт и сверяет `nonce` и `state`; при ручной проверке это делает приложение.

## Справочник

| Параметр | Значение |
|---|---|
| область | `openid` (+ `profile`, `email`, `address`, `phone`) |
| поток | код авторизации (с PKCE) |
| документ | `<issuer>/.well-known/openid-configuration` |
| ключи | `jwks_uri` |
| идентификатор | (`iss`, `sub`) |
| проверка | подпись, `iss`, `aud`, `azp`, `exp`, `nonce`, `at_hash`, `auth_time` |

## Подвохи

### Подвох 1. Чтение вместо проверки

`new JsonWebToken(token).GetPayloadValue("sub")` вернёт значение даже из подделки: чтение утверждений ничего не валидирует.

### Подвох 2. Email как идентификатор

Адрес может смениться, быть переназначен или не подтверждён; идентификатор — (`iss`, `sub`).

### Подвох 3. Токен для другого клиента

Без проверки `aud` токен, выданный другому приложению того же провайдера, принимается (проверено: `wrong aud rejected: aud`).

### Подвох 4. Забытый `nonce`

Если `nonce` не проверяется, перехваченный ID-токен можно предъявить повторно (проверено: `replayed nonce rejected: nonce`).

### Подвох 5. ID-токен вместо access-токена

ID-токен не для API: у него `aud` = клиент. API должен принимать access-токены со своим `aud`.

### Подвох 6. Доверие к документу обнаружения без проверки `issuer`

Если `issuer` из документа не совпадает с адресом, по которому он получен, документ нельзя принимать: можно подменить ключи.

## Чек-лист code review

- [ ] Поток — код + PKCE; `state` и `nonce` создаются, хранятся и сверяются.
- [ ] Проверяются подпись, `iss`, `aud` (+ `azp`), `exp`; алгоритм из белого списка.
- [ ] Пользователь идентифицируется по (`iss`, `sub`), не по email.
- [ ] ID-токен не используется как access-токен для API.
- [ ] После входа создаётся собственная сессия; выход завершает и её.
- [ ] Ключи берутся из `jwks_uri` провайдера с кешем и ротацией.
- [ ] Данные из `userinfo` сверены по `sub` с ID-токеном.

## Вопросы с собеседований

**1. Чем OIDC отличается от OAuth 2.0?**

<details><summary>Ответ</summary>

OAuth даёт доступ к API; OIDC добавляет ID-токен и стандартные способы узнать, кто вошёл (область `openid`, `userinfo`, обнаружение).

</details>

**2. (Подвох) Можно ли по access-токену понять, кто пользователь?**

<details><summary>Ответ</summary>

Нельзя полагаться: формат не определён, а `aud` — API. Для входа нужен ID-токен.

</details>

**3. Что проверять в ID-токене?**

<details><summary>Ответ</summary>

Подпись, `iss`, `aud` (и `azp`), `exp`, `nonce`, при необходимости `at_hash` и `auth_time`.

</details>

**4. Зачем `nonce`?**

<details><summary>Ответ</summary>

Привязывает ID-токен к конкретной попытке входа и не даёт повторно использовать перехваченный токен.

</details>

**5. (Подвох) Чем `nonce` отличается от `state`?**

<details><summary>Ответ</summary>

`state` связывает ответ с запросом (CSRF); `nonce` связывает ID-токен с сессией клиента (повтор токена).

</details>

**6. Что такое `sub` и как идентифицировать пользователя?**

<details><summary>Ответ</summary>

Стабильный идентификатор у издателя; идентификатор пользователя — пара (`iss`, `sub`).

</details>

**7. Что в документе обнаружения?**

<details><summary>Ответ</summary>

Адреса эндпойнтов, `jwks_uri`, поддерживаемые алгоритмы и потоки; доступен по `/.well-known/openid-configuration`.

</details>

**8. (Подвох) Библиотека проверила токен. Нужно ли что-то ещё?**

<details><summary>Ответ</summary>

Да, как минимум `nonce` (в .NET его проверяет не обработчик JWT, а уровень приложения/обработчик OIDC).

</details>

**9. Для чего `at_hash`?**

<details><summary>Ответ</summary>

Связывает ID-токен с выданным вместе с ним access-токеном; подмена access-токена обнаруживается (проверено на модели).

</details>

**10. Как завершить сессию?**

<details><summary>Ответ</summary>

Перенаправить на `end_session_endpoint` провайдера и завершить собственную сессию приложения.

</details>

## Шпаргалка

```text
OIDC = OAuth + scope openid + ID-токен
ID-токен: iss, sub, aud, exp, nonce, (at_hash, auth_time, acr, amr)
пользователь = (iss, sub)   проверять: подпись, iss, aud, exp, nonce
обнаружение: /.well-known/openid-configuration → jwks_uri
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [OAuth 2.0](../06-oauth2/expert.ru.md).

## Источники

- [OpenID Connect Core 1.0](https://openid.net/specs/openid-connect-core-1_0.html)
- [OpenID Connect Discovery 1.0](https://openid.net/specs/openid-connect-discovery-1_0.html)
- [RFC 8414: OAuth 2.0 Authorization Server Metadata](https://www.rfc-editor.org/rfc/rfc8414)
