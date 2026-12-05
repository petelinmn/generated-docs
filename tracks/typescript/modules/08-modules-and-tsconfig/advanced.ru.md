---
title: "Модули и tsconfig: продвинутая теория"
lang: ru
track: typescript
kind: module
doc: advanced
slug: 08-modules-and-tsconfig
part: 1
tags: [typescript,modules,esm,commonjs,tsconfig,module-resolution,verbatim-module-syntax,project-references]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Модули и tsconfig: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Версия: TypeScript 7.0.2, Node.js 24.15.

## Формат модуля: ESM и CommonJS

При `module: nodenext` формат каждого файла определяют расширение и поле `type` ближайшего `package.json`: `.mts` — ESM, `.cts` — CommonJS, `.ts` — по `type` (`module` или `commonjs`). Формат влияет на разрешённый синтаксис. В CommonJS-файле нельзя использовать `await` на верхнем уровне:

`package.json`:

```json
{"type": "commonjs"}
```

```ts
await Promise.resolve(1);
export {};
```

```text
main.ts(1,1): error TS1309: The current file is a CommonJS module and cannot use 'await' at the top level.
```

В `.mts`-файле это разрешено:

`tsconfig.json`:

```json
{"compilerOptions":{"target":"es2023","module":"nodenext","strict":true,"noEmit":true,"skipLibCheck":true,"types":["node"],"lib":["es2023"]},"include":["*.ts","*.mts","*.cts"]}
```

```ts
const v = await Promise.resolve(5);
console.log(v);
```

```text
5
```

В `.cts`-файле используют форму CommonJS: `import x = require(...)` и `export =`.

`tsconfig.json`:

```json
{"compilerOptions":{"target":"es2023","module":"nodenext","strict":true,"noEmit":true,"skipLibCheck":true,"types":["node"],"lib":["es2023"]},"include":["*.ts","*.mts","*.cts"]}
```

```ts
import path = require("node:path");
console.log(path.basename("/a/b.txt"));
export = {};
```

```text
b.txt
```

ESM-файл может импортировать CommonJS-модуль по умолчанию, получая значение `export =`:

`a.cts`:

```text
export = { n: 1 };
```

`tsconfig.json`:

```json
{"compilerOptions":{"target":"es2023","module":"nodenext","strict":true,"noEmit":true,"skipLibCheck":true,"types":["node"],"lib":["es2023"]},"include":["*.ts","*.mts","*.cts"]}
```

```ts
import a from "./a.cjs";
console.log(a.n);
```

```text
1
```

## module и moduleResolution

| `module` | Когда |
|---|---|
| `nodenext` | код запускает Node.js (ESM и CommonJS вместе) |
| `esnext` | код собирает бандлер |
| `commonjs` | только CommonJS (`import.meta` недоступен) |

`moduleResolution: "nodenext"` следует правилам Node.js (поле `exports`, расширения), `"bundler"` — правилам бандлеров (расширения необязательны, поддерживается `exports`). В TypeScript 7 значение `node10` удалено:

```text
tsconfig.json(1,54): error TS5108: Option 'moduleResolution=node10' has been removed. Please remove it from your configuration.
```

## verbatimModuleSyntax и isolatedModules

`verbatimModuleSyntax` требует писать `import type` для типов и сохраняет остальные импорты как есть. Так однофайловые транспайлеры (esbuild, tsx, Babel) знают, что стереть, не анализируя соседние файлы:

`util.ts`:

```ts
export const add = (a: number, b: number): number => a + b;
export type Pair = [number, number];
```

```ts
import { Pair } from "./util.js";

const p: Pair = [1, 2];
console.log(p);
```

```text
main.ts(1,10): error TS1484: 'Pair' is a type and must be imported using a type-only import when 'verbatimModuleSyntax' is enabled.
```

`isolatedModules` запрещает конструкции, которые невозможно скомпилировать по одному файлу, например реэкспорт типа без `type`:

`util.ts`:

```ts
export const add = (a: number, b: number): number => a + b;
export type Pair = [number, number];
```

```ts
export { Pair } from "./util.js";
```

```text
main.ts(1,10): error TS1205: Re-exporting a type when 'isolatedModules' is enabled requires using 'export type'.
```

## paths и псевдонимы

`paths` сопоставляет путь импорта с файлами. Опция `baseUrl`, ранее нужная для `paths`, в TypeScript 7 удалена:

```text
tsconfig.json(1,35): error TS5102: Option 'baseUrl' has been removed. Please remove it from your configuration.
  Use '"paths": {"*": ["./*"]}' instead.
```

