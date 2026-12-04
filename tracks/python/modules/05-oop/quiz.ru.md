---
title: "Квиз: ООП"
lang: ru
track: python
kind: module
doc: quiz
slug: 05-oop
part: 1
tags: [oop,classes,inheritance,mro,dunder-methods,dataclasses,abc,enum,composition]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Квиз: ООП

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `class A: x = []`; `a, b = A(), A()`; `a.x.append(1)`. Что в `b.x`?

- A) `None`
- B) `[1]`
- C) `[]`
- D) `AttributeError`

<details><summary>Ответ</summary>

**B.** Список — атрибут класса, общий для всех.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `class A: x = 1`; `a = A(); a.x = 5`. Что выведет `print(A.x, a.x)`?

- A) `1 1`
- B) `AttributeError`
- C) `1 5`
- D) `5 5`

<details><summary>Ответ</summary>

**C.** Присваивание создало атрибут экземпляра.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что использует `print([p])` для элемента списка?

- A) `__str__`
- B) `__format__`
- C) `__dict__`
- D) `__repr__`

<details><summary>Ответ</summary>

**D.** Контейнеры показывают `repr` элементов.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что будет при `obj.v = 2`, если `v` — `@property` без setter?

- A) `AttributeError`
- B) Создастся атрибут экземпляра
- C) Значение молча игнорируется
- D) `TypeError`

<details><summary>Ответ</summary>

**A.** property — data-дескриптор, он перехватывает присваивание.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Для чего обычно `@classmethod`?

- A) Ускорение вызова
- B) Альтернативные конструкторы, которые работают и в наследниках
- C) Приватные методы
- D) Методы без доступа к классу

<details><summary>Ответ</summary>

**B.** Он получает `cls`.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 `class D(B, C)`, `B(A)`, `C(A)`; каждый `f` возвращает свою букву плюс `super().f()`, `A.f` — `"A"`. Что вернёт `D().f()`?

- A) `"DBACA"`
- B) `"DCBA"`
- C) `"DBCA"`
- D) `"DBA"`

<details><summary>Ответ</summary>

**C.** MRO: D, B, C, A, object.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Класс определяет только `__eq__`. Что с `__hash__`?

- A) Наследуется от `object`
- B) Генерируется по полям
- C) Ничего
- D) Он становится `None`, объекты нехэшируемы

<details><summary>Ответ</summary>

**D.** Равные объекты должны иметь равные хэши.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Когда возникает `TypeError` у ABC с нереализованным `@abstractmethod`?

- A) При создании экземпляра
- B) При вызове метода
- C) При определении подкласса
- D) Никогда

<details><summary>Ответ</summary>

**A.** Проверка — в момент вызова класса.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Что даёт `@dataclass(frozen=True)`?

- A) Сортировку
- B) Запрет присваивания полей и `__hash__`
- C) Глубокую неизменяемость вложенных списков
- D) `__slots__`

<details><summary>Ответ</summary>

**B.** Вложенный список при этом можно менять.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Почему `__eq__` должен возвращать `NotImplemented` для чужих типов?

- A) Это то же, что `False`
- B) Для скорости
- C) Чтобы Python попробовал метод другого операнда, а затем сравнил по идентичности
- D) Чтобы получить исключение

<details><summary>Ответ</summary>

**C.** `NotImplemented` — не `False`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Почему `sum([Meters(1), Meters(2)])` падает без `__radd__`?

- A) `sum` работает только с числами
- B) Нужен `__iadd__`
- C) Нужен `__len__`
- D) `sum` начинает с `0`, и `0 + Meters(1)` требует `Meters.__radd__`

<details><summary>Ответ</summary>

**D.** `int.__add__` возвращает `NotImplemented`.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 `self.__x = 1` внутри класса `P`. Что даст `hasattr(P(), "__x")`?

- A) `False`: атрибут называется `_P__x`
- B) `True`
- C) `AttributeError`
- D) `None`

<details><summary>Ответ</summary>

**A.** Это name mangling.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 В экземпляре и в классе есть `prop`; в классе это `@property`. Что вернёт `obj.prop`?

- A) Сам объект property
- B) Значение property: data-дескриптор важнее `__dict__` экземпляра
- C) Значение из `__dict__` экземпляра
- D) `AttributeError`

<details><summary>Ответ</summary>

**B.** Порядок поиска атрибута.
→ [Экспертная теория](expert.ru.md)

</details>
