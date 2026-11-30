---
title: "Упражнения: проверка форм"
lang: ru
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

# Упражнения: проверка форм

🌐 **Русский** · [English](exercises.en.md)

## 1. 🟡 Пароль и повтор

**Задача:** ошибка на поле повтора, если пароли не совпадают.

<details><summary>Решение</summary>

```ts
import { z } from 'zod';

const Password = z
  .object({ password: z.string().min(8, 'short'), repeat: z.string() })
  .refine((v) => v.password === v.repeat, { path: ['repeat'], message: 'mismatch' });

const r = Password.safeParse({ password: 'longenough', repeat: 'other' });
console.log(z.flattenError(r.error!).fieldErrors);
```

Вывод `{ repeat: [ 'mismatch' ] }`.

</details>

## 2. 🟢 Обязательное число

**Задача:** отличать пустое поле от слишком малого значения.

<details><summary>Решение</summary>

```ts
import { z } from 'zod';

const Age = z.string().min(1, 'required').transform(Number).pipe(z.number().min(18, 'too young'));
console.log(Age.safeParse('').error?.issues[0].message, Age.safeParse('5').error?.issues[0].message);
```

Вывод `required too young`.

</details>
