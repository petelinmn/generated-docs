---
title: "Errors and data validation: basics"
lang: en
track: typescript
kind: module
doc: basics
slug: 13-errors-and-validation
part: 2
tags: [typescript,error-handling,unknown,type-guards,assertion-functions,result-type,validation,zod]
versions: "TypeScript 7.0.2, Node.js 24.15, zod 4.6.7"
status: draft
updated: 2026-12-24
---

# Errors and data validation: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were checked with `tsc --strict` (TypeScript 7.0.2) and run on Node.js 24.15; the Zod example on zod 4.6.7.

## What this module is about

Types exist only at compilation while data arrives at run time: JSON from a request, form fields, a response from someone else's service. The compiler cannot check that an arrived object really has a number where a number is expected. This check is written by the programmer — by hand or with a schema. The module shows how to accept outside data (`unknown` → check → type) and how to shape errors. The running example is validating the body of a request to create an order. It uses `unknown` and narrowing ([module 02](../02-basic-types/basics.en.md), [module 05](../05-unions-and-narrowing/basics.en.md)), error classes ([module 07](../07-classes/basics.en.md)) and the typing of `catch` from [module 12](../12-async-types/basics.en.md); JavaScript errors are described in a [separate module](../../../javascript/modules/14-errors-and-debugging/basics.en.md).

By the end of the module the reader can:

- handle a value in `catch` as `unknown` and convert it to `Error`;
- create custom errors with data and a `cause`;
- validate outside data: type guards `v is T`;
- describe rules with a Zod schema and get the type through `z.infer`;
- explain why an `as` cast does not replace a check.

## unknown in catch

Any value can be thrown, so the type of the `catch` variable is `unknown`. You cannot access `e.message` directly:

```ts
try {
  JSON.parse("{");
} catch (e) {
  console.log(e.message);
}
```

```text
snippet.ts(4,15): error TS18046: 'e' is of type 'unknown'.
```

An annotation allows only `unknown` and `any`:

```ts
try { throw 1; } catch (e: string) { }
```

```text
snippet.ts(1,28): error TS1196: Catch clause variable type annotation must be 'any' or 'unknown' if specified.
```

A typical solution is a normalizing function:

```ts
function toError(e: unknown): Error {
  if (e instanceof Error) return e;
  return new Error(typeof e === "string" ? e : JSON.stringify(e));
}

try {
  throw "plain string";
} catch (e) {
  console.log(toError(e).message);
}
try {
  throw { code: 7 };
} catch (e) {
  console.log(toError(e).message);
}
```

```text
plain string
{"code":7}
```

## Custom errors

An error class extends `Error`, sets `name` and can carry extra data. The `cause` parameter keeps the original reason:

```ts
class HttpError extends Error {
  constructor(readonly status: number, message: string, options?: ErrorOptions) {
    super(message, options);
    this.name = "HttpError";
  }
}

try {
  try {
    throw new TypeError("socket closed");
  } catch (e) {
    throw new HttpError(502, "upstream failed", { cause: e });
  }
} catch (e) {
  if (e instanceof HttpError) {
    console.log(e.name, e.status, e.message);
    console.log(e.cause instanceof TypeError, (e.cause as Error).message);
  }
}
```

```text
HttpError 502 upstream failed
true socket closed
```

## try / finally

The `finally` block always runs — after a `return` and after an exception:

```ts
function f(): number {
  try { return 1; } finally { console.log("cleanup"); }
}
console.log(f());
```

```text
cleanup
1
```

## Validating data from the outside world

`JSON.parse` returns `any`, and a typo in a field name goes unnoticed. Assign the result to `unknown` and the compiler demands a check:

```ts
const data = JSON.parse('{"name":"Ann"}');       // any: the typo below is not caught
const typed: unknown = JSON.parse('{"name":"Ann"}');
console.log(data.nme);
console.log(typed.name);
```

```text
snippet.ts(4,13): error TS18046: 'typed' is of type 'unknown'.
```

## Type guards

A function with the return type `v is T` narrows the type in an `if` branch:

```ts
interface User { id: number; name: string }

function isUser(v: unknown): v is User {
  return typeof v === "object" && v !== null
    && "id" in v && typeof v.id === "number"
    && "name" in v && typeof v.name === "string";
}

const raw: unknown = JSON.parse('{"id":1,"name":"Ann"}');
if (isUser(raw)) console.log(raw.name.toUpperCase());
```

```text
ANN
```

## A Zod schema

