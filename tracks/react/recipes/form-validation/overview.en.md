---
title: "Form validation"
lang: en
track: react
kind: recipe
doc: overview
slug: form-validation
part: 2
levels: [1, 2, 3, 4]
tags: [forms,validation,zod,accessibility,react]
versions: "React 19.3, Zod 4.6"
status: verified
updated: 2026-11-30
---

# Form validation

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Rules are a schema, errors appear next to fields, and the server validates everything again.

## Key ideas

- `safeParse` and per-field errors.
- Client validation is not protection.
- Accessible errors.

## Minimal example

```ts
z.object({ email: z.email() }).safeParse({ email: 'x' }).success; // false
```

## When to use and when not

- ✅ Any form with rules.
- ❌ A single unrestricted search box.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Minimal solution](basics.en.md) | the schema |
| [2. Production](advanced.en.md) | the component and accessibility |
| [3. Scale](expert.en.md) | edge cases, interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn react form-validation level 5` |
| 6. Tests | not created yet — `/learn react form-validation level 6` |

## Related materials

- Prerequisites: [forms](../../modules/05-forms/overview.en.md)
- Next: [actions](../../modules/13-actions/overview.en.md)
