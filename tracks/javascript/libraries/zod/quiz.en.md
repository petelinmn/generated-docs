---
title: "Quiz: Zod"
lang: en
track: javascript
kind: library
doc: quiz
slug: zod
part: 2
tags: [zod,schema-validation,runtime-validation,typescript]
versions: "zod 4.6.7, Node.js 24"
status: draft
updated: 2026-12-04
---

# Quiz: Zod

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `safeParse` do on invalid data?

- A) Fixes the data
- B) Returns `{ success: false, error }`
- C) Throws `ZodError`
- D) Returns `null`

<details><summary>Answer</summary>

**B.** It is `parse` that throws.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does `z.object` do with extra keys by default?

- A) Keeps them
- B) Renames them
- C) Strips them
- D) Throws an error

<details><summary>Answer</summary>

**C.** `strictObject` gives an error, `looseObject` keeps them.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `z.string().default("x")` give for the input `null`?

- A) `"x"`
- B) `null`
- C) `undefined`
- D) A validation error

<details><summary>Answer</summary>

**D.** `default` works only on `undefined`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 How do you get a TypeScript type from the `User` schema?

- A) `z.infer<typeof User>`
- B) `typeof User`
- C) `User.type`
- D) `z.type(User)`

<details><summary>Answer</summary>

**A.** The type is inferred from the schema.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What is `z.coerce.boolean().parse("false")`?

- A) `undefined`
- B) `true`
- C) `false`
- D) An error

<details><summary>Answer</summary>

**B.** It uses `Boolean(value)`; for strings use `z.stringbool()`.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What is needed if the schema has an `async` `refine`?

- A) `await` before `parse`
- B) `z.async()`
- C) `parseAsync` or `safeParseAsync`
- D) Nothing

<details><summary>Answer</summary>

**C.** Plain `parse` throws.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What is `discriminatedUnion` for?

- A) Merging objects
- B) Trying all variants
- C) Async validation
- D) Choosing a variant by a tag field

<details><summary>Answer</summary>

**D.** The error is more precise and the check faster than `union`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 How do you validate an already transformed value?

- A) `pipe` into the next schema
- B) `transform` twice
- C) `catch`
- D) You cannot

<details><summary>Answer</summary>

**A.** `schema.transform(...).pipe(next)`.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why is `refine` on an object sometimes not called?

- A) Only in strict mode
- B) A field has the wrong type
- C) It is a bug
- D) `await` is needed

<details><summary>Answer</summary>

**B.** On soft issues like `too_small` it still runs.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What does `brand` do at runtime?

- A) Adds a field
- B) Freezes the value
- C) Nothing: it affects only the type
- D) Checks the type

<details><summary>Answer</summary>

**C.** It is nominal typing at the TypeScript level.
→ [Expert theory](expert.en.md)

</details>
