---
title: "TypeScript в продакшене: базовая теория"
lang: ru
track: typescript
kind: module
doc: basics
slug: 21-typescript-in-production
part: 3
tags: [typescript,migration,allowjs,checkjs,jsdoc,strict,api-design,branded-types,ts-expect-error]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-24
---

# TypeScript в продакшене: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры запущены на TypeScript 7.0.2 и Node.js 24.15 с `strict`, `module: nodenext`, `lib: ["es2023"]` и `types: ["node"]`, если не сказано иное.

## О чём этот модуль

Новый проект на TypeScript — редкость: чаще приходится подключать TypeScript к уже работающему коду на JavaScript. Переписывать всё сразу рискованно, поэтому миграция идёт малыми шагами, и каждый шаг оставляет проект рабочим. Модуль показывает такой путь на проекте из трёх файлов: `allowJs`, `// @ts-check`, типы в JSDoc, включение строгих флагов по одному. Сквозной пример — расчёт заказа магазина, уже написанный на JavaScript. Опирается на `tsconfig.json` ([модуль 08](../08-modules-and-tsconfig/basics.ru.md)), режим `strict` ([модуль 01](../01-environment/basics.ru.md)), ошибки и проверку данных ([модуль 13](../13-errors-and-validation/basics.ru.md)), декларации ([модуль 15](../15-declaration-files/basics.ru.md)) и измерение проверки ([модуль 20](../20-compiler-performance/basics.ru.md)); сам код — из [JavaScript](../../../javascript/overview.ru.md).

К концу модуля читатель умеет:

- подключить TypeScript к проекту на JavaScript без переписывания (`allowJs`, `checkJs`);
- включать проверку по одному файлу через `// @ts-check` и отключать через `// @ts-nocheck`;
- описывать типы в JSDoc, не меняя расширения файлов;
- включать строгие флаги по одному и читать, что каждый находит;
- планировать порядок миграции: сначала проверка, затем типы, затем `.ts`.

## Постепенная миграция

План: (1) разрешить JavaScript в проекте, (2) включить проверку для отдельных файлов, (3) переименовывать файлы в `.ts` по мере готовности. Сначала — `allowJs`:

```jsonc
// tsconfig.json
{
  "compilerOptions": {
    "allowJs": true,
    "checkJs": false,
    "noEmit": true
  },
  "include": ["src"]
}
```

С `allowJs: true` и `checkJs: false` JavaScript входит в проект, но не проверяется:

`src/total.js`:

```js
export function total(items) {
  return items.reduce((s, i) => s + i.price, 0);
}
```

```console
$ npx tsc -p .   # allowJs, checkJs: false
(no output)
```

## Проверка JavaScript: checkJs и @ts-check

Опция `checkJs: true` проверяет все `.js` файлы проекта сразу. Для постепенного перехода удобнее комментарий `// @ts-check` в начале файла: проверяется только он.

```console
$ npx tsc -p .   # checkJs: false; only a.js has // @ts-check
src/a.js(3,1): error TS2322: Type 'string' is not assignable to type 'number'.
```

Обратное средство — `// @ts-nocheck`: отключает проверку файла при включённом `checkJs`:

```console
$ npx tsc -p .   # checkJs: true; c.js has // @ts-nocheck
src/d.js(2,1): error TS2322: Type 'string' is not assignable to type 'number'.
```

## Типы в JavaScript: JSDoc

Типы можно задавать JSDoc-комментариями, не меняя расширения файла. Тогда ошибка в вызове находится так же, как в `.ts`:

`src/total.js`:

```js
/**
 * @param {{ price: number }[]} items
 * @returns {number}
 */
export function total(items) {
  return items.reduce((s, i) => s + i.price, 0);
}

total([{ price: "10" }]);
```

```console
$ npx tsc -p .
src/total.js(9,10): error TS2322: Type 'string' is not assignable to type 'number'.
```

## Включение строгости по одному флагу

