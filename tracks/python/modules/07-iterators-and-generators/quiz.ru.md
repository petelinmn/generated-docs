---
title: "Квиз: Итераторы и генераторы"
lang: ru
track: python
kind: module
doc: quiz
slug: 07-iterators-and-generators
part: 1
tags: [iterators,generators,yield,lazy-evaluation,itertools,generator-expressions]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Квиз: Итераторы и генераторы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `def g(): yield 1; yield 2`. `x = g()`. Что выведет `print(list(x), list(x))`?

- A) `TypeError`
- B) `[1, 2] []`
- C) `[1, 2] [1, 2]`
- D) `[] []`

<details><summary>Ответ</summary>

**B.** Генератор исчерпывается один раз.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Генераторная функция печатает `run` перед `yield`. Что выведет `x = g(); print("created")`?

- A) Ничего
- B) `created`, затем `run`
- C) Только `created`
- D) `run`, затем `created`

<details><summary>Ответ</summary>

**C.** Тело не выполняется до `next()`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что `for` делает, когда итератор исчерпан?

- A) Возвращает `None`
- B) Начинает обход заново
- C) Поднимает `IndexError`
- D) Перехватывает `StopIteration` и выходит из цикла

<details><summary>Ответ</summary>

**D.** Это протокол итератора.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Чем `(x*x for x in data)` отличается от `[x*x for x in data]`?

- A) Значения вычисляются лениво, по одному
- B) Ничем
- C) Создаётся кортеж
- D) Работает только с числами

<details><summary>Ответ</summary>

**A.** Круглые скобки — генератор.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Что верно про `iter(it) is it` для итератора `it`?

- A) `TypeError`
- B) Всегда `True`
- C) Всегда `False`
- D) Зависит от типа элементов

<details><summary>Ответ</summary>

**B.** Итератор возвращает себя.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 `h` выдаёт 1 и делает `return 2`; `g` делает `r = yield from h(); yield r`. `list(g())`?

- A) `[2]`
- B) `[1, None]`
- C) `[1, 2]`
- D) `[1]`

<details><summary>Ответ</summary>

**C.** `yield from` возвращает значение `return`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Почему контейнер должен возвращать новый итератор из `__iter__`?

- A) Для скорости
- B) Этого требует `len`
- C) Иначе `SyntaxError`
- D) Чтобы его можно было обходить много раз

<details><summary>Ответ</summary>

**D.** Итератор исчерпывается.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что надо сделать перед первым `gen.send(10)`?

- A) `next(gen)`, чтобы дойти до `yield`
- B) Ничего
- C) `gen.close()`
- D) `iter(gen)`

<details><summary>Ответ</summary>

**A.** Иначе `TypeError`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Что делает `gen.close()`?

- A) Перезапускает генератор
- B) Поднимает `GeneratorExit` в точке паузы, выполняются `finally`
- C) Удаляет генератор из памяти
- D) Ничего, если генератор не исчерпан

<details><summary>Ответ</summary>

**B.** Это способ освободить ресурсы.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Что вернёт `list(itertools.batched(range(5), 2))`?

- A) `[[0, 1], [2, 3], [4]]`
- B) `ValueError`
- C) `[(0, 1), (2, 3), (4,)]`
- D) `[(0, 1), (2, 3)]`

<details><summary>Ответ</summary>

**C.** Последняя пачка может быть короче.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 `n = (x for x in range(5))`. Что выведет `print(2 in n, list(n))`?

- A) `True [0, 1, 2, 3, 4]`
- B) `True []`
- C) `False [3, 4]`
- D) `True [3, 4]`

<details><summary>Ответ</summary>

**D.** `in` потребил элементы до 2.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Во что превращается `StopIteration`, вылетевший из тела генератора?

- A) `RuntimeError`
- B) Обычное завершение генератора
- C) `GeneratorExit`
- D) `ValueError`

<details><summary>Ответ</summary>

**A.** PEP 479.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Почему `groupby("abab")` даёт четыре группы?

- A) Нужен `key=str`
- B) Он группирует только соседние одинаковые ключи
- C) Это ошибка CPython
- D) Он группирует по позиции

<details><summary>Ответ</summary>

**B.** Сначала отсортируйте.
→ [Экспертная теория](expert.ru.md)

</details>
