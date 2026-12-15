---
title: "Квиз: sSO и федерация"
lang: ru
track: identity
kind: module
doc: quiz
slug: 09-sso-and-federation
part: 2
tags: [sso, saml, federation, scim, assertion, provisioning, idp-initiated, replay, signature-wrapping]
status: draft
updated: 2026-12-15
---

# Квиз: sSO и федерация

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что такое SSO?

- A) общий пароль
- B) один токен навсегда
- C) один вход, доверие многих приложений к подтверждению IdP
- D) шифрование трафика

<details><summary>Ответ</summary>

**C.** У каждого приложения своя сессия.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Какой формат у SAML-утверждения?

- A) XML
- B) JSON
- C) бинарный
- D) YAML

<details><summary>Ответ</summary>

**A.** OIDC использует JWT.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Какие роли в SAML?

- A) клиент и сервер
- B) издатель и подписчик
- C) админ и пользователь
- D) принципал, IdP и SP

<details><summary>Ответ</summary>

**D.** Принципал — пользователь.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Для чего SCIM?

- A) для входа
- B) для жизненного цикла учётных записей
- C) для шифрования
- D) для обнаружения

<details><summary>Ответ</summary>

**B.** Вход — SAML/OIDC.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟢 Какие пути у SCIM?

- A) `/login`, `/logout`
- B) `/token`, `/jwks`
- C) `/Users`, `/Groups`
- D) `/saml`, `/sso`

<details><summary>Ответ</summary>

**C.** Медиатип — `application/scim+json`.
→ [Базовая](basics.ru.md)

</details>

## 6. 🟡 Что проверка `Audience` защищает?

- A) от медленных ответов
- B) от использования утверждения для другого SP
- C) от XXE
- D) от шифрования

<details><summary>Ответ</summary>

**B.** Проверено: `wrong audience`.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Как защититься от повтора утверждения?

- A) ничем
- B) увеличить окно
- C) убрать подпись
- D) хранить `ID` до конца окна и отвергать повторы

<details><summary>Ответ</summary>

**D.** Проверено: `replayed assertion`.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Чем рискованнее IdP-initiated вход?

- A) нет привязки к запросу SP
- B) он медленнее
- C) он не использует подпись
- D) он требует SCIM

<details><summary>Ответ</summary>

**A.** Поэтому предпочитают SP-initiated.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Когда выбирают SAML вместо OIDC?

- A) всегда
- B) никогда
- C) когда приложение умеет только SAML
- D) для мобильных приложений

<details><summary>Ответ</summary>

**C.** Новые системы чаще OIDC.
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🟡 Что делает PATCH в SCIM?

- A) заменяет всё
- B) изменяет атрибуты операциями add/remove/replace
- C) удаляет сервер
- D) выдаёт токен

<details><summary>Ответ</summary>

**B.** Для сервера PATCH необязателен.
→ [Продвинутая](advanced.ru.md)

</details>

## 11. 🔴 Что такое XML signature wrapping?

- A) шифрование подписи
- B) сжатие XML
- C) замена ключей
- D) подпись валидна, а читается другой неподписанный элемент

<details><summary>Ответ</summary>

**D.** Берите данные только из подписанного фрагмента.
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Почему отключения пользователя в IdP недостаточно?

- A) учётная запись и сессии в приложении остаются
- B) IdP не умеет отключать
- C) токены шифруются
- D) SCIM запрещает

<details><summary>Ответ</summary>

**A.** Нужны SCIM и завершение сессий.
→ [Экспертная](expert.ru.md)

</details>
