---
title: "Квиз: 08 · Обработка ошибок"
lang: ru
track: rxjs
kind: module
doc: quiz
slug: 08-error-handling
part: 2
tags: [rxjs, error-handling, retry]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Квиз: 08 · Обработка ошибок

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `catchError(() => EMPTY)` даёт:

- A) Зависший поток
- B) Только `complete`
- C) `error`
- D) `undefined` и `complete`

<details><summary>Ответ</summary>

**B.** `EMPTY` сразу завершается.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `try/catch` вокруг `subscribe` без обработчика `error`:

- A) Поймает только синхронную
- B) Вызовет `complete`
- C) Не поймает ошибку
- D) Поймает

<details><summary>Ответ</summary>

**C.** Перевыбрасывается позже.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 `catchError(...)`, затем `retry(2)`:

- A) Будет два повтора
- B) Три повтора
- C) Ошибка компиляции
- D) Повторов не будет

<details><summary>Ответ</summary>

**D.** Ошибка уже заменена.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 `retry({count: 3, delay: (e, n) => timer(100 * 2 ** (n - 1))})`, паузы:

- A) 100, 200, 400
- B) 100, 100, 100
- C) 200, 400, 800
- D) 0, 100, 200

<details><summary>Ответ</summary>

**A.** `retryCount` начинается с 1.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `timeout({ first: 200 })` при ответе через 500 мс:

- A) Повтор запроса
- B) Ошибка `TimeoutError` через 200 мс
- C) Значение придёт позже
- D) `complete` без значения

<details><summary>Ответ</summary>

**B.** Предел превышен.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Повторять ли `POST`, создающий заказ?

- A) Достаточно `finalize`
- B) Достаточно `timeout`
- C) Только при идемпотентности
- D) Всегда

<details><summary>Ответ</summary>

**C.** Иначе дубли.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 `repeat(3)` над `of(1)` выдаст:

- A) 1 четыре раза
- B) 1 один раз
- C) Бесконечно
- D) 1 три раза

<details><summary>Ответ</summary>

**D.** `count` — всего подписок.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 `catchError((e, caught) => caught)` при постоянной ошибке:

- A) Бесконечные повторы
- B) Один повтор
- C) Ошибка дальше
- D) Завершение

<details><summary>Ответ</summary>

**A.** `caught` — тот же поток.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Где окажется ошибка после `materialize`?

- A) В `finalize`
- B) В `next` как уведомление
- C) В `error`
- D) Потеряется

<details><summary>Ответ</summary>

**B.** Уведомление-значение.
→ [Экспертная теория](expert.ru.md)

</details>
