---
title: "02 · Settings with overrides"
lang: en
track: javascript
kind: code-review
doc: task
slug: 02-settings-merge
part: 1
tags: [code-review]
versions: "Node.js 24"
status: draft
updated: 2026-12-16
---


# 02 · Settings with overrides 🟢

🌐 [Русский](02-settings-merge.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A service merges default settings with user settings from a JSON request. Requirements:

- A new object is returned; `DEFAULTS` never change.
- Nested objects are merged key by key, arrays and primitives are replaced.
- Request data must not affect other objects of the program.
- `isEnabled(settings, name)` returns `true` only if the flag is explicitly on.

## Code

`settings-merge.js`:

```javascript
export const DEFAULTS = {
  theme: { color: 'blue', size: 12 },
  flags: { beta: false },
}

function merge(target, source) {
  for (const key in source) {
    if (typeof source[key] === 'object') {
      target[key] = merge(target[key] || {}, source[key])
    } else {
      target[key] = source[key]
    }
  }
  return target
}

export function buildSettings(overrides) {
  return merge({ ...DEFAULTS }, overrides)
}

export function isEnabled(settings, name) {
  return name in settings.flags
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**4 problems:** 2 blockers and 2 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 8 · important · `null` and arrays count as objects**

`typeof null` and `typeof []` are `'object'`. An array becomes an object with keys `0`, `1`, and `null` does not replace the value. Check explicitly: not `null`, not an array.

**PR comment:** "`null` and arrays must replace, not merge"

</details>

<details><summary>Problem 2</summary>

**Line 9 · blocker · prototype pollution**

For a `__proto__` key produced by `JSON.parse`, `target[key]` is `Object.prototype`, and the merge writes straight into it. The property appears on **every** object of the program, `isAdmin` for instance. Skip the keys `__proto__`, `constructor`, `prototype`.

**PR comment:** "Blocker: prototype pollution through `__proto__`"

</details>

<details><summary>Problem 3</summary>

**Line 18 · blocker · a shallow copy mutates `DEFAULTS`**

Spread copies the top level only: `theme` and `flags` stay the same objects. One user's settings become the defaults for everyone. Use `structuredClone(DEFAULTS)`.

**PR comment:** "Blocker: settings leak into `DEFAULTS`"

</details>

<details><summary>Problem 4</summary>

**Line 22 · important · presence is checked instead of the value**

`in` is true for `beta: false` and for inherited properties such as `toString`. Check `Object.hasOwn(...)` and `=== true`.

**PR comment:** "A disabled flag counts as enabled"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 11.** Assigning a primitive by value is fine here: the data comes from JSON, which has no functions, and primitives are copied.

</details>

<details><summary>Comments that do not count</summary>

No type validation: `size: "large"` from a request passes. Validate incoming settings with a schema, for instance [Zod](../libraries/zod/overview.en.md).

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/settings-merge.js](code/fixed/settings-merge.js), [code/tests/settings-merge.test.js](code/tests/settings-merge.test.js).

```bash
cd tracks/javascript/code-review/code
node --test tests/settings-merge.test.js
```

</details>

<details><summary>Related materials</summary>

- [Objects and prototypes](../modules/05-objects-and-prototypes/overview.en.md)
- [Security](../modules/20-security/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Spread syntax](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Operators/Spread_syntax)
- [structuredClone](https://developer.mozilla.org/en-US/docs/Web/API/Window/structuredClone)

</details>
