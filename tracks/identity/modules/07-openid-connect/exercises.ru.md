---
title: "Упражнения: openID Connect"
lang: ru
track: identity
kind: module
doc: exercises
slug: 07-openid-connect
part: 2
tags: [openid-connect, oidc, id-token, nonce, userinfo, discovery, claims, at-hash, sso]
status: draft
updated: 2026-12-15
---

# Упражнения: openID Connect

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. at_hash

Вычислите `at_hash` для access-токена из спецификации и сверьтесь с `77QmUPtjPfzWtF2AnpK9RQ`.

<details><summary>Подсказка</summary>

SHA-256, левые 16 байт, Base64url.

</details>

<details><summary>Решение</summary>

См. пример в обзоре: `half_hash(...)` возвращает `77QmUPtjPfzWtF2AnpK9RQ`.

</details>

## 2. Список проверок

Перечислите проверки ID-токена, которых не хватает в коде: `claims = jwt.decode(token, verify=False); login(claims['email'])`.

<details><summary>Подсказка</summary>

Подпись, издатель, получатель, срок, `nonce`, идентификатор.

</details>

<details><summary>Решение</summary>

Нет проверки подписи, `iss`, `aud`, `exp`, `nonce`; вход по email вместо (`iss`, `sub`). Любой может подделать токен и войти под чужим адресом.

</details>

## 3. Обнаружение

Какие три значения клиент берёт из документа обнаружения, зная только `issuer`?

<details><summary>Подсказка</summary>

Адреса эндпойнтов и ключи.

</details>

<details><summary>Решение</summary>

`authorization_endpoint`, `token_endpoint`, `jwks_uri` (также `userinfo_endpoint`). Адрес документа — `<issuer>/.well-known/openid-configuration`.

</details>

## 4. Две защиты

Объясните, какую атаку закрывает `state`, а какую `nonce`.

<details><summary>Подсказка</summary>

Запрос и ответ против токена и сессии.

</details>

<details><summary>Решение</summary>

`state` — подделку запроса на `redirect_uri` (CSRF): сверяется ответ с запросом. `nonce` — повторное предъявление перехваченного ID-токена: сверяется токен с сессией клиента.

</details>