Флаг `strict` — это набор проверок. В существующем проекте их включают по одному и исправляют ошибки партиями. Параметр без типа при `strict: false` допустим; при `noImplicitAny` — нет:

`src/impl.ts`:

```ts
export function double(x) {
  return x * 2;
}
```

```console
$ npx tsc -p .   # strict: false
(no output)
```

```console
$ npx tsc -p .   # strict: false, noImplicitAny: true
src/impl.ts(1,24): error TS7006: Parameter 'x' implicitly has an 'any' type.
```

Так же ведёт себя `strictNullChecks`:

`src/nulls.ts`:

```ts
export function len(s: string | null): number {
  return s.length;
}
```

```console
$ npx tsc -p .   # strict: false
(no output)
```

```console
$ npx tsc -p .   # strictNullChecks: true
src/nulls.ts(2,10): error TS18047: 's' is possibly 'null'.
```

## Аналогия: ремонт квартиры без переезда

Миграция — ремонт квартиры, в которой продолжают жить. Нельзя снести все стены сразу: меняют комнату за комнатой, и после каждой комнаты жить можно. Сначала приглашают инспектора только в одну комнату (`@ts-check`), потом в каждую (`checkJs`), потом вешают бирки на мебель (JSDoc-типы), и лишь затем меняют отделку на постоянную (`.ts` и `strict`). Инспектор по пути находит скрытые дефекты — это и есть выгода.

```mermaid
flowchart LR
    A[JS works] --> B["allowJs: tsc sees JS"]
    B --> C["// @ts-check in one file"]
    C --> D["checkJs: all files"]
    D --> E["JSDoc types, noImplicitAny"]
    E --> F["strictNullChecks, strict"]
    F --> G[".ts files, declarations"]
```

## Сценарий: миграция расчёта заказа

Три файла на JavaScript считают сумму заказа со скидкой клиента. Код работает и печатает правильные суммы, но в нём два скрытых дефекта, о которых узнаёт только проверка типов: в `main.js` количество передано строкой `"3"`, а `orders.js` не обрабатывает неизвестного клиента. Миграция идёт шагами; ниже финальное состояние файлов, а вывод показывает, что находит каждый шаг. Проект проверяется `tsc 7.0.2` при `noEmit`:

```js
// tsconfig.json (final state of the migration)
{
  "compilerOptions": {
    "module": "nodenext",
    "target": "es2023",
    "noEmit": true,
    "allowJs": true,
    "checkJs": true,
    "strict": true
  },
  "include": ["src"]
}

// src/pricing.js
/**
 * @typedef {{ qty: number, priceCents: number }} Line
 */

/**
 * @param {Line} line
 * @returns {number}
 */
export function lineTotal(line) {
  return line.qty * line.priceCents;
}

/**
 * @param {number} total
 * @param {number} percent
 * @returns {number}
 */
export function applyDiscount(total, percent) {
  return Math.round(total * (100 - percent) / 100);
}

// src/orders.js
// @ts-check
import { applyDiscount, lineTotal } from "./pricing.js";

/**
 * @typedef {import("./pricing.js").Line} Line
 * @typedef {{ id: number, customerId: string, lines: Line[] }} Order
 */

/** @type {Map<string, { name: string, discountPercent: number }>} */
const customers = new Map([["c1", { name: "Ann", discountPercent: 10 }]]);

/**
 * @param {Order} order
 * @returns {number}
 */
export function orderTotal(order) {
  const customer = customers.get(order.customerId);
  if (!customer) throw new Error(`unknown customer ${order.customerId}`);
  const sum = order.lines.reduce((acc, line) => acc + lineTotal(line), 0);
  return applyDiscount(sum, customer.discountPercent);
}

/**
 * @param {Order} order
 * @returns {string}
 */
export function describe(order) {
  return `order ${order.id}: ${(orderTotal(order) / 100).toFixed(2)}`;
}

// src/main.js
import { describe } from "./orders.js";

const order = { id: 1, customerId: "c1", lines: [{ qty: 2, priceCents: 1200 }, { qty: 1, priceCents: 450 }] };
console.log(describe(order));
console.log(describe({ id: 2, customerId: "c1", lines: [{ qty: 3, priceCents: 100 }] }));
```

