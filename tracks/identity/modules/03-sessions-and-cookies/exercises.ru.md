---
title: "Упражнения: сессии и cookie"
lang: ru
track: identity
kind: module
doc: exercises
slug: 03-sessions-and-cookies
part: 1
tags: [sessions, cookies, session-fixation, samesite, httponly, secure-cookie, logout, timeouts]
status: draft
updated: 2026-12-15
---

# Упражнения: сессии и cookie

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Фиксация на модели

Запустите модель сессий с `rotate=False` и с `rotate=True`. В каком случае украденный анонимный идентификатор даёт доступ к сессии Ada?

<details><summary>Подсказка</summary>

Сравните идентификатор до и после входа.

</details>

<details><summary>Решение</summary>

При `rotate=False` идентификатор тот же (`True ada`), и атакующий владеет сессией. При `rotate=True` старый идентификатор мёртв (`get` вернул `None`), у Ada новый.

</details>

## 2. Правильная cookie

Напишите заголовок `Set-Cookie` для сессии на 8 часов: префикс `__Host-`, все защитные атрибуты, явный `SameSite=Lax`.

<details><summary>Подсказка</summary>

Нужны `Secure`, `Path=/`, без `Domain`.

</details>

<details><summary>Решение</summary>

```text
Set-Cookie: __Host-sid=<id>; HttpOnly; Max-Age=28800; Path=/; SameSite=Lax; Secure
```

В ASP.NET Core: `HttpOnly = true, Secure = true, SameSite = Lax, Path = "/", MaxAge = 8 ч`.

</details>

## 3. Таймауты

Сессия создана в момент 0 с бездействием 900 и абсолютом 28800. Жива ли она в моменты 800, 1701 (после запроса в 800) и 29000 (при запросах каждые 600 с)?

<details><summary>Подсказка</summary>

Проверяйте и бездействие, и возраст.

</details>

<details><summary>Решение</summary>

800: жива. 1701: прошло 901 с после запроса в 800 — удалена. 29000: возраст 29000 > 28800 — истекла, несмотря на активность.

</details>

## 4. Проверка кода

В коде `Response.Cookies.Append("sid", id)` и `localStorage.setItem("sid", id)` укажите все проблемы.

<details><summary>Подсказка</summary>

Атрибуты, префикс, место хранения.

</details>

<details><summary>Решение</summary>

Нет `Secure`, `HttpOnly`, `SameSite`, префикса `__Host-`; идентификатор дублируется в `localStorage`, где его прочтёт любой скрипт. Оставить одну cookie с `HttpOnly`.

</details>
