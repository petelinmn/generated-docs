---
title: "Zod: advanced"
lang: en
track: typescript
kind: library
doc: advanced
slug: zod
part: 2
tags: [zod,schema-validation,runtime-validation,typescript,type-inference]
versions: "zod 4.6.7, TypeScript 7.0, Node.js 24"
status: draft
updated: 2026-12-04
---

# Zod: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). The examples were checked with `tsc --strict` (TypeScript 7.0.2) and run on Node.js 24.15, zod 4.6.7.

## Input and output

A schema has two types. `z.input` is what it accepts, `z.output` (also `z.infer`) is what it returns. `transform`, `pipe`, `coerce` and `default` make them differ:

```ts
import { z } from "zod";
const Port = z.string().regex(/^\d+$/).transform(Number).pipe(z.number().min(1).max(65535));
type PortIn = z.input<typeof Port>;    // string
type PortOut = z.output<typeof Port>;  // number

const p: PortOut = Port.parse("8080");
const raw: PortIn = "8080";
console.log(p, raw);

const Created = z.object({ at: z.coerce.date() });
type CIn = z.input<typeof Created>;     // { at: unknown }
type COut = z.output<typeof Created>;   // { at: Date }
const c: COut = Created.parse({ at: "2026-12-04T10:00:00Z" });
console.log(c.at.getUTCFullYear());
const ci: CIn = { at: 123 };
console.log(ci);
```

```text
8080 8080
2026
{ at: 123 }
```

`z.coerce.date()` accepts `unknown` and returns `Date`. The input type `{ at: unknown }` allows `{ at: 123 }`, and that is not a compile error — the check happens at run time. The result of `transform` is visible in the type:

```ts
import { z } from "zod";
const Len = z.string().transform((s) => s.length);
const n: string = Len.parse("four");
```

```console
$ tsc --noEmit --strict
snippet.ts(3,7): error TS2322: Type 'number' is not assignable to type 'string'.
```

Other cases where they diverge:

```ts
import { z } from "zod";
const A = z.coerce.number();
type AIn = z.input<typeof A>;     // unknown
type AOut = z.output<typeof A>;   // number
const x: AIn = { anything: true };
console.log(A.safeParse(x).success, A.parse("5"), A.parse(true), A.parse(null));
```

```text
false 5 1 0
```

`z.preprocess` accepts `unknown` too:

```ts
import { z } from "zod";
const Csv = z.preprocess(
  (v) => (typeof v === "string" ? v.split(",").map((s) => s.trim()) : v),
  z.array(z.string()),
);
type In = z.input<typeof Csv>;    // unknown
type Out = z.output<typeof Csv>;  // string[]
const o: Out = Csv.parse("a, b ,c");
console.log(o);
```

```text
[ 'a', 'b', 'c' ]
```

## Discriminated unions

`discriminatedUnion` infers a union type that a `switch` on the tag field narrows to the right variant. A `default` branch with `never` makes the check exhaustive:

```ts
import { z } from "zod";
const Shape = z.discriminatedUnion("kind", [
  z.object({ kind: z.literal("circle"), r: z.number() }),
  z.object({ kind: z.literal("rect"), w: z.number(), h: z.number() }),
]);
type Shape = z.infer<typeof Shape>;

function area(s: Shape): number {
  switch (s.kind) {
    case "circle": return Math.round(Math.PI * s.r ** 2);
    case "rect": return s.w * s.h;
    default: {
      const _never: never = s;     // compile error here when a new variant is added
      return _never;
    }
  }
}
console.log(area(Shape.parse({ kind: "rect", w: 2, h: 3 })));
```

```text
6
```

Add a variant to the schema and forget the `switch` — the compiler stops you:

```ts
import { z } from "zod";
const Shape = z.discriminatedUnion("kind", [
  z.object({ kind: z.literal("circle"), r: z.number() }),
  z.object({ kind: z.literal("rect"), w: z.number(), h: z.number() }),
  z.object({ kind: z.literal("line"), len: z.number() }),
]);
type Shape = z.infer<typeof Shape>;

function area(s: Shape): number {
  switch (s.kind) {
    case "circle": return s.r;
    case "rect": return s.w * s.h;
    default: {
      const _never: never = s;
      return _never;
    }
  }
}
```

