---
title: "Файлы деклараций: продвинутая теория"
lang: ru
track: typescript
kind: module
doc: advanced
slug: 15-declaration-files
part: 2
tags: [typescript,declaration-files,d-ts,definitelytyped,module-augmentation,declaration-merging,ambient-declarations]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Файлы деклараций: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Версия: TypeScript 7.0.2, Node.js 24.15.

## Маски модулей

`declare module "*.svg"` описывает все импорты, подходящие под шаблон — полезно для ресурсов, которые обрабатывает сборщик:

`types.d.ts`:

```ts
declare module "*.svg" {
  const url: string;
  export default url;
}
```

`logo.svg`:

```text
<svg/>
```

```ts
import url from "./logo.svg";
const s: string = url;
console.log(s);
```

## Объявления для модулей с export =

Модуль CommonJS с `export =` импортируют формой `import x = require(...)` (в файле `.cts`):

`m.cts`:

```text
function name() { return "m"; }
export = { name };
```

`tsconfig.json`:

```json
{"compilerOptions":{"target":"es2023","module":"nodenext","strict":true,"noEmit":true,"skipLibCheck":true,"types":["node"]},"include":["*.ts","*.cts","*.mts"]}
```

```ts
import m = require("./m.cjs");
console.log(m.name());
```

```text
m
```

## Расширение модуля

Блок `declare module "./lib.js"` внутри файла-модуля **расширяет** существующий модуль: интерфейсы сливаются, поэтому в `Options` появляется новое поле:

`lib.ts`:

```ts
export interface Options { name: string }
export const x = 1;
```

```ts
import type { Options } from "./lib.js";

declare module "./lib.js" {
  interface Options { verbose?: boolean }
}

const o: Options = { name: "x", verbose: true };
console.log(o);
```

```text
{ name: 'x', verbose: true }
```

## Расширение глобальных типов

В файле-модуле глобальные типы расширяют внутри `declare global`:

```ts
export {};

declare global {
  interface Array<T> {
    last(): T | undefined;
  }
}

Array.prototype.last = function () {
  return this[this.length - 1];
};
console.log([1, 2, 3].last());
```

```text
3
```

## Слияние деклараций

Интерфейсы с одним именем в одной области видимости сливаются в один:

```ts
interface Box { w: number }
interface Box { h: number }

const b: Box = { w: 1, h: 2 };
console.log(b);
```

```text
{ w: 1, h: 2 }
```

Функцию можно объединить с `namespace` — так описывают функции со свойствами:

```ts
function greet(n: string) {
  return "hi " + n;
}
namespace greet {
  export const lang = "en";
}
console.log(greet("x"), greet.lang);
```

```text
hi x en
```

## Перегрузки в декларациях

Несколько объявлений `declare function` с одним именем образуют перегрузки; подходящая выбирается по аргументам:

```ts
declare function parse(s: string): number;
declare function parse(s: string, radix: 16): bigint;

const a: number = parse("1");
const b: bigint = parse("ff", 16);
export { a, b };
```

## Типы в package.json

Если пакет поставляет собственные декларации, компилятор берёт их из поля `types` или из условия `types` в `exports`. В этом примере декларация сообщает, что `hello()` возвращает `string`:

```ts
import { hello } from "typed-pkg";
const s: number = hello();
```

```text
main.ts(2,7): error TS2322: Type 'string' is not assignable to type 'number'.
```

Подробности публикации — в модуле 16 и рецепте.

## skipLibCheck

Ошибки внутри `.d.ts`-файлов проверяются, если не задан `skipLibCheck`:

`bad.d.ts`:

```ts
export const x: Missing;
```

```ts
import { x } from "./bad.js";
console.log(x);
```

```text
bad.d.ts(1,17): error TS2304: Cannot find name 'Missing'.
```

С `skipLibCheck: true` проверка деклараций пропускается, а ошибка остаётся незамеченной; в стартовом `tsconfig.json` (`tsc --init`) опция включена:

`bad.d.ts`:

```ts
export const x: Missing;
```

```ts
import { x } from "./bad.js";
console.log(typeof x);
```

## Частые ошибки

- **Декларация не подхватывается** — файл не входит в `include` или объявлен в модуле, а не как глобальный.
- **`declare module "x";` как решение навсегда** — все типы пакета становятся `any`.
- **Расширение модуля без `import`** — блок `declare module "x"` в файле без `import`/`export` объявляет новый модуль, а не расширяет.
- **`skipLibCheck: true` скрывает ошибки** деклараций — включайте осознанно.

## Связанные материалы

- [Базовая теория](basics.ru.md)
- [Экспертная теория](expert.ru.md)
- [16 · Сборка и монорепозитории](../16-build-and-monorepos/overview.ru.md)
- [11 · Отображаемые и шаблонные литеральные типы](../11-mapped-and-template-literal-types/overview.ru.md)

## Источники

- [TypeScript Handbook: Declaration Merging](https://www.typescriptlang.org/docs/handbook/declaration-merging.html)
- [TypeScript Handbook: Modules .d.ts](https://www.typescriptlang.org/docs/handbook/declaration-files/templates/module-d-ts.html)
- [TypeScript Handbook: Publishing](https://www.typescriptlang.org/docs/handbook/declaration-files/publishing.html)
