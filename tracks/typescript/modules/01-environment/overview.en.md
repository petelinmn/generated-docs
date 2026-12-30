---
title: "Environment and tools"
lang: en
track: typescript
kind: module
doc: overview
slug: 01-environment
part: 1
levels: [1, 2, 3, 4]
tags: [typescript,tsc,tsconfig,strict,type-stripping]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Environment and tools

🌐 [Русский](overview.ru.md) · **English**

> The TypeScript environment: the `tsc` compiler, `tsconfig.json`, strict mode and running `.ts` files in Node.js.

## In short

TypeScript is a language plus the `tsc` compiler. The compiler does two things: it checks types and (optionally) emits plain JavaScript, erasing annotations. Since version 7.0 `tsc` is a native program and `strict` mode is on by default. You do not have to compile to run: Node.js 24 can strip types and execute `.ts` itself, but there is no type checking then.

## Key ideas

- Types exist only at compile time; at runtime only JavaScript remains.
- `tsc` and running are different steps: `tsc --noEmit` checks, `node app.ts` or `tsx app.ts` runs.
- `tsconfig.json` controls checking and output; `tsc --init` creates a starter file.
- `strict` enables a set of strict checks; in 7.0 it is on by default, and you should not turn it off.
- Node.js erases only "erasable" syntax: `enum` and `namespace` with code need a flag or `tsx`.
- Package types are attached through `types`; in 7.0 the default is an empty list.

## Minimal example

```ts
function greet(name: string): string {
  return "Hello, " + name;
}

console.log(greet("TypeScript"));
console.log(greet(42));
```

Compiler errors:

```text
snippet.ts(6,19): error TS2345: Argument of type 'number' is not assignable to parameter of type 'string'.
```

```text
Hello, TypeScript
Hello, 42
```

The error is found before running, but the program still executed: types were erased and `42` was simply concatenated with a string.

## When to use and when not

| Situation | Choice |
|---|---|
| An application or library maintained for a long time | TypeScript with `strict` |
| A throwaway script of a few lines | JavaScript or `node file.ts` without checking |
| You must run `.ts` with `enum`/decorators | `tsx` or a Node.js flag |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | install, `tsc`, `tsconfig.json`, `strict` mode, running `.ts` in Node.js |
| [2. Advanced theory](advanced.en.md) | `erasableSyntaxOnly`, `verbatimModuleSyntax`, import extensions, `tsx`, project layout |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn typescript 01-environment level 5` |
| 6. Tests | not created yet — `/learn typescript 01-environment level 6` |

## Related materials

- Prerequisite: [01 · JavaScript environment](../../../javascript/modules/01-environment/overview.en.md)
- Next: [02 · Basic types](../02-basic-types/overview.en.md)
- Analogues: [Python: environment](../../../python/modules/01-environment/overview.en.md)
- [02 · Basic types](../02-basic-types/overview.en.md)
- [08 · Modules and configuration](../08-modules-and-tsconfig/overview.en.md)
