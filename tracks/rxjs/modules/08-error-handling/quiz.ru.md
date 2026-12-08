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
updated: 2026-12-08
---

# Квиз: 08 · Обработка ошибок

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `of(1,2,3)` с исключением на 2 выдаст:

- A) Только ошибку
- B) 1 и ошибку
- C) 1, 3 и ошибку
- D) 1, ошибку и `complete`

<details><summary>Ответ</summary>

**B.** Ошибка терминальна.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `catchError(() => EMPTY)` даёт:

- A) `undefined` и `complete`
- B) Зависший поток
- C) Только `complete`
- D) `error`

<details><summary>Ответ</summary>

**C.** `EMPTY` сразу завершается.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 `try/catch` вокруг `subscribe` без обработчика `error`:

- A) Поймает
- B) Поймает только синхронную
- C) Вызовет `complete`
- D) Не поймает ошибку

<details><summary>Ответ</summary>

**D.** Перевыбрасывается позже.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 `catchError(...)`, затем `retry(2)`:

- A) Повторов не будет
- B) Будет два повтора
- C) Три повтора
- D) Ошибка компиляции

<details><summary>Ответ</summary>

**A.** Ошибка уже заменена.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `retry({count: 3, delay: (e, n) => timer(100 * 2 ** (n - 1))})`, паузы:

- A) 0, 100, 200
- B) 100, 200, 400
- C) 100, 100, 100
- D) 200, 400, 800

<details><summary>Ответ</summary>

**B.** `retryCount` начинается с 1.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `timeout({ first: 200 })` при ответе через 500 мс:

- A) `complete` без значения
- B) Повтор запроса
- C) Ошибка `TimeoutError` через 200 мс
- D) Значение придёт позже

<details><summary>Ответ</summary>

**C.** Предел превышен.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Повторять ли `POST`, создающий заказ?

- A) Всегда
- B) Достаточно `finalize`
- C) Достаточно `timeout`
- D) Только при идемпотентности

<details><summary>Ответ</summary>

**D.** Иначе дубли.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 `repeat(3)` над `of(1)` выдаст:

- A) 1 три раза
- B) 1 четыре раза
- C) 1 один раз
- D) Бесконечно

<details><summary>Ответ</summary>

**A.** `count` — всего подписок.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 `catchError((e, caught) => caught)` при постоянной ошибке:

- A) Завершение
- B) Бесконечные повторы
- C) Один повтор
- D) Ошибка дальше

<details><summary>Ответ</summary>

**B.** `caught` — тот же поток.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Где окажется ошибка после `materialize`?

- A) Потеряется
- B) В `finalize`
- C) В `next` как уведомление
- D) В `error`

<details><summary>Ответ</summary>

**C.** Уведомление-значение.
→ [Экспертная теория](expert.ru.md)

</details>
