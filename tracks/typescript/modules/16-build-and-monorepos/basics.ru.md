---
title: "Сборка и монорепозитории: базовая теория"
lang: ru
track: typescript
kind: module
doc: basics
slug: 16-build-and-monorepos
part: 2
tags: [typescript,build,esbuild,project-references,composite,monorepo,npm-workspaces,tsc]
versions: "TypeScript 7.0.2, Node.js 24.15, esbuild 0.28.2, npm 11"
status: draft
updated: 2026-12-24
---

# Сборка и монорепозитории: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры запущены на TypeScript 7.0.2, esbuild 0.28.2, npm 11 и Node.js 24.15; каждая команда выполнялась в чистой временной папке.

## О чём этот модуль

Node.js 24 запускает `.ts` напрямую, но программу чаще всего всё равно собирают: превращают в готовый к развёртыванию набор файлов, объединяют модули в один бандл, готовят `.d.ts` для библиотеки. Модуль объясняет, что делают `tsc` и сборщик (esbuild) и почему это две разные задачи: проверка типов и сборка. Сквозной пример — расчёт суммы заказа из двух файлов. Опирается на `tsconfig.json` и модули ([модуль 08](../08-modules-and-tsconfig/basics.ru.md)), файлы деклараций ([модуль 15](../15-declaration-files/basics.ru.md)) и запуск тестов ([модуль 14](../14-testing-vitest/basics.ru.md)); сборка в JavaScript-экосистеме — в [модуле «Модули»](../../../javascript/modules/09-modules/basics.ru.md).

К концу модуля читатель умеет:

- различать проверку типов (`tsc --noEmit`) и сборку (`tsc` с `outDir`, esbuild);
- объяснить ошибку `TS5011` и задать `rootDir`;
- собрать бандл esbuild и прочитать результат;
- связать проверку и сборку в скриптах `package.json`;
- сгенерировать `.d.ts` для библиотеки.

## tsc: проверка и сборка

`tsc -p .` читает `tsconfig.json`, проверяет типы и пишет файлы в `outDir`. Для сборки в TypeScript 7 нужен явный `rootDir`: без него компилятор не угадывает корень исходников:

```console
$ npx tsc -p .
tsconfig.json(1,21): error TS5011: The common source directory of 'tsconfig.json' is './src'. The 'rootDir' setting must be explicitly set to this or another path to adjust your output's file layout.
(exit code 2)
```

С `rootDir: "src"` выходные файлы повторяют структуру исходников; `--listEmittedFiles` показывает, что записано:

```console
$ npx tsc -p . --listEmittedFiles
TSFILE: dist/a.js
TSFILE: dist/a.d.ts
TSFILE: dist/b.js
TSFILE: dist/b.d.ts
```

## Проверка типов и сборка — разные задачи

Сборщик стирает типы и склеивает файлы, но не проверяет их. В примере ниже `tsc` находит ошибку, а esbuild всё равно собирает бандл, и программа печатает `42`:

`src/main.ts`:

```ts
import { twice } from "./util.js";
const s: string = twice(21);
console.log(s);
```

```console
$ npx tsc --noEmit
src/main.ts(2,7): error TS2322: Type 'number' is not assignable to type 'string'.
(exit code 1)
$ npx esbuild src/main.ts --bundle --format=esm --outfile=dist/main.js
$ node dist/main.js
42
```

Поэтому в проекте со сборщиком отдельная команда `tsc --noEmit` — обязательная часть проверки (например, в CI).

## Что получается в бандле

esbuild склеивает исходники в один файл и убирает типы:

```console
$ npx esbuild src/main.ts --bundle --format=esm --outfile=dist/main.js
$ cat dist/main.js
// src/util.ts
var twice = (n) => n * 2;

// src/main.ts
console.log(twice(21));
```

## Аналогия: корректор и типография

`tsc` — корректор: читает рукопись и находит ошибки. Сборщик esbuild — типография: берёт рукопись, срезает пометки на полях (типы), скрепляет страницы в одну брошюру (бандл) и печатает, не читая смысла. Типография умеет печатать очень быстро, и ей всё равно, есть ли в тексте ошибка. Поэтому корректор должен проверить рукопись до печати, и в хорошей издательской цепочке печать не начинается, пока корректор не сказал «чисто».

