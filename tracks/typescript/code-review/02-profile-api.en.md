---
title: "02 · A profile from an external API"
lang: en
track: typescript
kind: code-review
doc: task
slug: 02-profile-api
part: 1
tags: [code-review]
versions: "TypeScript 7.0, Node.js 24"
status: draft
updated: 2026-12-16
---


# 02 · A profile from an external API 🟢

🌐 [Русский](02-profile-api.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A client reads a user profile from a third-party API. Requirements:

- The response is JSON `{ "name": string, "email"?: string, "address"?: { "city": string } }`.
- An invalid response is an error with a clear message, not a crash somewhere later.
- `city` returns the city or `"unknown"`.
- `domain` returns the e-mail domain, or `null` if there is no e-mail.

## Code

`profile-api.ts`:

```typescript
export interface Profile {
  name: string
  email?: string
  address?: { city: string }
}

export function parseProfile(json: string): Profile {
  const data: Profile = JSON.parse(json)
  return data
}

export function city(profile: Profile): string {
  return profile.address!.city
}

export function domain(profile: Profile): string | null {
  return profile.email?.split('@')[1] as string
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**3 problems:** 2 blockers and 1 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 8 · blocker · a type is pinned on unchecked data**

`JSON.parse` returns `any`, and the annotation is accepted without any check. From then on the compiler believes `name` is a string. Declare `unknown` and check the fields (or use a schema such as Zod).

**PR comment:** "Blocker: external data is not validated"

</details>

<details><summary>Problem 2</summary>

**Line 13 · blocker · `!` hides a missing field**

The field is declared optional, and `!` tells the compiler to forget it. A profile without an address throws a `TypeError`. Use `profile.address?.city ?? 'unknown'`.

**PR comment:** "Blocker: crashes on a profile without an address"

</details>

<details><summary>Problem 3</summary>

**Line 17 · important · `as string` hides `undefined`**

Without an e-mail or without `@` the result is `undefined` while `string | null` is declared. A caller's `=== null` check fails. Drop the `as` and add `?? null`.

**PR comment:** "It returns `undefined` where `null` is promised"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 4.** A nested type declared inline in an interface is fine: a separate interface is needed only if the type is used elsewhere.

</details>

<details><summary>Comments that do not count</summary>

A syntax error from `JSON.parse` is not wrapped: the caller gets `SyntaxError`, not "invalid profile". With several such responses in a project, hand-written checks give way to [Zod](../libraries/zod/overview.en.md).

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/profile-api.ts](code/fixed/profile-api.ts), [code/tests/profile-api.test.ts](code/tests/profile-api.test.ts).

```bash
cd tracks/typescript/code-review/code
npx vitest run profile-api
```

</details>

<details><summary>Related materials</summary>

- [Errors and data validation](../modules/13-errors-and-validation/overview.en.md)
- [Zod](../libraries/zod/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Non-null assertion operator](https://www.typescriptlang.org/docs/handbook/2/everyday-types.html#non-null-assertion-operator-postfix-)
- [unknown](https://www.typescriptlang.org/docs/handbook/2/functions.html#unknown)

</details>
