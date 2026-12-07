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
updated: 2026-12-07
---

# Квиз: 06 · Операторы высшего порядка

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Три быстрых клика с `exhaustMap` и медленным запросом дают:

- A) Ни одного
- B) Один запрос
- C) Три запроса
- D) Два запроса

<details><summary>Ответ</summary>

**B.** Остальные отброшены.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Сохранения должны идти по порядку:

- A) `mergeMap`
- B) `exhaustMap`
- C) `concatMap`
- D) `switchMap`

<details><summary>Ответ</summary>

**C.** Очередь.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 Запрос упал, `catchError` стоит после `switchMap`:

- A) Продолжит принимать значения
- B) Запрос повторится
- C) Ошибка будет проигнорирована
- D) Внешний поток завершится

<details><summary>Ответ</summary>

**D.** Замещающий поток заменяет весь конвейер.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 `mergeMap(f, 2)` и пять значений по 100 мс:

- A) Всё за 300 мс
- B) За 500 мс
- C) За 100 мс
- D) Только два результата

<details><summary>Ответ</summary>

**A.** Три волны.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `concatMap` и внутренний `interval` без `take`:

- A) Ошибка
- B) Следующее значение не начнётся
- C) Всё работает параллельно
- D) Старый отменится

<details><summary>Ответ</summary>

**B.** Очередь ждёт завершения.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `from([1,2,3]).pipe(switchMap(x => of(x)))` выдаст:

- A) 1
- B) Ничего
- C) 1 2 3
- D) 3

<details><summary>Ответ</summary>

**C.** Синхронный внутренний успевает отдать значение.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 `groupBy` отдаёт:

- A) Массивы
- B) `Map`
- C) Пары ключ-значение
- D) Потоки с ключом

<details><summary>Ответ</summary>

**D.** Их разворачивают.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 Какой оператор для постраничной загрузки по ссылке `next`?

- A) `expand`
- B) `groupBy`
- C) `zip`
- D) `scan`

<details><summary>Ответ</summary>

**A.** Результат снова подаётся на вход.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Бесконечный внутренний поток и завершившийся источник:

- A) Отменит внутренний
- B) Результат не завершится
- C) Завершится вместе с источником
- D) Выдаст ошибку

<details><summary>Ответ</summary>

**B.** Ждёт внутренние потоки.
→ [Экспертная теория](expert.ru.md)

</details>