```mermaid
flowchart LR
    S[src/*.ts] --> C[tsc --noEmit]
    C -->|errors| X[stop: exit code 1]
    C -->|ok| E[esbuild --bundle]
    E --> B[dist/main.js]
    B --> N[node dist/main.js]
    S -.->|declaration| D[.d.ts for a library]
```

## Сценарий: сборка расчёта заказа

Проект из двух файлов собирается скриптом `build`: сначала `npm run typecheck` (то есть `tsc --noEmit`), и только затем esbuild. Условие выполняется оператором `&&`: если первая команда завершилась с ошибкой, вторая не запустится. Пакеты `typescript` и `esbuild` установлены в проект. Файлы:

```json
// package.json
{
  "name": "shop-build",
  "private": true,
  "type": "module",
  "scripts": {
    "typecheck": "tsc --noEmit",
    "build": "npm run typecheck && esbuild src/main.ts --bundle --format=esm --platform=node --outfile=dist/main.js",
    "start": "node dist/main.js"
  }
}

// tsconfig.json
{
  "compilerOptions": {
    "module": "nodenext",
    "target": "es2023",
    "strict": true,
    "noEmit": true,
    "allowImportingTsExtensions": true,
    "rootDir": "src",
    "types": ["node"]
  },
  "include": ["src"]
}

// src/price.ts
export interface Line {
  sku: string;
  qty: number;
  priceCents: number;
}

export const lineTotal = (line: Line): number => line.qty * line.priceCents;

// src/main.ts
import { lineTotal, type Line } from "./price.ts";

const lines: Line[] = [
  { sku: "M-1", qty: 2, priceCents: 1200 },
  { sku: "T-2", qty: 1, priceCents: 450 },
];
const total: number = lines.reduce((sum, l) => sum + lineTotal(l), 0);
console.log(`total: ${total / 100}`);
```

```text
$ npm run build                 # typecheck first, then the bundle
> tsc --noEmit
  dist\main.js  288b
Done in 13ms

$ npm start
total: 28.5

$ cat dist/main.js
// src/price.ts
var lineTotal = (line) => line.qty * line.priceCents;

// src/main.ts
var lines = [
  { sku: "M-1", qty: 2, priceCents: 1200 },
  { sku: "T-2", qty: 1, priceCents: 450 }
];
var total = lines.reduce((sum, l) => sum + lineTotal(l), 0);
console.log(`total: ${total / 100}`);

# after changing `const total: number` to `const total: string`
$ npm run build
> tsc --noEmit
src/main.ts(7,7): error TS2322: Type 'number' is not assignable to type 'string'.
src/main.ts(8,23): error TS2362: The left-hand side of an arithmetic operation must be of type 'any', 'number', 'bigint' or an enum type.
(exit code 1: esbuild did not run)

$ npx esbuild src/main.ts --bundle --format=esm --platform=node --outfile=dist/main2.js
  dist\main2.js  288b
$ node dist/main2.js           # esbuild alone does not check types
total: 28.5
```

### Разбор

- В `build` команда `tsc --noEmit` стоит перед `esbuild` и связана `&&`. Поэтому в блоке с ошибкой после замены `number` на `string` сборка остановилась с кодом 1 и `esbuild` не выполнялся. В `tsconfig.json` включён `noEmit`: `tsc` здесь только проверяет, а файлы пишет esbuild.
- Файл `dist/main.js` показывает, что делает сборщик: оба модуля объединены в один файл в порядке зависимостей (сначала `price.ts`, затем `main.ts`), `import` исчез, а аннотации типов (`: Line[]`, `: number`) и `interface Line` вырезаны. Размер — 288 байт. Запуск `npm start` печатает `total: 28.5` (2 × 12.00 + 4.50 — 28.50).
- Запуск esbuild отдельно, без `tsc`, собирает программу с ошибкой типа без единого замечания и она печатает то же `total: 28.5`. Сборщик стирает типы, но не вычисляет их. Поэтому отдельная проверка (`tsc --noEmit`) обязательна и в CI, и перед сборкой.
- Опция `rootDir: "src"` нужна, когда `tsc` пишет файлы в `outDir`: в TypeScript 7 без неё компилятор сообщает `TS5011: The common source directory of ... is './src'. The 'rootDir' setting must be explicitly set`, потому что структуру выходных файлов больше не угадывает. Для режима `noEmit` она не обязательна, но безвредна.
- Для библиотеки нужны объявления `.d.ts`: сборщик их не делает, их создаёт `tsc` (`--declaration --emitDeclarationOnly --outDir types`): получаются `price.d.ts` с интерфейсом `Line` и сигнатурой `lineTotal` и `main.d.ts`. Файл `price.d.ts` содержит только типы — именно его читает потребитель библиотеки ([модуль 15](../15-declaration-files/basics.ru.md)).

