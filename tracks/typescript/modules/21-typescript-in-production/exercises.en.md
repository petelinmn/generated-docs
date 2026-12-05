---
title: "Exercises: TypeScript in production"
lang: en
track: typescript
kind: module
doc: exercises
slug: 21-typescript-in-production
part: 3
tags: [typescript,migration,allowjs,checkjs,jsdoc,strict,api-design,branded-types,ts-expect-error]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Exercises: TypeScript in production

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were checked with TypeScript 7.0.2 on Node.js 24.

## 1. 🟢 Turn on JS checking

**Task:** turn on `checkJs` and look at the implicit-parameter errors in `.js`.

**Expected result:** TS7006 for parameters without types.

<details><summary>Hint</summary>

`allowJs: true`, `checkJs: true`.

</details>

<details><summary>Solution</summary>

```console
$ npx tsc -p .   # allowJs, checkJs: true
src/total.js(1,23): error TS7006: Parameter 'items' implicitly has an 'any' type.
src/total.js(2,24): error TS7006: Parameter 's' implicitly has an 'any' type.
src/total.js(2,27): error TS7006: Parameter 'i' implicitly has an 'any' type.
```

</details>

## 2. 🟡 JSDoc instead of renaming

**Task:** add JSDoc types to the function and catch an incorrect call.

**Expected result:** a TS2322 error in the call.

<details><summary>Hint</summary>

the `@param` and `@returns` tags.

</details>

<details><summary>Solution</summary>

`src/total.js`:

```js
/**
 * @param {{ price: number }[]} items
 * @returns {number}
 */
export function total(items) {
  return items.reduce((s, i) => s + i.price, 0);
}

total([{ price: "10" }]);
```

```console
$ npx tsc -p .
src/total.js(9,10): error TS2322: Type 'string' is not assignable to type 'number'.
```

</details>

## 3. 🔴 Identifier brands

**Task:** make `UserId` and `OrderId` incompatible.

**Expected result:** passing an `OrderId` to a function for `UserId` gives an error.

<details><summary>Hint</summary>

the intersection `string & { readonly __brand: ... }`.

</details>

<details><summary>Solution</summary>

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

</details>
