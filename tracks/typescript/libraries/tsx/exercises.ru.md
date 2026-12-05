---
title: "Упражнения: tsx"
lang: ru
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

# Упражнения: tsx

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены: TypeScript 7.0.2, Node.js 24.

## 1. 🟢 Запуск с аргументами

**Задача:** напишите скрипт, печатающий аргументы командной строки.

**Ожидаемый результат:** массив аргументов после имени файла.

<details><summary>Подсказка</summary>

`process.argv.slice(2)`.

</details>

<details><summary>Решение</summary>

`args.ts`:

```ts
console.log(process.argv.slice(2));
```

```console
$ npx tsx args.ts a --flag b
[ 'a', '--flag', 'b' ]
```

</details>

## 2. 🟡 Алиас пути

**Задача:** настройте `@/*` и импортируйте модуль по алиасу.

**Ожидаемый результат:** скрипт печатает 42.

<details><summary>Подсказка</summary>

`paths` в `tsconfig.json`, относительные пути.

</details>

<details><summary>Решение</summary>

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

## 3. 🔴 enum в node и tsx

**Задача:** запустите один и тот же файл с `enum` через `node` и через `tsx`.

**Ожидаемый результат:** в `node` ошибка, в tsx — результат.

<details><summary>Подсказка</summary>

`enum` требует генерации кода.

</details>

<details><summary>Решение</summary>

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