## Когда что использовать

| Задача | Инструмент | Проверяет типы |
|---|---|---|
| проверить типы | `tsc --noEmit` | да |
| выпустить `.js` по файлам | `tsc` с `outDir`, `rootDir` | да |
| `.d.ts` для библиотеки | `tsc --declaration --emitDeclarationOnly` | да |
| один бандл, быстро | esbuild (`--bundle`) | нет |
| бандл для фронтенда с горячей заменой | Vite | нет |
| запуск без сборки | `node file.ts` | нет |
| тесты | Vitest | нет |

Сравнение: в .NET компилятор проверяет и собирает за один шаг (`dotnet build`), и ошибка типов остановит сборку; в TypeScript эти роли распределены между инструментами и их надо связать самому. Для Node.js-сервиса часто хватает `node file.ts` и `tsc --noEmit` в CI; бандл нужен фронтенду, функциям в облаке и когда нужен один файл. В Go и Rust сборка встроена в язык ([Go](../../../golang/overview.ru.md), [Rust](../../../rust/overview.ru.md)).

## Попробуйте сами

1. Уберите `rootDir` из конфигурации и включите вывод файлов (`outDir`, без `noEmit`). Что скажет `tsc`?
2. Добавьте к команде esbuild флаг `--minify` и посмотрите на результат.
3. Соберите esbuild файл с `const n: number = "x"; console.log(n);` и запустите его.

<details>
<summary>Ответы</summary>

1. `error TS5011: The common source directory of 't.json' is './src'. The 'rootDir' setting must be explicitly set ...` (а при включённом `allowImportingTsExtensions` ещё и `TS5096`: опция допустима только вместе с `noEmit`, `emitDeclarationOnly` или `rewriteRelativeImportExtensions`).
2. Весь бандл сжимается в одну строку без пробелов и комментариев: `var t=e=>e.qty*e.priceCents;var r=[...` — поведение то же, размер меньше.
3. esbuild соберёт без замечаний, а программа напечатает `x`: тип `number` на строку не влияет. Ошибку покажет только `tsc --noEmit`.

</details>

## Итоги

- Проверка типов (`tsc --noEmit`) и сборка (esbuild, `tsc` с `outDir`) — разные задачи.
- Сборщик стирает типы и объединяет файлы, но ошибок типов не находит.
- Скрипт `build` ставит проверку перед сборкой через `&&`.
- Для вывода `.js` в TypeScript 7 нужен явный `rootDir`.
- `.d.ts` для библиотеки создаёт только `tsc`.

**Дальше:** здесь один пакет; когда пакетов несколько и они зависят друг от друга, проверку и сборку приходится упорядочивать — это ссылки между проектами и рабочие области npm, которые разбираются в [продвинутом уровне](advanced.ru.md) этого модуля. Следующий модуль базового пути — как устроен сам механизм типов: [«Устройство системы типов»](../17-type-system-internals/basics.ru.md).

## Связанные материалы

- [Обзор](overview.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [08 · Модули и tsconfig](../08-modules-and-tsconfig/overview.ru.md)
- [15 · Файлы деклараций](../15-declaration-files/overview.ru.md)

## Источники

- [TypeScript: tsc CLI Options](https://www.typescriptlang.org/docs/handbook/compiler-options.html)
- [TypeScript: TSConfig Reference](https://www.typescriptlang.org/tsconfig/)
- [esbuild: Getting Started](https://esbuild.github.io/getting-started/)
