---
title: "TypeScript in production: expert"
lang: en
track: typescript
kind: module
doc: expert
slug: 21-typescript-in-production
part: 3
tags: [typescript,migration,allowjs,checkjs,jsdoc,strict,api-design,branded-types,ts-expect-error]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# TypeScript in production: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Version: TypeScript 7.0.2, Node.js 24.15.

## Reference

| Tool | What it does | Notes |
|---|---|---|
| `allowJs` | includes `.js` in the project | no checking if `checkJs: false` |
| `checkJs` | checks all `.js` | the equivalent of `// @ts-check` for all files |
| `// @ts-check` | checks one `.js` | when `checkJs: false` |
| `// @ts-nocheck` | switches off checking for a file | when `checkJs: true` |
| `// @ts-ignore` | suppresses the error of the next line | does not report if there is nothing to suppress |
| `// @ts-expect-error` | suppresses and requires an error | an error if there is none |
| `strict` | a set of strict flags | includes `noImplicitAny`, `strictNullChecks` among others |
| `noImplicitAny` | forbids implicit `any` | the first migration step |
| `strictNullChecks` | `null` and `undefined` are separate types | the second step |
| `noUncheckedIndexedAccess` | indexes give `T \| undefined` | not part of `strict` |
| `exactOptionalPropertyTypes` | `?` is not equal to `\| undefined` | not part of `strict` |
| `satisfies` | a check without widening the type | an expression operator |
| JSDoc tags | `@param`, `@returns`, `@type`, `@typedef` | types in `.js` |

> ⚠️ Check: the full list of flags that make up `strict` in TypeScript 7 and the effect of `noUncheckedIndexedAccess`/`exactOptionalPropertyTypes` — see the TSConfig documentation; not run here.

## Internals

A `.js` file included through `allowJs` is parsed by the same parser but with additional rules: types are taken from JSDoc, and some JavaScript constructs are inferred specially. Turning on `checkJs` does not change emit: the files stay JavaScript. The comment directives `@ts-ignore` and `@ts-expect-error` act on the next line and are applied after checking: the compiler removes the errors on that line, and for `@ts-expect-error` adds an error if there was nothing to remove.

> ⚠️ Check: the details of JavaScript parsing and JSDoc-based inference in TypeScript 7 — see the documentation; only the behaviour shown in the examples was verified in these materials.

## Gotchas

- **`@ts-expect-error` without an error gives an error itself.** Verified above: `Unused '@ts-expect-error' directive`.
- **`@ts-ignore` does not report that it is outdated** and can hide a new error on the same line.
- **Without `types: ["node"]` `console` in `.js` is an error.** In TypeScript 7 `types` is empty by default; Node.js needs `@types/node`.
- **`allowJs` without `checkJs` checks nothing** — it only includes the files in the project.
- **An `as` cast does not check data:** it is an assertion to the compiler.
- **A brand exists only at the type level:** at run time `UserId` stays a plain string, and validation has to be done at creation.

## Trade-offs and alternatives

- **JSDoc or `.ts`:** JSDoc needs no build but is less expressive; `.ts` is the full syntax at the price of a compilation step.
- **Gradual migration or a rewrite:** gradual is safer but keeps a mixed project for longer.
- **A brand or a wrapper class:** a brand is free at run time; a class gives a check at creation and methods.
- **`@ts-expect-error` or a fix:** the directive is a debt: record its reason and deadline.

## Interview questions

<details><summary>1. How do you migrate a JavaScript project gradually?</summary>

Turn on `allowJs`, check files one by one through `// @ts-check` or `checkJs`, then rename them to `.ts`.

→ [basics](basics.en.md#gradual-migration)

</details>

<details><summary>2. How does `checkJs` differ from `// @ts-check`?</summary>

`checkJs` checks all `.js` files of the project; `// @ts-check` checks one file.

→ [basics](basics.en.md#checking-javascript-checkjs-and-ts-check)

</details>

<details><summary>3. How do you give types in `.js`?</summary>

With JSDoc comments: `@param`, `@returns`, `@type`; they are checked with `checkJs` or `@ts-check`.

→ [basics](basics.en.md#types-in-javascript-jsdoc)

</details>

<details><summary>4. Where to start turning on `strict`?</summary>

With `noImplicitAny`, then `strictNullChecks`, then the other flags, one by one, fixing errors in batches.

→ [basics](basics.en.md#turning-strictness-on-one-flag-at-a-time)

</details>

<details><summary>5. Why is `@ts-expect-error` better than `@ts-ignore`?</summary>

If there is no error, it becomes an error itself and reminds you to remove the directive.

→ [advanced theory](advanced.en.md#suppression-directives)

</details>

<details><summary>6. Why is data from the boundary `unknown`?</summary>

The `unknown` type forces a check before use; an `as` cast only promises.

→ [advanced theory](advanced.en.md#data-at-the-boundary-unknown-and-a-check)

</details>

<details><summary>7. What is a branded type?</summary>

A type like `string & { __brand: ... }` that makes structurally identical identifiers incompatible; at run time it is a plain string.

→ [advanced theory](advanced.en.md#branded-types)

</details>

<details><summary>8. Overloads or generics?</summary>

Generics when the result depends on the argument type uniformly; overloads for a finite set of call forms.

→ [advanced theory](advanced.en.md#overloads-or-generics)

</details>

<details><summary>9. What does `satisfies` do?</summary>

It checks a value against a type without widening the inferred type.

→ [advanced theory](advanced.en.md#satisfies)

</details>

<details><summary>10. Why does `allowJs` alone check nothing?</summary>

It only includes the files in the project; checking is turned on by `checkJs` or `// @ts-check`.

→ [expert theory](expert.en.md#gotchas)

</details>

<details><summary>11. What does `// @ts-nocheck` give?</summary>

It switches off checking for a file while `checkJs` is on; useful for files not yet migrated.

→ [expert theory](expert.en.md#reference)

</details>

<details><summary>12. When is a wrapper class better than a brand?</summary>

When a check at creation and methods are needed; a brand is free at run time but checks nothing.

→ [expert theory](expert.en.md#trade-offs-and-alternatives)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [08 · Modules and tsconfig](../08-modules-and-tsconfig/overview.en.md)
- [13 · Errors and validation](../13-errors-and-validation/overview.en.md)
- [15 · Declaration files](../15-declaration-files/overview.en.md)

## Sources

- [TSConfig: strict](https://www.typescriptlang.org/tsconfig/#strict)
- [TypeScript: Migrating from JavaScript](https://www.typescriptlang.org/docs/handbook/migrating-from-javascript.html)
- [TypeScript: JSDoc Reference](https://www.typescriptlang.org/docs/handbook/jsdoc-supported-types.html)
