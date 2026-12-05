---
title: "Errors and data validation: advanced"
lang: en
track: typescript
kind: module
doc: advanced
slug: 13-errors-and-validation
part: 2
tags: [typescript,error-handling,unknown,type-guards,assertion-functions,result-type,validation,zod]
versions: "TypeScript 7.0.2, Node.js 24.15, zod 4.6.7"
status: draft
updated: 2026-12-04
---

# Errors and data validation: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md). Version: TypeScript 7.0.2, Node.js 24.15.

## Assertion functions

`asserts v is T` narrows the type *after* the call: if the check fails the function throws.

```ts
interface User { id: number; name: string }

function isUser(v: unknown): v is User {
  return typeof v === "object" && v !== null
    && "id" in v && typeof v.id === "number"
    && "name" in v && typeof v.name === "string";
}

function assertUser(v: unknown): asserts v is User {
  if (!isUser(v)) throw new TypeError("not a User");
}

const bad: unknown = JSON.parse('{"id":"1"}');
try {
  assertUser(bad);
  console.log(bad.name);                 // here bad is User
} catch (e) {
  console.log((e as Error).message);
}
```

```text
not a User
```

The compiler requires the called name to have an explicit type annotation: assigning to a `const` without an annotation breaks the assertion.

```ts
function assertString(v: unknown): asserts v is string {
  if (typeof v !== "string") throw new TypeError("no");
}
const check = assertString;              // no explicit type annotation on the call target
const x: unknown = "a";
check(x);
```

```text
snippet.ts(6,1): error TS2775: Assertions require every name in the call target to be declared with an explicit type annotation.
```

## The Result type

Expected errors can be made part of the type. A union with the `ok` discriminant forces a check before the value is used:

```ts
type Result<T, E = Error> = { ok: true; value: T } | { ok: false; error: E };
const ok = <T,>(value: T): Result<T, never> => ({ ok: true, value });
const err = <E,>(error: E): Result<never, E> => ({ ok: false, error });

function parsePort(s: string): Result<number, string> {
  const n = Number(s);
  return Number.isInteger(n) && n > 0 && n < 65536 ? ok(n) : err(`bad port: ${s}`);
}

for (const s of ["8080", "x", "70000"]) {
  const r = parsePort(s);
  if (r.ok) console.log("port", r.value);
  else console.log("error", r.error);
}
```

```text
port 8080
error bad port: x
error bad port: 70000
```

Without checking `ok` you cannot access `value`:

```ts
type Result<T, E = Error> = { ok: true; value: T } | { ok: false; error: E };
declare const r: Result<number, string>;
console.log(r.value);
```

```text
snippet.ts(3,15): error TS2339: Property 'value' does not exist on type 'Result<number, string>'.
  Property 'value' does not exist on type '{ ok: false; error: string; }'.
```

## Exhaustive checking with never

The function `assertNever(x: never)` accepts only a value of type `never`: when a new variant is added to the union the call no longer compiles.

```ts
type Shape = { kind: "circle"; r: number } | { kind: "square"; a: number };

function assertNever(x: never): never {
  throw new Error(`unexpected: ${JSON.stringify(x)}`);
}

function area(s: Shape): number {
  switch (s.kind) {
    case "circle": return Math.PI * s.r ** 2;
    case "square": return s.a ** 2;
    default: return assertNever(s);
  }
}
console.log(area({ kind: "square", a: 3 }));
```

```text
9
```

```ts
type Shape = { kind: "circle"; r: number } | { kind: "square"; a: number } | { kind: "tri"; b: number };
function assertNever(x: never): never { throw new Error("x"); }

function area(s: Shape): number {
  switch (s.kind) {
    case "circle": return 1;
    case "square": return 2;
    default: return assertNever(s);        // "tri" is not handled
  }
}
```

```text
snippet.ts(8,33): error TS2345: Argument of type '{ kind: "tri"; b: number; }' is not assignable to parameter of type 'never'.
```

## Several async operations

`Promise.allSettled` waits for all operations and returns the result of each; `reason` has type `any`, and is cast by hand.

```ts
const results = await Promise.allSettled([Promise.resolve(1), Promise.reject(new Error("no")), 3]);
for (const r of results) {
  if (r.status === "fulfilled") console.log("ok", r.value);
  else console.log("fail", (r.reason as Error).message);
}
```

```text
ok 1
fail no
ok 3
```

`Promise.any` is rejected with an `AggregateError` if all are rejected:

```ts
try {
  await Promise.any([Promise.reject(new Error("a")), Promise.reject(new Error("b"))]);
} catch (e) {
  if (e instanceof AggregateError) console.log(e.errors.map((x: Error) => x.message));
}
```

```text
[ 'a', 'b' ]
```

## Releasing resources: using

A `using` declaration calls `[Symbol.dispose]()` when the block is left, including by an exception. It needs `lib: esnext.disposable`:

```ts
class Conn {
  constructor(public name: string) { console.log("open", name); }
  [Symbol.dispose]() { console.log("close", this.name); }
}

function run() {
  using c = new Conn("db");
  throw new Error("fail in " + c.name);
}
try { run(); } catch (e) { console.log((e as Error).message); }
```

```text
open db
close db
fail in db
```

## System boundaries

Validate data where it enters the program: an HTTP response, file contents, `process.env`, CLI arguments. Inside the program trust the types. It is convenient to keep a Zod schema next to the type — see [Zod](../../libraries/zod/overview.en.md) and the validated configuration recipe.

## Common mistakes

- **`as User` instead of a check** — the compiler trusts, the program fails later.
- **Swallowing errors:** an empty `catch` hides the cause; at least log it.
- **Losing the cause:** pass `{ cause: e }` when rethrowing.
- **Throwing a non-`Error`:** strings have no stack.
- **`any` in `reason` of `allSettled`:** cast to `Error` after checking.

## Related materials

- [Basic theory](basics.en.md)
- [Expert theory](expert.en.md)
- [12 · Async types](../12-async-types/overview.en.md)

## Sources

- [TypeScript Handbook: Narrowing — type predicates, assertion functions](https://www.typescriptlang.org/docs/handbook/2/narrowing.html)
- [TypeScript 5.2: using declarations](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-5-2.html)
- [MDN: Promise.allSettled](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Promise/allSettled)
