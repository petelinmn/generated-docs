---
title: "Квиз: реализация в .NET"
lang: ru
track: identity
kind: module
doc: quiz
slug: 11-implementation-in-dotnet
part: 3
tags: [aspnet-core, jwt-bearer, authorization-policy, aspnet-core-identity, password-hasher, openid-connect-client, claims]
status: draft
updated: 2026-12-15
---

# Квиз: реализация в .NET

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Какой порядок middleware верен?

- A) `UseAuthorization`, затем `UseAuthentication`
- B) `UseAuthentication`, затем `UseAuthorization`
- C) любой
- D) только `UseAuthorization`

<details><summary>Ответ</summary>

**B.** Сначала нужно узнать пользователя.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что вернётся при верном токене без нужной области?

- A) 401
- B) 200
- C) 403
- D) 500

<details><summary>Ответ</summary>

**C.** Проверено: `/orders, no scope 403`.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что вернётся без токена на защищённый эндпойнт?

- A) 401
- B) 403
- C) 200
- D) 404

<details><summary>Ответ</summary>

**A.** Проверено: `/me, no token 401`.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что проверяет `ValidAudience`?

- A) срок
- B) подпись
- C) издателя
- D) что токен предназначен этому API

<details><summary>Ответ</summary>

**D.** Проверено: `wrong audience 401`.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟢 Чем хэшируются пароли в ASP.NET Core Identity (V3)?

- A) MD5
- B) PBKDF2 (HMAC-SHA512)
- C) SHA-1
- D) base64

<details><summary>Ответ</summary>

**B.** Проверено: 100000 итераций.
→ [Базовая](basics.ru.md)

</details>

## 6. 🟡 Что делает `MapInboundClaims = false`?

- A) отключает проверку подписи
- B) шифрует утверждения
- C) оставляет имена утверждений как в токене
- D) удаляет утверждения

<details><summary>Ответ</summary>

**C.** Тогда нужны `NameClaimType`/`RoleClaimType`.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Как закрыть API по умолчанию?

- A) `FallbackPolicy` с `RequireAuthenticatedUser`
- B) `AllowAnonymous` везде
- C) убрать `UseAuthorization`
- D) `ClockSkew = 0`

<details><summary>Ответ</summary>

**A.** Открытые эндпойнты помечают явно.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Достаточно ли политики роли для изменения документа?

- A) да
- B) да, если роль admin
- C) да, если HTTPS
- D) нет, нужна проверка принадлежности объекта

<details><summary>Ответ</summary>

**D.** Иначе IDOR.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Как обработчик OIDC входит пользователя?

- A) по паролю
- B) код + PKCE, проверка ID-токена, cookie-сессия
- C) по ключу API
- D) по IP

<details><summary>Ответ</summary>

**B.** Секрет клиента — из конфигурации.
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🟡 Чем тестируют эндпойнты с аутентификацией?

- A) отключают аутентификацию
- B) не тестируют
- C) `TestServer`/`WebApplicationFactory` с тестовыми токенами
- D) вручную в браузере

<details><summary>Ответ</summary>

**C.** Проверяют 401/403.
→ [Продвинутая](advanced.ru.md)

</details>

## 11. 🔴 Почему `RequireRole("admin")` может не сработать при валидном токене?

- A) токен просрочен
- B) роль зашифрована
- C) нет HTTPS
- D) утверждение переименовано или неверный `RoleClaimType`

<details><summary>Ответ</summary>

**D.** Проверьте `MapInboundClaims` и типы утверждений.
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Что хранит хэш V3 внутри себя?

- A) маркер формата, итерации, соль и ключ
- B) только ключ
- C) пароль
- D) IP

<details><summary>Ответ</summary>

**A.** 13 + 16 + 32 = 61 байт.
→ [Экспертная](expert.ru.md)

</details>
