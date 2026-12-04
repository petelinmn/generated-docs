---
title: "Quiz: Pydantic"
lang: en
track: python
kind: library
doc: quiz
slug: pydantic
part: 2
tags: [pydantic,validation,serialization,settings,json-schema]
versions: "Pydantic 2.14, pydantic-settings 2.16, Python 3.15"
status: draft
updated: 2026-12-04
---

# Quiz: Pydantic

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `User(id="42")` give with `id: int`?

- A) `TypeError`
- B) `id == 42` (int)
- C) `ValidationError`
- D) `id == "42"`

<details><summary>Answer</summary>

**B.** Lax mode converts strings.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What happens to an extra field by default?

- A) It is kept
- B) A warning
- C) It is ignored
- D) An error

<details><summary>Answer</summary>

**C.** `extra="ignore"`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How do you get a JSON-compatible dict with dates as strings?

- A) `model_dump()`
- B) `dict(model)`
- C) `model.json()`
- D) `model_dump(mode="json")`

<details><summary>Answer</summary>

**D.** `.json()` is the v1 API.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 How many errors does Pydantic report if three fields are invalid?

- A) Three, all at once
- B) One — the first
- C) None
- D) It depends on the order

<details><summary>Answer</summary>

**A.** `e.errors()`.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 How do you check that passwords match?

- A) `computed_field`
- B) `model_validator(mode="after")`
- C) A `field_validator` on one field
- D) `Field(eq=...)`

<details><summary>Answer</summary>

**B.** A cross-field rule.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 How do you validate a `list[int]` without a model?

- A) `list[int](data)`
- B) You cannot
- C) `TypeAdapter(list[int])`
- D) `BaseModel(list[int])`

<details><summary>Answer</summary>

**C.** TypeAdapter for any type.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What wins in pydantic-settings: `.env` or an environment variable?

- A) `.env`
- B) The default
- C) A conflict error
- D) The environment variable

<details><summary>Answer</summary>

**D.** The environment overrides `.env`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Why `discriminator="kind"`?

- A) Pick the union model by the tag immediately
- B) Rename a field
- C) Hide a field
- D) Make the field required

<details><summary>Answer</summary>

**A.** Faster, with clearer errors.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Is `user.age = "x"` checked after the model is created, by default?

- A) There is an `AttributeError`
- B) No, `validate_assignment=True` is needed
- C) Yes, always
- D) Yes, only for int

<details><summary>Answer</summary>

**B.** Or `frozen=True`.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What does `model_construct` do?

- A) Creates a copy
- B) Validates more strictly
- C) Creates a model without validation
- D) Builds a JSON Schema

<details><summary>Answer</summary>

**C.** Only for trusted data.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 Is `tags: list[str] = []` dangerous in a Pydantic model?

- A) Yes, the list is shared
- B) It is a definition error
- C) Only for frozen
- D) No, the value is copied for each instance

<details><summary>Answer</summary>

**D.** Unlike function arguments.
→ [Expert theory](expert.en.md)

</details>
