---
title: "Квиз: Кэш и service worker"
lang: ru
track: web-platform
kind: module
doc: quiz
slug: 16-caching-and-service-workers
part: 3
tags: [web-platform, http-caching, service-worker, cache-api, offline, pwa]
versions: "RFC 9111, Service Workers; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Квиз: Кэш и service worker

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что значит `max-age=60`?

- A) удалить через 60 с
- B) 60 с ответ считается свежим
- C) повторять запрос каждые 60 с
- D) ждать ответа 60 с

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что делать с HTML?

<details><summary>Ответ</summary>

`no-cache`.

</details>

## 3. 🟢 Где работает service worker?

<details><summary>Ответ</summary>

По HTTPS и на `localhost`.

</details>

## 4. 🟢 Что даст `immutable` с хешем в имени?

<details><summary>Ответ</summary>

Никаких повторных проверок.

</details>

## 5. 🟡 Какой статус увидит `fetch` при ревалидации 304?

<details><summary>Ответ</summary>

200 с телом из кэша.

</details>

## 6. 🟡 Что увидит пользователь при «сначала кэш» после изменения цены?

<details><summary>Ответ</summary>

Старую цену.

</details>

## 7. 🟡 Выберите верное

- [ ] A) `no-cache` запрещает хранение.
- [ ] B) `private` запрещает общие кэши.
- [ ] C) Worker сохраняет глобальные переменные всегда.
- [ ] D) Для офлайна нужно заранее положить ресурсы.

<details><summary>Ответ</summary>

**B, D.**

</details>

## 8. 🟡 Найдите ошибку: `cache.put(req, res); return res;`

<details><summary>Ответ</summary>

Нужен `res.clone()`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему новый `sw.js` не действует сразу?

<details><summary>Ответ</summary>

Ждёт закрытия управляемых страниц.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Выпущен worker с ошибкой. Что делать?

<details><summary>Ключевые пункты ответа</summary>

- выпустить «пустой» worker с `skipWaiting`, очисткой кэшей и отменой регистрации;
- не кэшировать `sw.js` надолго.

</details>
