---
title: "Квиз: 02 · Создание потоков"
lang: ru
track: rxjs
kind: module
doc: quiz
slug: 02-creation
part: 1
tags: [rxjs, observables, creation-functions, events]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# Квиз: 02 · Создание потоков

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `of([1, 2, 3])` вызовет `next`:

- A) Шесть раз
- B) Один раз
- C) Три раза
- D) Ни разу

<details><summary>Ответ</summary>

**B.** Массив — одно значение.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `from('hi')` отдаёт:

- A) Ошибку
- B) Ничего
- C) `h`, затем `i`
- D) `hi`

<details><summary>Ответ</summary>

**C.** Строка итерируема.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Клик до подписки на `fromEvent`:

- A) Буферизуется
- B) Приходит при подписке
- C) Вызывает ошибку
- D) Теряется

<details><summary>Ответ</summary>

**D.** Слушателя ещё нет.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 `of(config)` после изменения переменной отдаст:

- A) Старое значение
- B) Новое
- C) `undefined`
- D) Оба

<details><summary>Ответ</summary>

**A.** Аргумент вычислен при создании.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Две подписки на `defer(() => request())`:

- A) Ошибка
- B) Два запроса
- C) Один запрос
- D) Ни одного

<details><summary>Ответ</summary>

**B.** Фабрика вызывается на каждую.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Отписка от `fromFetch` до ответа:

- A) Повторяет запрос
- B) Завершает поток значением
- C) Прерывает запрос
- D) Ничего не делает

<details><summary>Ответ</summary>

**C.** Используется `AbortController`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 `timer(0, 150).pipe(take(2))` отдаёт значения в моменты:

- A) 150 и 300 мс
- B) 0 и 0 мс
- C) 150 и 150 мс
- D) 0 и 150 мс

<details><summary>Ответ</summary>

**D.** Сначала задержка 0.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 `range(5, 3)` отдаёт:

- A) 5 6 7
- B) 5 4 3
- C) Ничего
- D) 3 4 5

<details><summary>Ответ</summary>

**A.** Начало и количество.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 `iif(c, from(request()), of(1))`: когда выполнится `request()`?

- A) Никогда
- B) При создании, всегда
- C) Только если `c` истинно
- D) При подписке

<details><summary>Ответ</summary>

**B.** Аргументы вычисляются заранее.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Повторная подписка на `from(generator())`:

- A) Выбросит ошибку
- B) Получит последнее
- C) Не получит значений
- D) Получит все заново

<details><summary>Ответ</summary>

**C.** Итератор уже израсходован.
→ [Экспертная теория](expert.ru.md)

</details>
