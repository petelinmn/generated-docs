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
updated: 2026-12-24
---

# Окружение и инструменты: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены `tsc --strict` и запущены на TypeScript 7.0.2, Node.js 24.15, tsx 4.23.

## О чём этот модуль

Любой проект на TypeScript начинается с трёх вещей: компилятор `tsc`, файл настроек `tsconfig.json` и способ запускать код. Модуль показывает их на маленькой программе расчёта стоимости строки заказа — это сквозной пример трека: интернет-магазин с заказами, товарами и ценами. Язык TypeScript — это [JavaScript](../../../javascript/modules/01-environment/basics.ru.md) с проверкой типов, поэтому знакомство с JavaScript и Node.js (npm, запуск скриптов) предполагается из соответствующего трека.

К концу модуля читатель умеет:

- установить TypeScript и проверить проект командой `tsc --noEmit`;
- читать сообщения компилятора вида `error TS2322`;
- понимать, что типы стираются и не существуют во время выполнения;
- настроить `tsconfig.json` и включить режим `strict`;
- запустить `.ts`-файл напрямую в Node.js и объяснить, чего этот запуск не проверяет.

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

## Аналогия: корректор перед печатью

JavaScript — рукопись, которая уходит в печать как есть: опечатку замечает читатель. TypeScript добавляет корректора: он вычитывает рукопись до печати и отмечает ошибки на полях (`tsc` и редактор). После вычитки пометки на полях в тираж не попадают — типы стираются, остаётся обычный JavaScript. Печатный станок (Node.js) корректора не спрашивает: он печатает любую рукопись, и если её не вычитали, ошибка доедет до читателя.

```mermaid
flowchart LR
    A[price.ts] --> B[tsc: check types]
    B -->|errors| C[fix the code]
    C --> A
    B -->|ok| D[types erased]
    D --> E[JavaScript]
    E --> F[Node.js runs it]
    A -.->|node price.ts: no check| F
```

## Сценарий: строка заказа и неверный тип количества

Программа читает количество из аргумента командной строки и печатает сумму строки. Аргументы командной строки в Node.js — всегда строки, поэтому первая версия, где `qty: process.argv[2] ?? "3"`, содержит ошибку типа. Файл `price.ts` ниже — исправленная версия; `tsconfig.json` лежит рядом: `strict: true`, `noEmit: true`, `types: ["node"]` (для `process`), `allowImportingTsExtensions` и `module: nodenext`.

```ts
interface OrderLine {
  sku: string;
  qty: number;
  priceCents: number;
}

function lineTotal(line: OrderLine): number {
  return line.qty * line.priceCents;
}

function format(cents: number): string {
  return (cents / 100).toFixed(2);
}

const line: OrderLine = { sku: "A-1", qty: Number(process.argv[2] ?? "3"), priceCents: 1999 };
console.log(`${line.sku}: ${format(lineTotal(line))}`);
```

```text
$ npx tsc -p .          # with qty: process.argv[2] ?? "3" (before the fix)
price.ts(15,39): error TS2322: Type 'string' is not assignable to type 'number'.

$ node price.ts 5      # the same unfixed file still runs: Node only strips types
A-1: 99.95

$ npx tsc -p .         # after the fix, with Number(...)
$ node price.ts
A-1: 59.97
$ node price.ts abc
A-1: NaN
```

### Разбор

- `interface OrderLine` описывает форму объекта: три поля с типами. Это только описание для компилятора — в JavaScript оно не превратится ни во что.
- Первый запуск `tsc` сообщает `error TS2322` в строке 15, столбце 39: строка `"3"` присвоена полю типа `number`. Код `TS2322` — устойчивый номер диагностики, по нему ищут объяснение.
- Невыправленный файл всё равно запустился и напечатал `99.95`: JavaScript умножил строку `"5"` на число `1999` и привёл её к числу. Ошибка осталась незамеченной, а при `"abc"` результат был бы `NaN`. Node.js лишь стирает аннотации и не проверяет их, поэтому `tsc` нужен как отдельный шаг.
- Исправление `Number(...)` превращает строку в число явно, и `tsc` молчит (пустой вывод, код выхода 0). Но проверка типов не отвечает за значения: `node price.ts abc` печатает `NaN`, потому что `Number("abc")` — тоже `number`. Типы ловят несоответствие видов данных, а не неверные данные: для них нужна проверка во время выполнения (модуль [«Ошибки и валидация»](../13-errors-and-validation/basics.ru.md)).
- Опция `noEmit` означает «только проверить»: файлы `.js` не создаются, потому что запуск берёт на себя Node.js. Опция `types: ["node"]` подключает типы Node.js; без неё `process` не найден (см. «Попробуйте сами»).

## Зачем разделять проверку и запуск

