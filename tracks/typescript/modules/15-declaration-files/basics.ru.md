---
title: "Файлы деклараций: базовая теория"
lang: ru
track: typescript
kind: module
doc: basics
slug: 15-declaration-files
part: 2
tags: [typescript,declaration-files,d-ts,definitelytyped,module-augmentation,declaration-merging,ambient-declarations]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-24
---

# Файлы деклараций: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены `tsc --strict` (TypeScript 7.0.2) и, где это возможно, запущены на Node.js 24.15. Файлы примера лежат в одной папке.

## О чём этот модуль

Много кода на JavaScript написано без типов: старые модули проекта, пакеты из npm, переменные, которые подставляет сборщик. TypeScript не может вывести их типы сам, и пока типов нет, они считаются `any`, то есть не защищены. Файл объявлений `.d.ts` описывает типы уже существующего JavaScript, ничего не выполняя. Модуль показывает, как подключить непроверенный JavaScript к проекту: рядом лежащий модуль, пакет без типов, глобальная переменная. Сквозной пример — форматирование цены и налог из старой библиотеки. Опирается на модули и `tsconfig.json` ([модуль 08](../08-modules-and-tsconfig/basics.ru.md)), описание функций ([модуль 04](../04-functions/basics.ru.md)) и модули JavaScript ([JavaScript: модули](../../../javascript/modules/09-modules/basics.ru.md)).

К концу модуля читатель умеет:

- написать `.d.ts` для соседнего JavaScript-файла;
- понимать ошибку `TS7016` и три способа её устранить;
- описать пакет без типов через `declare module`;
- объявить глобальное имя и знать, что объявление не создаёт значение;
- понимать, что `declaration: true` создаёт `.d.ts` из TypeScript.

## Файл .d.ts рядом с JavaScript

Файл `.d.ts` описывает типы для JavaScript-файла с тем же именем. Ключевое слово `declare` сообщает, что реализация существует в другом месте:

`legacy.js`:

```js
export function greet(name) { return "hi " + name; }
export const VERSION = "1.0";
```

`legacy.d.ts`:

```ts
export declare function greet(name: string): string;
export declare const VERSION: string;
```

```ts
import { greet, VERSION } from "./legacy.js";
console.log(greet("Ann"), VERSION);
```

```text
hi Ann 1.0
```

Теперь вызов с неверным аргументом не пройдёт проверку:

`legacy.js`:

```js
export function greet(name) { return "hi " + name; }
export const VERSION = "1.0";
```

`legacy.d.ts`:

```ts
export declare function greet(name: string): string;
export declare const VERSION: string;
```

```ts
import { greet } from "./legacy.js";
greet(1);
```

```text
main.ts(2,7): error TS2345: Argument of type 'number' is not assignable to parameter of type 'string'.
```

Без `.d.ts` компилятор не знает типов JavaScript-файла и сообщает об этом:

`legacy.js`:

```js
export function greet(name) { return "hi " + name; }
export const VERSION = "1.0";
```

```ts
import { greet } from "./legacy.js";
console.log(greet("Ann"));
```

```text
main.ts(1,23): error TS7016: Could not find a declaration file for module './legacy.js'. 'legacy.js' implicitly has an 'any' type.
```

## Пакет без типов

Пакет без деклараций вызывает ту же ошибку TS7016, а компилятор подсказывает два решения — пакет `@types/…` или файл с `declare module`:

```ts
import x from "no-types-pkg";
console.log(x);
```

```text
main.ts(1,15): error TS7016: Could not find a declaration file for module 'no-types-pkg'. 'node_modules/no-types-pkg/index.js' implicitly has an 'any' type.
  Try `npm i --save-dev @types/no-types-pkg` if it exists or add a new declaration (.d.ts) file containing `declare module 'no-types-pkg';`
```

Быстрое решение — краткая форма `declare module`: все импорты становятся `any`.

`types.d.ts`:

```ts
declare module "no-types-pkg";
```

```ts
import x from "no-types-pkg";
const n: string = x.anything.goes();       // x is any
console.log(typeof n);
```

Лучше описать нужную часть:

`types.d.ts`:

```ts
declare module "no-types-pkg" {
  const value: number;
  export default value;
}
```

```ts
import x from "no-types-pkg";
const n: number = x;
console.log(n);
```

## Пакеты @types

Типы для многих JavaScript-пакетов опубликованы отдельно в пространстве имён `@types` (проект DefinitelyTyped): для пакета `express` это `@types/express`. Такой пакет ставят как зависимость разработки. Если в `tsconfig.json` задан массив `types`, подключаются только перечисленные пакеты (см. [модуль 08](../08-modules-and-tsconfig/overview.ru.md)).

## Глобальные объявления

Имена, которые создаёт среда (например, переменная, подставляемая сборщиком), объявляют в файле `.d.ts` без `import`/`export`. `declare var` виден и через `globalThis`:

`globals.d.ts`:

```ts
declare var APP_VERSION: string;
```

