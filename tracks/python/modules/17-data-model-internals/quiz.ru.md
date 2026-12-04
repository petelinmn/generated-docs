---
title: "Квиз: Модель данных и внутренности"
lang: ru
track: python
kind: module
doc: quiz
slug: 17-data-model-internals
part: 3
tags: [data-model,descriptors,slots,metaclasses,garbage-collection,reference-counting,weakref]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Квиз: Модель данных и внутренности

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что выведет `a = [1]; b = a; b.append(2); print(a)`?

- A) Ошибку
- B) `[1, 2]`
- C) `[1]`
- D) `[2]`

<details><summary>Ответ</summary>

**B.** `b` — второе имя того же списка.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Когда вызывается `__getattr__`?

- A) Только для методов
- B) При присваивании
- C) Когда обычный поиск не нашёл атрибут
- D) При каждом доступе

<details><summary>Ответ</summary>

**C.** Каждый доступ — `__getattribute__`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что должен делать `__getattr__` для неизвестного имени?

- A) Вернуть `None`
- B) Поднять `KeyError`
- C) Вызвать `super().__getattr__`
- D) Поднять `AttributeError`

<details><summary>Ответ</summary>

**D.** Иначе сломаются `hasattr` и `getattr(..., default)`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что такое `type(Dog)` для обычного класса `Dog`?

- A) `type`
- B) `object`
- C) `Dog`
- D) `class`

<details><summary>Ответ</summary>

**A.** `type` — метакласс по умолчанию.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Почему не стоит закрывать файлы в `__del__`?

- A) Он работает только с `__slots__`
- B) Момент вызова не гарантирован
- C) `__del__` запрещён
- D) Он вызывается дважды

<details><summary>Ответ</summary>

**B.** Используйте `with`.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Какой метод дескриптора сообщает ему имя атрибута?

- A) `__init__`
- B) `__getattr__`
- C) `__set_name__`
- D) `__get__`

<details><summary>Ответ</summary>

**C.** Вызывается при создании класса.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что даёт `__slots__ = ("x", "y")`?

- A) Атрибуты становятся приватными
- B) Атрибуты становятся неизменяемыми
- C) Ускоряет создание класса
- D) Нет `__dict__`, меньше памяти, новые атрибуты запрещены

<details><summary>Ответ</summary>

**D.** Атрибуты — в фиксированных ячейках.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что освобождает два объекта, ссылающиеся друг на друга, после `del`?

- A) Циклический сборщик мусора
- B) Подсчёт ссылок сразу
- C) Ничто: утечка навсегда
- D) `__del__`

<details><summary>Ответ</summary>

**A.** Счётчики в цикле не падают до нуля.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Чем удобен `WeakValueDictionary` для кэша?

- A) Он сохраняется на диск
- B) Записи исчезают, когда объект больше нигде не нужен
- C) Он быстрее `dict`
- D) Он потокобезопасен

<details><summary>Ответ</summary>

**B.** Слабые ссылки не удерживают объекты.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Чем опасно `self.x` внутри `__getattribute__`?

- A) Ничем
- B) Утечкой памяти
- C) Бесконечная рекурсия
- D) `x` станет `None`

<details><summary>Ответ</summary>

**C.** Нужен `super().__getattribute__`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 В `obj.__dict__` есть `a`, в классе `a` — дескриптор с `__get__` и `__set__`. Что вернёт `obj.a`?

- A) Значение из `__dict__`
- B) `AttributeError`
- C) Зависит от порядка присваивания
- D) Результат `__get__` дескриптора

<details><summary>Ответ</summary>

**D.** Дескриптор данных важнее словаря экземпляра.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Почему `g.hello is g.hello` — `False`?

- A) Каждое обращение создаёт новый связанный метод
- B) Методы копируются в экземпляр
- C) Из-за GIL
- D) Это `True`

<details><summary>Ответ</summary>

**A.** Функция — дескриптор не-данных.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Что выбрать для регистрации подклассов вместо метакласса?

- A) `__del__`
- B) `__init_subclass__`
- C) `__set_name__`
- D) `__getattr__`

<details><summary>Ответ</summary>

**B.** Проще и не конфликтует с другими метаклассами.
→ [Экспертная теория](expert.ru.md)

</details>
