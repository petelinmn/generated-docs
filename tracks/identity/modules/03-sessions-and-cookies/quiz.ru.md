---
title: "Квиз: сессии и cookie"
lang: ru
track: identity
kind: module
doc: quiz
slug: 03-sessions-and-cookies
part: 1
tags: [sessions, cookies, session-fixation, samesite, httponly, secure-cookie, logout, timeouts]
status: draft
updated: 2026-12-15
---

# Квиз: сессии и cookie

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что клиент хранит при серверной сессии?

- A) все данные пользователя
- B) случайный идентификатор в cookie
- C) пароль
- D) подписанный профиль

<details><summary>Ответ</summary>

**B.** Состояние остаётся на сервере.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Какой атрибут скрывает cookie от `document.cookie`?

- A) `Secure`
- B) `SameSite`
- C) `Path`
- D) `HttpOnly`

<details><summary>Ответ</summary>

**D.** Это затрудняет кражу через XSS.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что требует префикс `__Host-`?

- A) `Secure`, `Path=/`, без `Domain`
- B) только `HttpOnly`
- C) только `SameSite=None`
- D) домен второго уровня

<details><summary>Ответ</summary>

**A.** Cookie привязана к одному узлу.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что выдаст `Cookies.Append("theme", "dark")` без параметров в ASP.NET Core?

- A) cookie с `Secure; HttpOnly`
- B) cookie с `SameSite=Strict`
- C) cookie без `Secure`, `HttpOnly` и `SameSite`
- D) ошибку

<details><summary>Ответ</summary>

**C.** `theme=dark; path=/`.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟢 Сколько бит у `token_urlsafe(32)`?

- A) 128
- B) 256
- C) 32
- D) 64

<details><summary>Ответ</summary>

**B.** 32 байта = 256 бит; 43 символа.
→ [Базовая](basics.ru.md)

</details>

## 6. 🟡 Что нужно сделать после входа, чтобы исключить фиксацию?

- A) удалить cookie
- B) сменить пароль
- C) увеличить Max-Age
- D) выдать новый идентификатор сессии

<details><summary>Ответ</summary>

**D.** Старый идентификатор уничтожается.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что покажет `get` для идентификатора, который сервер не выдавал?

- A) `None`
- B) новую сессию
- C) ошибку 500
- D) сессию администратора

<details><summary>Ответ</summary>

**A.** Неизвестные идентификаторы не принимаются.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Зачем нужен абсолютный таймаут?

- A) чтобы ускорить вход
- B) чтобы шифровать cookie
- C) чтобы активность не продлевала сессию бесконечно
- D) чтобы менять пароль

<details><summary>Ответ</summary>

**C.** Модель: сессия истекла через 28900 с, хотя её использовали.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Где OWASP советует не хранить идентификаторы и токены?

- A) в cookie с `HttpOnly`
- B) в `localStorage` и `sessionStorage`
- C) в серверном хранилище
- D) в памяти сервера

<details><summary>Ответ</summary>

**B.** Любой скрипт страницы их прочитает.
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🟡 Что должен сделать выход минимум?

- A) очистить историю браузера
- B) перезагрузить страницу
- C) изменить `SameSite`
- D) удалить сессию на сервере

<details><summary>Ответ</summary>

**D.** Очистка cookie — только дополнение.
→ [Продвинутая](advanced.ru.md)

</details>

## 11. 🔴 Почему `Domain=example.com` опасен?

- A) cookie уходит всем поддоменам, включая недоверенные
- B) cookie перестаёт работать
- C) браузер отбрасывает её
- D) она теряет `Secure`

<details><summary>Ответ</summary>

**A.** Без `Domain` cookie принадлежит одному узлу.
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Что проект RFC 6265bis говорит о `Path`?

- A) это граница безопасности
- B) это обязательный атрибут
- C) на него нельзя полагаться для безопасности
- D) он шифрует cookie

<details><summary>Ответ</summary>

**C.** Скрипты того же источника могут читать cookie.
→ [Экспертная](expert.ru.md)

</details>
