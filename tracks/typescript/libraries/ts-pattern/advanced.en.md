---
title: "ts-pattern: advanced"
lang: en
track: typescript
kind: library
doc: advanced
slug: ts-pattern
part: 2
tags: [ts-pattern,pattern-matching,discriminated-unions,exhaustive,typescript]
versions: "ts-pattern 5.9.2, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# ts-pattern: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md). Version: ts-pattern 5.9.2, TypeScript 7.0.2, Node.js 24.15.

## P patterns

The `P` object holds ready-made patterns: types (`P.string`, `P.number`), conditions (`P.number.gt(100)`), arrays (`P.array(...)`), `P.nullish` and others. Branches are checked from top to bottom and the first matching one fires:

```ts
import { match, P } from "ts-pattern";

const classify = (v: unknown): string =>
  match(v)
    .with(P.string, (s) => `string of length ${s.length}`)
    .with(P.number.gt(100), (n) => `big number ${n}`)
    .with(P.number, (n) => `number ${n}`)
    .with(P.array(P.string), (a) => `strings: ${a.join(",")}`)
    .with({ id: P.number }, (o) => `object with id ${o.id}`)
    .with(P.nullish, () => "nothing")
    .otherwise(() => "unknown");

console.log(classify("hey"));
console.log(classify(500));
console.log(classify(5));
console.log(classify(["a", "b"]));
console.log(classify({ id: 7 }));
console.log(classify(null));
console.log(classify(true));
```

```text
string of length 3
big number 500
number 5
strings: a,b
object with id 7
nothing
unknown
```

## Selecting a part of the value: P.select

`P.select()` passes to the handler not the whole value but the selected part:

```ts
import { match, P } from "ts-pattern";

type Result =
  | { status: "ok"; data: { items: string[] } }
  | { status: "error"; message: string };

const show = (r: Result): string =>
  match(r)
    .with({ status: "ok", data: { items: P.select() } }, (items) => `items: ${items.length}`)
    .with({ status: "error", message: P.select() }, (m) => `error: ${m}`)
    .exhaustive();

console.log(show({ status: "ok", data: { items: ["a", "b"] } }));
console.log(show({ status: "error", message: "boom" }));
```

```text
items: 2
error: boom
```

## Several variants: P.union

`P.union(a, b)` combines several values in one pattern:

```ts
import { match, P } from "ts-pattern";

type Event =
  | { type: "click"; x: number }
  | { type: "key"; key: string }
  | { type: "scroll"; dy: number };

const isPointer = (e: Event): boolean =>
  match(e)
    .with({ type: P.union("click", "scroll") }, () => true)
    .with({ type: "key" }, () => false)
    .exhaustive();

console.log(isPointer({ type: "click", x: 1 }), isPointer({ type: "key", key: "a" }));
```

```text
true false
```

## Tuples

Matching a pair of values is convenient for finite state machines; `P.any` is "any value":

```ts
import { match, P } from "ts-pattern";

type State = "idle" | "loading" | "done";
type Action = "start" | "finish" | "reset";

const next = (s: State, a: Action): State =>
  match([s, a] as const)
    .with(["idle", "start"], () => "loading" as const)
    .with(["loading", "finish"], () => "done" as const)
    .with([P.any, "reset"], () => "idle" as const)
    .otherwise(() => s);

console.log(next("idle", "start"), next("loading", "finish"), next("done", "reset"), next("idle", "finish"));
```

```text
loading done idle idle
```

## A type guard: isMatching

`isMatching(pattern)` returns a guard function suitable for checking data from the boundary (but a full check, for example with error messages, is given by [zod](../zod/overview.en.md)):

```ts
import { isMatching, P } from "ts-pattern";

const isUser = isMatching({ id: P.number, name: P.string });

const data: unknown = JSON.parse('{"id":1,"name":"Ann"}');
if (isUser(data)) {
  console.log(data.name.toUpperCase());
}
console.log(isUser({ id: "1" }));
```

```text
ANN
false
```

## What happens at run time when completeness is not met

Types can be bypassed with a cast; then `.exhaustive()` throws an error at run time:

```ts
import { match } from "ts-pattern";

type Shape = { kind: "circle" } | { kind: "square" };

const bad = { kind: "triangle" } as unknown as Shape;
try {
  match(bad)
    .with({ kind: "circle" }, () => 1)
    .with({ kind: "square" }, () => 2)
    .exhaustive();
} catch (e) {
  console.log((e as Error).message);
}
```

```text
Pattern matching error: no pattern matches value {"kind":"triangle"}
```

## Common mistakes

- **`.otherwise` instead of `.exhaustive()`:** a new variant does not cause a compile error.
- **The order of branches:** the first matching one wins; put a special case above a general one.
- **A type cast before `match`:** bypasses the completeness check.
- **A pattern instead of data validation:** `isMatching` does not say which field is wrong.

## Related materials

- [Basic theory](basics.en.md)
- [Expert theory](expert.en.md)
- [05 · Unions and narrowing](../../modules/05-unions-and-narrowing/overview.en.md)
- [zod](../zod/overview.en.md)

## Sources

- [ts-pattern: Patterns](https://github.com/gvergnaud/ts-pattern#patterns)
- [ts-pattern: P.select](https://github.com/gvergnaud/ts-pattern#pselect)
- [ts-pattern: isMatching](https://github.com/gvergnaud/ts-pattern#ismatching)
