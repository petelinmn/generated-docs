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
updated: 2026-12-08
---

# Квиз: 04 · Операторы времени

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Значения в 0, 100, 200 мс, дальше тишина. `debounceTime(300)` отдаст:

- A) Ничего
- B) Третье в 500 мс
- C) Первое в 300 мс
- D) Все три с задержкой

<details><summary>Ответ</summary>

**B.** 300 мс после последнего.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Те же значения и `throttleTime(300)`:

- A) Все
- B) Первое и последнее
- C) Только первое
- D) Только последнее

<details><summary>Ответ</summary>

**C.** Остальные попали в закрытый интервал.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Для поиска по мере ввода подходит:

- A) `delay`
- B) `bufferCount`
- C) `timestamp`
- D) `debounceTime`

<details><summary>Ответ</summary>

**D.** Запрос после паузы в наборе.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 `debounceTime(300)` на потоке с интервалом 100 мс без остановки:

- A) Не выдаст ничего
- B) Каждое третье
- C) Раз в 300 мс
- D) Ошибку

<details><summary>Ответ</summary>

**A.** Паузы не наступает.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `delay(1000)` и ошибка источника:

- A) Превращается в значение
- B) Ошибка проходит сразу
- C) Задерживается на 1 с
- D) Теряется

<details><summary>Ответ</summary>

**B.** Задерживаются только значения.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `timeout({ each: 400 })` при паузе 500 мс:

- A) Завершение
- B) Повтор
- C) Ошибка `TimeoutError`
- D) Пропуск значения

<details><summary>Ответ</summary>

**C.** Пауза больше предела.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что отдаёт `bufferTime(400)`, если в интервале не было значений?

- A) Ничего
- B) `null`
- C) Прошлый буфер
- D) Пустой массив

<details><summary>Ответ</summary>

**D.** Буфер закрывается по часам.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 `windowTime` отдаёт:

- A) Объекты `Observable`
- B) Массивы
- C) Значения
- D) Промисы

<details><summary>Ответ</summary>

**A.** Их нужно развернуть.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Какой оператор отсчитывает интервалы независимо от значений?

- A) `auditTime`
- B) `sampleTime`
- C) `debounceTime`
- D) `throttleTime`

<details><summary>Ответ</summary>

**B.** Часы идут с подписки.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Зачем операторы времени принимают планировщик?

- A) Чтобы кешировать значения
- B) Чтобы повторять при ошибке
- C) Чтобы подменять часы, например в тестах
- D) Чтобы выполняться в другом потоке ОС

<details><summary>Ответ</summary>

**C.** Время становится управляемым.
→ [Экспертная теория](expert.ru.md)

</details>
