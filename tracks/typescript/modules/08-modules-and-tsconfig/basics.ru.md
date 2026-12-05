---
title: "Модули и tsconfig: базовая теория"
lang: ru
track: typescript
kind: module
doc: basics
slug: 08-modules-and-tsconfig
part: 1
tags: [typescript,modules,esm,commonjs,tsconfig,module-resolution,verbatim-module-syntax,project-references]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Модули и tsconfig: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены `tsc --strict` (TypeScript 7.0.2) и запущены на Node.js 24.15. Файлы примеров лежат в одной папке; имя запускаемого файла указано в сообщениях компилятора.

## Модули ES: import и export

Файл становится модулем, как только в нём появляется `import` или `export`. Именованные экспорты импортируют в фигурных скобках, экспорт по умолчанию — без них:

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

Реэкспорт собирает API пакета в одном файле:

`util.ts`:

```ts
export const add = (a: number, b: number): number => a + b;
```

```ts
export * as math from "./util.js";
export { add as sum } from "./util.js";
```

## Расширения в путях

Node.js не подставляет расширения в ESM, поэтому при `module: nodenext` компилятор требует расширение в относительных путях — и это расширение **выходного** файла (`.js`), а не исходного:

`util.ts`:

```ts
export const add = (a: number, b: number): number => a + b;
```

```ts
import { add } from "./util";
console.log(add(1, 2));
```

```text
main.ts(1,21): error TS2835: Relative import paths need explicit file extensions in ECMAScript imports when '--moduleResolution' is 'node16' or 'nodenext'. Did you mean './util.js'?
```

Для кода, который собирает бандлер, расширения не нужны: `"module": "esnext"` и `"moduleResolution": "bundler"`.

`util.ts`:

```ts
export const add = (a: number, b: number): number => a + b;
```

```ts
import { add } from "./util";
console.log(add(1, 2));
```

## import type и export type

`import type` подключает только тип: такой импорт исчезает из выходного JavaScript, а использовать его как значение нельзя.

`util.ts`:

```ts
export class Pair {}
```

```ts
import type { Pair } from "./util.js";

const p: Pair = new Pair();
```

```text
main.ts(3,21): error TS1361: 'Pair' cannot be used as a value because it was imported using 'import type'.
```

Форма `import { add, type Pair }` (см. пример выше) смешивает значения и типы в одном импорте.

## tsconfig.json: с чего начать

`tsc --init` создаёт стартовый файл. В TypeScript 7.0.2 он содержит такие опции (комментарии опущены):

```json
{
  "compilerOptions": {
    "module": "nodenext",
    "target": "esnext",
    "types": [],
    "sourceMap": true,
    "declaration": true,
    "declarationMap": true,
    "noUncheckedIndexedAccess": true,
    "exactOptionalPropertyTypes": true,
    "strict": true,
    "jsx": "react-jsx",
    "verbatimModuleSyntax": true,
    "isolatedModules": true,
    "noUncheckedSideEffectImports": true,
    "moduleDetection": "force",
    "skipLibCheck": true
  }
}
```

`tsc --showConfig` печатает итоговую конфигурацию с учётом `extends` и значений, которые компилятор выводит сам. Например, `moduleResolution` не указан, но выведен из `module`:

```console
$ npx tsc --showConfig
{
    "compilerOptions": {
        "module": "nodenext",
        "strict": true,
        "target": "es2023",
        "moduleResolution": "nodenext",
        "moduleDetection": "force"
    }
}
```

Важные значения по умолчанию в TypeScript 7.0.2. Строгий режим включён без настройки:

`tsconfig.json`:

```json
{"compilerOptions":{"noEmit":true,"types":[]}}
```

```ts
let f = (x) => x;
export { f };
```

```text
t.ts(1,10): error TS7006: Parameter 'x' implicitly has an 'any' type.
```

Пакеты `@types/*` не подключаются сами: `types` по умолчанию пуст, поэтому глобальные имена Node.js недоступны, пока не указано `"types": ["node"]`:

`tsconfig.json`:

```json
{"compilerOptions":{"noEmit":true}}
```

```ts
console.log(process.argv.length);
export {};
```

```text
t.ts(1,13): error TS2591: Cannot find name 'process'. Do you need to install type definitions for node? Try `npm i --save-dev @types/node` and then add 'node' to the types field in your tsconfig.
```

## Проверка и сборка

`tsc -p .` проверяет проект и, если `noEmit` не включён, пишет файлы. `outDir` задаёт папку вывода, `rootDir` — корень исходников, `declaration` добавляет `.d.ts`. Список файлов, которые запишет компилятор, показывает `--listEmittedFiles`:

```console
$ npx tsc -p . --listEmittedFiles
TSFILE: dist/a.js
TSFILE: dist/a.d.ts
TSFILE: dist/b.js
TSFILE: dist/b.d.ts
```

## Ключевые опции строгости

`strict` — набор проверок, включённый по умолчанию. Несколько опций в него не входят, но стоят включения:

| Опция | Что делает |
|---|---|
| `noUncheckedIndexedAccess` | элемент массива или индексной сигнатуры получает тип `T \| undefined` |
| `exactOptionalPropertyTypes` | `a?: number` не принимает явный `undefined` |
| `noImplicitOverride` | переопределение метода требует `override` |
| `noUnusedLocals`, `noUnusedParameters` | запрещают неиспользуемые переменные и параметры |
| `noFallthroughCasesInSwitch` | запрещает «проваливание» в `switch` |

```ts
const a: number[] = [1];
const x = a[5];
console.log(x.toFixed());
```

```text
snippet.ts(3,13): error TS18048: 'x' is possibly 'undefined'.
```

```ts
interface O { a?: number }
const o: O = { a: undefined };
```

```text
snippet.ts(2,7): error TS2375: Type '{ a: undefined; }' is not assignable to type 'O' with 'exactOptionalPropertyTypes: true'. Consider adding 'undefined' to the types of the target's properties.
  Types of property 'a' are incompatible.
    Type 'undefined' is not assignable to type 'number'.
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [01 · Окружение TypeScript](../01-environment/overview.ru.md)
- [07 · Классы](../07-classes/overview.ru.md)

## Источники

- [TypeScript: Modules Reference](https://www.typescriptlang.org/docs/handbook/modules/reference.html)
- [TypeScript: TSConfig Reference](https://www.typescriptlang.org/tsconfig/)
- [TypeScript: Compiler Options](https://www.typescriptlang.org/docs/handbook/compiler-options.html)
