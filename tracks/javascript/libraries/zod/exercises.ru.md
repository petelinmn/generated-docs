---
title: "Упражнения: Zod"
lang: ru
track: javascript
kind: library
doc: exercises
slug: zod
part: 2
tags: [zod,schema-validation,runtime-validation,typescript]
versions: "zod 4.6.7, Node.js 24"
status: draft
updated: 2026-12-04
---

# Упражнения: Zod

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском на Node.js 24.

## 1. 🟢 Форма регистрации

**Задача:** опишите схему `{ email, age }`: email — корректный адрес, age — целое от 18. Проверьте валидный и невалидный ввод и выведите коды проблем.

**Ожидаемый результат:** валидный объект и `['invalid_format', 'too_small']`.

<details><summary>Подсказка</summary>

`z.email()`, `z.number().int().min(18)`, `safeParse`.

</details>

<details><summary>Решение</summary>

```js
import { z } from "zod";

const Signup = z.object({ email: z.email(), age: z.number().int().min(18) });

console.log(Signup.parse({ email: "a@b.co", age: 20 }));
const r = Signup.safeParse({ email: "bad", age: 10 });
console.log(r.error.issues.map((i) => i.code));
```

```text
{ email: 'a@b.co', age: 20 }
[ 'invalid_format', 'too_small' ]
```

</details>

## 2. 🟡 Переменные окружения

**Задача:** превратите объект строк `{ PORT: "8080", DEBUG: "true", MODE: "dev" }` в `{ port: number, debug: boolean, mode }`; `MODE` — `dev` или `prod`, по умолчанию `dev`.

**Ожидаемый результат:** `{ port: 8080, debug: true, mode: 'dev' }`.

<details><summary>Подсказка</summary>

`z.coerce.number()`, `z.stringbool()`, `z.enum(...).default(...)`, `transform`.

</details>

<details><summary>Решение</summary>

```js
import { z } from "zod";

const Env = z
  .object({
    PORT: z.coerce.number().int().min(1).max(65535),
    DEBUG: z.stringbool().default(false),
    MODE: z.enum(["dev", "prod"]).default("dev"),
  })
  .transform((e) => ({ port: e.PORT, debug: e.DEBUG, mode: e.MODE }));

console.log(Env.parse({ PORT: "8080", DEBUG: "true" }));
```

```text
{ port: 8080, debug: true, mode: 'dev' }
```

</details>

## 3. 🔴 События

**Задача:** опишите события `click { x, y }` и `key { code }` через `discriminatedUnion` и проверьте функцию `handle`, которая возвращает строку для каждого типа; неизвестный тип должен дать `invalid_union`.

**Ожидаемый результат:** `click at 1,2`, `key Enter`, `invalid_union`.

<details><summary>Подсказка</summary>

поле-метка `type`; `switch` по `e.type`.

</details>

<details><summary>Решение</summary>

```js
import { z } from "zod";

const Event = z.discriminatedUnion("type", [
  z.object({ type: z.literal("click"), x: z.number(), y: z.number() }),
  z.object({ type: z.literal("key"), code: z.string() }),
]);

function handle(raw) {
  const e = Event.parse(raw);
  switch (e.type) {
    case "click": return `click at ${e.x},${e.y}`;
    case "key": return `key ${e.code}`;
  }
}

console.log(handle({ type: "click", x: 1, y: 2 }));
console.log(handle({ type: "key", code: "Enter" }));
console.log(Event.safeParse({ type: "scroll" }).error.issues[0].code);
```

```text
click at 1,2
key Enter
invalid_union
```

</details>