```console
$ tsc --noEmit --strict
snippet.ts(14,13): error TS2322: Type '{ kind: "line"; len: number; }' is not assignable to type 'never'.
```

## Recursive schemas

Recursion needs a hand-written type and an annotation on the schema: otherwise TypeScript cannot infer a type that depends on itself. In Zod 4 the self-reference is written as a getter:

```ts
import { z } from "zod";
type Category = { name: string; children: Category[] };

const Category: z.ZodType<Category> = z.object({
  name: z.string(),
  get children() {
    return z.array(Category);
  },
});

console.log(JSON.stringify(Category.parse({ name: "root", children: [{ name: "leaf", children: [] }] })));
console.log(Category.safeParse({ name: "root", children: [{ name: 1, children: [] }] }).success);
```

```text
{"name":"root","children":[{"name":"leaf","children":[]}]}
false
```

## A schema for an existing type

If the type already exists (a generated client, a shared package), tie the schema to it with `satisfies`. The exact schema type is kept:

```ts
import { z } from "zod";
interface Account { id: number; email: string }

// the schema must produce (at least) the Account shape: otherwise tsc reports the mismatch
const AccountSchema = z.object({ id: z.number(), email: z.email() }) satisfies z.ZodType<Account>;
console.log(AccountSchema.parse({ id: 1, email: "a@b.co" }));
```

```text
{ id: 1, email: 'a@b.co' }
```

On a mismatch `tsc` shows exactly which field is incompatible:

```ts
import { z } from "zod";
interface Account { id: number; email: string }

const AccountSchema = z.object({ id: z.number(), email: z.number() }) satisfies z.ZodType<Account>;
```

```console
$ tsc --noEmit --strict
snippet.ts(4,71): error TS1360: Type 'ZodObject<{ id: ZodNumber; email: ZodNumber; }, $strip>' does not satisfy the expected type 'ZodType<Account, unknown, $ZodTypeInternals<Account, unknown>>'.
  The types of '_zod.output.email' are incompatible between these types.
    Type 'number' is not assignable to type 'string'.
```

## Generic functions over schemas

`z.ZodType` is the base type of any schema, `z.output<S>` computes the result type:

```ts
import { z } from "zod";
function parseJson<S extends z.ZodType>(schema: S, text: string): z.output<S> {
  return schema.parse(JSON.parse(text));
}

const n = parseJson(z.object({ n: z.number() }), '{"n":5}');
console.log(n.n + 1);

const arr = parseJson(z.array(z.string()), '["a","b"]');
console.log(arr.length);
```

```text
6
2
```

## Nominal types with brand

`brand` turns a string or number into a "tagged" type. Identifiers of different entities stop mixing:

```ts
import { z } from "zod";
const UserId = z.uuid().brand<"UserId">();
const OrderId = z.uuid().brand<"OrderId">();
type UserId = z.infer<typeof UserId>;
type OrderId = z.infer<typeof OrderId>;

function loadUser(id: UserId) { return `user ${id.slice(0, 8)}`; }

const uid = UserId.parse("00000000-0000-4000-8000-000000000000");
console.log(loadUser(uid), typeof uid);
```

```text
user 00000000 string
```

```ts
import { z } from "zod";
const UserId = z.uuid().brand<"UserId">();
const OrderId = z.uuid().brand<"OrderId">();
type UserId = z.infer<typeof UserId>;

function loadUser(id: UserId) { return id; }

const oid = OrderId.parse("00000000-0000-4000-8000-000000000000");
loadUser(oid);
loadUser("00000000-0000-4000-8000-000000000000");
```

```console
$ tsc --noEmit --strict
snippet.ts(9,10): error TS2345: Argument of type 'string & $brand<"OrderId">' is not assignable to parameter of type 'string & $brand<"UserId">'.
  Type 'string & $brand<"OrderId">' is not assignable to type '$brand<"UserId">'.
    Types of property '[$brand]' are incompatible.
      Property 'UserId' is missing in type '{ OrderId: true; }' but required in type '{ UserId: true; }'.
snippet.ts(10,10): error TS2345: Argument of type 'string' is not assignable to parameter of type 'string & $brand<"UserId">'.
  Type 'string' is not assignable to type '$brand<"UserId">'.
```