```ts
console.log(typeof globalThis.APP_VERSION, APP_VERSION.toUpperCase());
```

`declare const` создаёт глобальное имя, но в `globalThis` его нет:

`globals.d.ts`:

```ts
declare const APP_VERSION: string;
```

```ts
console.log(globalThis.APP_VERSION);
```

```text
main.ts(1,24): error TS2339: Property 'APP_VERSION' does not exist on type 'typeof globalThis'.
```

## Генерация деклараций

При `"declaration": true` компилятор создаёт `.d.ts` из исходников; `emitDeclarationOnly` пишет только их. Приватные члены классов в декларации теряют типы:

`src/a.ts`:

```ts
export interface P { x: number }
export function mk(x: number): P { return { x }; }
export const k = mk(1);
export class C {
  private n = 1;
  get(): number { return this.n; }
}
```

```console
$ npx tsc -p .
```

`types/a.d.ts`:

```ts
export interface P {
    x: number;
}
export declare function mk(x: number): P;
export declare const k: P;
export declare class C {
    private n;
    get(): number;
}
```

## Аналогия: этикетка на банке без маркировки

JavaScript-код — банка без этикетки: что внутри, неизвестно, и компилятор по умолчанию относится к содержимому как к чему угодно (`any`). Файл `.d.ts` — этикетка: «внутри: функция `formatPrice(число, строка?)`, возвращает строку». Банку она не меняет и не наполняет — только описывает. Если этикетка врёт, банка от этого не изменится, а программа сломается при выполнении: компилятор доверяет этикетке.

```mermaid
flowchart LR
    M[main.ts] --> L[legacy.js]
    LD[legacy.d.ts] -.->|types for| L
    M --> X[node_modules/legacy-tax]
    TD[types.d.ts: declare module] -.->|types for| X
    M --> G[APP_NAME]
    GD[globals.d.ts: declare const] -.->|name for| G
```

## Сценарий: три источника JavaScript без типов

Файл `main.ts` использует три вещи, у которых нет типов: модуль `legacy.js` из того же проекта, пакет `legacy-tax` (в `node_modules` лежит только JavaScript) и глобальную переменную `APP_NAME`, которую подставит окружение. Для каждой дальше добавляется своя декларация. В `tsconfig.json` включены `strict`, `noEmit` и `allowImportingTsExtensions`; файлы:

```ts
// main.ts
import { formatPrice, VERSION } from "./legacy.js";
import { taxCents } from "legacy-tax";

const net = 1999;
const tax = taxCents(net, 19);
console.log(formatPrice(net + tax), VERSION, APP_NAME);

// legacy.js
export function formatPrice(cents, currency) {
  return (cents / 100).toFixed(2) + " " + (currency || "EUR");
}
export const VERSION = "1.0";

// legacy.d.ts
export declare function formatPrice(cents: number, currency?: string): string;
export declare const VERSION: string;

// node_modules/legacy-tax/index.js
export function taxCents(amount, ratePercent) {
  return Math.round((amount * ratePercent) / 100);
}

// types.d.ts
declare module "legacy-tax" {
  export function taxCents(amount: number, ratePercent: number): number;
}

// globals.d.ts
declare const APP_NAME: string;
```

```text
$ npx tsc -p .            # only main.ts and legacy.js, no declarations yet
main.ts(1,38): error TS7016: Could not find a declaration file for module './legacy.js'. '.../legacy.js' implicitly has an 'any' type.
main.ts(2,26): error TS7016: Could not find a declaration file for module 'legacy-tax'. '.../node_modules/legacy-tax/index.js' implicitly has an 'any' type.
  Try `npm i --save-dev @types/legacy-tax` if it exists or add a new declaration (.d.ts) file containing `declare module 'legacy-tax';`
main.ts(6,46): error TS2304: Cannot find name 'APP_NAME'.

$ npx tsc -p .            # after adding legacy.d.ts
main.ts(2,26): error TS7016: Could not find a declaration file for module 'legacy-tax'. ...
main.ts(6,46): error TS2304: Cannot find name 'APP_NAME'.

$ npx tsc -p .            # after adding types.d.ts
main.ts(6,46): error TS2304: Cannot find name 'APP_NAME'.

$ npx tsc -p .            # after adding globals.d.ts
(no output, exit code 0)

$ node main.ts            # types are fine, but the variable does not exist at run time
ReferenceError: APP_NAME is not defined

$ node run.js             # run.js sets globalThis.APP_NAME = "shop" and imports main.ts
23.79 EUR 1.0 shop
```

### Разбор

