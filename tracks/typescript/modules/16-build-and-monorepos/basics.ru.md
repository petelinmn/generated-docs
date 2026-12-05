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
updated: 2026-12-04
---

# Сборка и монорепозитории: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры запущены на TypeScript 7.0.2, esbuild 0.28.2, npm 11 и Node.js 24.15; каждая команда выполнялась в чистой временной папке.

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

## Связанные материалы

- [Обзор](overview.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [08 · Модули и tsconfig](../08-modules-and-tsconfig/overview.ru.md)
- [15 · Файлы деклараций](../15-declaration-files/overview.ru.md)

## Источники

- [TypeScript: tsc CLI Options](https://www.typescriptlang.org/docs/handbook/compiler-options.html)
- [TypeScript: TSConfig Reference](https://www.typescriptlang.org/tsconfig/)
- [esbuild: Getting Started](https://esbuild.github.io/getting-started/)
