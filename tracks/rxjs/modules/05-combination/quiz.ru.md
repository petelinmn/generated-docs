---
title: "Квиз: 05 · Комбинирование потоков"
lang: ru
track: rxjs
kind: module
doc: quiz
slug: 05-combination
part: 2
tags: [rxjs, operators, combination, forkjoin]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Квиз: 05 · Комбинирование потоков

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `combineLatest`, один поток ещё молчит:

- A) Ошибка
- B) Ничего не выдаёт
- C) Подставляет `undefined`
- D) Выдаёт без него

<details><summary>Ответ</summary>

**B.** Нужны все.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `concat(a$, b$)`, где `a$` бесконечен:

- A) `b$` вытеснит `a$`
- B) Ошибка
- C) `b$` не подпишется никогда
- D) Оба работают

<details><summary>Ответ</summary>

**C.** Очередь ждёт завершения.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 `forkJoin([of(1), EMPTY])`:

- A) `[1, undefined]`
- B) `[1]`
- C) Ошибка
- D) Только завершение

<details><summary>Ответ</summary>

**D.** Один из входов без значения.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 `zip` из потока A B C и потока 1 2:

- A) Две пары
- B) Три пары
- C) Шесть пар
- D) Одна пара

<details><summary>Ответ</summary>

**A.** По номеру.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Клик должен отправить текущие значения формы:

- A) `merge(clicks$, form$)`
- B) `clicks$.pipe(withLatestFrom(form$))`
- C) `combineLatest([clicks$, form$])`
- D) `forkJoin([clicks$, form$])`

<details><summary>Ответ</summary>

**B.** Выдача только по клику.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `merge(a$, b$, c$, 2)`:

- A) Повторяет дважды
- B) Ждёт 2 мс
- C) Одновременно не больше двух
- D) Берёт два значения

<details><summary>Ответ</summary>

**C.** Число — предел параллельности.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 `combineLatest([of(1,2,3), of('a')])` выдаст:

- A) `[1,'a']`
- B) Три пары
- C) Ничего
- D) `[3,'a']`

<details><summary>Ответ</summary>

**D.** Первый уже всё отдал.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 `partition` на холодном HTTP-потоке:

- A) Два запроса
- B) Один запрос
- C) Ни одного
- D) Ошибка

<details><summary>Ответ</summary>

**A.** Две независимые подписки.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Ошибка внутри одного входа `forkJoin` без перехвата:

- A) Игнорируется
- B) Отменяет остальные
- C) Остальные доделываются, результат частичный
- D) Заменяется на `null`

<details><summary>Ответ</summary>

**B.** Комбинация завершается ошибкой.
→ [Экспертная теория](expert.ru.md)

</details>