The tag exists only in types: at run time `typeof uid` is `string`.

## Immutable data

`readonly()` freezes the result and changes the type:

```ts
import { z } from "zod";
const Cfg = z.object({ host: z.string(), ports: z.array(z.number()) }).readonly();
type Cfg = z.infer<typeof Cfg>;
const c = Cfg.parse({ host: "h", ports: [1] });
console.log(Object.isFrozen(c), Object.isFrozen(c.ports));
```

```text
true false
```

```ts
import { z } from "zod";
const Cfg = z.object({ host: z.string(), ports: z.array(z.number()) }).readonly();
const c = Cfg.parse({ host: "h", ports: [1] });
c.host = "x";
c.ports.push(2);
```

```console
$ tsc --noEmit --strict
snippet.ts(4,3): error TS2540: Cannot assign to 'host' because it is a read-only property.
```

The compiler rejects only the assignment to `c.host`: the type `Readonly<...>` is shallow, so `c.ports.push(2)` type-checks. At run time too only the object itself is frozen: `Object.isFrozen(c.ports)` is `false` (checked in exercise 3).

## Errors

The error type is parameterised by the data type, and the formatted shapes are typed too:

```ts
import { z } from "zod";
const User = z.object({ name: z.string(), tags: z.array(z.string()) });
const r = User.safeParse({ name: 1, tags: [2] });
if (!r.success) {
  const flat = z.flattenError(r.error);
  const fieldErrors: { name?: string[]; tags?: string[] } = flat.fieldErrors;
  console.log(fieldErrors, flat.formErrors);
  const tree = z.treeifyError(r.error);
  console.log(tree.properties?.name?.errors, tree.properties?.tags?.items?.[0]?.errors);
}
```

```text
{
  name: [ 'Invalid input: expected string, received number' ],
  tags: [ 'Invalid input: expected string, received number' ]
} []
[ 'Invalid input: expected string, received number' ] [ 'Invalid input: expected string, received number' ]
```

```ts
import { z } from "zod";
const S = z.object({ a: z.number() });
const r = S.safeParse({});
if (!r.success) {
  const e: z.ZodError<z.infer<typeof S>> = r.error;
  console.log(e.issues[0]?.code, e.issues[0]?.path);
}
```

```text
invalid_type [ 'a' ]
```

## Async checks

The schema type does not know a check is asynchronous: `parse` compiles but throws `$ZodAsyncError`. Use `parseAsync`:

```ts
import { z } from "zod";
const Name = z.string().refine(async (v) => v !== "admin", { error: "taken" });
type N = z.infer<typeof Name>;
console.log((await Name.safeParseAsync("admin")).success);
try {
  Name.parse("bob");
} catch (e) {
  console.log((e as Error).constructor.name);
}
```

```text
false
$ZodAsyncError
```

## Defaults and catch

`default` replaces `undefined` and must have the type of the **output**, `prefault` the type of the input; `catch` hides data errors:

```ts
import { z } from "zod";
const S = z.object({ createdAt: z.date().default(() => new Date(0)), n: z.number().prefault(1) });
console.log(S.parse({}).createdAt.toISOString());
const T = z.string().transform((s) => s.length).default(0);
type TOut = z.output<typeof T>;
console.log(T.parse(undefined), T.parse("ab"));
```

```text
1970-01-01T00:00:00.000Z
0 2
```

```ts
import { z } from "zod";
const Level = z.enum(["low", "high"]).catch("low");
type L = z.output<typeof Level>;      // "low" | "high"
console.log(Level.parse("nope"));
```

```text
low
```

## Related materials

- [Basics](basics.en.md) · [Expert theory](expert.en.md)
- [Zod in the JavaScript track](../../../javascript/libraries/zod/advanced.en.md)
- [06 · Generics](../../modules/06-generics/overview.en.md)
- [18 · Type-level programming](../../modules/18-type-level-programming/overview.en.md)

## Sources

- [Zod: Defining schemas](https://zod.dev/api)
- [Zod: Type inference](https://zod.dev/basics#type-inference)
- [Zod: Error formatting](https://zod.dev/error-formatting)
- [Zod: Branded types](https://zod.dev/api#branded-types)
