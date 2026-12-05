---
title: "Exercises: Zod (TypeScript)"
lang: en
track: typescript
kind: library
doc: exercises
slug: zod
part: 2
tags: [zod,schema-validation,runtime-validation,typescript,type-inference]
versions: "zod 4.6.7, TypeScript 7.0, Node.js 24"
status: draft
updated: 2026-12-04
---

# Exercises: Zod (TypeScript)

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were checked with `tsc --strict` and run on Node.js 24.

## 1. 🟢 A type from a schema

**Task:** describe a `Product { id, title, price }` schema, derive the type and write a function `format(p: Product): string` that takes the checked value. Check an `unknown` input via `safeParse`.

**Expected result:** `#1 Pen: 2.5` and `invalid`.

<details><summary>Hint</summary>

`z.infer<typeof Product>`, `safeParse`, `success`.

</details>

<details><summary>Solution</summary>

```ts
import { z } from "zod";

const Product = z.object({ id: z.number().int(), title: z.string(), price: z.number().nonnegative() });
type Product = z.infer<typeof Product>;

const format = (p: Product): string => `#${p.id} ${p.title}: ${p.price}`;

function show(input: unknown): string {
  const r = Product.safeParse(input);
  return r.success ? format(r.data) : "invalid";
}
console.log(show({ id: 1, title: "Pen", price: 2.5 }));
console.log(show({ id: "1" }));
```

```text
#1 Pen: 2.5
invalid
```

</details>

## 2. 🟡 Input and output

**Task:** describe a settings schema `{ retries: string -> number, tags: "a,b" -> string[] }` and show at the type level that `z.input` and `z.output` differ: assign values to both types.

**Expected result:** `{ retries: 3, tags: [ 'a', 'b' ] }`.

<details><summary>Hint</summary>

`z.coerce.number()`, `transform`, `z.input<typeof S>`.

</details>

<details><summary>Solution</summary>

```ts
import { z } from "zod";

const Settings = z.object({
  retries: z.coerce.number().int(),
  tags: z.string().transform((s) => s.split(",")),
});
type In = z.input<typeof Settings>;
type Out = z.output<typeof Settings>;

const input: In = { retries: "3", tags: "a,b" };
const out: Out = Settings.parse(input);
console.log(out);
```

```text
{ retries: 3, tags: [ 'a', 'b' ] }
```

</details>

## 3. 🟡 Readonly and brand

**Task:** create a brand `Email` from `z.email()`, a function `send(to: Email)` and make sure the compiler rejects a plain string. Then check whether `readonly()` freezes the object and the nested array.

**Expected result:** a `tsc` error for the string; then `true false`.

<details><summary>Hint</summary>

`z.email().brand<"Email">()`; `Object.isFrozen`.

</details>

<details><summary>Solution</summary>

```ts
import { z } from "zod";

const Email = z.email().brand<"Email">();
type Email = z.infer<typeof Email>;
const send = (to: Email) => `sent to ${to}`;

console.log(send(Email.parse("a@b.co")));

const Cfg = z.object({ ports: z.array(z.number()) }).readonly();
const c = Cfg.parse({ ports: [1, 2] });
console.log(Object.isFrozen(c), Object.isFrozen(c.ports));
```

```text
sent to a@b.co
true false
```

</details>

## 4. 🔴 An exhaustive event handler

**Task:** describe the events `login { user }`, `logout { user }`, `error { message }` with `discriminatedUnion`, write `describe(e: Event): string` with a `never` check and make sure that adding a fourth variant makes `tsc` fail.

**Expected result:** strings for the three events; `TS2322` for a fourth variant.

<details><summary>Hint</summary>

`default: const _x: never = e`.

</details>

<details><summary>Solution</summary>

```ts
import { z } from "zod";

const Event = z.discriminatedUnion("type", [
  z.object({ type: z.literal("login"), user: z.string() }),
  z.object({ type: z.literal("logout"), user: z.string() }),
  z.object({ type: z.literal("error"), message: z.string() }),
]);
type Event = z.infer<typeof Event>;

function describe(e: Event): string {
  switch (e.type) {
    case "login": return `${e.user} in`;
    case "logout": return `${e.user} out`;
    case "error": return `error: ${e.message}`;
    default: {
      const _exhaustive: never = e;
      return _exhaustive;
    }
  }
}
for (const raw of [{ type: "login", user: "ann" }, { type: "logout", user: "ann" }, { type: "error", message: "boom" }]) {
  console.log(describe(Event.parse(raw)));
}
```

```text
ann in
ann out
error: boom
```

</details>
