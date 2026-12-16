---
title: "09 · Memoising asynchronous calls"
lang: en
track: typescript
kind: code-review
doc: task
slug: 09-memoize
part: 3
tags: [code-review]
versions: "TypeScript 7.0, Node.js 24"
status: draft
updated: 2026-12-16
---


# 09 · Memoising asynchronous calls 🔴

🌐 [Русский](09-memoize.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A generic wrapper caches the results of an asynchronous function. Requirements:

- The argument and result types are preserved.
- Different arguments must not share an entry.
- Concurrent calls with equal arguments run the function once.
- An error is not cached.
- The wrapper can be applied to an object method: `this` is preserved.

## Code

`memoize.ts`:

```typescript
const cache = new Map<string, unknown>()

export function memoize<T extends Function>(fn: T): T {
  return (async (...args: any[]) => {
    const key = args.join(',')
    if (cache.has(key)) {
      return cache.get(key)
    }
    const result = await fn(...args)
    cache.set(key, result)
    return result
  }) as any
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**5 problems:** 2 blockers and 3 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 1 · blocker · one cache for all functions**

The cache lives at module level: `getUser(7)` and `getOrder(7)` get the same key, and the second function returns the wrong object, while the type promises the right one. Create the `Map` inside `memoize`.

**PR comment:** "Blocker: functions see each other's results"

</details>

<details><summary>Problem 2</summary>

**Lines 3 and 12 · important · the types are lost**

`Function` accepts anything and is called unchecked inside, and `as any` disables the result check. For a synchronous function type `T` lies: it starts returning a promise. Describe the signature with `Args` and `Result` parameters.

**PR comment:** "`Function` and `any` hide type errors"

</details>

<details><summary>Problem 3</summary>

**Line 4 · important · an arrow function loses `this`**

An arrow function has no `this` of its own, and `fn(...args)` is called without an object. A method wrapped this way crashes. Return a `function` and call `fn.apply(this, args)`.

**PR comment:** "Methods need `this`"

</details>

<details><summary>Problem 4</summary>

**Line 5 · blocker · keys collide**

`('x,y', 'z')` and `('x', 'y,z')` give the same string; every object becomes `[object Object]`. Use `JSON.stringify` and limit `Args` to primitives.

**PR comment:** "Blocker: different arguments, one key"

</details>

<details><summary>Problem 5</summary>

**Line 9 · important · concurrent calls all run**

The entry appears after the `await`. Put the promise itself into the cache before waiting and delete it if it rejects.

**PR comment:** "Cache the promise, not the result"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 6.** Checking with `has` rather than by value is right: `0` and `undefined` are cached too.

</details>

<details><summary>Comments that do not count</summary>

The cache is unlimited in size and time. `JSON.stringify` does not tell `NaN` from `null`.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/memoize.ts](code/fixed/memoize.ts), [code/tests/memoize.test.ts](code/tests/memoize.test.ts).

```bash
cd tracks/typescript/code-review/code
npx vitest run memoize
```

</details>

<details><summary>Related materials</summary>

- [Generics](../modules/06-generics/overview.en.md)
- [Functions](../modules/04-functions/overview.en.md)

</details>

<details><summary>Sources</summary>

- [this in functions](https://www.typescriptlang.org/docs/handbook/2/functions.html#declaring-this-in-a-function)
- [Array.prototype.join](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Array/join)

</details>
