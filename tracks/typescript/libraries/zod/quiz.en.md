---
title: "Quiz: Zod (TypeScript)"
lang: en
track: typescript
kind: library
doc: quiz
slug: zod
part: 2
tags: [zod,schema-validation,runtime-validation,typescript,type-inference]
versions: "zod 4.6.7, TypeScript 7.0, Node.js 24"
status: draft
updated: 2026-12-04
---

# Quiz: Zod (TypeScript)

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 How do you get a TypeScript type from the `User` schema?

- A) `z.type(User)`
- B) `z.infer<typeof User>`
- C) `typeof User`
- D) `User.type`

<details><summary>Answer</summary>

**B.** `typeof User` is the type of the schema itself (`ZodObject<...>`), not of the data.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What happens with `r.data.id` if `r` is a `safeParse` result and `success` is not checked?

- A) It compiles and works
- B) `ZodError` is thrown
- C) Compile error `TS18048`: `r.data` is possibly `undefined`
- D) It compiles, always fails at run time

<details><summary>Answer</summary>

**C.** The result is a union; only a `success` check narrows it.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Why is `JSON.parse(text)` dangerous for typed code?

- A) It always throws
- B) It returns `unknown`
- C) It cannot read numbers
- D) It returns `any` and the compiler checks nothing

<details><summary>Answer</summary>

**D.** A schema turns `any` into a checked value.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What type does the field `d: z.string().default("x")` get in `z.output`?

- A) `d: string` (required)
- B) `d?: string`
- C) `d: string | undefined`
- D) `d: "x"`

<details><summary>Answer</summary>

**A.** In `z.input` the key is optional, in `z.output` it is always present.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 What does `z.object({ a: z.string() })` give for the input `{ a: "x", extra: 1 }`?

- A) `undefined`
- B) `{ a: "x" }` — the extra key is stripped
- C) An error
- D) `{ a: "x", extra: 1 }`

<details><summary>Answer</summary>

**B.** `strictObject` gives an error, `looseObject` keeps it.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 What are `z.input` and `z.output` for `z.string().transform((s) => s.length)`?

- A) both `number`
- B) input `number`, output `string`
- C) input `string`, output `number`
- D) both `string`

<details><summary>Answer</summary>

**C.** `transform` changes the output type.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How do you make `tsc` complain when a new variant was added to a `discriminatedUnion` but the `switch` was not updated?

- A) Add `strict` to the schema
- B) Use `union` instead of `discriminatedUnion`
- C) It is impossible
- D) In `default` assign the value to a variable of type `never`

<details><summary>Answer</summary>

**D.** An unhandled variant is not assignable to `never` — `TS2322`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 How do you tie a schema to an existing interface `Account` without losing the schema methods?

- A) `schema satisfies z.ZodType<Account>`
- B) `const schema: z.ZodType<Account>`
- C) `schema as Account`
- D) `z.infer<Account>`

<details><summary>Answer</summary>

**A.** The annotation narrows the schema type to `ZodType<Account>`, `satisfies` does not.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 What does `brand<"UserId">()` do at run time?

- A) Freezes the value
- B) Nothing: it affects only the type
- C) Adds a `UserId` field to the value
- D) Checks that the value is a UUID

<details><summary>Answer</summary>

**B.** The compiler provides nominality.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 Why does a recursive schema need the explicit annotation `z.ZodType<Category>`?

- A) It is faster at run time
- B) `strict` mode requires it
- C) TypeScript cannot infer a type that depends on itself
- D) `parse` does not work without it

<details><summary>Answer</summary>

**C.** The type is declared by hand, the self-reference is a getter or `z.lazy`.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 Why is `{ a: undefined }` allowed for `z.infer<z.object({ a: z.string().optional() })>` even with `exactOptionalPropertyTypes`?

- A) The option does not affect inferred types
- B) It is a zod bug
- C) The option works only for classes
- D) The field type is `a?: string | undefined`: `undefined` is explicit

<details><summary>Answer</summary>

**D.** The explicit `| undefined` is what lifts the restriction.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 What happens when you run `node file.ts` containing `enum Color { Red = "red" }`?

- A) `ERR_UNSUPPORTED_TYPESCRIPT_SYNTAX`: enum is not supported in strip-only mode
- B) It works as usual
- C) A warning, but it works
- D) A `tsc` type error

<details><summary>Answer</summary>

**A.** `tsx` or `tsc` can generate code for enums; Node.js cannot.
→ [Expert theory](expert.en.md)

</details>