A schema validates data at run time and infers the type; details are in the [Zod material](../../libraries/zod/overview.en.md). The example at the start of the overview shows `safeParse` and `parse`.

## An analogy: a checkpoint

The border of a program is a checkpoint. Inside everyone speaks the same language of types while at the entrance stands a guard: they open the package (`unknown`), check the documents against a list and either let it through with a pass of the required form (a type) or send it back with a list of remarks. An `as` cast is a guard who signs a pass without looking in the package: the paper is in order and the contents are unknown.

```mermaid
flowchart LR
    T[JSON text] --> P[readBody: JSON.parse]
    P -->|SyntaxError| E1[ValidationError with cause]
    P --> U[unknown]
    U --> V{parseOrder / schema}
    V -->|issues| E2[ValidationError with issues]
    V -->|ok| O[OrderInput]
```

## A scenario: validating a request body

`readBody` parses JSON and turns a `SyntaxError` into a `ValidationError` with the original cause in `cause`. `parseOrder` checks `unknown` by hand and collects all remarks at once. The same rules are written as a Zod schema; the type `Order` is derived from it. The `zod` 4.6.7 package is installed in the project. The file `validate.ts` passes `tsc --strict` and runs directly:

```ts
import { z } from "zod";

interface OrderInput {
  sku: string;
  qty: number;
  email?: string;
}

class ValidationError extends Error {
  readonly issues: string[];

  constructor(issues: string[], options?: ErrorOptions) {
    super(`invalid order: ${issues.join("; ")}`, options);
    this.name = "ValidationError";
    this.issues = issues;
  }
}

function isRecord(value: unknown): value is Record<string, unknown> {
  return typeof value === "object" && value !== null && !Array.isArray(value);
}

// hand-written validation: collect all problems, return a typed value
function parseOrder(raw: unknown): OrderInput {
  if (!isRecord(raw)) throw new ValidationError(["body must be an object"]);
  const issues: string[] = [];
  if (typeof raw.sku !== "string" || raw.sku === "") issues.push("sku must be a non-empty string");
  if (typeof raw.qty !== "number" || !Number.isInteger(raw.qty) || raw.qty < 1) {
    issues.push("qty must be a positive integer");
  }
  if (raw.email !== undefined && (typeof raw.email !== "string" || !raw.email.includes("@"))) {
    issues.push("email must look like an address");
  }
  if (issues.length > 0) throw new ValidationError(issues);
  return raw as unknown as OrderInput;
}

// the same rules as a schema; the type is derived from it
const OrderSchema = z.object({
  sku: z.string().min(1),
  qty: z.number().int().min(1),
  email: z.email().optional(),
});
type Order = z.infer<typeof OrderSchema>;

function toError(e: unknown): Error {
  return e instanceof Error ? e : new Error(String(e));
}

function readBody(text: string): unknown {
  try {
    return JSON.parse(text);
  } catch (e) {
    throw new ValidationError(["body is not valid JSON"], { cause: toError(e) });
  }
}

const bodies = [
  '{"sku":"M-1","qty":2,"email":"ann@example.com"}',
  '{"sku":"","qty":0,"email":"nope"}',
  "[1, 2]",
  "{broken",
];

for (const text of bodies) {
  try {
    const order = parseOrder(readBody(text));
    console.log("ok:", order);
  } catch (e) {
    if (e instanceof ValidationError) {
      console.log(e.name, e.issues, e.cause instanceof SyntaxError ? "(cause: SyntaxError)" : "");
    } else {
      throw e;
    }
  }
}

const checked = OrderSchema.safeParse(JSON.parse(bodies[1]!));
if (!checked.success) {
  console.log(checked.error.issues.map((i) => `${i.path.join(".")}: ${i.message}`));
}
const good: Order = OrderSchema.parse(JSON.parse(bodies[0]!));
console.log(good.qty + 1);
```

```text
ok: { sku: 'M-1', qty: 2, email: 'ann@example.com' }
ValidationError [
  'sku must be a non-empty string',
  'qty must be a positive integer',
  'email must look like an address'
] 
ValidationError [ 'body must be an object' ] 
ValidationError [ 'body is not valid JSON' ] (cause: SyntaxError)
[
  'sku: Too small: expected string to have >=1 characters',
  'qty: Too small: expected number to be >=1',
  'email: Invalid email address'
]
3
```

### Walkthrough

