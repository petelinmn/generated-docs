---
title: "Exercises: Environment and tools"
lang: en
track: typescript
kind: module
doc: exercises
slug: 01-environment
part: 1
tags: [typescript,tsc,tsconfig,strict,type-stripping]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Exercises: Environment and tools

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were checked with `tsc --strict` and run on Node.js 24.

## 1. 🟢 Fix strict errors

**Task:** the function `len(s)` takes `string | null` and must return the length, and 0 for `null`. Add types so the code compiles under `strict`.

**Expected result:** the output is `5` and `0`.

<details><summary>Hint</summary>

Narrow the type with a `null` check before touching `.length`.

</details>

<details><summary>Solution</summary>

```ts
function len(s: string | null): number {
  return s === null ? 0 : s.length;
}
console.log(len("hello"), len(null));
```

```text
5 0
```

</details>

## 2. 🟡 Replacing enum

**Task:** replace `enum Level { Low, High }` with an `as const` object and a union type of its values so the code passes `erasableSyntaxOnly`.

**Expected result:** the output is `1` and `high`.

<details><summary>Hint</summary>

`type Level = (typeof Level)[keyof typeof Level]`.

</details>

<details><summary>Solution</summary>

```ts
const Level = { Low: "low", High: "high" } as const;
type Level = (typeof Level)[keyof typeof Level];

const order: Level[] = [Level.Low, Level.High];
console.log(order.indexOf(Level.High), order[1]);
```

```text
1 high
```

</details>

## 3. 🔴 Safe JSON parsing

**Task:** write `parse(text)` that returns the number from JSON `{"n": 5}` or `null` on any error. Remember that in `catch` the variable is `unknown`.

**Expected result:** the output is `5`, then `null`, then `null`.

<details><summary>Hint</summary>

`JSON.parse` returns `any`; assign the result to `unknown` and check it.

</details>

<details><summary>Solution</summary>

```ts
function parse(text: string): number | null {
  try {
    const data: unknown = JSON.parse(text);
    if (typeof data === "object" && data !== null && "n" in data && typeof data.n === "number") {
      return data.n;
    }
    return null;
  } catch {
    return null;
  }
}
console.log(parse('{"n": 5}'));
console.log(parse('{"n": "5"}'));
console.log(parse("{bad"));
```

```text
5
null
null
```

</details>
