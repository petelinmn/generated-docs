---
title: "Квиз: oAuth 2.0"
lang: ru
track: identity
kind: module
doc: quiz
slug: 06-oauth2
part: 2
tags: [oauth2, authorization-code, pkce, client-credentials, scopes, redirect-uri, state, refresh-token, rfc-9700]
status: draft
updated: 2026-12-15
---

# Квиз: oAuth 2.0

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что делегирует OAuth 2.0?

- A) доступ к ресурсам
- B) личность пользователя
- C) пароль
- D) сессию

<details><summary>Ответ</summary>

**A.** Для личности — OpenID Connect.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Какой поток основной для приложений с пользователем?

- A) implicit
- B) пароль владельца
- C) код авторизации с PKCE
- D) client credentials

<details><summary>Ответ</summary>

**C.** Остальные — для других случаев или не используются.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что вычисляет клиент для PKCE?

- A) HMAC от секрета
- B) `BASE64URL(SHA256(verifier))`
- C) MD5 от кода
- D) RSA-подпись

<details><summary>Ответ</summary>

**B.** Контрольный вектор RFC 7636 совпал.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Какой поток для вызова сервис–сервис без пользователя?

- A) код авторизации
- B) implicit
- C) device
- D) client credentials

<details><summary>Ответ</summary>

**D.** Токен выдаётся самому приложению.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟢 Как сравнивается `redirect_uri`?

- A) по префиксу
- B) точным совпадением строки
- C) по домену
- D) по шаблону

<details><summary>Ответ</summary>

**B.** В модели префиксы и двойники отвергнуты.
→ [Базовая](basics.ru.md)

</details>

## 6. 🟡 Что случится при повторном обмене того же кода?

- A) выдастся второй токен
- B) ничего
- C) `invalid_grant`
- D) код продлится

<details><summary>Ответ</summary>

**C.** Код одноразовый.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 От чего защищает `state`?

- A) CSRF на `redirect_uri`
- B) перехвата токена в сети
- C) подбора пароля
- D) XSS

<details><summary>Ответ</summary>

**A.** Клиент сверяет возвращённое значение.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Почему секрет клиента нельзя встроить в SPA?

- A) он слишком длинный
- B) он зашифруется
- C) браузер его удалит
- D) его извлечёт любой

<details><summary>Ответ</summary>

**D.** Публичный клиент опирается на PKCE.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Что проверяет сервер ресурсов, кроме подписи?

- A) язык пользователя
- B) `aud`, `exp` и `scope`
- C) размер токена
- D) IP клиента

<details><summary>Ответ</summary>

**B.** Плюс принадлежность объекта.
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🟡 Что RFC 9700 говорит об implicit?

- A) рекомендуется
- B) обязателен
- C) не использовать
- D) только для SPA

<details><summary>Ответ</summary>

**C.** Токен в адресной строке — риск.
→ [Продвинутая](advanced.ru.md)

</details>

## 11. 🔴 Как вор с перехваченным `code`, но без `code_verifier`, получит токен?

- A) подберёт `state`
- B) повторит запрос
- C) подменит `redirect_uri`
- D) никак: `invalid_grant: PKCE mismatch`

<details><summary>Ответ</summary>

**D.** Проверено на модели.
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Доказывает ли access-токен, что пользователь вошёл в приложение?

- A) нет, для этого ID-токен OIDC
- B) да
- C) да, если JWT
- D) да, если есть `scope`

<details><summary>Ответ</summary>

**A.** OAuth не определяет вход пользователя.
→ [Экспертная](expert.ru.md)

</details>
