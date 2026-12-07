---
title: "Квиз: 04 · Операторы времени"
lang: ru
track: rxjs
kind: module
doc: quiz
slug: 04-time-operators
part: 1
tags: [rxjs, operators, debounce, throttling, timeouts]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Квиз: 04 · Операторы времени

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Те же значения и `throttleTime(300)`:

- A) Первое и последнее
- B) Только первое
- C) Только последнее
- D) Все

<details><summary>Ответ</summary>

**B.** Остальные попали в закрытый интервал.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Для поиска по мере ввода подходит:

- A) `bufferCount`
- B) `timestamp`
- C) `debounceTime`
- D) `delay`

<details><summary>Ответ</summary>

**C.** Запрос после паузы в наборе.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 `debounceTime(300)` на потоке с интервалом 100 мс без остановки:

- A) Каждое третье
- B) Раз в 300 мс
- C) Ошибку
- D) Не выдаст ничего

<details><summary>Ответ</summary>

**D.** Паузы не наступает.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 `delay(1000)` и ошибка источника:

- A) Ошибка проходит сразу
- B) Задерживается на 1 с
- C) Теряется
- D) Превращается в значение

<details><summary>Ответ</summary>

**A.** Задерживаются только значения.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `timeout({ each: 400 })` при паузе 500 мс:

- A) Повтор
- B) Ошибка `TimeoutError`
- C) Пропуск значения
- D) Завершение

<details><summary>Ответ</summary>

**B.** Пауза больше предела.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что отдаёт `bufferTime(400)`, если в интервале не было значений?

- A) `null`
- B) Прошлый буфер
- C) Пустой массив
- D) Ничего

<details><summary>Ответ</summary>

**C.** Буфер закрывается по часам.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 `windowTime` отдаёт:

- A) Массивы
- B) Значения
- C) Промисы
- D) Объекты `Observable`

<details><summary>Ответ</summary>

**D.** Их нужно развернуть.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 Какой оператор отсчитывает интервалы независимо от значений?

- A) `sampleTime`
- B) `debounceTime`
- C) `throttleTime`
- D) `auditTime`

<details><summary>Ответ</summary>

**A.** Часы идут с подписки.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Зачем операторы времени принимают планировщик?

- A) Чтобы повторять при ошибке
- B) Чтобы подменять часы, например в тестах
- C) Чтобы выполняться в другом потоке ОС
- D) Чтобы кешировать значения

<details><summary>Ответ</summary>

**B.** Время становится управляемым.
→ [Экспертная теория](expert.ru.md)

</details>
