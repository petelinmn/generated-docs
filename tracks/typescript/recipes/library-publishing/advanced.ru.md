---
title: "Публикация библиотеки: продвинутая теория"
lang: ru
track: typescript
kind: recipe
doc: advanced
slug: library-publishing
part: 3
tags: [library-publishing,npm,package-exports,declaration-files,dual-package,esm,commonjs,typescript]
versions: "TypeScript 7.0.2, Node.js 24.15, esbuild 0.28.2, npm 11"
status: draft
updated: 2026-12-04
---

# Публикация библиотеки: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовый уровень](basics.ru.md). Версия: TypeScript 7.0.2, Node.js 24.15, npm 11.

## Закрытые внутренности

Всё, что не перечислено в `exports`, недоступно снаружи. Попытка импортировать внутренний файл даёт ошибку, хотя он есть в `dist`:

```console
$ npx tsc -p .
$ node deep.mjs   # import "mylib/dist/internal.js"
node:internal/modules/esm/resolve:310
  return new ERR_PACKAGE_PATH_NOT_EXPORTED(
         ^

Error [ERR_PACKAGE_PATH_NOT_EXPORTED]: Package subpath './dist/internal.js' is not defined by "exports" in package.json imported from deep.mjs
  code: 'ERR_PACKAGE_PATH_NOT_EXPORTED'
}

Node.js v24.15.0
(exit code 1)
```

## Проверка типов глазами потребителя

Файл `consumer.ts` импортирует пакет по имени и проверяется отдельной конфигурацией. Ошибка типа в использовании (`add` возвращает `number`) видна потребителю благодаря `.d.ts`:

`consumer.ts`:

```ts
import { add, type Options } from "mylib";

const o: Options = { precision: 2 };
const n: string = add(1, 2);
console.log(o, n);
```

```console
$ npx tsc -p .
$ npx tsc -p tsconfig.consumer.json
consumer.ts(4,7): error TS2322: Type 'number' is not assignable to type 'string'.
(exit code 1)
```

## Частые ошибки

- **Пустой или отсутствующий `exports`:** внутренние файлы становятся публичным API.
- **Условие `types` после `default`:** TypeScript не доберётся до деклараций (условия проверяются по порядку).
- **В пакет попали исходники и тесты:** забыли `files` или `.npmignore`.
- **Публикация без проверки со стороны потребителя:** внутри проекта всё работает, снаружи — нет.

> ⚠️ Проверить: порядок условий в `exports` и поведение TypeScript при `types` после `default` — по документации Node.js и TypeScript; в этом рецепте не запускалось.

## Связанные материалы

- [Базовый уровень](basics.ru.md)
- [Экспертный уровень](expert.ru.md)
- [15 · Файлы деклараций](../../modules/15-declaration-files/overview.ru.md)

## Источники

- [Node.js: Package exports](https://nodejs.org/api/packages.html#exports)
- [TypeScript: Modules — Reference](https://www.typescriptlang.org/docs/handbook/modules/reference.html)
- [npm: npm-pack](https://docs.npmjs.com/cli/v11/commands/npm-pack)
