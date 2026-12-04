---
title: "Zod: advanced"
lang: en
track: javascript
kind: library
doc: advanced
slug: zod
part: 2
tags: [zod,schema-validation,runtime-validation,typescript]
versions: "zod 4.6.7, Node.js 24"
status: draft
updated: 2026-12-04
---

# Zod: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). The examples were run on Node.js 24.15, zod 4.6.7.

## Transforms and refinements

```js
import { z } from "zod";
const Trimmed = z.string().trim().toLowerCase();
console.log(Trimmed.parse("  HeLLo "));

const Len = z.string().transform((s) => s.length);
console.log(Len.parse("four"));

const Port = z.string().regex(/^\d+$/).transform(Number).pipe(z.number().min(1).max(65535));
console.log(Port.parse("8080"), Port.safeParse("70000").success);

const Even = z.number().refine((n) => n % 2 === 0, { error: "must be even" });
console.log(Even.safeParse(3).error.issues[0].message);

const Passwords = z
  .object({ a: z.string(), b: z.string() })
  .refine((v) => v.a === v.b, { path: ["b"], error: "passwords differ" });
console.log(Passwords.safeParse({ a: "x", b: "y" }).error.issues[0].path);
```

```text
hello
4
8080 false
must be even
[ 'b' ]
```

- `transform` changes the value; `pipe` hands the result to the next schema.
- `refine(fn, { error, path })` adds a rule; to relate fields put it on the object and set `path`.
- Built-in checks (`trim`, `toLowerCase`, `min`, `max`, `regex`) are handier than custom `refine`.

## Coercion

```js
import { z } from "zod";
console.log(z.coerce.number().parse("42"), z.coerce.number().safeParse("abc").success);
console.log(z.coerce.boolean().parse("false"));              // any truthy value -> true
console.log(z.stringbool().parse("false"), z.stringbool().parse("yes"));
console.log(z.coerce.date().parse("2026-12-04").toISOString());
console.log(z.coerce.number().parse(""));                    // Number("") is 0
```

```text
42 false
true
false true
2026-12-04T00:00:00.000Z
0
```

`z.coerce.*` converts the value (`Number(...)`, `Boolean(...)`) before checking. `z.coerce.boolean()` is true for any non-empty string, `z.coerce.number()` turns `""` into `0`. For string flags use `z.stringbool()`.

## Unions and collections

```js
import { z } from "zod";
const Shape = z.discriminatedUnion("kind", [
  z.object({ kind: z.literal("circle"), r: z.number() }),
  z.object({ kind: z.literal("rect"), w: z.number(), h: z.number() }),
]);

console.log(Shape.parse({ kind: "rect", w: 2, h: 3 }));
const bad = Shape.safeParse({ kind: "triangle" });
console.log(bad.error.issues[0].code);

console.log(z.union([z.string(), z.number()]).parse(5));
console.log(z.array(z.number()).min(1).safeParse([]).success);
console.log(z.tuple([z.string(), z.number()]).parse(["a", 1]));
console.log(z.record(z.string(), z.number()).parse({ a: 1, b: 2 }));
```

```text
{ kind: 'rect', w: 2, h: 3 }
invalid_union
5
false
[ 'a', 1 ]
{ a: 1, b: 2 }
```

`discriminatedUnion` picks a variant by a tag field; `union` tries variants one by one.

## Errors and their formatting

```js
import { z } from "zod";
const User = z.object({
  name: z.string().min(2, "name is too short"),
  tags: z.array(z.string()),
});
const r = User.safeParse({ name: "A", tags: [1] });

console.log(z.flattenError(r.error));
console.log(JSON.stringify(z.treeifyError(r.error)));
console.log(z.prettifyError(r.error));
```

```text
{
  formErrors: [],
  fieldErrors: {
    name: [ 'name is too short' ],
    tags: [ 'Invalid input: expected string, received number' ]
  }
}
{"errors":[],"properties":{"name":{"errors":["name is too short"]},"tags":{"errors":[],"items":[{"errors":["Invalid input: expected string, received number"]}]}}}
✖ name is too short
  → at name
✖ Invalid input: expected string, received number
  → at tags[0]
```

`z.flattenError` gives a flat shape for forms, `z.treeifyError` a tree following the schema structure, `z.prettifyError` readable text. Set the message as the second argument (`min(2, "…")`) or with the `error` parameter.

## Async checks

```js
import { z } from "zod";
const Free = z.string().refine(async (name) => {
  await new Promise((r) => setTimeout(r, 1));
  return name !== "admin";
}, { error: "taken" });

console.log((await Free.safeParseAsync("admin")).success, (await Free.safeParseAsync("bob")).success);

try {
  Free.parse("bob");                 // an async refinement needs parseAsync
} catch (e) {
  console.log(e.constructor.name, "-", e.message);
}
```

```text
false true
$ZodAsyncError - Encountered Promise during synchronous parse. Use .parseAsync() instead.
```

If the schema has an `async` check, `parseAsync`/`safeParseAsync` is required.

## A schema as the source of the type and JSON Schema

```js
import { z } from "zod";
const User = z.object({ id: z.number(), name: z.string().default("anon") });
const out = User.parse({ id: 1 });
console.log(out);
console.log(JSON.stringify(z.toJSONSchema(User)));
```

```text
{ id: 1, name: 'anon' }
{"$schema":"https://json-schema.org/draft/2020-12/schema","type":"object","properties":{"id":{"type":"number"},"name":{"default":"anon","type":"string"}},"required":["id","name"],"additionalProperties":false}
```

`z.toJSONSchema` produces JSON Schema for documentation or other languages. The TypeScript type is `z.infer<typeof User>`.

## Related materials

- [Basics](basics.en.md) · [Expert theory](expert.en.md)
- [12 · Promises and async/await](../../modules/12-promises-and-async-await/overview.en.md)

## Sources

- [Zod: Defining schemas](https://zod.dev/api)
- [Zod: Error formatting](https://zod.dev/error-formatting)
- [Zod: JSON Schema](https://zod.dev/json-schema)
