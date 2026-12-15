---
title: "Квиз: атаки на OAuth и защита"
lang: ru
track: identity
kind: module
doc: quiz
slug: 13-oauth-attacks-and-defences
part: 3
tags: [oauth-attacks, redirect-uri, code-interception, pkce-downgrade, login-csrf, mix-up, token-leakage, rfc-9700, rfc-9207, sender-constrained-tokens]
status: draft
updated: 2026-12-15
---

# Квиз: атаки на OAuth и защита

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Почему префиксное сравнение `redirect_uri` опасно?

- A) оно медленное
- B) допускает адреса атакующего с тем же началом
- C) оно шифрует код
- D) оно требует PKCE

<details><summary>Ответ</summary>

**B.** Проверено: prefix match → `ATTACK SUCCEEDS`.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что защищает от обмена перехваченного кода?

- A) `state`
- B) `nonce`
- C) CORS
- D) PKCE

<details><summary>Ответ</summary>

**D.** Вор без верификатора: `PKCE mismatch`.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 От чего защищает `state`?

- A) login CSRF
- B) перехвата токена
- C) подбора пароля
- D) XSS

<details><summary>Ответ</summary>

**A.** Проверка при возврате: `state mismatch`.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что делает атакующий при понижении PKCE?

- A) подбирает верификатор
- B) меняет `state`
- C) убирает `code_challenge` из запроса
- D) меняет ключ

<details><summary>Ответ</summary>

**C.** Сервер должен требовать PKCE.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟢 Какой документ — основной источник рекомендаций по безопасности OAuth?

- A) RFC 2616
- B) RFC 9700
- C) RFC 1918
- D) RFC 791

<details><summary>Ответ</summary>

**B.** Best Current Practice.
→ [Базовая](basics.ru.md)

</details>

## 6. 🟡 Достаточно ли клиенту использовать PKCE?

- A) да
- B) да, для SPA
- C) нет, сервер должен требовать PKCE
- D) нет, нужен TLS 1.0

<details><summary>Ответ</summary>

**C.** Иначе возможно понижение.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Как открытый редирект в клиенте вредит OAuth?

- A) позволяет вывести код с доверенного адреса
- B) ускоряет вход
- C) отключает `state`
- D) меняет `aud`

<details><summary>Ответ</summary>

**A.** Перенаправляйте только внутрь приложения.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что нужно сделать с кодом после первой попытки обмена?

- A) оставить
- B) продлить
- C) передать клиенту
- D) удалить, даже при неудаче

<details><summary>Ответ</summary>

**D.** Иначе возможен перебор верификатора.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Как защититься от mix-up?

- A) длиннее секрет
- B) отдельные настройки провайдера и сверка `iss`
- C) короче токен
- D) отключить HTTPS

<details><summary>Ответ</summary>

**B.** Параметр `iss` по RFC 9207.
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🟡 Почему шаблон `*` в `redirect_uri` плох?

- A) он медленный
- B) он не поддерживается
- C) повторяет ошибку префикса
- D) он требует секрета

<details><summary>Ответ</summary>

**C.** Регистрируйте точные адреса.
→ [Продвинутая](advanced.ru.md)

</details>

## 11. 🔴 Что ограничивает ущерб от украденного токена?

- A) длинный срок
- B) отсутствие `aud`
- C) публичный секрет
- D) короткий срок, `aud`, привязка к отправителю

<details><summary>Ответ</summary>

**D.** Плюс ротация refresh.
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Почему токены в URL опасны?

- A) попадают в историю, журналы и `Referer`
- B) слишком длинные
- C) не подписаны
- D) не работают с HTTPS

<details><summary>Ответ</summary>

**A.** Поэтому не используют implicit.
→ [Экспертная](expert.ru.md)

</details>
