---
title: "TypeScript in production: advanced"
lang: en
track: typescript
kind: module
doc: advanced
slug: 21-typescript-in-production
part: 3
tags: [typescript,migration,allowjs,checkjs,jsdoc,strict,api-design,branded-types,ts-expect-error]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# TypeScript in production: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md). Version: TypeScript 7.0.2, Node.js 24.15.

## Suppression directives

For known problems there are two directives. `@ts-ignore` suppresses any error on the next line, always. `@ts-expect-error` suppresses, but itself becomes an error if there is nothing to suppress:

`src/d.ts`:

```ts
let n: number = 1;
// @ts-ignore
n = "x";
// @ts-expect-error
n = 2;
export { n };
```

```console
$ npx tsc -p .
src/d.ts(4,1): error TS2578: Unused '@ts-expect-error' directive.
```

The `@ts-expect-error` directive is preferable: when the problem is fixed, the compiler tells you to remove the directive. It is useful to write the reason next to it.

## Data at the boundary: unknown and a check

Data from JSON, the network and user input has no verified type. The `unknown` type forces you to check a value before using it (more in [module 13](../13-errors-and-validation/overview.en.md)):

```ts
interface User {
  id: number;
  name: string;
}

function isUser(v: unknown): v is User {
  return typeof v === "object" && v !== null
    && typeof (v as User).id === "number"
    && typeof (v as User).name === "string";
}

function parseUser(json: string): User {
  const data: unknown = JSON.parse(json);
  if (!isUser(data)) throw new TypeError("not a User");
  return data;
}

console.log(parseUser('{"id":1,"name":"Ann"}'));
try {
  parseUser('{"id":"1"}');
} catch (e) {
  console.log((e as Error).message);
}
```

```text
{ id: 1, name: 'Ann' }
not a User
```

## Designing API types

### Option objects and literals

It is better to gather parameters into an object with optional fields: the call reads well, and extra names in a literal are rejected.

```ts
interface Options {
  retries?: number;
  timeoutMs?: number;
}

export function connect(url: string, options: Options = {}): string {
  const { retries = 3, timeoutMs = 1000 } = options;
  return `${url} retries=${retries} timeout=${timeoutMs}`;
}

console.log(connect("db://x"));
console.log(connect("db://x", { retries: 5 }));
// @ts-expect-error unknown option names are rejected in an object literal
connect("db://x", { retry: 5 });
```

```text
db://x retries=3 timeout=1000
db://x retries=5 timeout=1000
```

### Unions instead of flags and exceptions

A result that may be an error can be expressed as a discriminated union: the compiler makes you check `ok`.

```ts
type Result<T> = { ok: true; value: T } | { ok: false; error: string };

function parseIntSafe(s: string): Result<number> {
  const n = Number.parseInt(s, 10);
  return Number.isNaN(n) ? { ok: false, error: `not a number: ${s}` } : { ok: true, value: n };
}

for (const s of ["42", "x"]) {
  const r = parseIntSafe(s);
  console.log(r.ok ? r.value : r.error);
}
```

```text
42
not a number: x
```

### Branded types

Structural typing cannot tell a `string` user identifier from a `string` order identifier. A "brand" makes them incompatible:

```ts
type Brand<T, B extends string> = T & { readonly __brand: B };
type UserId = Brand<string, "UserId">;
type OrderId = Brand<string, "OrderId">;

const userId = (s: string) => s as UserId;
const orderId = (s: string) => s as OrderId;

function loadUser(id: UserId): string {
  return `user:${id}`;
}

console.log(loadUser(userId("u1")));
// @ts-expect-error an OrderId is not a UserId
loadUser(orderId("o1"));
```

```text
user:u1
```

```ts
type Brand<T, B extends string> = T & { readonly __brand: B };
type UserId = Brand<string, "UserId">;
type OrderId = Brand<string, "OrderId">;

declare const o: OrderId;
declare function loadUser(id: UserId): string;
loadUser(o);
loadUser("u1");
```

```text
snippet.ts(7,10): error TS2345: Argument of type 'OrderId' is not assignable to parameter of type 'UserId'.
  Type 'OrderId' is not assignable to type '{ readonly __brand: "UserId"; }'.
    Types of property '__brand' are incompatible.
      Type '"OrderId"' is not assignable to type '"UserId"'.
snippet.ts(8,10): error TS2345: Argument of type 'string' is not assignable to parameter of type 'UserId'.
  Type 'string' is not assignable to type '{ readonly __brand: "UserId"; }'.
```

### Overloads or generics

If the result depends on the type of the argument, a generic function fits; overloads are needed when the set of valid calls is finite and each has its own result:

```ts
function wrap(x: string): string[];
function wrap(x: number): number[];
function wrap(x: string | number): (string | number)[] {
  return [x];
}

const a = wrap("a");
const b = wrap(1);
console.log(a, b);
// @ts-expect-error no overload accepts boolean
wrap(true);
```

```text
[ 'a' ] [ 1 ]
```

```ts
function wrap<T>(x: T): T[] {
  return [x];
}

const a = wrap("a");
const b = wrap(1);
const c = wrap(true);
console.log(a, b, c);
```

```text
[ 'a' ] [ 1 ] [ true ]
```

### satisfies

The `satisfies` operator checks a value against a type without widening the inferred type:

```ts
const routes = {
  home: "/",
  user: "/users/:id",
} satisfies Record<string, string>;

type Name = keyof typeof routes;
const n: Name = "home";
console.log(routes.user, n);
```

```text
/users/:id home
```

## Common mistakes

- **`any` "for now"** — stays forever and switches off checking around it.
- **`@ts-ignore` without a reason** — also hides future errors on the same line.
- **A cast `as` instead of a check** — the compiler trusts you, the data does not.
- **Turning on all of `strict` in one commit** — thousands of errors nobody reads.
- **Public types inferred from the implementation** — an accidental change of the implementation changes the API.

## Linting

> ⚠️ Check: the `typescript-eslint` rules (for example `no-explicit-any`, `no-floating-promises`) and their configuration were not run in these materials; check the typescript-eslint documentation.

## Related materials

- [Basic theory](basics.en.md)
- [Expert theory](expert.en.md)
- [06 · Generics](../06-generics/overview.en.md)
- [13 · Errors and validation](../13-errors-and-validation/overview.en.md)
- [20 · Compiler performance](../20-compiler-performance/overview.en.md)

## Sources

- [TypeScript: Type Checking JavaScript Files](https://www.typescriptlang.org/docs/handbook/type-checking-javascript-files.html)
- [TypeScript: Do's and Don'ts](https://www.typescriptlang.org/docs/handbook/declaration-files/do-s-and-don-ts.html)
- [TypeScript: The satisfies operator](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-4-9.html)
- [typescript-eslint: Getting Started](https://typescript-eslint.io/getting-started/)
