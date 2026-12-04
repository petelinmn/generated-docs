---
title: "Квиз: Аннотации типов"
lang: ru
track: python
kind: module
doc: quiz
slug: 09-type-hints
part: 2
tags: [type-hints,static-typing,mypy,generics,protocols,typing]
versions: "Python 3.12+ (examples: 3.15), mypy 2.4"
status: draft
updated: 2026-12-04
---

# Квиз: Аннотации типов

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `def f(x: int) -> int: return x`. Что выведет `print(f("a"))`?

- A) `None`
- B) `a`
- C) `TypeError`
- D) `0`

<details><summary>Ответ</summary>

**B.** Аннотации не проверяются во время выполнения.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как правильно аннотировать кортеж любой длины из строк?

- A) `tuple(str)`
- B) `list[str]`
- C) `tuple[str, ...]`
- D) `tuple[str]`

<details><summary>Ответ</summary>

**C.** `tuple[str]` — ровно один элемент.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Функция возвращает `str | None`. Что нужно сделать перед `.upper()`?

- A) Ничего
- B) Вызвать `cast`
- C) Обернуть в `str()`
- D) Проверить `is not None`

<details><summary>Ответ</summary>

**D.** Проверка сужает тип.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Чем `Any` отличается от `object`?

- A) `Any` отключает проверку, `object` требует сужения
- B) Ничем
- C) `object` отключает проверку
- D) `Any` — только для чисел

<details><summary>Ответ</summary>

**A.** Безопаснее `object`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Кто проверяет аннотации?

- A) Никто, они только для документации
- B) Статический анализатор: mypy, pyright
- C) Интерпретатор при вызове
- D) Компилятор в байт-код

<details><summary>Ответ</summary>

**B.** Также их читают библиотеки во время выполнения.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Что выведет `reveal_type(first(["a"]))` для `def first[T](xs: list[T]) -> T`?

- A) `Any`
- B) `list[str]`
- C) `builtins.str`
- D) `T`

<details><summary>Ответ</summary>

**C.** `T` выводится из аргумента.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Нужно ли наследоваться от `Protocol`, чтобы класс ему соответствовал?

- A) Да, всегда
- B) Только с `@runtime_checkable`
- C) Только для dataclass
- D) Нет, достаточно нужных методов

<details><summary>Ответ</summary>

**D.** Структурная типизация.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что делает `cast(int, "x")` во время выполнения?

- A) Возвращает `"x"` без проверки
- B) Поднимает `TypeError`
- C) Возвращает `int("x")`
- D) Возвращает `None`

<details><summary>Ответ</summary>

**A.** Это подсказка анализатору.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Чем `T: Sized` отличается от `T: (int, float)`?

- A) Второе — объединение `int | float`
- B) Граница: любой подтип; ограничения: ровно один из типов
- C) Ничем
- D) Первое — ошибка синтаксиса

<details><summary>Ответ</summary>

**B.** Это разные механизмы.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Зачем `assert_never` в `match`?

- A) Чтобы `match` не падал
- B) Это обязательный синтаксис
- C) Анализатор сообщит о необработанном варианте
- D) Для скорости

<details><summary>Ответ</summary>

**C.** Проверка исчерпывающего разбора.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Почему mypy отвергает передачу `list[Dog]` в параметр `list[Animal]`?

- A) `Dog` не наследует `Animal`
- B) Это ошибка mypy
- C) `list` ковариантен
- D) `list` инвариантен

<details><summary>Ответ</summary>

**D.** Используйте `Sequence`.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Что вернёт `isinstance([1], list[int])`?

- A) `TypeError`
- B) `True`
- C) `False`
- D) `None`

<details><summary>Ответ</summary>

**A.** Обобщения стираются.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Почему в Python 3.14 `def link(self, other: Node)` работает до определения `Node`?

- A) Нужен `from __future__`
- B) Аннотации вычисляются лениво
- C) Python игнорирует неизвестные имена
- D) Это работает с Python 3.0

<details><summary>Ответ</summary>

**B.** PEP 649/749.
→ [Экспертная теория](expert.ru.md)

</details>