```text
# step 0: the JavaScript project works
$ node src/main.js
order 1: 25.65
order 2: 2.70

# step 1-3: allowJs; "// @ts-check" in orders.js; checkJs: true -- all with strict: false
$ npx tsc -p .
(no output, exit code 0)

# step 4: strict: true on untyped JavaScript
$ npx tsc -p . | grep -c "error TS"
8       (7x TS7006 "implicitly has an 'any' type", 1x TS18048 "'customer' is possibly 'undefined'")

# step 5: strict: false, noImplicitAny: true
$ npx tsc -p . | grep -c "error TS"
7

# step 6: JSDoc types in pricing.js and orders.js, noImplicitAny
$ npx tsc -p .
src/main.js(5,59): error TS2322: Type 'string' is not assignable to type 'number'.

# step 7: + strictNullChecks
$ npx tsc -p .
src/main.js(5,59): error TS2322: Type 'string' is not assignable to type 'number'.
src/orders.js(19,29): error TS18048: 'customer' is possibly 'undefined'.

# the bug behind step 7, before the fix
> describe({ id: 3, customerId: "zz", lines: [] })
TypeError: Cannot read properties of undefined (reading 'discountPercent')

# step 8: fixes (qty: 3, a check for the customer), strict: true
$ npx tsc -p .
(no output, exit code 0)
$ node src/main.js
order 1: 25.65
order 2: 2.70
```

### Разбор

- Шаги 1–3 при `strict: false` не дают ни одной ошибки: параметры без типов считаются `any`, и проверять нечего. Это нормальный старт: проект остаётся рабочим, а `tsc` уже читает JavaScript и использует его для подсказок в редакторе. Строка `// @ts-check` в `orders.js` включает проверку только в этом файле, `checkJs: true` — во всех.
- Шаг 4 включает сразу весь `strict`: восемь ошибок. Семь из них — `TS7006` (параметры без типа), одна — `TS18048` (`customer` может быть `undefined`). Шаг 5 включает только `noImplicitAny` и сводит набор к семи: так флаги разбираются по очереди, и каждый коммит исправляет одну категорию. Порядок обычно такой: `noImplicitAny`, затем `strictNullChecks`, потом остальные части `strict`.
- Шаг 6 описывает типы JSDoc-комментариями (`@param`, `@returns`, `@typedef`) без смены расширения. Ошибок `TS7006` не остаётся, зато первый настоящий дефект найден: `src/main.js(5,59): Type 'string' is not assignable to type 'number'` — в вызове `describe` количество записано строкой `"3"`. Программа при этом работала: JavaScript привёл `"3" * 100` к числу, и итог `2.70` был верным по случайности.
- Шаг 7 добавляет `strictNullChecks` и находит второй дефект: `Map.get` возвращает `undefined` для неизвестного ключа, а код обращается к `customer.discountPercent` без проверки. Блок «the bug behind step 7» показывает, чем это кончится при выполнении: `TypeError: Cannot read properties of undefined (reading 'discountPercent')`. Исправление — явная проверка `if (!customer) throw ...`: теперь ошибка осмысленная.
- Шаг 8 — финальное состояние: `strict: true`, `checkJs: true`, `tsc` молчит. Дальше файлы можно переименовывать в `.ts` по одному (и заменять JSDoc аннотациями), `.ts` и `.js` импортируют друг друга: типы из `.ts` проверяют вызовы из `.js` с `// @ts-check` (проверено: вызов `lineTotal({ qty: 1 })` даёт `Property 'priceCents' is missing`). Миграция заканчивается, когда `allowJs` больше не нужен.

## Когда что использовать

