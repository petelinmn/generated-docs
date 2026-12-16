---
title: "03 · Price list and discounts"
lang: en
track: typescript
kind: code-review
doc: task
slug: 03-price-list
part: 1
tags: [code-review]
versions: "TypeScript 7.0, Node.js 24"
status: draft
updated: 2026-12-16
---


# 03 · Price list and discounts 🟢

🌐 [Русский](03-price-list.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A module computes the price of an item. Requirements:

- Prices in cents come from the price list passed in; an unknown SKU is an error.
- `discount` is a percentage; not passed means 5, passed `0` means no discount.
- Customer levels are `Basic`, `Silver`, `Gold`; `Basic` is a level too.
- `describe` returns the level name, or `"guest"` if no level is passed.

## Code

`price-list.ts`:

```typescript
export enum Level {
  Basic,
  Silver,
  Gold,
}

export function price(list: Record<string, number>, sku: string, discount?: number): number {
  const base = list[sku]
  const percent = discount || 5
  return base - (base * percent) / 100
}

export function describe(level?: Level): string {
  if (!level) {
    return 'guest'
  }
  return Level[level]
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**4 problems:** 2 blockers and 2 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 8 · blocker · a missing key is typed as `number`**

Without `noUncheckedIndexedAccess` the type of `list[sku]` is `number` although it may be `undefined`. An unknown SKU gives `NaN` that reaches the bill. Check presence (`Object.hasOwn`) and enable `noUncheckedIndexedAccess`.

**PR comment:** "Blocker: an unknown SKU gives `NaN`"

</details>

<details><summary>Problem 2</summary>

**Line 9 · important · `0` is replaced with 5**

`||` reacts to any falsy value. Optional parameters need `??`.

**PR comment:** "`??`, not `||`"

</details>

<details><summary>Problem 3</summary>

**Line 10 · important · cents come out fractional**

`999 − 5%` is `949.05` cents. Round by the agreed rule.

**PR comment:** "An amount in cents must be an integer"

</details>

<details><summary>Problem 4</summary>

**Line 14 · blocker · the first `enum` member is zero**

`Level.Basic === 0`, and `!0` is true: a basic customer is shown as a guest. Compare with `undefined` or start the `enum` at 1.

**PR comment:** "Blocker: `Basic` turns into a guest"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 17.** The reverse mapping `Level[0] === 'Basic'` exists for numeric enums, so the name comes out right. String enums have no such mapping.

</details>

<details><summary>Comments that do not count</summary>

`enum` emits code and is rejected by `erasableSyntaxOnly`; an `as const` object is a common replacement. The range of `discount` is not checked.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/price-list.ts](code/fixed/price-list.ts), [code/tests/price-list.test.ts](code/tests/price-list.test.ts).

```bash
cd tracks/typescript/code-review/code
npx vitest run price-list
```

</details>

<details><summary>Related materials</summary>

- [Basic types](../modules/02-basic-types/overview.en.md)
- [Modules and tsconfig](../modules/08-modules-and-tsconfig/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Enums: reverse mappings](https://www.typescriptlang.org/docs/handbook/enums.html#reverse-mappings)
- [noUncheckedIndexedAccess](https://www.typescriptlang.org/tsconfig/#noUncheckedIndexedAccess)

</details>
