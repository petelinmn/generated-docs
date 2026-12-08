---
title: "Квиз: 06 · Операторы высшего порядка"
lang: ru
track: rxjs
kind: module
doc: quiz
slug: 06-higher-order-mapping
part: 2
tags: [rxjs, operators, switchmap, concurrency]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# Квиз: 06 · Операторы высшего порядка

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Поиск по мере ввода: какой оператор не покажет устаревший ответ?

- A) `map`
- B) `switchMap`
- C) `mergeMap`
- D) `concatMap`

<details><summary>Ответ</summary>

**B.** Старый запрос отменяется.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Три быстрых клика с `exhaustMap` и медленным запросом дают:

- A) Два запроса
- B) Ни одного
- C) Один запрос
- D) Три запроса

<details><summary>Ответ</summary>

**C.** Остальные отброшены.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Сохранения должны идти по порядку:

- A) `switchMap`
- B) `mergeMap`
- C) `exhaustMap`
- D) `concatMap`

<details><summary>Ответ</summary>

**D.** Очередь.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Запрос упал, `catchError` стоит после `switchMap`:

- A) Внешний поток завершится
- B) Продолжит принимать значения
- C) Запрос повторится
- D) Ошибка будет проигнорирована

<details><summary>Ответ</summary>

**A.** Замещающий поток заменяет весь конвейер.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `mergeMap(f, 2)` и пять значений по 100 мс:

- A) Только два результата
- B) Всё за 300 мс
- C) За 500 мс
- D) За 100 мс

<details><summary>Ответ</summary>

**B.** Три волны.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `concatMap` и внутренний `interval` без `take`:

- A) Старый отменится
- B) Ошибка
- C) Следующее значение не начнётся
- D) Всё работает параллельно

<details><summary>Ответ</summary>

**C.** Очередь ждёт завершения.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 `from([1,2,3]).pipe(switchMap(x => of(x)))` выдаст:

- A) 3
- B) 1
- C) Ничего
- D) 1 2 3

<details><summary>Ответ</summary>

**D.** Синхронный внутренний успевает отдать значение.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 `groupBy` отдаёт:

- A) Потоки с ключом
- B) Массивы
- C) `Map`
- D) Пары ключ-значение

<details><summary>Ответ</summary>

**A.** Их разворачивают.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Какой оператор для постраничной загрузки по ссылке `next`?

- A) `scan`
- B) `expand`
- C) `groupBy`
- D) `zip`

<details><summary>Ответ</summary>

**B.** Результат снова подаётся на вход.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Бесконечный внутренний поток и завершившийся источник:

- A) Выдаст ошибку
- B) Отменит внутренний
- C) Результат не завершится
- D) Завершится вместе с источником

<details><summary>Ответ</summary>

**C.** Ждёт внутренние потоки.
→ [Экспертная теория](expert.ru.md)

</details>
