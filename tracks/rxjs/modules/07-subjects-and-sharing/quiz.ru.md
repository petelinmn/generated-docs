---
title: "Квиз: 07 · Subject и разделение потока"
lang: ru
track: rxjs
kind: module
doc: quiz
slug: 07-subjects-and-sharing
part: 2
tags: [rxjs, subject, multicasting, sharereplay]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Квиз: 07 · Subject и разделение потока

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `new BehaviorSubject('a')`, затем подписка даст:

- A) `a` после `complete`
- B) `a` сразу
- C) Ничего
- D) `undefined`

<details><summary>Ответ</summary>

**B.** Отдаёт текущее.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `AsyncSubject` выдаёт:

- A) Первое значение
- B) Два последних
- C) Последнее значение при завершении
- D) Каждое значение с задержкой

<details><summary>Ответ</summary>

**C.** Только на `complete`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 Два подписчика `http$` без разделения:

- A) Один запрос
- B) Ошибка
- C) Второй получит кэш
- D) Два запроса

<details><summary>Ответ</summary>

**D.** Холодный источник.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 `shareReplay(1)` над `interval`, все отписались:

- A) Интервал продолжает работать
- B) Остановится
- C) Завершится
- D) Выдаст ошибку

<details><summary>Ответ</summary>

**A.** `refCount` по умолчанию `false`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Как дать короткую паузу перед отключением источника?

- A) `bufferSize: ms`
- B) `resetOnRefCountZero: () => timer(ms)`
- C) `delay(ms)`
- D) `debounceTime(ms)`

<details><summary>Ответ</summary>

**B.** Отложенный сброс.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 После `share` источник упал, и подписались снова:

- A) Ничего не придёт
- B) Исключение
- C) Источник запустится заново
- D) Та же ошибка из кэша

<details><summary>Ответ</summary>

**C.** `resetOnError: true`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 `of(1,2).pipe(share())` и две подписки подряд:

- A) Второй не получит ничего
- B) Второй получит 2
- C) Ошибка
- D) Источник выполнится дважды

<details><summary>Ответ</summary>

**D.** Сброс после `complete`.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 Вызов `next` после `unsubscribe()` самого `Subject`:

- A) Бросает `ObjectUnsubscribedError`
- B) Игнорируется
- C) Открывает заново
- D) Выдаёт `complete`

<details><summary>Ответ</summary>

**A.** Объект закрыт.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Что заменяет `publishReplay` и `refCount`?

- A) `toArray`
- B) `share` с `ReplaySubject`
- C) `defer`
- D) `scan`

<details><summary>Ответ</summary>

**B.** Единый оператор.
→ [Экспертная теория](expert.ru.md)

</details>
