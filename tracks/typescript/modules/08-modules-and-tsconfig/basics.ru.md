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
updated: 2026-12-24
---

# Модули и tsconfig: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены `tsc --strict` (TypeScript 7.0.2) и запущены на Node.js 24.15. Файлы примеров лежат в одной папке; имя запускаемого файла указано в сообщениях компилятора.

## О чём этот модуль

Реальная программа состоит из многих файлов, и два вопроса определяют, соберётся ли она: как файлы подключают друг друга (модули и пути) и как компилятору объяснить правила проекта (`tsconfig.json`). Модуль разбирает оба на проекте из трёх файлов: типы, денежные функции и точка входа заказа. Основы окружения и настройка `strict` — в [модуле 01](../01-environment/basics.ru.md); ES-модули JavaScript — в [модуле «Модули»](../../../javascript/modules/09-modules/basics.ru.md); ограничения запуска `.ts` напрямую уже встречались в [модуле 07](../07-classes/basics.ru.md).

К концу модуля читатель умеет:

- подключать файлы через `import`/`export` и понимать, зачем в пути нужно расширение;
- отличать `import type` от обычного импорта и знать, что делает `verbatimModuleSyntax`;
- настроить `tsconfig.json` для сборки в `dist` и для запуска `node src/index.ts`;
- читать итоговую конфигурацию через `--showConfig` и список файлов через `--listEmittedFiles`;
- выбирать дополнительные опции строгости.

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

## Аналогия: библиотека с каталогом

Модули — книги в библиотеке, `import` — заявка на книгу в каталоге. Каталог требует точный адрес: полка и название вместе с расширением, потому что читальный зал (Node.js) сам ничего не угадывает. `tsconfig.json` — правила библиотеки: откуда брать книги (`include`), куда складывать копии (`outDir`), какие книги считать справочными, а не выдавать на руки (`import type`).

```mermaid
flowchart LR
    I[src/index.ts] --> M[src/money.ts]
    I -.->|import type| T[src/types.ts]
    M -.->|import type| T
    I --> N[node src/index.ts: run directly]
    I --> C[tsc -p . ] --> D[dist/*.js] --> R[node dist/index.js]
```

## Сценарий: проект из трёх файлов: запуск и сборка

Файл `tsconfig.json` в корне проекта задаёт сборку в `dist`, строгий режим, типы Node.js, `verbatimModuleSyntax` (импорты остаются как записаны), `erasableSyntaxOnly` (только стираемый синтаксис, чтобы Node.js мог запускать `.ts`) и `rewriteRelativeImportExtensions` (при сборке `.ts` в путях заменяется на `.js`):

```json
{
  "compilerOptions": {
    "module": "nodenext",
    "target": "es2023",
    "strict": true,
    "types": ["node"],
    "rootDir": "src",
    "outDir": "dist",
    "rewriteRelativeImportExtensions": true,
    "verbatimModuleSyntax": true,
    "erasableSyntaxOnly": true
  },
  "include": ["src"]
}
```

Файл `package.json` содержит `{"type":"module"}`. В исходниках пути записаны с расширением `.ts`:

```ts
// src/types.ts
export interface Line {
  sku: string;
  qty: number;
  priceCents: number;
}

// src/money.ts
import type { Line } from "./types.ts";

export const CURRENCY = "EUR";

export function total(lines: Line[]): number {
  return lines.reduce((sum, l) => sum + l.qty * l.priceCents, 0);
}

export function format(cents: number): string {
  return `${(cents / 100).toFixed(2)} ${CURRENCY}`;
}

// src/index.ts
import { format, total } from "./money.ts";
import type { Line } from "./types.ts";

const lines: Line[] = [
  { sku: "M-1", qty: 2, priceCents: 1200 },
  { sku: "T-2", qty: 1, priceCents: 450 },
];

console.log(format(total(lines)));
```

```text
$ node src/index.ts
28.50 EUR

$ npx tsc -p . --listEmittedFiles
TSFILE: .../dist/types.js
TSFILE: .../dist/money.js
TSFILE: .../dist/index.js

$ cat dist/index.js
import { format, total } from "./money.js";
const lines = [
    { sku: "M-1", qty: 2, priceCents: 1200 },
    { sku: "T-2", qty: 1, priceCents: 450 },
];
console.log(format(total(lines)));

$ node dist/index.js
28.50 EUR
```

### Разбор

