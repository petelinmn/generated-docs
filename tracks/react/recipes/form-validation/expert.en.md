---
title: "Form validation: scale and edge cases"
lang: en
track: react
kind: recipe
doc: expert
slug: form-validation
part: 2
tags: [forms,validation,zod,accessibility,react]
versions: "React 19.3, Zod 4.6"
status: verified
updated: 2026-11-30
---

# Form validation: scale and edge cases

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Edge cases

- **Empty string and `coerce`:** separate "not filled in" before converting.
- **Async validation** (is the email taken): discard stale answers; a unique index in the database has the last word.
- **Double submit:** disable the button and use an idempotency key on the server.
- **Related fields** (password and repeat): validate at object level (`refine`).
- **One schema on client and server:** a shared module and the `z.infer` type.

## Interview questions

**1. Is client validation enough?**

<details><summary>Answer</summary>

No, it can be bypassed.

</details>

**2. Controlled or uncontrolled fields?**

<details><summary>Answer</summary>

Controlled when the value is needed on every keystroke; otherwise `FormData` is simpler.

</details>

**3. How do you make errors accessible?**

<details><summary>Answer</summary>

`aria-invalid`, `aria-describedby`, focus on the error.

</details>

## Related materials

- [Actions](../../modules/13-actions/overview.en.md)
- [API design](../../../system-design/modules/05-api-design/overview.en.md)

## Sources

- [Zod API](https://zod.dev/api)
