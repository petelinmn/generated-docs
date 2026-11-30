---
title: "Exercises: form validation"
lang: en
track: react
kind: recipe
doc: exercises
slug: form-validation
part: 2
tags: [forms,validation,zod,accessibility,react]
versions: "React 19.3, Zod 4.6"
status: verified
updated: 2026-11-30
---

# Exercises: form validation

🌐 [Русский](exercises.ru.md) · **English**

## 1. 🟡 Password and repeat

**Task:** an error on the repeat field when passwords differ.

<details><summary>Solution</summary>

```ts
import { z } from 'zod';

const Password = z
  .object({ password: z.string().min(8, 'short'), repeat: z.string() })
  .refine((v) => v.password === v.repeat, { path: ['repeat'], message: 'mismatch' });

const r = Password.safeParse({ password: 'longenough', repeat: 'other' });
console.log(z.flattenError(r.error!).fieldErrors);
```

Output `{ repeat: [ 'mismatch' ] }`.

</details>

## 2. 🟢 A required number

**Task:** tell an empty field from a too small value.

<details><summary>Solution</summary>

```ts
import { z } from 'zod';

const Age = z.string().min(1, 'required').transform(Number).pipe(z.number().min(18, 'too young'));
console.log(Age.safeParse('').error?.issues[0].message, Age.safeParse('5').error?.issues[0].message);
```

Output `required too young`.

</details>
