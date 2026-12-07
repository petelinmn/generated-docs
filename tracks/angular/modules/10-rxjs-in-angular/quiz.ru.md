---
title: "Квиз: 10 · RxJS в Angular"
lang: ru
track: angular
kind: module
doc: quiz
slug: 10-rxjs-in-angular
part: 2
tags: [angular, rxjs, signals, interop]
versions: "Angular 22.3; TypeScript 6.0; RxJS 7.8"
status: draft
updated: 2026-12-07
---

# Квиз: 10 · RxJS в Angular

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Кто отписывается у `toSignal`?

- A) Сам поток
- B) Angular при уничтожении владельца
- C) Вы вручную
- D) Никто

<details><summary>Ответ</summary>

**B.** Привязано к `DestroyRef`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `takeUntilDestroyed()` в обычном методе:

- A) Ничего не делает
- B) Отписывает сразу
- C) Бросает ошибку
- D) Работает

<details><summary>Ответ</summary>

**C.** Нужен `DestroyRef`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 `set('b'); set('c')` до тика, `toObservable` выдаст:

- A) `b` и `c`
- B) Только `b`
- C) Ничего
- D) Только `c`

<details><summary>Ответ</summary>

**D.** Асинхронно, последнее.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 Поиск с задержкой и отменой удобнее всего:

- A) `toObservable` + `debounceTime` + `switchMap`
- B) `computed`
- C) `effect` с `setTimeout` без очистки
- D) `async`

<details><summary>Ответ</summary>

**A.** RxJS управляет временем.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `params` ресурса вернул `undefined`:

- A) Прежнее значение и `loading`
- B) Загрузки нет, статус `idle`
- C) Загрузка с `undefined`
- D) Ошибка

<details><summary>Ответ</summary>

**B.** Способ ничего не запрашивать.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Параметр ресурса сменился во время загрузки:

- A) Новая ждёт
- B) Ошибка
- C) Срабатывает `abortSignal`
- D) Обе загрузки применяются

<details><summary>Ответ</summary>

**C.** Устаревшее отменяется.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 Статус после `user.set(x)`:

- A) `resolved`
- B) `reloading`
- C) `idle`
- D) `local`

<details><summary>Ответ</summary>

**D.** Локальная правка.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 При `reload()` значение:

- A) Сохраняется
- B) Становится `undefined`
- C) Становится `defaultValue`
- D) Бросает при чтении

<details><summary>Ответ</summary>

**A.** Статус `reloading`.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 `toSignal` внутри метода, вызываемого из шаблона:

- A) Эквивалентно `async`
- B) Ошибка и лишние подписки: так нельзя
- C) Нормальная практика
- D) Кэшируется сам

<details><summary>Ответ</summary>

**B.** Создавайте один раз в поле.
→ [Экспертная теория](expert.ru.md)

</details>
