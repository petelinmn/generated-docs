---
title: "Монорепозиторий: продвинутая теория"
lang: ru
track: typescript
kind: recipe
doc: advanced
slug: monorepo-setup
part: 3
tags: [monorepo,npm-workspaces,project-references,composite,tsc-build,typescript]
versions: "TypeScript 7.0.2, Node.js 24.15, npm 11"
status: draft
updated: 2026-12-04
---

# Монорепозиторий: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовый уровень](basics.ru.md). Версия: TypeScript 7.0.2, Node.js 24.15, npm 11.

## Инкрементальная сборка

Файл `stamp.mjs` запоминает время изменения собранных файлов и после следующей сборки показывает, что пересобрано. Когда ничего не менялось, `tsc -b` ничего не делает; правка в приложении пересобирает только приложение; новый экспорт в `core` пересобирает и `core`, и зависимый `app`:

```console
$ npm install
added 2 packages
$ npx tsc -b   # first build
$ node stamp.mjs save
$ npx tsc -b   # nothing changed
$ node stamp.mjs
core: unchanged
app: unchanged
$ # edit packages/app/src/main.ts
$ npx tsc -b
$ node stamp.mjs
core: unchanged
app: rebuilt
$ # add an export to packages/core/src/index.ts (the public types change)
$ npx tsc -b
$ node stamp.mjs
core: rebuilt
app: rebuilt
```

## Правка только тела функции

Если изменить лишь реализацию в `core`, а публичные типы оставить прежними, пересобирается один `core`: файлы `.d.ts` не изменились, и `app` остаётся прежним:

```console
$ npm install
added 2 packages
$ npx tsc -b
$ node stamp.mjs save
$ # change only the body of add in packages/core/src/index.ts
$ npx tsc -b
$ node stamp.mjs
core: rebuilt
app: unchanged
```

## Очистка

`tsc -b --clean` удаляет результат сборки всех проектов графа; после него в `dist` ничего нет (команда `ls` ничего не выводит):

```console
$ npm install
added 2 packages
$ npx tsc -b
$ npx tsc -b --clean
$ ls packages/*/dist
```

## Ошибка в зависимом пакете

Ошибки типов показываются с путём пакета, а сборка зависимых останавливается:

```console
$ npm install
added 2 packages
$ npx tsc -b
packages/app/src/main.ts(3,7): error TS2322: Type 'number' is not assignable to type 'string'.
(exit code 2)
```

## Частые ошибки

- **Нет `references` у зависимого пакета:** `tsc -p packages/app` ищет типы `@demo/core` в `dist`, которого может не быть (см. ниже).
- **`rootDir` не задан:** в `dist` попадают лишние пути.
- **Пересечение `include`:** файлы одного пакета попадают в другой проект.
- **Запуск `tsc` без `-b`:** зависимости не пересобираются.

Без ссылок на `core` сборка `app` отдельно видит, что зависимость не собрана:

```console
$ npm install
added 2 packages
$ npx tsc -p packages/app
packages/app/src/main.ts(1,21): error TS2307: Cannot find module '@demo/core' or its corresponding type declarations.
(exit code 2)
```

## Связанные материалы

- [Базовый уровень](basics.ru.md)
- [Экспертный уровень](expert.ru.md)
- [20 · Производительность компилятора](../../modules/20-compiler-performance/overview.ru.md)

## Источники

- [TypeScript: Project References](https://www.typescriptlang.org/docs/handbook/project-references.html)
- [TypeScript: Build Mode](https://www.typescriptlang.org/docs/handbook/project-references.html#build-mode-for-typescript)
- [npm: Workspaces](https://docs.npmjs.com/cli/v11/using-npm/workspaces)
