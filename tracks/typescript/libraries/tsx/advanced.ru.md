---
title: "tsx: продвинутая теория"
lang: ru
track: typescript
kind: library
doc: advanced
slug: tsx
part: 2
tags: [tsx,typescript,runner,esm,commonjs,esbuild]
versions: "tsx 4.23.15, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# tsx: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Версия: tsx 4.23.15, TypeScript 7.0.2, Node.js 24.15.

## Пути из tsconfig

tsx читает `paths` из `tsconfig.json`: алиас `@/*` разрешается в `./src/*`. В TypeScript 7 опция `baseUrl` удалена, поэтому пути в `paths` пишут относительно `tsconfig.json`:

`tsconfig.json`:

```json
{
  "compilerOptions": {
    "module": "nodenext",
    "target": "es2023",
    "strict": true,
    "paths": {
      "@/*": [
        "./src/*"
      ]
    }
  }
}
```

`src/util.ts`:

```ts
export const double = (n: number): number => n * 2;
```

`main.ts`:

```ts
import { double } from "@/util.ts";

console.log(double(21));
```

```console
$ npx tsx main.ts
42
```

## enum: tsx и встроенное стирание типов Node.js

Встроенное в Node.js стирание типов удаляет только аннотации и не умеет генерировать код. Конструкции, которым код нужен (`enum`, `namespace`), в нём не поддерживаются, а в tsx работают:

`enum.ts`:

```ts
enum Color {
  Red,
  Green,
}
console.log(Color.Green);
```

```console
$ npx tsx enum.ts
1
```

```console
$ node enum.ts
node:internal/modules/run_main:107
    triggerUncaughtException(
    ^

enum.ts:1
  > enum Color {
      Red,
      Green,
  > }
    console.log(Color.Green);

SyntaxError [ERR_UNSUPPORTED_TYPESCRIPT_SYNTAX]: TypeScript enum is not supported in strip-only mode
  code: 'ERR_UNSUPPORTED_TYPESCRIPT_SYNTAX'
}

Node.js v24.15.0
```

## Подключение к node: --import

Тот же загрузчик можно подключить к обычному `node`, например для тестов или других инструментов, которые запускают `node`:

```console
$ node --import tsx enum.ts
1
```

## Частые ошибки

- **Считать tsx проверкой типов:** код с ошибками запускается.
- **Полагаться на `enum` и `namespace`:** в плоском Node.js они не запустятся; лучше объекты `as const` (см. [модуль 02](../../modules/02-basic-types/overview.ru.md)).
- **Использовать `baseUrl`:** в TypeScript 7 он удалён; пишите относительные `paths`.
- **Запускать в продакшене без сборки,** не оценив время старта и зависимость от загрузчика.

## Связанные материалы

- [Базовая теория](basics.ru.md)
- [Экспертная теория](expert.ru.md)
- [08 · Модули и tsconfig](../../modules/08-modules-and-tsconfig/overview.ru.md)

## Источники

- [tsx: TypeScript path aliases](https://tsx.is/typescript)
- [tsx: Node.js enhancement](https://tsx.is/node)
- [Node.js: Running TypeScript natively](https://nodejs.org/api/typescript.html)
