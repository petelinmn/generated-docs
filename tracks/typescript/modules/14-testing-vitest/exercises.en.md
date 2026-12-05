---
title: "Exercises: testing: vitest"
lang: en
track: typescript
kind: module
doc: exercises
slug: 14-testing-vitest
part: 2
tags: [typescript,vitest,testing,mocking,coverage,type-testing,expect-type-of]
versions: "TypeScript 7.0.2, Node.js 24.15, vitest 5.1.2"
status: draft
updated: 2026-12-04
---

# Exercises: testing: vitest

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were checked with TypeScript 7.0.2 on Node.js 24.

## 1. 🟢 The first test

**Task:** write a function `add` and a test that checks `add(1, 2)`.

**Expected result:** the test passes.

<details><summary>Hint</summary>

`expect(add(1, 2)).toBe(3)`.

</details>

<details><summary>Solution</summary>

`calc.ts`:

```ts
export const add = (a: number, b: number): number => a + b;
```

```ts
import { expect, it } from "vitest";
import { add } from "./calc.js";

it("adds", () => {
  expect(add(1, 2)).toBe(3);
});
```

</details>

## 2. 🟡 An exception

**Task:** check that `div(1, 0)` throws a `RangeError` with the message `division by zero`.

**Expected result:** the test passes.

<details><summary>Hint</summary>

wrap the call in a function.

</details>

<details><summary>Solution</summary>

`calc.ts`:

```ts
export const add = (a: number, b: number): number => a + b;

export function div(a: number, b: number): number {
  if (b === 0) throw new RangeError("division by zero");
  return a / b;
}
```

```ts
import { expect, it } from "vitest";
import { div } from "./calc.js";

it("throws", () => {
  expect(() => div(1, 0)).toThrow(RangeError);
  expect(() => div(1, 0)).toThrow("division by zero");
});
```

</details>

## 3. 🔴 Mocks and time

**Task:** using fake timers, check that a function scheduled with `setTimeout(fn, 1000)` is not called after 999 ms and is called after 1000 ms.

**Expected result:** the test passes.

<details><summary>Hint</summary>

`vi.useFakeTimers()`, `vi.advanceTimersByTime()`.

</details>

<details><summary>Solution</summary>

```ts
import { expect, it, vi } from "vitest";

it("fires after one second", () => {
  vi.useFakeTimers();
  const fn = vi.fn();
  setTimeout(fn, 1000);
  vi.advanceTimersByTime(999);
  expect(fn).not.toHaveBeenCalled();
  vi.advanceTimersByTime(1);
  expect(fn).toHaveBeenCalledOnce();
  vi.useRealTimers();
});
```

</details>
