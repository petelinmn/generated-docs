---
title: "Квиз: 11 · Свои операторы и устройство"
lang: ru
track: rxjs
kind: module
doc: quiz
slug: 11-custom-operators
part: 3
tags: [rxjs, operators, internals, backpressure]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# Квиз: 11 · Свои операторы и устройство

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Самый простой свой оператор из `map` и `filter`:

- A) `Observable.prototype`
- B) `pipe(map(...), filter(...))`
- C) `new Subject()`
- D) Наследник `Observable`

<details><summary>Ответ</summary>

**B.** Композиция.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `source$.pipe(map(f))` меняет `source$`?

- A) Только после подписки
- B) Только для `Subject`
- C) Нет, возвращает новый
- D) Да

<details><summary>Ответ</summary>

**C.** Неизменяемость.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Тип оператора, не меняющего тип значений:

- A) `Observer<T>`
- B) `Subject<T>`
- C) `Subscription`
- D) `MonoTypeOperatorFunction<T>`

<details><summary>Ответ</summary>

**D.** По названию.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 `let i = 0` снаружи `map` в фабрике оператора, две подписки:

- A) Счётчик общий
- B) У каждой свой
- C) Ошибка типов
- D) Сбрасывается сам

<details><summary>Ответ</summary>

**A.** Создан один раз.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Что нужно вернуть из `new Observable` с `setInterval`?

- A) Ничего
- B) Функцию с `clearInterval`
- C) Идентификатор таймера
- D) `true`

<details><summary>Ответ</summary>

**B.** Teardown.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Синхронный цикл в `new Observable` и `take(2)`:

- A) Бросит исключение
- B) Вернёт 2 значения и прервётся
- C) Цикл продолжится без проверки `closed`
- D) Остановится сам

<details><summary>Ответ</summary>

**C.** JavaScript не прерывает функцию.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 `a$.pipe(A, B).subscribe()`: кто подписывается первым?

- A) A
- B) Источник
- C) Одновременно
- D) B

<details><summary>Ответ</summary>

**D.** Снизу вверх.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 Источник в 10 раз быстрее потребителя с `concatMap`:

- A) Растёт очередь
- B) Источник замедляется
- C) Значения теряются
- D) Ошибка

<details><summary>Ответ</summary>

**A.** Нет обратного давления.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Что вытягивает значения по запросу потребителя?

- A) `fromEvent`
- B) Асинхронный генератор с `for await`
- C) `interval`
- D) `Subject`

<details><summary>Ответ</summary>

**B.** Pull-модель.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Исключение в `next` подписчика попадёт:

- A) В `complete`
- B) Никуда
- C) В глобальный обработчик
- D) В его же `error`

<details><summary>Ответ</summary>

**C.** Не входит в поток.
→ [Экспертная теория](expert.ru.md)

</details>