- Первый запуск `tsc` без деклараций даёт три ошибки, и первая и вторая — `TS7016`: «Could not find a declaration file for module». Из-за режима `noImplicitAny` (часть `strict`) модуль без типов не молча становится `any`, а требует решения. Подсказка в тексте ошибки перечисляет оба пути: пакет `@types/…` (если он существует) или файл с `declare module`.
- `legacy.d.ts` стоит рядом с `legacy.js` и носит то же имя: `tsc` подбирает его сам. Ключевое слово `declare` сообщает, что реализация существует где-то ещё, а `currency?: string` отражает, что аргумент необязателен — в JavaScript это видно по `currency || "EUR"`. После добавления файла остаётся две ошибки; вызов `formatPrice("19.99")` теперь отвергается: `Argument of type 'string' is not assignable to parameter of type 'number'`.
- Для пакета `legacy-tax` нет файла `.d.ts`, поэтому в `types.d.ts` объявлен модуль: `declare module "legacy-tax" { export function taxCents(...) }`. Краткая форма `declare module "legacy-tax";` без тела тоже снимает ошибку, но всё содержимое становится `any` — в проверке присваивание `const s: string = taxCents(1, 2)` не вызвало ошибки. Описывайте только используемые функции: это быстро, и типы защищают вызовы.
- Глобальное имя объявляется в файле без `import` и `export` (иначе это модуль, и объявление не станет глобальным): `declare const APP_NAME: string`. После этого `tsc` молчит (код выхода 0). Но декларация ничего не создаёт: `node main.ts` падает с `ReferenceError: APP_NAME is not defined`. Значение должен задать сборщик или код запуска — в сценарии это `run.js`, где `globalThis.APP_NAME = "shop"`, и результат `23.79 EUR 1.0 shop` (1999 плюс налог 19% — 380 центов — равно 2379).
- Декларации проверяют только сторону вызова. Если `legacy.d.ts` объявит `formatPrice` как возвращающую `number`, компилятор поверит: ошибка проявится при выполнении. Поэтому для популярных пакетов берут проверенные типы из `@types/…` (DefinitelyTyped), а собственные декларации держат маленькими.

## Когда что использовать

| Ситуация | Решение |
|---|---|
| свой JavaScript-файл | `имя.d.ts` рядом или `allowJs` + `checkJs` |
| пакет npm без типов | `npm i -D @types/пакет`, если есть |
| нет `@types` | `declare module "пакет" { ... }` в `.d.ts` |
| нужно быстро и без проверки | `declare module "пакет";` (всё `any`) |
| глобальная переменная | `declare const NAME: T` в файле без `import`/`export` |
| свой пакет на TypeScript | `declaration: true`, `types` в `package.json` |
| расширить чужой тип | слияние деклараций, `declare module` с `interface` |

Сравнение: в C# у библиотек есть метаданные в самой сборке, в Python типы поставляются файлами `.pyi` и маркером `py.typed` ([Python: типы](../../../python/modules/01-environment/basics.ru.md)) — `.d.ts` играет ту же роль. Альтернатива декларациям — переписать модуль на TypeScript или включить `allowJs` с `checkJs`, и компилятор сам выведет типы из JSDoc-комментариев и кода; это дороже для чужих пакетов, но удобно для своего JavaScript при постепенной миграции.

## Попробуйте сами

1. Замените `types.d.ts` на `declare module "legacy-tax";` и напишите `const s: string = taxCents(1, 2);`. Будет ли ошибка?
2. Вызовите `formatPrice("19.99")` после добавления `legacy.d.ts`. Что скажет `tsc`?
3. Объявите `declare const APP_NAME: string;`, но не задавайте значение, и запустите `node main.ts`. Что произойдёт?

<details>
<summary>Ответы</summary>

1. Нет: краткая форма делает все импорты `any`, поэтому присваивание проходит (`tsc` завершается с кодом 0). Проверка вызовов теряется — описывайте нужные функции.
2. `error TS2345: Argument of type 'string' is not assignable to parameter of type 'number'.`
3. `tsc` не возражает, а `node` падает: `ReferenceError: APP_NAME is not defined`. Декларация описывает значение, но не создаёт его.

</details>

## Итоги

- `.d.ts` описывает типы существующего JavaScript и ничего не выполняет.
- Ошибка `TS7016` значит, что у модуля нет деклараций: поставить `@types/…` или написать свои.
- `declare module "x" { ... }` описывает пакет; краткая форма делает его `any`.
- Глобальные имена объявляют в файле без `import`/`export`; значение должно появиться при выполнении.
- Компилятор доверяет декларациям: неверная декларация ломает программу при выполнении.

**Дальше:** в сценарии проект был одним небольшим пакетом, а настоящая кодовая база — это несколько пакетов, которые собираются в правильном порядке и ссылаются друг на друга. Как организовать сборку — в модуле [«Сборка и монорепозитории»](../16-build-and-monorepos/basics.ru.md).

## Связанные материалы

- [Обзор](overview.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [08 · Модули и tsconfig](../08-modules-and-tsconfig/overview.ru.md)

## Источники

- [TypeScript Handbook: Declaration Files — Introduction](https://www.typescriptlang.org/docs/handbook/declaration-files/introduction.html)
- [TypeScript Handbook: Declaration Files — Do's and Don'ts](https://www.typescriptlang.org/docs/handbook/declaration-files/do-s-and-don-ts.html)
- [TypeScript: Modules Reference — Ambient modules](https://www.typescriptlang.org/docs/handbook/modules/reference.html)