| Этап | Опции | Что происходит |
|---|---|---|
| 1. подключить | `allowJs`, `noEmit` | `tsc` читает JS, ошибок нет |
| 2. по одному файлу | `// @ts-check` | проверяется только этот файл |
| 3. все файлы | `checkJs` | проверка всего JS |
| 4. типы | JSDoc `@param`, `@typedef` | проверка вызовов |
| 5. строгость | `noImplicitAny`, `strictNullChecks`, затем `strict` | по одному флагу за PR |
| 6. переход на `.ts` | переименование файлов | типы в аннотациях |
| 7. закрепить | `tsc --noEmit` в CI, правило линтера | регрессии не проходят |
| исключения | `// @ts-nocheck`, `// @ts-expect-error` | временные, с комментарием |

Сравнение: постепенная типизация — особенность TypeScript и Python (`mypy` с `--strict` по модулям, [Python: типы](../../../python/modules/01-environment/basics.ru.md)); в C# строгость задают в проекте целиком (`Nullable enable`) и по файлам директивой `#nullable`. Альтернатива переписыванию — оставить JavaScript с JSDoc и `checkJs`: типы те же, сборка проще, но выразительность ниже (сложные типы из [модулей 10–11](../10-conditional-types/basics.ru.md) в JSDoc писать неудобно). Для библиотек без типов остаются декларации ([модуль 15](../15-declaration-files/basics.ru.md)).

## Попробуйте сами

1. Добавьте `// @ts-check` в файл с непроаннотированными параметрами при `strict: false`. Сколько ошибок покажет `tsc`?
2. Включите только `noImplicitAny` на исходных файлах без JSDoc и посчитайте ошибки. Чем результат отличается от полного `strict`?
3. Вызовите `describe` с `customerId: "zz"` до исправления `orders.js`. Что произойдёт при выполнении?

<details>
<summary>Ответы</summary>

1. Ни одной: без `noImplicitAny` параметры без типов считаются `any`, проверять нечего (шаг 2 в выводе).
2. Семь ошибок вместо восьми: все `TS7006`; ошибки `TS18048` (возможный `undefined`) нет, потому что `strictNullChecks` ещё выключен.
3. `TypeError: Cannot read properties of undefined (reading 'discountPercent')`: `Map.get` вернул `undefined`. `strictNullChecks` предупреждает об этом ещё до запуска.

</details>

## Итоги

- Миграция идёт малыми шагами, и после каждого проект остаётся рабочим.
- `allowJs` подключает JavaScript, `// @ts-check` и `checkJs` включают проверку, JSDoc задаёт типы без смены расширения.
- Строгие флаги включают по одному (`noImplicitAny`, затем `strictNullChecks`), а ошибки исправляют партиями.
- Проверка типов находит скрытые дефекты уже работающего кода: строку вместо числа и необработанный `undefined`.
- Результат закрепляют проверкой `tsc --noEmit` в CI.

**Дальше:** это последний модуль базового пути: от окружения и типов до миграции реального проекта. Следующий шаг — файлы `advanced` и `expert` модулей, где разбираются нетривиальные сценарии и внутреннее устройство, и смежные треки: [JavaScript](../../../javascript/overview.ru.md), [React](../../../react/overview.ru.md), [Angular](../../../angular/overview.ru.md).

## Связанные материалы

- [Обзор](overview.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [08 · Модули и tsconfig](../08-modules-and-tsconfig/overview.ru.md)
- [13 · Ошибки и валидация](../13-errors-and-validation/overview.ru.md)

## Источники

- [TypeScript: Migrating from JavaScript](https://www.typescriptlang.org/docs/handbook/migrating-from-javascript.html)
- [TSConfig: allowJs](https://www.typescriptlang.org/tsconfig/#allowJs)
- [TSConfig: checkJs](https://www.typescriptlang.org/tsconfig/#checkJs)
- [TypeScript: JSDoc Reference](https://www.typescriptlang.org/docs/handbook/jsdoc-supported-types.html)
