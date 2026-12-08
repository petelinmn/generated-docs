---
title: "Квиз: 08 · Дженерики и итераторы"
lang: ru
track: golang
kind: module
doc: quiz
slug: 08-generics-and-iterators
part: 2
tags: [golang, generics, type-parameters, iterators, constraints]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# Квиз: 08 · Дженерики и итераторы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Объявление обобщённой функции:

- A) `generic func F(v T)`
- B) `func F[T any](v T)`
- C) `func F<T>(v T)`
- D) `func F(v any T)`

<details><summary>Ответ</summary>

**B.** Квадратные скобки.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Для `<` нужно ограничение:

- A) `comparable`
- B) `fmt.Stringer`
- C) `cmp.Ordered`
- D) `any`

<details><summary>Ответ</summary>

**C.** `comparable` даёт только равенство.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 `type MyInt int` подходит под `interface{ int }`?

- A) Да
- B) Только указатель
- C) Только в тестах
- D) Нет, нужно `~int`

<details><summary>Ответ</summary>

**D.** Без тильды — ровно `int`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Метод `func (l List[T]) Map[U any](…)` в Go 1.27:

- A) Допустим
- B) Ошибка компиляции
- C) Допустим только в интерфейсе
- D) Требует флага эксперимента

<details><summary>Ответ</summary>

**A.** Обобщённые методы появились в 1.27.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Итератор не проверяет результат `yield`, а цикл делает `break`:

- A) Ошибка компиляции
- B) Паника
- C) Значения молча отбрасываются
- D) Цикл продолжается

<details><summary>Ответ</summary>

**B.** Runtime проверяет контракт.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `slices.Collect(maps.Keys(m))` возвращает:

- A) Канал
- B) Копию словаря
- C) Срез ключей в случайном порядке
- D) Отсортированный срез

<details><summary>Ответ</summary>

**C.** Для порядка — `slices.Sorted`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 После `next, stop := iter.Pull(seq)` обязательно:

- A) Закрыть канал
- B) Вызвать `yield`
- C) Ничего
- D) Вызвать `stop`

<details><summary>Ответ</summary>

**D.** Иначе остаётся незавершённая сопрограмма.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Бесконечный итератор в `for range` с `break`:

- A) Нормально завершается
- B) Зависает
- C) Переполняет память
- D) Не компилируется

<details><summary>Ответ</summary>

**A.** Значения вычисляются по требованию.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Type switch по параметру типа `v T`:

- A) Работает только для чисел
- B) Требует `any(v)`
- C) Пишется `v.(type)` напрямую
- D) Запрещён полностью

<details><summary>Ответ</summary>

**B.** Сначала нужно преобразование к интерфейсу.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Обобщённый метод может реализовать метод интерфейса?

- A) Да, если тип выведен
- B) Только с `comparable`
- C) Нет
- D) Да

<details><summary>Ответ</summary>

**C.** Это прямо исключено.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Когда дженерик не нужен?

- A) Для контейнеров
- B) Для алгоритмов над срезами
- C) Для типобезопасного кэша
- D) Когда функция только вызывает методы интерфейса

<details><summary>Ответ</summary>

**D.** Интерфейса достаточно.
→ [Экспертная теория](expert.ru.md)

</details>
