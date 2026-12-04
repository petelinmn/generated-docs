---
title: "Quiz: Data model and internals"
lang: en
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

# Quiz: Data model and internals

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `a = [1]; b = a; b.append(2); print(a)` print?

- A) An error
- B) `[1, 2]`
- C) `[1]`
- D) `[2]`

<details><summary>Answer</summary>

**B.** `b` is a second name for the same list.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 When is `__getattr__` called?

- A) Only for methods
- B) On assignment
- C) When normal lookup did not find the attribute
- D) On every access

<details><summary>Answer</summary>

**C.** Every access is `__getattribute__`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What must `__getattr__` do for an unknown name?

- A) Return `None`
- B) Raise `KeyError`
- C) Call `super().__getattr__`
- D) Raise `AttributeError`

<details><summary>Answer</summary>

**D.** Otherwise `hasattr` and `getattr(..., default)` break.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What is `type(Dog)` for an ordinary class `Dog`?

- A) `type`
- B) `object`
- C) `Dog`
- D) `class`

<details><summary>Answer</summary>

**A.** `type` is the default metaclass.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 Why shouldn't you close files in `__del__`?

- A) It only works with `__slots__`
- B) The moment of the call is not guaranteed
- C) `__del__` is forbidden
- D) It is called twice

<details><summary>Answer</summary>

**B.** Use `with`.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 Which descriptor method tells it the attribute name?

- A) `__init__`
- B) `__getattr__`
- C) `__set_name__`
- D) `__get__`

<details><summary>Answer</summary>

**C.** Called when the class is created.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does `__slots__ = ("x", "y")` give?

- A) The attributes become private
- B) The attributes become immutable
- C) It speeds up class creation
- D) No `__dict__`, less memory, new attributes forbidden

<details><summary>Answer</summary>

**D.** Attributes live in fixed cells.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What frees two objects referring to each other after `del`?

- A) The cyclic garbage collector
- B) Reference counting, immediately
- C) Nothing: a permanent leak
- D) `__del__`

<details><summary>Answer</summary>

**A.** The counts in a cycle never reach zero.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 Why is `WeakValueDictionary` handy for a cache?

- A) It is saved to disk
- B) Entries disappear when the object is no longer needed elsewhere
- C) It is faster than `dict`
- D) It is thread-safe

<details><summary>Answer</summary>

**B.** Weak references do not keep objects alive.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 What is dangerous about `self.x` inside `__getattribute__`?

- A) Nothing
- B) A memory leak
- C) Infinite recursion
- D) `x` becomes `None`

<details><summary>Answer</summary>

**C.** `super().__getattribute__` is needed.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 `obj.__dict__` has `a`, and in the class `a` is a descriptor with `__get__` and `__set__`. What does `obj.a` return?

- A) The value from `__dict__`
- B) `AttributeError`
- C) It depends on the order of assignment
- D) The result of the descriptor's `__get__`

<details><summary>Answer</summary>

**D.** A data descriptor beats the instance dict.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 Why is `g.hello is g.hello` `False`?

- A) Each access creates a new bound method
- B) Methods are copied into the instance
- C) Because of the GIL
- D) It is `True`

<details><summary>Answer</summary>

**A.** A function is a non-data descriptor.
→ [Expert theory](expert.en.md)

</details>

## 13. 🔴 What do you choose to register subclasses instead of a metaclass?

- A) `__del__`
- B) `__init_subclass__`
- C) `__set_name__`
- D) `__getattr__`

<details><summary>Answer</summary>

**B.** Simpler and does not conflict with other metaclasses.
→ [Expert theory](expert.en.md)

</details>
