---
title: "Quiz: Type hints"
lang: en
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

# Quiz: Type hints

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `def f(x: int) -> int: return x`. What does `print(f("a"))` print?

- A) `None`
- B) `a`
- C) `TypeError`
- D) `0`

<details><summary>Answer</summary>

**B.** Annotations are not checked at runtime.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How do you annotate a tuple of strings of any length?

- A) `tuple(str)`
- B) `list[str]`
- C) `tuple[str, ...]`
- D) `tuple[str]`

<details><summary>Answer</summary>

**C.** `tuple[str]` is exactly one element.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 A function returns `str | None`. What must be done before `.upper()`?

- A) Nothing
- B) Call `cast`
- C) Wrap it in `str()`
- D) Check `is not None`

<details><summary>Answer</summary>

**D.** The check narrows the type.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 How does `Any` differ from `object`?

- A) `Any` turns checking off, `object` requires narrowing
- B) No difference
- C) `object` turns checking off
- D) `Any` is only for numbers

<details><summary>Answer</summary>

**A.** `object` is safer.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 Who checks annotations?

- A) Nobody, they are only for documentation
- B) A static analyzer: mypy, pyright
- C) The interpreter on a call
- D) The bytecode compiler

<details><summary>Answer</summary>

**B.** Libraries also read them at runtime.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 What does `reveal_type(first(["a"]))` show for `def first[T](xs: list[T]) -> T`?

- A) `Any`
- B) `list[str]`
- C) `builtins.str`
- D) `T`

<details><summary>Answer</summary>

**C.** `T` is inferred from the argument.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Must a class inherit from a `Protocol` to match it?

- A) Yes, always
- B) Only with `@runtime_checkable`
- C) Only for a dataclass
- D) No, having the required methods is enough

<details><summary>Answer</summary>

**D.** Structural typing.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does `cast(int, "x")` do at runtime?

- A) Returns `"x"` without a check
- B) Raises `TypeError`
- C) Returns `int("x")`
- D) Returns `None`

<details><summary>Answer</summary>

**A.** It is a hint for the analyzer.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 How does `T: Sized` differ from `T: (int, float)`?

- A) The second is the union `int | float`
- B) A bound: any subtype; constraints: exactly one of the types
- C) No difference
- D) The first is a syntax error

<details><summary>Answer</summary>

**B.** These are different mechanisms.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 Why `assert_never` in a `match`?

- A) So that `match` does not fail
- B) It is mandatory syntax
- C) The analyzer reports an unhandled variant
- D) For speed

<details><summary>Answer</summary>

**C.** An exhaustiveness check.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 Why does mypy reject passing a `list[Dog]` to a `list[Animal]` parameter?

- A) `Dog` does not inherit `Animal`
- B) It is a mypy bug
- C) `list` is covariant
- D) `list` is invariant

<details><summary>Answer</summary>

**D.** Use `Sequence`.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 What does `isinstance([1], list[int])` return?

- A) `TypeError`
- B) `True`
- C) `False`
- D) `None`

<details><summary>Answer</summary>

**A.** Generics are erased.
→ [Expert theory](expert.en.md)

</details>

## 13. 🔴 Why does `def link(self, other: Node)` work before `Node` is defined in Python 3.14?

- A) `from __future__` is needed
- B) Annotations are evaluated lazily
- C) Python ignores unknown names
- D) It has worked since Python 3.0

<details><summary>Answer</summary>

**B.** PEP 649/749.
→ [Expert theory](expert.en.md)

</details>
