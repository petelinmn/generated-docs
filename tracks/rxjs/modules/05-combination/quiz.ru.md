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
updated: 2026-12-08
---

# Квиз: 05 · Комбинирование потоков

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что нужно для нескольких HTTP-запросов с общим результатом?

- A) `race`
- B) `forkJoin`
- C) `merge`
- D) `concat`

<details><summary>Ответ</summary>

**B.** Один набор после всех.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `combineLatest`, один поток ещё молчит:

- A) Выдаёт без него
- B) Ошибка
- C) Ничего не выдаёт
- D) Подставляет `undefined`

<details><summary>Ответ</summary>

**C.** Нужны все.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 `concat(a$, b$)`, где `a$` бесконечен:

- A) Оба работают
- B) `b$` вытеснит `a$`
- C) Ошибка
- D) `b$` не подпишется никогда

<details><summary>Ответ</summary>

**D.** Очередь ждёт завершения.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 `forkJoin([of(1), EMPTY])`:

- A) Только завершение
- B) `[1, undefined]`
- C) `[1]`
- D) Ошибка

<details><summary>Ответ</summary>

**A.** Один из входов без значения.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `zip` из потока A B C и потока 1 2:

- A) Одна пара
- B) Две пары
- C) Три пары
- D) Шесть пар

<details><summary>Ответ</summary>

**B.** По номеру.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Клик должен отправить текущие значения формы:

- A) `forkJoin([clicks$, form$])`
- B) `merge(clicks$, form$)`
- C) `clicks$.pipe(withLatestFrom(form$))`
- D) `combineLatest([clicks$, form$])`

<details><summary>Ответ</summary>

**C.** Выдача только по клику.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 `merge(a$, b$, c$, 2)`:

- A) Берёт два значения
- B) Повторяет дважды
- C) Ждёт 2 мс
- D) Одновременно не больше двух

<details><summary>Ответ</summary>

**D.** Число — предел параллельности.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 `combineLatest([of(1,2,3), of('a')])` выдаст:

- A) `[3,'a']`
- B) `[1,'a']`
- C) Три пары
- D) Ничего

<details><summary>Ответ</summary>

**A.** Первый уже всё отдал.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 `partition` на холодном HTTP-потоке:

- A) Ошибка
- B) Два запроса
- C) Один запрос
- D) Ни одного

<details><summary>Ответ</summary>

**B.** Две независимые подписки.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Ошибка внутри одного входа `forkJoin` без перехвата:

- A) Заменяется на `null`
- B) Игнорируется
- C) Отменяет остальные
- D) Остальные доделываются, результат частичный

<details><summary>Ответ</summary>

**C.** Комбинация завершается ошибкой.
→ [Экспертная теория](expert.ru.md)

</details>
