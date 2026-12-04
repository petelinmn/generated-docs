---
title: "Quiz: OOP"
lang: en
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

# Quiz: OOP

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `class A: x = []`; `a, b = A(), A()`; `a.x.append(1)`. What is in `b.x`?

- A) `None`
- B) `[1]`
- C) `[]`
- D) `AttributeError`

<details><summary>Answer</summary>

**B.** The list is a class attribute shared by all.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `class A: x = 1`; `a = A(); a.x = 5`. What does `print(A.x, a.x)` print?

- A) `1 1`
- B) `AttributeError`
- C) `1 5`
- D) `5 5`

<details><summary>Answer</summary>

**C.** The assignment created an instance attribute.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `print([p])` use for the list element?

- A) `__str__`
- B) `__format__`
- C) `__dict__`
- D) `__repr__`

<details><summary>Answer</summary>

**D.** Containers show the `repr` of their elements.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What happens on `obj.v = 2` if `v` is a `@property` without a setter?

- A) `AttributeError`
- B) An instance attribute is created
- C) The value is silently ignored
- D) `TypeError`

<details><summary>Answer</summary>

**A.** A property is a data descriptor; it intercepts assignment.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 What is `@classmethod` usually for?

- A) Faster calls
- B) Alternative constructors that also work in subclasses
- C) Private methods
- D) Methods without access to the class

<details><summary>Answer</summary>

**B.** It receives `cls`.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 `class D(B, C)`, `B(A)`, `C(A)`; each `f` returns its letter plus `super().f()`, `A.f` returns `"A"`. What does `D().f()` return?

- A) `"DBACA"`
- B) `"DCBA"`
- C) `"DBCA"`
- D) `"DBA"`

<details><summary>Answer</summary>

**C.** MRO: D, B, C, A, object.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 A class defines only `__eq__`. What happens to `__hash__`?

- A) It is inherited from `object`
- B) It is generated from the fields
- C) Nothing
- D) It becomes `None`, the objects are unhashable

<details><summary>Answer</summary>

**D.** Equal objects must have equal hashes.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 When does a `TypeError` occur for an ABC with an unimplemented `@abstractmethod`?

- A) When creating an instance
- B) When calling the method
- C) When defining the subclass
- D) Never

<details><summary>Answer</summary>

**A.** The check happens when the class is called.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 What does `@dataclass(frozen=True)` give?

- A) Sorting
- B) No field assignment and a `__hash__`
- C) Deep immutability of nested lists
- D) `__slots__`

<details><summary>Answer</summary>

**B.** A nested list can still be changed.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 Why should `__eq__` return `NotImplemented` for foreign types?

- A) It is the same as `False`
- B) For speed
- C) So that Python tries the other operand's method and then compares by identity
- D) To get an exception

<details><summary>Answer</summary>

**C.** `NotImplemented` is not `False`.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 Why does `sum([Meters(1), Meters(2)])` fail without `__radd__`?

- A) `sum` works only with numbers
- B) `__iadd__` is needed
- C) `__len__` is needed
- D) `sum` starts from `0`, and `0 + Meters(1)` needs `Meters.__radd__`

<details><summary>Answer</summary>

**D.** `int.__add__` returns `NotImplemented`.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 `self.__x = 1` inside class `P`. What does `hasattr(P(), "__x")` give?

- A) `False`: the attribute is named `_P__x`
- B) `True`
- C) `AttributeError`
- D) `None`

<details><summary>Answer</summary>

**A.** This is name mangling.
→ [Expert theory](expert.en.md)

</details>

## 13. 🔴 Both the instance and the class have `prop`; in the class it is a `@property`. What does `obj.prop` return?

- A) The property object itself
- B) The property's value: a data descriptor beats the instance `__dict__`
- C) The value from the instance `__dict__`
- D) `AttributeError`

<details><summary>Answer</summary>

**B.** The attribute lookup order.
→ [Expert theory](expert.en.md)

</details>
