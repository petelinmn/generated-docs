---
title: "Публикация библиотеки: базовая теория"
lang: ru
track: typescript
kind: recipe
doc: basics
slug: library-publishing
part: 3
tags: [library-publishing,npm,package-exports,declaration-files,dual-package,esm,commonjs,typescript]
versions: "TypeScript 7.0.2, Node.js 24.15, esbuild 0.28.2, npm 11"
status: draft
updated: 2026-12-04
---

# Публикация библиотеки: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Проверено на TypeScript 7.0.2, Node.js 24.15 и npm 11. Пакет называется `mylib`.

## package.json и tsconfig.json

`type: "module"` делает `.js` ESM. Поле `exports` перечисляет точки входа; для TypeScript первым стоит условие `types`. Поле `files` оставляет в пакете только `dist`:

```json
// package.json
{
  "name": "mylib",
  "version": "1.0.0",
  "type": "module",
  "exports": {
    ".": {
      "types": "./dist/index.d.ts",
      "default": "./dist/index.js"
    }
  },
  "files": [
    "dist"
  ]
}
```

Конфигурация сборки выпускает JavaScript и декларации в `dist`:

```json
// tsconfig.json
{
  "compilerOptions": {
    "module": "nodenext",
    "target": "es2023",
    "strict": true,
    "skipLibCheck": true,
    "types": [],
    "declaration": true,
    "rootDir": "src",
    "outDir": "dist"
  },
  "include": [
    "src"
  ]
}
```

## Сборка и проверка по имени пакета

Пакет можно импортировать по собственному имени (самоссылка работает, если задан `exports`) — это проверка глазами потребителя:

```console
$ npx tsc -p .
$ ls dist
dist/index.d.ts
dist/index.js
dist/internal.d.ts
dist/internal.js
$ node check.mjs   # imports the package by its own name
3
```

## Что попадёт в пакет

Команда `npm pack --dry-run` показывает список файлов будущего архива, ничего не публикуя. Исходники (`src/`) в него не входят благодаря `files`; `package.json` включается всегда:

```console
$ npx tsc -p .
$ npm pack --dry-run   # list of files in the tarball
dist/index.d.ts
dist/index.js
dist/internal.d.ts
dist/internal.js
package.json
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Продвинутый уровень](advanced.ru.md)
- [08 · Модули и tsconfig](../../modules/08-modules-and-tsconfig/overview.ru.md)
- [15 · Файлы деклараций](../../modules/15-declaration-files/overview.ru.md)

## Источники

- [Node.js: Package exports](https://nodejs.org/api/packages.html#exports)
- [npm: package.json — files](https://docs.npmjs.com/cli/v11/configuring-npm/package-json#files)
- [TypeScript: Publishing](https://www.typescriptlang.org/docs/handbook/declaration-files/publishing.html)