В экосистеме JavaScript за каждый шаг отвечает отдельный инструмент: редактор показывает ошибки при наборе, `tsc` проверяет проект целиком, Node.js или браузер запускает результат, тесты проверяют поведение. TypeScript встраивается в эту цепочку, а не заменяет её: проверка типов — самый дешёвый уровень контроля (секунды, без запуска программы), но не единственный. На практике команда `tsc --noEmit` стоит в скрипте `npm run typecheck`, выполняется в CI перед тестами и блокирует слияние при ошибках. Разделение даёт скорость: запуск и тесты идут на стёртых типах, а медленная проверка выполняется отдельно и параллельно.

## Когда что использовать

| Подход | Что проверяет типы | Когда подходит |
|---|---|---|
| `tsc --noEmit` + `node file.ts` | `tsc` | сервисы и скрипты на Node.js 24+ |
| `tsc` с `outDir` | `tsc` | публикация библиотеки, сборка для старых окружений |
| `tsx file.ts` | никто | быстрый запуск скриптов |
| бандлер (Vite, esbuild) | никто (типы — отдельным `tsc`) | фронтенд |
| редактор | редактор по `tsconfig.json` | подсказки при написании |
| JavaScript + JSDoc + `checkJs` | `tsc` | не хочется менять расширения файлов |

Сравнение: TypeScript не единственный способ проверять типы. В Python аналог — аннотации и `mypy`/Pyright ([Python: типы](../../../python/modules/01-environment/basics.ru.md)), в C# типы проверяет сам компилятор и без них код не соберётся. Особенность TypeScript — типы необязательны для выполнения и полностью стираются, поэтому гарантия действует только на границе, где данные приходят в программу извне (JSON, аргументы, ответы сети).

## Попробуйте сами

1. Уберите аннотацию типа параметра: `function lineTotal(line)`. Что сообщит `tsc` при `strict: true` и при `--strict false`?
2. Замените `priceCents: 1999` на `priceCents: "1999"` и запустите `tsc`, а затем `node price.ts 2`.
3. Поставьте в `tsconfig.json` `"types": []` и запустите `tsc -p .`.

<details>
<summary>Ответы</summary>

1. При `strict: true`: `error TS7006: Parameter 'line' implicitly has an 'any' type.` При `--strict false` ошибок нет (код выхода 0): параметр молча становится `any`, и проверка внутри функции отключается.
2. `tsc` сообщает `error TS2322: Type 'string' is not assignable to type 'number'`, но `node price.ts 2` всё равно печатает `A-1: 39.98`: JavaScript приводит `"1999" * 2` к числу. Ошибка типов не останавливает запуск.
3. `error TS2591: Cannot find name 'process'. Do you need to install type definitions for node?` — без `@types/node` в `types` компилятор не знает глобальных имён Node.js.

</details>

## Ошибки новичка

- ❌ Считать, что `node app.ts` проверяет типы → ✅ проверяет только `tsc` (или редактор).
- ❌ Писать `tsc a.ts` в папке с `tsconfig.json` → ✅ `tsc` без файлов или `tsc -p .`; в 7.0 иначе будет ошибка (подробнее в [продвинутом уровне](advanced.ru.md)).
- ❌ Выключать `strict`, чтобы «отстали ошибки» → ✅ исправлять причину.
- ❌ Забыть `types: ["node"]` и удивляться, что `node:fs` «не найден» → ✅ подключить типы явно.

## Итоги

- `tsc` проверяет типы и выдаёт диагностики `TSxxxx`; `--noEmit` — только проверка.
- Типы стираются: во время выполнения остаётся обычный JavaScript, и типы ничего не гарантируют для данных извне.
- `tsconfig.json` задаёт правила проекта; новый код пишут со `strict`.
- `node file.ts` запускает TypeScript, но не проверяет его: нужны оба шага.
- Подключение типов Node.js (`types: ["node"]`) — отдельный шаг.

**Дальше:** ошибка `string` вместо `number` — первый пример базовых типов. Какие бывают примитивы, массивы и кортежи и как работает вывод типов — в модуле [«Базовые типы»](../02-basic-types/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [01 · Окружение JavaScript](../../../javascript/modules/01-environment/overview.ru.md)
- Дальше: [02 · Базовые типы](../02-basic-types/overview.ru.md)

## Источники

- [TypeScript: tsc CLI](https://www.typescriptlang.org/docs/handbook/compiler-options.html)
- [TSConfig Reference: strict](https://www.typescriptlang.org/tsconfig/#strict)
- [Announcing TypeScript 7.0](https://devblogs.microsoft.com/typescript/announcing-typescript-7-0/)
- [Node.js: Running TypeScript natively](https://nodejs.org/docs/latest-v24.x/api/typescript.html)