Пути в `paths` задают относительно `tsconfig.json`:

`src/lib/util.ts`:

```ts
export const add = (a: number, b: number): number => a + b;
```

```ts
import { add } from "@lib/util.js";
console.log(add(1, 2));
```

```text
3
```

`tsc` не переписывает пути в выходных файлах: псевдонимы должен понимать сборщик или загрузчик среды выполнения.

## extends и наследование конфигурации

`extends` подключает базовый файл, а опции дочернего перекрывают его опции (`strict: false` ниже заменил `true`):

```console
$ npx tsc --showConfig
{
    "compilerOptions": {
        "module": "nodenext",
        "strict": false,
        "target": "es2023",
        "moduleResolution": "nodenext",
        "moduleDetection": "force"
    }
}
```

## Проекты: composite и tsc -b

Проект с `"composite": true` можно подключать в другой через `references`, а `tsc -b` (build mode) собирает проекты в порядке зависимостей и пропускает неизменившиеся. Корневой `tsconfig.json` содержит `"files": []` и список `references`; успешная сборка не печатает ничего. Подробнее — в модуле 16.

## Дополнительные опции строгости

```ts
export function f(a: number) {
  const b = 1;
}
```

```text
snippet.ts(1,19): error TS6133: 'a' is declared but its value is never read.
snippet.ts(2,9): error TS6133: 'b' is declared but its value is never read.
```

```ts
class A { run() {} }
class B extends A { run() {} }
```

```text
snippet.ts(2,21): error TS4114: This member must have an 'override' modifier because it overrides a member in the base class 'A'.
```

```ts
export function f(n: number) {
  switch (n) {
    case 1:
      console.log("one");
    case 2:
      console.log("two");
  }
}
```

```text
snippet.ts(3,5): error TS7029: Fallthrough case in switch.
```

## Динамический import и JSON

`import()` возвращает `Promise` модуля со всеми типами:

`util.ts`:

```ts
export const add = (a: number, b: number): number => a + b;
```

```ts
const m = await import("./util.js");
const r: number = m.add(1, 2);
console.log(r);
```

```text
3
```

JSON-файл подключают при `resolveJsonModule`; в `nodenext` требуется атрибут импорта `with { type: "json" }`:

`data.json`:

```json
{"port": 8080}
```

```ts
import data from "./data.json" with { type: "json" };
console.log(data.port);
```

```text
8080
```

## erasableSyntaxOnly и запуск без сборки

Node.js умеет запускать `.ts`-файлы, удаляя типы, но не умеет выполнять конструкции, которым нужна генерация кода (`enum`, `namespace` со значениями, параметры-свойства). `erasableSyntaxOnly` запрещает их:

```ts
enum Color { Red }
console.log(Color.Red);
```

```text
snippet.ts(1,6): error TS1294: This syntax is not allowed when 'erasableSyntaxOnly' is enabled.
```

`rewriteRelativeImportExtensions` разрешает писать в исходниках `./util.ts`, а при компиляции заменяет расширение на `.js`:

`util.ts`:

```ts
export const add = (a: number, b: number): number => a + b;
```

```ts
import { add } from "./util.ts";
console.log(add(1, 2));
```

```text
3
```

## Частые ошибки

- **`./util` без расширения в `nodenext`** — ошибка TS2835; добавьте `.js`.
- **Глобалы Node.js не найдены** — добавьте `"types": ["node"]` и установите `@types/node`.
- **Типы импортируются без `type` при `verbatimModuleSyntax`** — ошибка TS1484.
- **Псевдонимы `paths` работают в `tsc`, но не в Node.js** — `tsc` их не переписывает.
- **`moduleResolution` не соответствует среде** — код проходит проверку, но не запускается.

## Связанные материалы

- [Базовая теория](basics.ru.md)
- [Экспертная теория](expert.ru.md)
- [16 · Сборка и монорепозитории](../16-build-and-monorepos/overview.ru.md)
- [15 · Файлы деклараций](../15-declaration-files/overview.ru.md)

## Источники

- [TypeScript: Modules — Theory](https://www.typescriptlang.org/docs/handbook/modules/theory.html)
- [TypeScript: Modules — Guide for choosing compiler options](https://www.typescriptlang.org/docs/handbook/modules/guides/choosing-compiler-options.html)
- [TypeScript: Project References](https://www.typescriptlang.org/docs/handbook/project-references.html)
- [Node.js: Modules — TypeScript](https://nodejs.org/api/typescript.html)
