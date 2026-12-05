---
title: "Файлы деклараций: базовая теория"
lang: ru
track: typescript
kind: module
doc: basics
slug: 15-declaration-files
part: 2
tags: [typescript,declaration-files,d-ts,definitelytyped,module-augmentation,declaration-merging,ambient-declarations]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Файлы деклараций: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены `tsc --strict` (TypeScript 7.0.2) и, где это возможно, запущены на Node.js 24.15. Файлы примера лежат в одной папке.

## Файл .d.ts рядом с JavaScript

Файл `.d.ts` описывает типы для JavaScript-файла с тем же именем. Ключевое слово `declare` сообщает, что реализация существует в другом месте:

`legacy.js`:

```js
export function greet(name) { return "hi " + name; }
export const VERSION = "1.0";
```

`legacy.d.ts`:

```ts
export declare function greet(name: string): string;
export declare const VERSION: string;
```

```ts
import { greet, VERSION } from "./legacy.js";
console.log(greet("Ann"), VERSION);
```

```text
hi Ann 1.0
```

Теперь вызов с неверным аргументом не пройдёт проверку:

`legacy.js`:

```js
export function greet(name) { return "hi " + name; }
export const VERSION = "1.0";
```

`legacy.d.ts`:

```ts
export declare function greet(name: string): string;
export declare const VERSION: string;
```

```ts
import { greet } from "./legacy.js";
greet(1);
```

```text
main.ts(2,7): error TS2345: Argument of type 'number' is not assignable to parameter of type 'string'.
```

Без `.d.ts` компилятор не знает типов JavaScript-файла и сообщает об этом:

`legacy.js`:

```js
export function greet(name) { return "hi " + name; }
export const VERSION = "1.0";
```

```ts
import { greet } from "./legacy.js";
console.log(greet("Ann"));
```

```text
main.ts(1,23): error TS7016: Could not find a declaration file for module './legacy.js'. 'legacy.js' implicitly has an 'any' type.
```

## Пакет без типов

Пакет без деклараций вызывает ту же ошибку TS7016, а компилятор подсказывает два решения — пакет `@types/…` или файл с `declare module`:

```ts
import x from "no-types-pkg";
console.log(x);
```

```text
main.ts(1,15): error TS7016: Could not find a declaration file for module 'no-types-pkg'. 'node_modules/no-types-pkg/index.js' implicitly has an 'any' type.
  Try `npm i --save-dev @types/no-types-pkg` if it exists or add a new declaration (.d.ts) file containing `declare module 'no-types-pkg';`
```

Быстрое решение — краткая форма `declare module`: все импорты становятся `any`.

`types.d.ts`:

```ts
declare module "no-types-pkg";
```

```ts
import x from "no-types-pkg";
const n: string = x.anything.goes();       // x is any
console.log(typeof n);
```

Лучше описать нужную часть:

`types.d.ts`:

```ts
declare module "no-types-pkg" {
  const value: number;
  export default value;
}
```

```ts
import x from "no-types-pkg";
const n: number = x;
console.log(n);
```

## Пакеты @types

Типы для многих JavaScript-пакетов опубликованы отдельно в пространстве имён `@types` (проект DefinitelyTyped): для пакета `express` это `@types/express`. Такой пакет ставят как зависимость разработки. Если в `tsconfig.json` задан массив `types`, подключаются только перечисленные пакеты (см. [модуль 08](../08-modules-and-tsconfig/overview.ru.md)).

## Глобальные объявления

Имена, которые создаёт среда (например, переменная, подставляемая сборщиком), объявляют в файле `.d.ts` без `import`/`export`. `declare var` виден и через `globalThis`:

`globals.d.ts`:

```ts
declare var APP_VERSION: string;
```

```ts
console.log(typeof globalThis.APP_VERSION, APP_VERSION.toUpperCase());
```

`declare const` создаёт глобальное имя, но в `globalThis` его нет:

`globals.d.ts`:

```ts
declare const APP_VERSION: string;
```

```ts
console.log(globalThis.APP_VERSION);
```

```text
main.ts(1,24): error TS2339: Property 'APP_VERSION' does not exist on type 'typeof globalThis'.
```

## Генерация деклараций

При `"declaration": true` компилятор создаёт `.d.ts` из исходников; `emitDeclarationOnly` пишет только их. Приватные члены классов в декларации теряют типы:

`src/a.ts`:

```ts
export interface P { x: number }
export function mk(x: number): P { return { x }; }
export const k = mk(1);
export class C {
  private n = 1;
  get(): number { return this.n; }
}
```

```console
$ npx tsc -p .
```

`types/a.d.ts`:

```ts
export interface P {
    x: number;
}
export declare function mk(x: number): P;
export declare const k: P;
export declare class C {
    private n;
    get(): number;
}
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [08 · Модули и tsconfig](../08-modules-and-tsconfig/overview.ru.md)

## Источники

- [TypeScript Handbook: Declaration Files — Introduction](https://www.typescriptlang.org/docs/handbook/declaration-files/introduction.html)
- [TypeScript Handbook: Declaration Files — Do's and Don'ts](https://www.typescriptlang.org/docs/handbook/declaration-files/do-s-and-don-ts.html)
- [TypeScript: Modules Reference — Ambient modules](https://www.typescriptlang.org/docs/handbook/modules/reference.html)
