---
title: "ts-pattern: basics"
lang: en
track: typescript
kind: library
doc: basics
slug: ts-pattern
part: 2
tags: [ts-pattern,pattern-matching,discriminated-unions,exhaustive,typescript]
versions: "ts-pattern 5.9.2, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# ts-pattern: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were run on ts-pattern 5.9.2, TypeScript 7.0.2 (`strict`) and Node.js 24.15.

## The first match expression

`match(value)` starts the chain, `.with(pattern, handler)` adds branches, `.exhaustive()` finishes it. The handler receives the value narrowed by the pattern: in the `circle` branch `r` is available, in `square` — `side`.

```ts
import { match } from "ts-pattern";

type Shape =
  | { kind: "circle"; r: number }
  | { kind: "square"; side: number }
  | { kind: "rect"; w: number; h: number };

const area = (s: Shape): number =>
  match(s)
    .with({ kind: "circle" }, ({ r }) => Math.PI * r ** 2)
    .with({ kind: "square" }, ({ side }) => side ** 2)
    .with({ kind: "rect" }, ({ w, h }) => w * h)
    .exhaustive();

console.log(area({ kind: "square", side: 3 }));
console.log(area({ kind: "rect", w: 2, h: 5 }));
console.log(area({ kind: "circle", r: 1 }).toFixed(3));
```

```text
9
10
3.142
```

## Completeness check

If you remove a branch, `.exhaustive()` stops compiling:

```ts
import { match } from "ts-pattern";

type Shape =
  | { kind: "circle"; r: number }
  | { kind: "square"; side: number };

export const area = (s: Shape): number =>
  match(s)
    .with({ kind: "circle" }, ({ r }) => Math.PI * r ** 2)
    .exhaustive();
```

```text
snippet.ts(10,6): error TS2349: This expression is not callable.
  Type 'NonExhaustiveError<{ kind: "square"; side: number; }>' has no call signatures.
```

The message points to the uncovered variant `square`. This way adding a new variant to the type immediately shows every place where it has to be handled.

## The default branch: otherwise

When there are too many variants (for example numbers), `.otherwise` — the default branch — is used:

```ts
import { match } from "ts-pattern";

const describe = (n: number): string =>
  match(n)
    .with(0, () => "zero")
    .with(1, () => "one")
    .otherwise((x) => `many (${x})`);

console.log(describe(0), describe(1), describe(7));
```

```text
zero one many (7)
```

## Related materials

- [Overview](overview.en.md)
- [Advanced theory](advanced.en.md)
- [05 · Unions and narrowing](../../modules/05-unions-and-narrowing/overview.en.md)

## Sources

- [ts-pattern: README](https://github.com/gvergnaud/ts-pattern)
- [ts-pattern: match](https://github.com/gvergnaud/ts-pattern#match)
- [ts-pattern: exhaustive](https://github.com/gvergnaud/ts-pattern#exhaustive)
