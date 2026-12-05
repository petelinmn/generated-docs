---
title: "Exercises: modules and tsconfig"
lang: en
track: typescript
kind: module
doc: exercises
slug: 08-modules-and-tsconfig
part: 1
tags: [typescript,modules,esm,commonjs,tsconfig,module-resolution,verbatim-module-syntax,project-references]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Exercises: modules and tsconfig

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were checked with TypeScript 7.0.2 on Node.js 24.

## 1. 🟢 Named and default imports

**Task:** create `m.ts` with a default export `1` and a named `x = 2` and import both in `main.ts` (with `nodenext`).

**Expected result:** `1 2`.

<details><summary>Hint</summary>

the path extension is `.js`.

</details>

<details><summary>Solution</summary>

`m.ts`:

```ts
export default 1;
export const x = 2;
```

```ts
import def, { x } from "./m.js";
console.log(def, x);
```

```text
1 2
```

</details>

## 2. 🟡 A type-only import

**Task:** import the class `Pair` with `import type` and make sure `new Pair()` does not compile.

**Expected result:** error TS1361.

<details><summary>Hint</summary>

the type can be used only in type positions.

</details>

<details><summary>Solution</summary>

`util.ts`:

```ts
export class Pair {}
```

```ts
import type { Pair } from "./util.js";

const p: Pair = new Pair();
```

```text
snippet.ts(3,21): error TS1361: 'Pair' cannot be used as a value because it was imported using 'import type'.
```

</details>

## 3. 🔴 Strictness

**Task:** enable `noUncheckedIndexedAccess` and get an error on accessing `a[5]` without a check; then fix it with `if (x !== undefined)`.

**Expected result:** `2`.

<details><summary>Hint</summary>

the option adds `undefined` to array elements.

</details>

<details><summary>Solution</summary>

```ts
const a: number[] = [1, 2];
const x = a[1];
if (x !== undefined) console.log(x.toFixed());
```

```text
2
```

</details>
