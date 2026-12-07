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
updated: 2026-12-07
---

# Квиз: 11 · Свои операторы и устройство

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `source$.pipe(map(f))` меняет `source$`?

- A) Только для `Subject`
- B) Нет, возвращает новый
- C) Да
- D) Только после подписки

<details><summary>Ответ</summary>

**B.** Неизменяемость.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Тип оператора, не меняющего тип значений:

- A) `Subject<T>`
- B) `Subscription`
- C) `MonoTypeOperatorFunction<T>`
- D) `Observer<T>`

<details><summary>Ответ</summary>

**C.** По названию.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 `let i = 0` снаружи `map` в фабрике оператора, две подписки:

- A) У каждой свой
- B) Ошибка типов
- C) Сбрасывается сам
- D) Счётчик общий

<details><summary>Ответ</summary>

**D.** Создан один раз.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 Что нужно вернуть из `new Observable` с `setInterval`?

- A) Функцию с `clearInterval`
- B) Идентификатор таймера
- C) `true`
- D) Ничего

<details><summary>Ответ</summary>

**A.** Teardown.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Синхронный цикл в `new Observable` и `take(2)`:

- A) Вернёт 2 значения и прервётся
- B) Цикл продолжится без проверки `closed`
- C) Остановится сам
- D) Бросит исключение

<details><summary>Ответ</summary>

**B.** JavaScript не прерывает функцию.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🔴 `a$.pipe(A, B).subscribe()`: кто подписывается первым?

- A) Источник
- B) Одновременно
- C) B
- D) A

<details><summary>Ответ</summary>

**C.** Снизу вверх.
→ [Экспертная теория](expert.ru.md)

</details>

## 7. 🔴 Источник в 10 раз быстрее потребителя с `concatMap`:

- A) Источник замедляется
- B) Значения теряются
- C) Ошибка
- D) Растёт очередь

<details><summary>Ответ</summary>

**D.** Нет обратного давления.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 Что вытягивает значения по запросу потребителя?

- A) Асинхронный генератор с `for await`
- B) `interval`
- C) `Subject`
- D) `fromEvent`

<details><summary>Ответ</summary>

**A.** Pull-модель.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Исключение в `next` подписчика попадёт:

- A) Никуда
- B) В глобальный обработчик
- C) В его же `error`
- D) В `complete`

<details><summary>Ответ</summary>

**B.** Не входит в поток.
→ [Экспертная теория](expert.ru.md)

</details>
