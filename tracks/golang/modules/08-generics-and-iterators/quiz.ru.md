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
updated: 2026-12-07
---

# Квиз: 08 · Дженерики и итераторы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Для `<` нужно ограничение:

- A) `fmt.Stringer`
- B) `cmp.Ordered`
- C) `any`
- D) `comparable`

<details><summary>Ответ</summary>

**B.** `comparable` даёт только равенство.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `type MyInt int` подходит под `interface{ int }`?

- A) Только указатель
- B) Только в тестах
- C) Нет, нужно `~int`
- D) Да

<details><summary>Ответ</summary>

**C.** Без тильды — ровно `int`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 Метод `func (l List[T]) Map[U any](…)` в Go 1.27:

- A) Ошибка компиляции
- B) Допустим только в интерфейсе
- C) Требует флага эксперимента
- D) Допустим

<details><summary>Ответ</summary>

**D.** Обобщённые методы появились в 1.27.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 Итератор не проверяет результат `yield`, а цикл делает `break`:

- A) Паника
- B) Значения молча отбрасываются
- C) Цикл продолжается
- D) Ошибка компиляции

<details><summary>Ответ</summary>

**A.** Runtime проверяет контракт.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `slices.Collect(maps.Keys(m))` возвращает:

- A) Копию словаря
- B) Срез ключей в случайном порядке
- C) Отсортированный срез
- D) Канал

<details><summary>Ответ</summary>

**B.** Для порядка — `slices.Sorted`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 После `next, stop := iter.Pull(seq)` обязательно:

- A) Вызвать `yield`
- B) Ничего
- C) Вызвать `stop`
- D) Закрыть канал

<details><summary>Ответ</summary>

**C.** Иначе остаётся незавершённая сопрограмма.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Бесконечный итератор в `for range` с `break`:

- A) Зависает
- B) Переполняет память
- C) Не компилируется
- D) Нормально завершается

<details><summary>Ответ</summary>

**D.** Значения вычисляются по требованию.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Type switch по параметру типа `v T`:

- A) Требует `any(v)`
- B) Пишется `v.(type)` напрямую
- C) Запрещён полностью
- D) Работает только для чисел

<details><summary>Ответ</summary>

**A.** Сначала нужно преобразование к интерфейсу.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Обобщённый метод может реализовать метод интерфейса?

- A) Только с `comparable`
- B) Нет
- C) Да
- D) Да, если тип выведен

<details><summary>Ответ</summary>

**B.** Это прямо исключено.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Когда дженерик не нужен?

- A) Для алгоритмов над срезами
- B) Для типобезопасного кэша
- C) Когда функция только вызывает методы интерфейса
- D) Для контейнеров

<details><summary>Ответ</summary>

**C.** Интерфейса достаточно.
→ [Экспертная теория](expert.ru.md)

</details>
