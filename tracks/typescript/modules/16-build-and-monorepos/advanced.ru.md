---
title: "Сборка и монорепозитории: продвинутая теория"
lang: ru
track: typescript
kind: module
doc: advanced
slug: 16-build-and-monorepos
part: 2
tags: [typescript,build,esbuild,project-references,composite,monorepo,npm-workspaces,tsc]
versions: "TypeScript 7.0.2, Node.js 24.15, esbuild 0.28.2, npm 11"
status: draft
updated: 2026-12-04
---

# Сборка и монорепозитории: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Версия: TypeScript 7.0.2, npm 11, Node.js 24.15.

## Монорепозиторий: workspaces и project references

Репозиторий с двумя пакетами: `@demo/core` (библиотека) и `@demo/app` (приложение, зависящее от `core`). Поле `workspaces` в корневом `package.json` включает npm workspaces, а `references` в `tsconfig.json` связывает проекты для компилятора:

`package.json`:

```json
{"name":"root","private":true,"workspaces":["packages/*"]}
```

`tsconfig.json`:

```json
{"files":[],"references":[{"path":"./packages/core"},{"path":"./packages/app"}]}
```

`packages/core/package.json`:

```json
{"name":"@demo/core","version":"1.0.0","type":"module","exports":{".":{"types":"./dist/index.d.ts","default":"./dist/index.js"}}}
```

`packages/core/tsconfig.json`:

```json
{"compilerOptions":{"composite":true,"declaration":true,"module":"nodenext","target":"es2023","strict":true,"skipLibCheck":true,"types":[],"rootDir":"src","outDir":"dist"},"include":["src"]}
```

`packages/core/src/index.ts`:

```ts
export const add = (a: number, b: number): number => a + b;
```

`packages/app/package.json`:

```json
{"name":"@demo/app","version":"1.0.0","type":"module","dependencies":{"@demo/core":"1.0.0"}}
```

`packages/app/tsconfig.json`:

```json
{"compilerOptions":{"composite":true,"module":"nodenext","target":"es2023","strict":true,"skipLibCheck":true,"types":[],"rootDir":"src","outDir":"dist"},"include":["src"],"references":[{"path":"../core"}]}
```

`packages/app/src/main.ts`:

```ts
import { add } from "@demo/core";
console.log(add(1, 2));
```

Команды: `npm install` создаёт в `node_modules/@demo` ссылки на пакеты, `tsc -b` собирает проекты в порядке зависимостей (сначала `core`, затем `app`), а `node` запускает результат:

```console
$ npm install
added 2 packages
$ npx tsc -b
$ ls packages/*/dist
packages/app/dist/main.d.ts
packages/app/dist/main.js
packages/core/dist/index.d.ts
packages/core/dist/index.js
$ node packages/app/dist/main.js
3
```

Приложение импортирует `@demo/core` по имени. Типы берутся из `dist/index.d.ts` благодаря условию `types` в `exports` пакета `core` (см. [модуль 15](../15-declaration-files/overview.ru.md)), а потому `core` нужно собрать раньше `app` — это и делает `tsc -b`.

## Ошибка в зависимости

Если проект, от которого зависят другие, содержит ошибку, `tsc -b` сообщает о ней и не собирает зависимые проекты:

```console
$ npx tsc -b
core/src/index.ts(1,14): error TS2322: Type 'string' is not assignable to type 'number'.
(exit code 2)
```

## composite обязателен для ссылаемых проектов

Проект, на который указывает `references`, должен иметь `"composite": true`. Без него `tsc -b` сообщает ошибку TS6306:

```console
$ npx tsc -b
app/tsconfig.json(1,168): error TS6306: Referenced project 'core' must have setting "composite": true.
(exit code 2)
```

## Разделение ролей

Типичный проект с бандлером: компилятор отвечает за проверку и `.d.ts` (`tsc --noEmit`, `tsc --emitDeclarationOnly`), сборщик — за код. Один и тот же `tsconfig.json` читают оба инструмента, поэтому опции (`paths`, `target`) нужно согласовать (см. [модуль 08](../08-modules-and-tsconfig/overview.ru.md)).

## Частые ошибки

- **Нет проверки типов в сборке** — сборщик не сообщит об ошибках; добавьте `tsc --noEmit`.
- **Нет `rootDir` в TypeScript 7** — ошибка TS5011.
- **Нет `composite` у ссылаемого проекта** — ошибка TS6306.
- **Приложение импортирует исходники соседнего пакета через `../../`** — обходит границы пакета; импортируйте по имени.
- **`dist` в Git** — артефакты сборки не коммитят (см. `.gitignore`).

## Связанные материалы

- [Базовая теория](basics.ru.md)
- [Экспертная теория](expert.ru.md)
- [Монорепозиторий](../../recipes/monorepo-setup/overview.ru.md)
- [Публикация библиотеки](../../recipes/library-publishing/overview.ru.md)

## Источники

- [TypeScript Handbook: Project References](https://www.typescriptlang.org/docs/handbook/project-references.html)
- [npm: workspaces](https://docs.npmjs.com/cli/using-npm/workspaces)
- [Node.js: Package exports](https://nodejs.org/api/packages.html#package-entry-points)
