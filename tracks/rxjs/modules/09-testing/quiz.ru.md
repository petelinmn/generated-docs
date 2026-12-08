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
updated: 2026-12-08
---

# Квиз: 09 · Тестирование потоков

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Как проверить `of(1,2).pipe(map(x => x*2))`?

- A) Никак
- B) `toArray` и сравнение
- C) Только marble-тест
- D) `setTimeout` и сравнение

<details><summary>Ответ</summary>

**B.** Поток синхронный.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `cold('-a|')`: значение придёт через:

- A) Сразу
- B) 1 мс после старта теста независимо от подписки
- C) 1 мс после подписки
- D) 10 мс

<details><summary>Ответ</summary>

**C.** Холодный отсчитывает от подписки.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что значит `(a|)`?

- A) Два значения
- B) Необязательное значение
- C) Ошибка
- D) Значение и завершение в одном кадре

<details><summary>Ответ</summary>

**D.** Группа.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Тест проверяет в `subscribe` после `delay(100)` и не ждёт:

- A) Пройдёт, ничего не проверив
- B) Упадёт по тайм-ауту
- C) Дождётся сам
- D) Не скомпилируется

<details><summary>Ответ</summary>

**A.** Колбэк не успел.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Как убедиться, что старый запрос отменён?

- A) `console.log`
- B) `expectSubscriptions`
- C) `toArray`
- D) `delay`

<details><summary>Ответ</summary>

**B.** Видно `!`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `hot('a-^-b|')` — что увидит подписчик?

- A) Только `a`
- B) Ничего
- C) `b` и завершение
- D) `a`, `b` и завершение

<details><summary>Ответ</summary>

**C.** `a` было до подписки.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что делает код более тестируемым?

- A) Глобальный `Subject`
- B) Вложенные `subscribe`
- C) `setTimeout` внутри `map`
- D) Источники передаются параметрами

<details><summary>Ответ</summary>

**D.** Можно подставить `cold`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 `from(Promise.resolve(1))` внутри `run`:

- A) Значение придёт после выхода из `run`
- B) Придёт на кадре 0
- C) Придёт на кадре 1
- D) Вызовет ошибку типов

<details><summary>Ответ</summary>

**A.** Микрозадача.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Пробелы внутри диаграммы в `run`:

- A) Запрещены
- B) Игнорируются
- C) Равны кадру
- D) Означают паузу 10 мс

<details><summary>Ответ</summary>

**B.** Для выравнивания.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Как тестировать `interval` без `take`?

- A) Через `lastValueFrom`
- B) Невозможно
- C) С диаграммой отписки
- D) Ждать завершения

<details><summary>Ответ</summary>

**C.** `^ … !`.
→ [Экспертная теория](expert.ru.md)

</details>
