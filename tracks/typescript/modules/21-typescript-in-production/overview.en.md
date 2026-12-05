---
title: "TypeScript in production"
lang: en
track: typescript
kind: module
doc: overview
slug: 21-typescript-in-production
part: 3
levels: [1, 2, 3, 4]
tags: [typescript,migration,allowjs,checkjs,jsdoc,strict,api-design,branded-types,ts-expect-error]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# TypeScript in production

🌐 [Русский](overview.ru.md) · **English**

> How to move a project from JavaScript to TypeScript gradually, how to turn on strict checks one at a time, and how to design public API types so that they are convenient and safe to use.

## In short

Moving to TypeScript does not require stopping development. The `allowJs` and `checkJs` options let `.js` and `.ts` live in one project and turn checking on file by file: with a `// @ts-check` comment or JSDoc annotations. Strictness is raised gradually: first `noImplicitAny`, then `strictNullChecks`, then the rest of the `strict` family. The `@ts-expect-error` directive records known problems without hiding new ones. At the boundary of the system (JSON, user input, network) data is treated as `unknown` and checked. More on checking is in [module 13](../13-errors-and-validation/overview.en.md); on project setup in [module 08](../08-modules-and-tsconfig/overview.en.md); on speed in [module 20](../20-compiler-performance/overview.en.md).

## Key ideas

- Migration is gradual: `allowJs` + `checkJs` or `// @ts-check` per file.
- JSDoc gives types in `.js` without renaming.
- `strict` is turned on one flag at a time, recording the number of errors.
- `@ts-expect-error` is better than `@ts-ignore`: it tells you when the suppression became unnecessary.
- Data from the boundary is `unknown` plus a check.
- In a public API: explicit types, unions instead of flags, branded types for identifiers.
- Do not use `any` as a "temporary" solution without a plan to remove it.

## Minimal example

`src/total.js`:

```js
export function total(items) {
  return items.reduce((s, i) => s + i.price, 0);
}
```

With `checkJs: true` JavaScript is checked too:

```console
$ npx tsc -p .   # allowJs, checkJs: true
src/total.js(1,23): error TS7006: Parameter 'items' implicitly has an 'any' type.
src/total.js(2,24): error TS7006: Parameter 's' implicitly has an 'any' type.
src/total.js(2,27): error TS7006: Parameter 'i' implicitly has an 'any' type.
```

## When to use and when not

| Situation | Approach |
|---|---|
| A large JS code base | `allowJs`, then `@ts-check` file by file |
| A small new module | `.ts` right away |
| A library for various consumers | explicit public API types |
| Data from an external boundary | `unknown` + a check |

- ❌ Do not rewrite everything in one commit: the errors will drown in noise.
- ❌ Do not suppress errors with `@ts-ignore` without a comment giving the reason.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | `allowJs`, `checkJs`, JSDoc, turning on `strict` gradually |
| [2. Advanced theory](advanced.en.md) | suppression directives, `unknown` at the boundary, API design: brands, unions, overloads, `satisfies` |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn typescript 21-typescript-in-production level 5` |
| 6. Tests | not created yet — `/learn typescript 21-typescript-in-production level 6` |

## Related materials

- [08 · Modules and tsconfig](../08-modules-and-tsconfig/overview.en.md)
- [13 · Errors and validation](../13-errors-and-validation/overview.en.md)
- [15 · Declaration files](../15-declaration-files/overview.en.md)
- [20 · Compiler performance](../20-compiler-performance/overview.en.md)
- [type-fest (library)](../../libraries/type-fest/overview.en.md) — utility types and `Tagged`
