---
title: "Окружение и инструменты: базовая теория"
lang: ru
track: typescript
kind: module
doc: basics
slug: 01-environment
part: 1
tags: [typescript,tsc,tsconfig,strict,type-stripping]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Окружение и инструменты: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены `tsc --strict` и запущены на TypeScript 7.0.2, Node.js 24.15, tsx 4.23.

## Зачем это нужно

JavaScript находит ошибку типа только когда код дошёл до неё. TypeScript ловит такие ошибки до запуска — в редакторе и в `tsc`. Цена: дополнительный шаг проверки и файл настроек.

## Установка

```console
npm install --save-dev typescript @types/node
```

Пакет `typescript` содержит команду `tsc`; `@types/node` — типы встроенных модулей Node.js (`node:fs`, `process`, `console`).

```console
Version 7.0.2
```

## Проверка типов

`tsc` читает `tsconfig.json` и сообщает о проблемах в формате `файл(строка,столбец): error TSxxxx: сообщение`. Код `TSxxxx` — стабильный идентификатор диагностики, по нему удобно искать документацию.

```console
npx tsc --noEmit
```

`--noEmit` значит «только проверить, ничего не писать». Это основной режим, когда запуском занимается `tsx` или `node`.

## Что происходит с типами

Аннотации стираются, остаётся JavaScript. Посмотрим на вывод `tsc` и запустим результат:

`a.ts`:

```ts
interface User { name: string }
function hi(u: User): string { return `hi ${u.name}`; }
console.log(hi({ name: "Ann" }));
```

`tsc -p .` создаёт `out/a.js`:

```js
function hi(u) { return `hi ${u.name}`; }
console.log(hi({ name: "Ann" }));
```

```text
hi Ann
```

`interface` исчез целиком, у параметра пропала аннотация, всё остальное осталось как было.

## tsconfig.json

Файл `tsconfig.json` лежит в корне проекта. `tsc --init` создаёт его с рекомендуемыми значениями (вывод 7.0.2, комментарии убраны):

```console

Created a new tsconfig.json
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
    "skipLibCheck": true,
  }
}
```

Главные опции на старте:

| Опция | Смысл |
|---|---|
| `strict` | строгие проверки (в 7.0 по умолчанию `true`) |
| `target` | версия JavaScript на выходе |
| `module` | формат модулей: `nodenext` для Node.js |
| `types` | какие пакеты `@types/*` подключать; `[]` — ни одного |
| `noEmit` | только проверка, без файлов |
| `outDir` | куда писать `.js` |
| `include` | какие файлы входят в проект |

`tsc --showConfig` печатает итоговую конфигурацию (после `extends`, с вычисленными `include` и `exclude`):

```console
{
    "compilerOptions": {
        "outDir": "./out"
    },
    "include": [
        "src"
    ],
    "exclude": [
        "out"
    ]
}
```

## Режим strict

`strict` — это не одна проверка, а группа: `strictNullChecks`, `noImplicitAny`, `strictFunctionTypes`, `strictBindCallApply`, `strictPropertyInitialization`, `noImplicitThis`, `useUnknownInCatchVariables`, `alwaysStrict`. Вот что они находят:

```ts
function len(s: string | null): number {
  return s.length;
}
function add(a, b) {
  return a + b;
}
let x: string = undefined;
```

Ошибки компилятора:

```text
snippet.ts(2,10): error TS18047: 's' is possibly 'null'.
snippet.ts(4,14): error TS7006: Parameter 'a' implicitly has an 'any' type.
snippet.ts(4,17): error TS7006: Parameter 'b' implicitly has an 'any' type.
snippet.ts(7,5): error TS2322: Type 'undefined' is not assignable to type 'string'.
```

Без `strict` эти же ошибки молчат:

```console
tsc -p .  # strict: false
(no output, exit code 0)
```

Новый код всегда пишите со `strict`; в 7.0 это значение по умолчанию.

## Запуск .ts в Node.js

Node.js 24 выполняет `.ts` напрямую: просто стирает аннотации и ничего не проверяет.

```console
$ node app.ts
Ann not a number
```

Ошибки типов Node.js не видит: значение `n` напечатано как есть. Поэтому в проекте нужны оба шага: проверка (`tsc --noEmit`) и запуск.

## Ошибки новичка

- ❌ Считать, что `node app.ts` проверяет типы → ✅ проверяет только `tsc` (или редактор).
- ❌ Писать `tsc a.ts` в папке с `tsconfig.json` → ✅ `tsc` без файлов или `tsc -p .`; в 7.0 иначе будет ошибка (подробнее в [продвинутом уровне](advanced.ru.md)).
- ❌ Выключать `strict`, чтобы «отстали ошибки» → ✅ исправлять причину.
- ❌ Забыть `types: ["node"]` и удивляться, что `node:fs` «не найден» → ✅ подключить типы явно.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [01 · Окружение JavaScript](../../../javascript/modules/01-environment/overview.ru.md)
- Дальше: [02 · Базовые типы](../02-basic-types/overview.ru.md)

## Источники

- [TypeScript: tsc CLI](https://www.typescriptlang.org/docs/handbook/compiler-options.html)
- [TSConfig Reference: strict](https://www.typescriptlang.org/tsconfig/#strict)
- [Announcing TypeScript 7.0](https://devblogs.microsoft.com/typescript/announcing-typescript-7-0/)
- [Node.js: Running TypeScript natively](https://nodejs.org/docs/latest-v24.x/api/typescript.html)
