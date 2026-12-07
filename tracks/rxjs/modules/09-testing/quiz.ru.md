---
title: "Квиз: 09 · Тестирование потоков"
lang: ru
track: rxjs
kind: module
doc: quiz
slug: 09-testing
part: 2
tags: [rxjs, testing, marble-testing, virtual-time]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Квиз: 09 · Тестирование потоков

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `cold('-a|')`: значение придёт через:

- A) 1 мс после старта теста независимо от подписки
- B) 1 мс после подписки
- C) 10 мс
- D) Сразу

<details><summary>Ответ</summary>

**B.** Холодный отсчитывает от подписки.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что значит `(a|)`?

- A) Необязательное значение
- B) Ошибка
- C) Значение и завершение в одном кадре
- D) Два значения

<details><summary>Ответ</summary>

**C.** Группа.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 Тест проверяет в `subscribe` после `delay(100)` и не ждёт:

- A) Упадёт по тайм-ауту
- B) Дождётся сам
- C) Не скомпилируется
- D) Пройдёт, ничего не проверив

<details><summary>Ответ</summary>

**D.** Колбэк не успел.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 Как убедиться, что старый запрос отменён?

- A) `expectSubscriptions`
- B) `toArray`
- C) `delay`
- D) `console.log`

<details><summary>Ответ</summary>

**A.** Видно `!`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `hot('a-^-b|')` — что увидит подписчик?

- A) Ничего
- B) `b` и завершение
- C) `a`, `b` и завершение
- D) Только `a`

<details><summary>Ответ</summary>

**B.** `a` было до подписки.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что делает код более тестируемым?

- A) Вложенные `subscribe`
- B) `setTimeout` внутри `map`
- C) Источники передаются параметрами
- D) Глобальный `Subject`

<details><summary>Ответ</summary>

**C.** Можно подставить `cold`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 `from(Promise.resolve(1))` внутри `run`:

- A) Придёт на кадре 0
- B) Придёт на кадре 1
- C) Вызовет ошибку типов
- D) Значение придёт после выхода из `run`

<details><summary>Ответ</summary>

**D.** Микрозадача.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 Пробелы внутри диаграммы в `run`:

- A) Игнорируются
- B) Равны кадру
- C) Означают паузу 10 мс
- D) Запрещены

<details><summary>Ответ</summary>

**A.** Для выравнивания.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Как тестировать `interval` без `take`?

- A) Невозможно
- B) С диаграммой отписки
- C) Ждать завершения
- D) Через `lastValueFrom`

<details><summary>Ответ</summary>

**B.** `^ … !`.
→ [Экспертная теория](expert.ru.md)

</details>
