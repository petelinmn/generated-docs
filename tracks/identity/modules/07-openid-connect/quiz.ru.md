---
title: "Квиз: openID Connect"
lang: ru
track: identity
kind: module
doc: quiz
slug: 07-openid-connect
part: 2
tags: [openid-connect, oidc, id-token, nonce, userinfo, discovery, claims, at-hash, sso]
status: draft
updated: 2026-12-15
---

# Квиз: openID Connect

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что добавляет OIDC к OAuth 2.0?

- A) новый тип шифрования
- B) ID-токен и область `openid`
- C) второй пароль
- D) сессии на сервере

<details><summary>Ответ</summary>

**B.** Ответ токен-эндпойнта содержит `id_token`.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что идентифицирует пользователя?

- A) email
- B) имя
- C) телефон
- D) пара (`iss`, `sub`)

<details><summary>Ответ</summary>

**D.** Остальное меняется.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Для кого предназначен ID-токен?

- A) для клиента (приложения)
- B) для API
- C) для браузера
- D) для базы данных

<details><summary>Ответ</summary>

**A.** `aud` = `client_id`.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Где лежит документ обнаружения?

- A) `/jwks`
- B) `/token`
- C) `/.well-known/openid-configuration`
- D) `/userinfo`

<details><summary>Ответ</summary>

**C.** Он содержит `jwks_uri` и адреса эндпойнтов.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟢 Что делает `nonce`?

- A) шифрует токен
- B) привязывает токен к попытке входа
- C) продлевает токен
- D) заменяет `state`

<details><summary>Ответ</summary>

**B.** Проверено: `replayed nonce rejected: nonce`.
→ [Базовая](basics.ru.md)

</details>

## 6. 🟡 Чем `state` отличается от `nonce`?

- A) ничем
- B) `state` — для JWT, `nonce` — для cookie
- C) `state` связывает ответ с запросом, `nonce` — токен с сессией
- D) `nonce` секретный

<details><summary>Ответ</summary>

**C.** Это разные атаки: CSRF и повтор.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Как проверить, что access-токен выдан вместе с ID-токеном?

- A) сравнить `at_hash`
- B) сравнить `iat`
- C) сравнить `aud`
- D) сравнить размер

<details><summary>Ответ</summary>

**A.** Левая половина SHA-256 в Base64url.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что делать с ID-токеном после проверки?

- A) отправлять в API как bearer
- B) хранить в `localStorage`
- C) передавать в URL
- D) создать свою сессию приложения

<details><summary>Ответ</summary>

**D.** ID-токен — доказательство входа для клиента.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Что даёт `max_age`?

- A) срок токена
- B) ограничение на возраст аутентификации (`auth_time`)
- C) срок сессии браузера
- D) размер токена

<details><summary>Ответ</summary>

**B.** Проверено на модели.
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🟡 Что проверять при нескольких значениях `aud`?

- A) ничего
- B) срок
- C) наличие `azp` со своим `client_id`
- D) `nonce`

<details><summary>Ответ</summary>

**C.** Проверено: `multi aud no azp rejected: azp`.
→ [Продвинутая](advanced.ru.md)

</details>

## 11. 🔴 Проверяет ли обработчик JWT в .NET `nonce`?

- A) да, всегда
- B) да, если указать `ValidAudience`
- C) да, при `ValidateLifetime`
- D) нет, это делает приложение или обработчик OIDC

<details><summary>Ответ</summary>

**D.** Проверено: библиотека валидирует подпись, `iss`, `aud`, срок.
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Почему чтение утверждений (`JsonWebToken`) небезопасно как проверка?

- A) оно ничего не валидирует
- B) оно медленное
- C) оно меняет токен
- D) оно удаляет `nonce`

<details><summary>Ответ</summary>

**A.** Нужен `ValidateTokenAsync`.
→ [Экспертная](expert.ru.md)

</details>
