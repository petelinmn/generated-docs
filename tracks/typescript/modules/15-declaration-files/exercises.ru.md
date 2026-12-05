---
title: "Упражнения: файлы деклараций"
lang: ru
track: typescript
kind: module
doc: exercises
slug: 15-declaration-files
part: 2
tags: [typescript,declaration-files,d-ts,definitelytyped,module-augmentation,declaration-merging,ambient-declarations]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Упражнения: файлы деклараций

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены: TypeScript 7.0.2, Node.js 24.

## 1. 🟢 Типы для JavaScript

**Задача:** напишите `legacy.d.ts` для `legacy.js` (функция `greet(name)` и константа `VERSION`) и вызовите `greet` из TypeScript.

**Ожидаемый результат:** `hi Ann 1.0`.

<details><summary>Подсказка</summary>

`export declare function …`.

</details>

<details><summary>Решение</summary>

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

</details>

## 2. 🟡 Маска модуля

**Задача:** опишите импорт `*.svg` как строку и импортируйте `logo.svg`.

**Ожидаемый результат:** компиляция проходит.

<details><summary>Подсказка</summary>

`declare module "*.svg"` и `export default`.

</details>

<details><summary>Решение</summary>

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

</details>

## 3. 🔴 Расширение модуля

**Задача:** добавьте в интерфейс `Options` из `lib.ts` необязательное поле `verbose` через `declare module` и используйте его.

**Ожидаемый результат:** `{ name: 'x', verbose: true }`.

<details><summary>Подсказка</summary>

блок `declare module "./lib.js"` внутри файла-модуля.

</details>

<details><summary>Решение</summary>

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

</details>
