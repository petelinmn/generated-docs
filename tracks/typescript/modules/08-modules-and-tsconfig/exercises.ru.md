---
title: "Упражнения: модули и tsconfig"
lang: ru
track: typescript
kind: module
doc: exercises
slug: 08-modules-and-tsconfig
part: 1
tags: [typescript,modules,esm,commonjs,tsconfig,module-resolution,verbatim-module-syntax,project-references]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Упражнения: модули и tsconfig

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены: TypeScript 7.0.2, Node.js 24.

## 1. 🟢 Именованный и импорт по умолчанию

**Задача:** создайте `m.ts` с экспортом по умолчанию `1` и именованным `x = 2` и импортируйте оба в `main.ts` (при `nodenext`).

**Ожидаемый результат:** `1 2`.

<details><summary>Подсказка</summary>

расширение в пути — `.js`.

</details>

<details><summary>Решение</summary>

`m.ts`:

```ts
export default 1;
export const x = 2;
```

```ts
import def, { x } from "./m.js";
console.log(def, x);
```

```text
1 2
```

</details>

## 2. 🟡 Типовой импорт

**Задача:** импортируйте класс `Pair` через `import type` и убедитесь, что `new Pair()` не компилируется.

**Ожидаемый результат:** ошибка TS1361.

<details><summary>Подсказка</summary>

тип можно использовать только в позициях типов.

</details>

<details><summary>Решение</summary>

`util.ts`:

```ts
export class Pair {}
```

```ts
import type { Pair } from "./util.js";

const p: Pair = new Pair();
```

```text
snippet.ts(3,21): error TS1361: 'Pair' cannot be used as a value because it was imported using 'import type'.
```

</details>

## 3. 🔴 Строгость

**Задача:** включите `noUncheckedIndexedAccess` и получите ошибку при обращении к `a[5]` без проверки; затем исправьте проверкой `if (x !== undefined)`.

**Ожидаемый результат:** `2`.

<details><summary>Подсказка</summary>

опция добавляет `undefined` к элементам массива.

</details>

<details><summary>Решение</summary>

```ts
const a: number[] = [1, 2];
const x = a[1];
if (x !== undefined) console.log(x.toFixed());
```

```text
2
```

</details>
