---
title: "Упражнения: Zod (TypeScript)"
lang: ru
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

# Упражнения: Zod (TypeScript)

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены `tsc --strict` и запуском на Node.js 24.

## 1. 🟢 Тип из схемы

**Задача:** опишите схему `Product { id, title, price }`, выведите тип и напишите функцию `format(p: Product): string`, которая принимает проверенное значение. Проверьте `unknown`-вход через `safeParse`.

**Ожидаемый результат:** `#1 Pen: 2.5` и `invalid`.

<details><summary>Подсказка</summary>

`z.infer<typeof Product>`, `safeParse`, `success`.

</details>

<details><summary>Решение</summary>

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

## 2. 🟡 Вход и выход

**Задача:** опишите схему настроек `{ retries: string -> number, tags: "a,b" -> string[] }` и покажите на уровне типов, что `z.input` и `z.output` различаются: присвойте значения обоим типам.

**Ожидаемый результат:** `{ retries: 3, tags: [ 'a', 'b' ] }`.

<details><summary>Подсказка</summary>

`z.coerce.number()`, `transform`, `z.input<typeof S>`.

</details>

<details><summary>Решение</summary>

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

## 3. 🟡 Readonly и brand

**Задача:** создайте бренд `Email` из `z.email()`, функцию `send(to: Email)` и убедитесь, что обычная строка компилятором не принимается. Затем проверьте, замораживает ли `readonly()` объект и вложенный массив.

**Ожидаемый результат:** ошибка `tsc` для строки; затем `true false`.

<details><summary>Подсказка</summary>

`z.email().brand<"Email">()`; `Object.isFrozen`.

</details>

<details><summary>Решение</summary>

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

## 4. 🔴 Исчерпывающий разбор события

**Задача:** опишите события `login { user }`, `logout { user }`, `error { message }` через `discriminatedUnion`, напишите `describe(e: Event): string` с проверкой на `never` и убедитесь, что при добавлении четвёртого варианта `tsc` падает.

**Ожидаемый результат:** строки для трёх событий; для четвёртого варианта — `TS2322`.

<details><summary>Подсказка</summary>

`default: const _x: never = e`.

</details>

<details><summary>Решение</summary>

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
