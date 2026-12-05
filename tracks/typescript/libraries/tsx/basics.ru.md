---
title: "tsx: базовая теория"
lang: ru
track: typescript
kind: library
doc: basics
slug: tsx
part: 2
tags: [tsx,typescript,runner,esm,commonjs,esbuild]
versions: "tsx 4.23.15, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# tsx: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры запущены на tsx 4.23.15, TypeScript 7.0.2 и Node.js 24.15.

## Запуск файла

Файл запускается командой `tsx`; никакого `tsc` и `dist/` не нужно:

`hello.ts`:

```ts
interface User {
  name: string;
}

const u: User = { name: "Ann" };
console.log(`hello, ${u.name}`);
```

```console
$ npx tsx hello.ts
hello, Ann
```

## Аргументы командной строки

Аргументы после имени файла доступны так же, как в Node.js:

`args.ts`:

```ts
console.log(process.argv.slice(2));
```

```console
$ npx tsx args.ts a --flag b
[ 'a', '--flag', 'b' ]
```

## Типы не проверяются

Файл с ошибкой типа `tsc` отвергает, а tsx — запускает: типы просто стираются.

```ts
const n: number = "not a number";
console.log(typeof n);
```

```text
snippet.ts(1,7): error TS2322: Type 'string' is not assignable to type 'number'.
```

```text
string
```

Проверку выполняют отдельно: `tsc --noEmit` (см. [модуль 08](../../modules/08-modules-and-tsconfig/overview.ru.md)).

## ESM и CommonJS

Расширение файла выбирает систему модулей: `.mts` — ESM, `.cts` — CommonJS. Это видно по `typeof require`:

```console
$ npx tsx a.mts
mts 1 undefined
```

```console
$ npx tsx b.cts
cts 2 function
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [08 · Модули и tsconfig](../../modules/08-modules-and-tsconfig/overview.ru.md)

## Источники

- [tsx: Getting started](https://tsx.is/getting-started)
- [tsx: Node.js enhancement](https://tsx.is/node)
- [Node.js: Running TypeScript natively](https://nodejs.org/api/typescript.html)
