---
title: "Квиз: Типизированный API-клиент"
lang: ru
track: typescript
kind: recipe
doc: quiz
slug: typed-api-client
part: 2
tags: [api-client,fetch,zod,validation,abort-signal,retry,typescript]
versions: "zod 4.6.7, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Квиз: Типизированный API-клиент

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какой тип возвращает `res.json()`?

- A) `string`
- B) `any`
- C) `unknown`
- D) `object`

<details><summary>Ответ</summary>

**B.** Поэтому нужна схема.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что даёт `schema.parse(value)`?

- A) `null` при ошибке
- B) Промис
- C) Значение с точным типом или `ZodError`
- D) Всегда `any`

<details><summary>Ответ</summary>

**C.** Проверка на границе.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Бросает ли `fetch` исключение при ответе 404?

- A) Да всегда
- B) Только на 500
- C) Только для POST
- D) Нет, нужно проверить `res.ok`

<details><summary>Ответ</summary>

**D.** Исключение — только на сетевых ошибках.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Как задать тайм-аут для `fetch`?

- A) `signal: AbortSignal.timeout(ms)`
- B) `timeout: ms`
- C) `setTimeout` вокруг `await`
- D) Нельзя

<details><summary>Ответ</summary>

**A.** Ошибка — `TimeoutError`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Зачем разные классы ошибок?

- A) Незачем
- B) Чтобы различать статус, форму и таймаут
- C) Для скорости
- D) Так требует `fetch`

<details><summary>Ответ</summary>

**B.** Решения о повторе зависят от причины.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Как тип результата выводится из схемы в параметре `S extends z.ZodType`?

- A) `ReturnType<S>`
- B) `keyof S`
- C) `z.output<S>`
- D) `S`

<details><summary>Ответ</summary>

**C.** Тип данных после разбора.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что произойдёт без проверки `res.ok` для ответа 404 с телом ошибки?

- A) Придёт исключение `HttpError`
- B) Вернётся `undefined`
- C) Ничего
- D) Тело разберётся схемой успеха и даст неверную форму

<details><summary>Ответ</summary>

**D.** Сообщение вводит в заблуждение.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Какие запросы безопасно повторять?

- A) Идемпотентные, например `GET`
- B) Любые
- C) Только `POST`
- D) Никакие

<details><summary>Ответ</summary>

**A.** И с ограничением числа попыток.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что даёт реестр эндпоинтов в типах?

- A) Ничего
- B) Типизированные аргументы пути и результат по имени
- C) Автоматические повторы
- D) Кэш

<details><summary>Ответ</summary>

**B.** `Parameters<Endpoints[K]["path"]>`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что нужно добавить к простому повтору в реальной системе?

- A) Повтор для `POST`
- B) Ничего
- C) Задержку с ростом, джиттер, `Retry-After`, общий дедлайн
- D) Больше попыток

<details><summary>Ответ</summary>

**C.** Иначе повторы усугубят перегрузку.
→ [Экспертная теория](expert.ru.md)

</details>
