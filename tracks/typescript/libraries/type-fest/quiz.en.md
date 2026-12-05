---
title: "Quiz: type-fest"
lang: en
track: typescript
kind: library
doc: quiz
slug: type-fest
part: 2
tags: [type-fest,utility-types,typescript,type-level,jsonify,tagged-types]
versions: "type-fest 6.0.3, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Quiz: type-fest

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Does type-fest contain run-time code?

- A) Only in the browser
- B) No, only types
- C) Yes, utilities
- D) Only in Node.js

<details><summary>Answer</summary>

**B.** Import through `import type`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does `SetOptional<User, "id">` do?

- A) Removes `id`
- B) Makes `id` required
- C) Makes only `id` optional
- D) Makes all fields optional

<details><summary>Answer</summary>

**C.** `Partial` affects all fields.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How do you check type equality?

- A) `A == B`
- B) `typeof A === B`
- C) `A extends B`
- D) `IsEqual<A, B>`

<details><summary>Answer</summary>

**D.** Then assign a constant.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does `RequireAtLeastOne` give?

- A) Requires at least one of the keys
- B) Removes keys
- C) Makes all keys required
- D) Merges objects

<details><summary>Answer</summary>

**A.** An empty object does not compile.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Why is `LiteralUnion` better than `"red" | string`?

- A) It is not
- B) It keeps literal suggestions
- C) It is faster
- D) It forbids other strings

<details><summary>Answer</summary>

**B.** The plain union collapses to `string`.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What does `Tagged<string, "UserId">` do?

- A) Checks the value
- B) Adds a prefix
- C) A nominal type incompatible with other tags
- D) Encrypts the string

<details><summary>Answer</summary>

**C.** The tag exists only in the type.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does `Jsonify<T>` do to `Date`?

- A) Keeps `Date`
- B) Turns it into `number`
- C) Removes the field
- D) Turns it into `string`

<details><summary>Answer</summary>

**D.** As `JSON.stringify` does.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does `Get<Config, "db.port">` return?

- A) The type of the `port` field of the nested `db`
- B) The string `"db.port"`
- C) The run-time value
- D) `never`

<details><summary>Answer</summary>

**A.** A type, at the type level.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why does `Jsonify` not replace data validation?

- A) It changes data
- B) It describes a shape but does not check values
- C) It is slow
- D) It is forbidden

<details><summary>Answer</summary>

**B.** For validation, use a schema.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why does `import type` matter?

- A) It turns on `strict`
- B) It is needed for `enum`
- C) It creates no run-time dependency; mandatory under `verbatimModuleSyntax`
- D) It speeds up `tsc` twofold

<details><summary>Answer</summary>

**C.** The package contains only types.
→ [Expert theory](expert.en.md)

</details>
