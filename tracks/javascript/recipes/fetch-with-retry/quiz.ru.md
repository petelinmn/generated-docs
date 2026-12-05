---
title: "Квиз: Fetch с повторами"
lang: ru
track: javascript
kind: recipe
doc: quiz
slug: fetch-with-retry
part: 2
tags: [fetch,retry,backoff,timeout,idempotency,abort-signal]
versions: "Node.js 24"
status: draft
updated: 2026-12-04
---

# Квиз: Fetch с повторами

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что делает `fetch` при статусе 503?

- A) Возвращает `null`
- B) Возвращает ответ, `res.ok === false`
- C) Бросает исключение
- D) Повторяет сам

<details><summary>Ответ</summary>

**B.** Исключение — только при сетевом сбое.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как ограничить время запроса?

- A) `setTimeout` вокруг `fetch` без отмены
- B) Никак
- C) `signal: AbortSignal.timeout(ms)`
- D) `timeout: ms` в `fetch`

<details><summary>Ответ</summary>

**C.** Без отмены запрос останется висеть.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Какая ошибка при таймауте?

- A) `RangeError`
- B) `SyntaxError`
- C) `EvalError`
- D) `TimeoutError`

<details><summary>Ответ</summary>

**D.** Имя ошибки удобно проверять при повторе.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Какие ошибки не стоит повторять?

- A) 404 и 400
- B) 503
- C) 502
- D) Сетевые сбои

<details><summary>Ответ</summary>

**A.** Клиентские ошибки повтор не исправит.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что даёт jitter?

- A) Ничего
- B) Разносит повторы разных клиентов во времени
- C) Ускоряет запрос
- D) Сжимает ответ

<details><summary>Ответ</summary>

**B.** Без него сбойные клиенты повторяют синхронно.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что важнее: `Retry-After` или своя пауза?

- A) Случайный выбор
- B) Нет разницы
- C) `Retry-After` сервера (с потолком)
- D) Своя пауза

<details><summary>Ответ</summary>

**C.** Сервер знает, когда будет готов.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Как объединить отмену пользователя и таймаут?

- A) `Promise.all`
- B) Два `fetch`
- C) Нельзя
- D) `AbortSignal.any`

<details><summary>Ответ</summary>

**D.** Срабатывает первый из сигналов.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Когда безопасно повторять POST?

- A) С ключом идемпотентности
- B) Всегда
- C) Никогда
- D) Только при 404

<details><summary>Ответ</summary>

**A.** Иначе возможны дубликаты.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что такое retry storm?

- A) Сжатие трафика
- B) Лавина повторов на нескольких уровнях
- C) Ошибка DNS
- D) Тип таймаута

<details><summary>Ответ</summary>

**B.** 3×3×3 = 27 запросов вместо одного.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что делает circuit breaker?

- A) Кэширует ответы
- B) Шифрует запросы
- C) Временно прекращает вызовы к сбойному сервису
- D) Увеличивает число попыток

<details><summary>Ответ</summary>

**C.** Даёт сервису время восстановиться.
→ [Экспертная теория](expert.ru.md)

</details>
