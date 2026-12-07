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
updated: 2026-12-07
---

# Квиз: 02 · Создание потоков

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `from('hi')` отдаёт:

- A) Ничего
- B) `h`, затем `i`
- C) `hi`
- D) Ошибку

<details><summary>Ответ</summary>

**B.** Строка итерируема.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Клик до подписки на `fromEvent`:

- A) Приходит при подписке
- B) Вызывает ошибку
- C) Теряется
- D) Буферизуется

<details><summary>Ответ</summary>

**C.** Слушателя ещё нет.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 `of(config)` после изменения переменной отдаст:

- A) Новое
- B) `undefined`
- C) Оба
- D) Старое значение

<details><summary>Ответ</summary>

**D.** Аргумент вычислен при создании.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 Две подписки на `defer(() => request())`:

- A) Два запроса
- B) Один запрос
- C) Ни одного
- D) Ошибка

<details><summary>Ответ</summary>

**A.** Фабрика вызывается на каждую.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Отписка от `fromFetch` до ответа:

- A) Завершает поток значением
- B) Прерывает запрос
- C) Ничего не делает
- D) Повторяет запрос

<details><summary>Ответ</summary>

**B.** Используется `AbortController`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `timer(0, 150).pipe(take(2))` отдаёт значения в моменты:

- A) 0 и 0 мс
- B) 150 и 150 мс
- C) 0 и 150 мс
- D) 150 и 300 мс

<details><summary>Ответ</summary>

**C.** Сначала задержка 0.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 `range(5, 3)` отдаёт:

- A) 5 4 3
- B) Ничего
- C) 3 4 5
- D) 5 6 7

<details><summary>Ответ</summary>

**D.** Начало и количество.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 `iif(c, from(request()), of(1))`: когда выполнится `request()`?

- A) При создании, всегда
- B) Только если `c` истинно
- C) При подписке
- D) Никогда

<details><summary>Ответ</summary>

**A.** Аргументы вычисляются заранее.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Повторная подписка на `from(generator())`:

- A) Получит последнее
- B) Не получит значений
- C) Получит все заново
- D) Выбросит ошибку

<details><summary>Ответ</summary>

**B.** Итератор уже израсходован.
→ [Экспертная теория](expert.ru.md)

</details>