- `node src/index.ts` работает без сборки: Node.js стирает типы и сам загружает `./money.ts` — поэтому в пути должно быть настоящее имя файла с расширением `.ts`. Строка `28.50 EUR` — результат `2 × 12.00 + 4.50`.
- При сборке `tsc` пишет три файла в `dist` (вывод `--listEmittedFiles`), и в `dist/index.js` импорт стал `./money.js`: это сделала опция `rewriteRelativeImportExtensions`. Файл `dist/types.js` почти пуст: в нём только типы, которые стёрлись. `node dist/index.js` печатает то же самое.
- `import type { Line }` исчезает из выходного JavaScript полностью, а `import { format, total }` остаётся: при `verbatimModuleSyntax` компилятор не угадывает, что стирать, а переносит запись как есть, поэтому тип нужно импортировать явно через `type`. Если написать `import { Line } from "./types.ts"`, `tsc` сообщит `TS1484: 'Line' is a type and must be imported using a type-only import`, а Node.js при запуске без проверки упадёт с `SyntaxError: ... does not provide an export named 'Line'`.
- Запись пути без расширения (`"./money"`) отвергается ещё до запуска: `TS2835: Relative import paths need explicit file extensions ... Did you mean './money.js'?`, потому что Node.js в ESM не подставляет расширения. А запись `"./money.js"` в исходнике проходит проверку `tsc` (он сопоставляет `.js` с `money.ts`), но `node src/index.ts` падает: `ERR_MODULE_NOT_FOUND ... src\money.js`, так как файла `.js` рядом нет. Выбирайте один способ: расширения `.ts` и запуск `node src/...` или расширения `.js` и обязательная сборка.

## Когда что использовать

| Задача | Опции `tsconfig.json` |
|---|---|
| только проверка, запуск Node.js | `noEmit`, `allowImportingTsExtensions` |
| сборка пакета для Node.js | `outDir`, `rootDir`, `declaration` |
| единый запуск `.ts` и сборка | `rewriteRelativeImportExtensions` |
| код для бандлера (Vite, esbuild) | `module: esnext`, `moduleResolution: bundler` |
| типы Node.js | `types: ["node"]` |
| строгое разделение типов и значений | `verbatimModuleSyntax` |
| запрет нестираемого синтаксиса | `erasableSyntaxOnly` |
| проверка индексов и необязательных полей | `noUncheckedIndexedAccess`, `exactOptionalPropertyTypes` |

Сравнение: в Python импорты разрешаются по `sys.path` без расширений ([Python: модули](../../../python/modules/04-modules-and-packages/basics.ru.md)), в C# проект собирается из всех файлов папки без `import`. Для браузера и фронтенда сборкой занимается бандлер, и расширения в путях не нужны; для Node.js важно, чтобы запись в исходнике совпадала с тем, что Node.js найдёт во время выполнения.

## Попробуйте сами

1. Замените в `index.ts` путь `"./money.ts"` на `"./money"` и запустите `tsc -p . --noEmit`. Что сообщит компилятор?
2. Замените `import type { Line }` на `import { Line }`. Что скажет `tsc` и что произойдёт при `node src/index.ts`?
3. Запишите путь `"./money.js"` в исходнике и запустите `node src/index.ts`. Что произойдёт, и пройдёт ли `tsc`?

<details>
<summary>Ответы</summary>

1. `error TS2835: Relative import paths need explicit file extensions in ECMAScript imports when '--moduleResolution' is 'node16' or 'nodenext'. Did you mean './money.js'?` — модуль `nodenext` требует расширение.
2. `tsc`: `error TS1484: 'Line' is a type and must be imported using a type-only import when 'verbatimModuleSyntax' is enabled.` Node.js: `SyntaxError: The requested module './types.ts' does not provide an export named 'Line'` (в этом примере импорт типа не стирается).
3. `tsc` ошибок не даёт (код выхода 0), а Node.js падает: `ERR_MODULE_NOT_FOUND: Cannot find module '...\src\money.js'`. Файла `money.js` в `src` нет, он появится только после сборки в `dist`.

</details>

## Итоги

- Файл с `import` или `export` — модуль; относительные пути в ESM записывают с расширением.
- `import type` стирается без следа; `verbatimModuleSyntax` требует явно разделять типы и значения.
- `tsconfig.json` задаёт `include`, `outDir`, `module`, `types` и строгость; `--showConfig` показывает итог, `--listEmittedFiles` — результат сборки.
- Для запуска `.ts` в Node.js включают `erasableSyntaxOnly` и пишут пути с `.ts` (`rewriteRelativeImportExtensions` исправит их при сборке).
- Дополнительные опции — `noUncheckedIndexedAccess`, `exactOptionalPropertyTypes` — ловят то, что не включено в `strict`.

**Дальше:** в проекте уже есть собственные типы, а `types: ["node"]` подключил готовые. Как из одних типов получать другие — `Partial`, `Pick`, `Omit`, `Record` и родственные — в модуле [«Служебные типы»](../09-utility-types/basics.ru.md).

## Связанные материалы

- [Обзор](overview.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [01 · Окружение TypeScript](../01-environment/overview.ru.md)
- [07 · Классы](../07-classes/overview.ru.md)

## Источники

- [TypeScript: Modules Reference](https://www.typescriptlang.org/docs/handbook/modules/reference.html)
- [TypeScript: TSConfig Reference](https://www.typescriptlang.org/tsconfig/)
- [TypeScript: Compiler Options](https://www.typescriptlang.org/docs/handbook/compiler-options.html)
