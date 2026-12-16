---
title: "05 · Sign-up validation"
lang: en
track: javascript
kind: code-review
doc: task
slug: 05-signup-validation
part: 2
tags: [code-review]
versions: "Node.js 24"
status: draft
updated: 2026-12-16
---


# 05 · Sign-up validation 🟡

🌐 [Русский](05-signup-validation.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

The server validates a sign-up form. Requirements:

- A user name is 3–16 characters: Latin letters, digits and `_` only.
- `findBanned(name)` is `true` if the name contains a banned word; the words are plain strings.
- The welcome page shows the name as text.
- The functions are called many times.

## Code

`signup-validation.js`:

```javascript
const NAME = /[a-zA-Z0-9_]{3,16}/g
const BANNED = ['root', 'admin', 'sys.op']

export function isValidName(name) {
  return NAME.test(name)
}

export function findBanned(name) {
  return BANNED.some((word) => new RegExp(word).test(name))
}

export function welcome(name) {
  return `<h1>Welcome, ${name.replace('<', '&lt;')}!</h1>`
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**4 problems:** 2 blockers and 2 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 1 · blocker · no anchors**

Without `^` and `$` the regular expression looks for a matching **fragment**. `<script>abc` and a string of any length pass. Use `^[a-zA-Z0-9_]{3,16}$`.

**PR comment:** "Blocker: without `^…$` nothing is validated"

</details>

<details><summary>Problem 2</summary>

**Line 5 · important · the `g` flag makes `test` depend on previous calls**

A global expression keeps `lastIndex` and the next call searches from there: the same name passes and fails by turns. Remove `g`. Also check the type: `test(undefined)` searches the string `"undefined"`.

**PR comment:** "`g` + `test` gives random rejections"

</details>

<details><summary>Problem 3</summary>

**Line 9 · important · a word becomes a pattern, case matters**

The dot in `sys.op` means "any character", and `Admin` is not found. A substring search needs only `toLowerCase().includes(word)`.

**PR comment:** "`includes` instead of `RegExp`, and normalise the case"

</details>

<details><summary>Problem 4</summary>

**Line 13 · blocker · only the first character is escaped**

`replace` with a string replaces one occurrence, and `<` is not the only dangerous character. This is XSS. Escape all of them (`&`, `<`, `>`, quotes) or use a template engine and `textContent`.

**PR comment:** "Blocker: XSS, the escaping has holes"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 9.** `some` stops at the first match and returns `false` for an empty list; no separate check is needed.

</details>

<details><summary>Comments that do not count</summary>

The banned list is hard-coded. There is no message for the user: the function returns a boolean only.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/signup-validation.js](code/fixed/signup-validation.js), [code/tests/signup-validation.test.js](code/tests/signup-validation.test.js).

```bash
cd tracks/javascript/code-review/code
node --test tests/signup-validation.test.js
```

</details>

<details><summary>Related materials</summary>

- [Strings, numbers, dates, regular expressions](../modules/08-strings-numbers-dates-regex/overview.en.md)
- [Security](../modules/20-security/overview.en.md)

</details>

<details><summary>Sources</summary>

- [RegExp.prototype.test](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/RegExp/test)
- [String.prototype.replace](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/String/replace)

</details>
