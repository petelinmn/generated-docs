---
title: "01 · Cart total"
lang: en
track: javascript
kind: code-review
doc: task
slug: 01-cart-total
part: 1
tags: [code-review]
versions: "Node.js 24"
status: draft
updated: 2026-12-16
---


# 01 · Cart total 🟢

🌐 [Русский](01-cart-total.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

An online shop computes the order total. Requirements:

- Prices arrive as **strings** in cents (`"1990"`), the quantity as a number or a string from a form.
- The total is the sum of "price × quantity".
- `discount` is a percentage from 0 to 100; the default is 10. The value `0` means "no discount".
- The array of items passed in is not modified.
- The receipt lists items by cost, largest first.

## Code

`cart-total.js`:

```javascript
export function cartTotal(items, discount) {
  const percent = discount || 10

  let total = 0
  for (const i in items) {
    const item = items[i]
    total = total + item.price * item.quantity
  }

  const lines = items.sort((a, b) => a.price * a.quantity < b.price * b.quantity)

  return { total: total - (total * percent) / 100, lines }
}

export function addShipping(price, shipping) {
  return price + shipping
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**5 problems:** 2 blockers and 3 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 2 · important · a 0% discount turns into 10%**

`||` takes the right side for any falsy left side, `0` included. Use `??`: it applies only to `null` and `undefined`.

**PR comment:** "`??` instead of `||`: zero is a valid value"

</details>

<details><summary>Problem 2</summary>

**Line 10 · blocker · the caller's array is modified**

`sort` sorts in place and returns the same array. The cart on the page suddenly reorders. Use `toSorted` or a copy `[...items].sort(...)`.

**PR comment:** "`sort` mutates the input, use `toSorted`"

</details>

<details><summary>Problem 3</summary>

**Line 10 · important · the comparator returns a boolean**

A comparator must return a negative number, zero or a positive one. `true`/`false` become `1`/`0`, "less than" never happens, and the order here does not change. Write `cost(b) - cost(a)`.

**PR comment:** "The comparator must return a number"

</details>

<details><summary>Problem 4</summary>

**Line 12 · important · fractions of a cent are not rounded**

A 15% discount on 999 cents gives `849.15` cents. Round the result and agree on the rule.

**PR comment:** "An amount in cents must be an integer"

</details>

<details><summary>Problem 5</summary>

**Line 16 · blocker · strings are concatenated**

The values are strings: `"100" + "50"` is `"10050"`. `*` converts strings to numbers, `+` does not. Convert explicitly with `Number(...)`.

**PR comment:** "Blocker: `+` concatenates strings, use `Number`"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 7.** Strings are safe here: `*` converts both operands to numbers and `total` stays a number. Converting explicitly is still better, as the function below shows.

</details>

<details><summary>Comments that do not count</summary>

`for...in` over an array walks string keys, added properties included: use `for...of` or `reduce`. There is no input validation (`Number("abc")` is `NaN`).

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/cart-total.js](code/fixed/cart-total.js), [code/tests/cart-total.test.js](code/tests/cart-total.test.js).

```bash
cd tracks/javascript/code-review/code
node --test tests/cart-total.test.js
```

</details>

<details><summary>Related materials</summary>

- [Types and values](../modules/02-types-and-values/overview.en.md)
- [Arrays and collections](../modules/07-arrays-and-collections/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Array.prototype.sort](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Array/sort)
- [Nullish coalescing](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Operators/Nullish_coalescing)

</details>
