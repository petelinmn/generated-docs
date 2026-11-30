---
title: "Form validation: the minimal solution"
lang: en
track: react
kind: recipe
doc: basics
slug: form-validation
part: 2
tags: [forms,validation,zod,accessibility,react]
versions: "React 19.3, Zod 4.6"
status: verified
updated: 2026-11-30
---

# Form validation: the minimal solution

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [forms](../../modules/05-forms/basics.en.md) · **Time:** ~1 h

Describe the rules as a schema and use it on both client and server. The example uses [Zod](https://zod.dev).

```ts
import { z } from 'zod';

const Schema = z.object({
  email: z.email('bad email'),
  age: z.coerce.number().int().min(18, 'too young'),
});

const bad = Schema.safeParse({ email: 'x', age: '5' });
console.log(bad.success, JSON.stringify(z.flattenError(bad.error!).fieldErrors));
console.log(Schema.safeParse({ email: 'a@b.co', age: '20' }).data);
console.log(Schema.safeParse({ email: 'a@b.co', age: '' }).error?.issues[0].message);
```

```text
false {"email":["bad email"],"age":["too young"]}
{ email: 'a@b.co', age: 20 }
too young
```

`safeParse` does not throw. `coerce` turns the field string into a number; an empty string becomes `0`, hence "too young" rather than "required".

## Related materials

- [Forms](../../modules/05-forms/overview.en.md)

## Sources

- [Zod basics](https://zod.dev/basics)
