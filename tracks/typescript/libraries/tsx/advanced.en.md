---
title: "tsx: advanced"
lang: en
track: typescript
kind: library
doc: advanced
slug: tsx
part: 2
tags: [tsx,typescript,runner,esm,commonjs,esbuild]
versions: "tsx 4.23.15, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# tsx: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md). Version: tsx 4.23.15, TypeScript 7.0.2, Node.js 24.15.

## Paths from tsconfig

tsx reads `paths` from `tsconfig.json`: the alias `@/*` resolves to `./src/*`. In TypeScript 7 the `baseUrl` option is removed, so the `paths` entries are written relative to `tsconfig.json`:

`tsconfig.json`:

```json
{
  "compilerOptions": {
    "module": "nodenext",
    "target": "es2023",
    "strict": true,
    "paths": {
      "@/*": [
        "./src/*"
      ]
    }
  }
}
```

`src/util.ts`:

```ts
export const double = (n: number): number => n * 2;
```

`main.ts`:

```ts
import { double } from "@/util.ts";

console.log(double(21));
```

```console
$ npx tsx main.ts
42
```

## enum: tsx and Node.js built-in type stripping

Node.js built-in type stripping removes only annotations and cannot generate code. Constructs that need code (`enum`, `namespace`) are not supported there but work in tsx:

`enum.ts`:

```ts
enum Color {
  Red,
  Green,
}
console.log(Color.Green);
```

```console
$ npx tsx enum.ts
1
```

```console
$ node enum.ts
node:internal/modules/run_main:107
    triggerUncaughtException(
    ^

enum.ts:1
  > enum Color {
      Red,
      Green,
  > }
    console.log(Color.Green);

SyntaxError [ERR_UNSUPPORTED_TYPESCRIPT_SYNTAX]: TypeScript enum is not supported in strip-only mode
  code: 'ERR_UNSUPPORTED_TYPESCRIPT_SYNTAX'
}

Node.js v24.15.0
```

## Attaching to node: --import

The same loader can be attached to plain `node`, for example for tests or other tools that launch `node`:

```console
$ node --import tsx enum.ts
1
```

## Common mistakes

- **Treating tsx as a type check:** code with errors runs.
- **Relying on `enum` and `namespace`:** they will not run in plain Node.js; prefer `as const` objects (see [module 02](../../modules/02-basic-types/overview.en.md)).
- **Using `baseUrl`:** it is removed in TypeScript 7; write relative `paths`.
- **Running in production without a build** without weighing the start-up time and the dependency on the loader.

## Related materials

- [Basic theory](basics.en.md)
- [Expert theory](expert.en.md)
- [08 · Modules and tsconfig](../../modules/08-modules-and-tsconfig/overview.en.md)

## Sources

- [tsx: TypeScript path aliases](https://tsx.is/typescript)
- [tsx: Node.js enhancement](https://tsx.is/node)
- [Node.js: Running TypeScript natively](https://nodejs.org/api/typescript.html)
