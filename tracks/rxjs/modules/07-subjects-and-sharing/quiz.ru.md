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
updated: 2026-12-08
---

# Квиз: 07 · Subject и разделение потока

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Подписчик `Subject` пришёл после `next(1)`. Он получит:

- A) Все прошлые
- B) Только будущие значения
- C) Значение 1
- D) Ошибку

<details><summary>Ответ</summary>

**B.** `Subject` не хранит.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `new BehaviorSubject('a')`, затем подписка даст:

- A) `undefined`
- B) `a` после `complete`
- C) `a` сразу
- D) Ничего

<details><summary>Ответ</summary>

**C.** Отдаёт текущее.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 `AsyncSubject` выдаёт:

- A) Каждое значение с задержкой
- B) Первое значение
- C) Два последних
- D) Последнее значение при завершении

<details><summary>Ответ</summary>

**D.** Только на `complete`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Два подписчика `http$` без разделения:

- A) Два запроса
- B) Один запрос
- C) Ошибка
- D) Второй получит кэш

<details><summary>Ответ</summary>

**A.** Холодный источник.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `shareReplay(1)` над `interval`, все отписались:

- A) Выдаст ошибку
- B) Интервал продолжает работать
- C) Остановится
- D) Завершится

<details><summary>Ответ</summary>

**B.** `refCount` по умолчанию `false`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Как дать короткую паузу перед отключением источника?

- A) `debounceTime(ms)`
- B) `bufferSize: ms`
- C) `resetOnRefCountZero: () => timer(ms)`
- D) `delay(ms)`

<details><summary>Ответ</summary>

**C.** Отложенный сброс.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 После `share` источник упал, и подписались снова:

- A) Та же ошибка из кэша
- B) Ничего не придёт
- C) Исключение
- D) Источник запустится заново

<details><summary>Ответ</summary>

**D.** `resetOnError: true`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 `of(1,2).pipe(share())` и две подписки подряд:

- A) Источник выполнится дважды
- B) Второй не получит ничего
- C) Второй получит 2
- D) Ошибка

<details><summary>Ответ</summary>

**A.** Сброс после `complete`.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Вызов `next` после `unsubscribe()` самого `Subject`:

- A) Выдаёт `complete`
- B) Бросает `ObjectUnsubscribedError`
- C) Игнорируется
- D) Открывает заново

<details><summary>Ответ</summary>

**B.** Объект закрыт.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что заменяет `publishReplay` и `refCount`?

- A) `scan`
- B) `toArray`
- C) `share` с `ReplaySubject`
- D) `defer`

<details><summary>Ответ</summary>

**C.** Единый оператор.
→ [Экспертная теория](expert.ru.md)

</details>
