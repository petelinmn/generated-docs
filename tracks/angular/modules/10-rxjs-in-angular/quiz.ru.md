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
updated: 2026-12-08
---

# Квиз: 10 · RxJS в Angular

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `toSignal(subject)` без параметров сразу вернёт:

- A) Первое будущее значение
- B) `undefined`
- C) `null`
- D) Ошибку

<details><summary>Ответ</summary>

**B.** Поток ещё молчит.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Кто отписывается у `toSignal`?

- A) Никто
- B) Сам поток
- C) Angular при уничтожении владельца
- D) Вы вручную

<details><summary>Ответ</summary>

**C.** Привязано к `DestroyRef`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 `takeUntilDestroyed()` в обычном методе:

- A) Работает
- B) Ничего не делает
- C) Отписывает сразу
- D) Бросает ошибку

<details><summary>Ответ</summary>

**D.** Нужен `DestroyRef`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 `set('b'); set('c')` до тика, `toObservable` выдаст:

- A) Только `c`
- B) `b` и `c`
- C) Только `b`
- D) Ничего

<details><summary>Ответ</summary>

**A.** Асинхронно, последнее.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Поиск с задержкой и отменой удобнее всего:

- A) `async`
- B) `toObservable` + `debounceTime` + `switchMap`
- C) `computed`
- D) `effect` с `setTimeout` без очистки

<details><summary>Ответ</summary>

**B.** RxJS управляет временем.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `params` ресурса вернул `undefined`:

- A) Ошибка
- B) Прежнее значение и `loading`
- C) Загрузки нет, статус `idle`
- D) Загрузка с `undefined`

<details><summary>Ответ</summary>

**C.** Способ ничего не запрашивать.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Параметр ресурса сменился во время загрузки:

- A) Обе загрузки применяются
- B) Новая ждёт
- C) Ошибка
- D) Срабатывает `abortSignal`

<details><summary>Ответ</summary>

**D.** Устаревшее отменяется.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Статус после `user.set(x)`:

- A) `local`
- B) `resolved`
- C) `reloading`
- D) `idle`

<details><summary>Ответ</summary>

**A.** Локальная правка.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 При `reload()` значение:

- A) Бросает при чтении
- B) Сохраняется
- C) Становится `undefined`
- D) Становится `defaultValue`

<details><summary>Ответ</summary>

**B.** Статус `reloading`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 `toSignal` внутри метода, вызываемого из шаблона:

- A) Кэшируется сам
- B) Эквивалентно `async`
- C) Ошибка и лишние подписки: так нельзя
- D) Нормальная практика

<details><summary>Ответ</summary>

**C.** Создавайте один раз в поле.
→ [Экспертная теория](expert.ru.md)

</details>