- `ValidationError` extends `Error`, sets `name` and carries the list `issues`. The parameter `options?: ErrorOptions` is passed to `super` — this is how `cause` is preserved: the last line of the `bodies` block shows `(cause: SyntaxError)`. The field `issues` is declared explicitly and not through `constructor(readonly issues...)` because running `.ts` directly does not support parameter properties ([module 07](../07-classes/basics.en.md)).
- `isRecord` is a type guard: after it `raw.sku` is available as `unknown` and each field is checked separately. The output shows that the body `{"sku":"","qty":0,"email":"nope"}` gave three remarks at once and not only the first: the client fixes everything in one go. The array `[1, 2]` is rejected as "not an object" although `typeof [] === "object"`: hence `Array.isArray` in the check.
- The last line of `parseOrder` is `return raw as unknown as OrderInput`: the cast is acceptable only because all fields are checked above. This is a weak spot of manual checking: if the `qty` check is removed the code stays working for the compiler while a string ends up in `OrderInput` (see "Try it yourself"). A schema has no such weak spot: the type is derived from the check itself.
- `OrderSchema` describes the same rules declaratively; `z.infer<typeof OrderSchema>` gives the type `Order` so the interface and the check do not diverge. `safeParse` returns an object with a `success` flag and a list of remarks (three lines with a path and a message), `parse` throws a `ZodError` on failure and returns a ready `Order` on success (`good.qty + 1` prints `3`). The Zod messages are the library's; your own wording is set by the arguments of the checks.
- In the `for` loop errors that are not a `ValidationError` are rethrown (`throw e`): only what is expected should be caught otherwise a real programmer error will be taken for a data error.

## When to use what

| Approach | Pros | Cons | When |
|---|---|---|---|
| `as Type` | short | no check | only after a check or for trusted data |
| a guard `v is T` | no dependencies, any logic | duplicates the type, mistakes possible | small forms |
| a schema (Zod etc.) | the type is derived, remarks per field | a dependency, run time | API boundaries, configs |
| validator classes | decorators, familiar from Java/C# | reflection, depends on a style | together with frameworks |
| JSON Schema + a validator | language-independent | types must be generated | a shared contract for several languages |

Comparison: in C# and Java types are checked on deserialization (an error when a field type does not match), in Python validation is done by Pydantic and similar ([FastAPI](../../../python/modules/19-web-fastapi/basics.en.md)). TypeScript has no built-in check: `JSON.parse` returns `any` and data must be checked explicitly. More about the library is in the [Zod](../../libraries/zod/overview.en.md) material and about vulnerabilities from unchecked input in the [application security](../../../application-security/overview.en.md) track.

## Try it yourself

1. Remove the `qty` check from `parseOrder` and pass the body `{"sku":"a","qty":"5"}`. What does `order.qty + 1` give?
2. Execute `throw "text"` in `try` and check `e instanceof Error` in `catch`.
3. Call `OrderSchema.parse({ qty: "5" })` inside `try`. What does `catch` catch and is it an `Error`?

<details>
<summary>Answers</summary>

1. The result is the string `"51"`: the compiler thinks `qty` is a number (it was told `as OrderInput`) and at run time it is the string `"5"` and `+` concatenates. The `as` cast checks nothing.
2. `false`: a string was thrown and not an error object. So `catch` needs a normalizer like `toError` which wraps any value in an `Error`.
3. A `ZodError` exception is caught: the checks `e instanceof z.ZodError` and `e instanceof Error` give `true` and `name` is `ZodError`. For `safeParse` there is no exception: `{ success: false, error }` is returned.

</details>

## Summary

- Types do not check data from the outside world: `JSON.parse` returns `any` and `catch` gives `unknown`.
- Outside data is accepted as `unknown` and checked with type guards or a schema.
- Custom errors extend `Error`, set `name`, carry data and a `cause`.
- A Zod schema gives a check and a type from one description so they do not diverge.
- Only expected errors should be caught; others are rethrown.

**Next:** schemas and checks live in a project next to tests: how to check such behavior automatically, including errors, is in the module [Testing with Vitest](../14-testing-vitest/basics.en.md).

## Related materials

- [Overview](overview.en.md)
- [Advanced theory](advanced.en.md)
- [05 · Unions and narrowing](../05-unions-and-narrowing/overview.en.md)
- [Zod](../../libraries/zod/overview.en.md)

## Sources

- [TypeScript Handbook: Narrowing](https://www.typescriptlang.org/docs/handbook/2/narrowing.html)
- [MDN: Error](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Error)
- [MDN: try...catch](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Statements/try...catch)
