---
title: "Exercises: tsx"
lang: en
track: typescript
kind: library
doc: exercises
slug: tsx
part: 2
tags: [tsx,typescript,runner,esm,commonjs,esbuild]
versions: "tsx 4.23.15, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Exercises: tsx

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were checked with TypeScript 7.0.2 on Node.js 24.

## 1. 🟢 Run with arguments

**Task:** write a script that prints the command-line arguments.

**Expected result:** the array of arguments after the file name.

<details><summary>Hint</summary>

`process.argv.slice(2)`.

</details>

<details><summary>Solution</summary>

`args.ts`:

```ts
console.log(process.argv.slice(2));
```

```console
$ npx tsx args.ts a --flag b
[ 'a', '--flag', 'b' ]
```

</details>

## 2. 🟡 A path alias

**Task:** set up `@/*` and import a module by the alias.

**Expected result:** the script prints 42.

<details><summary>Hint</summary>

`paths` in `tsconfig.json`, relative paths.

</details>

<details><summary>Solution</summary>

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

</details>

## 3. 🔴 enum in node and tsx

**Task:** run the same file with an `enum` through `node` and through `tsx`.

**Expected result:** an error in `node`, a result in tsx.

<details><summary>Hint</summary>

`enum` needs code generation.

</details>

<details><summary>Solution</summary>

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

</details>
