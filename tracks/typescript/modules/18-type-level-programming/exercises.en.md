---
title: "Exercises: type-level programming"
lang: en
track: typescript
kind: module
doc: exercises
slug: 18-type-level-programming
part: 3
tags: [typescript,type-level-programming,recursive-types,tuple-types,template-literal-types,builder-pattern,branded-types,union-to-intersection]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Exercises: type-level programming

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were checked with TypeScript 7.0.2 on Node.js 24.

## 1. 🟢 Last

**Task:** write `Last<T>` — the type of a tuple's last element — and check `Last<[1, 2, 3]>` as `3`.

**Expected result:** the check passes.

<details><summary>Hint</summary>

`T extends readonly [...unknown[], infer L]`.

</details>

<details><summary>Solution</summary>

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;

type Last<T extends readonly unknown[]> = T extends readonly [...unknown[], infer L] ? L : never;
type _1 = Expect<Equal<Last<[1, 2, 3]>, 3>>;
console.log("ok");
```

```text
ok
```

</details>

## 2. 🟡 CamelCase

**Task:** write `CamelCase<S>` for `snake_case` and check `"user_first_name"`.

**Expected result:** the check passes.

<details><summary>Hint</summary>

recursion over `${infer H}_${infer R}` and `Capitalize`.

</details>

<details><summary>Solution</summary>

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;

type CamelCase<S extends string> =
  S extends `${infer H}_${infer R}` ? `${H}${Capitalize<CamelCase<R>>}` : S;
type _1 = Expect<Equal<CamelCase<"user_first_name">, "userFirstName">>;
console.log("ok");
```

```text
ok
```

</details>

## 3. 🔴 A typed get

**Task:** implement `get(obj, "a.b")` with path autocompletion and an exact result type.

**Expected result:** `5432`.

<details><summary>Hint</summary>

`Paths<T>` for the parameter and `Get<T, P>` for the result.

</details>

<details><summary>Solution</summary>

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;

type Paths<T> = T extends object
  ? { [K in keyof T & string]: T[K] extends object ? K | `${K}.${Paths<T[K]>}` : K }[keyof T & string]
  : never;
type Get<T, P extends string> = P extends `${infer H}.${infer R}`
  ? H extends keyof T ? Get<T[H], R> : never
  : P extends keyof T ? T[P] : never;

function get<T, P extends Paths<T>>(o: T, p: P): Get<T, P & string> {
  return p.split(".").reduce<any>((acc, k) => acc[k], o);
}

const cfg = { db: { host: "h", port: 5432 }, name: "n" };
const port = get(cfg, "db.port");
type _1 = Expect<Equal<typeof port, number>>;
console.log(port);
```

```text
5432
```

</details>
