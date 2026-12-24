---
title: "Устройство системы типов: базовая теория"
lang: ru
track: typescript
kind: module
doc: basics
slug: 17-type-system-internals
part: 3
tags: [typescript,type-system,structural-typing,variance,assignability,satisfies,branded-types,soundness]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-24
---

# Устройство системы типов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены `tsc --strict` (TypeScript 7.0.2) и запущены на Node.js 24.15. Типы сверяются помощником `Equal`/`Expect`: при несовпадении пример не скомпилируется.

## О чём этот модуль

Чтобы уверенно читать ошибки компилятора, нужно знать правила, по которым он решает «этот тип подходит сюда». Модуль объясняет их без формальностей: совместимость определяется формой, литеральные типы расширяются в зависимости от места, у типов есть иерархия подтипов, а оператор `satisfies` проверяет значение, не теряя его точного типа. Сквозной пример — таблица тарифов доставки заказа. Структурная типизация впервые встретилась в [модуле 03](../03-objects-and-interfaces/basics.ru.md), литеральные типы и `never` — в [модуле 02](../02-basic-types/basics.ru.md), `as const` и `typeof` — в [модуле 11](../11-mapped-and-template-literal-types/basics.ru.md); здесь они собираются в общую картину.

К концу модуля читатель умеет:

- объяснять, почему значение подходит или не подходит под тип (форма, а не имя);
- предсказывать, расширится ли литеральный тип у `let`, `const` и `as const`;
- понимать иерархию: литерал → примитив, `never` → всё → `unknown`;
- выбирать между аннотацией типа и `satisfies`;
- проверять вычисленные типы помощником `Equal`/`Expect`.

## Структурная совместимость

Значение подходит, если у него есть все нужные члены. Имя класса или интерфейса не имеет значения, лишние члены допустимы:

```ts
interface Point { x: number; y: number }
class P3 { constructor(public x: number, public y: number, public z: number) {} }

const p: Point = new P3(1, 2, 3);            // structural: the extra member z does not matter
console.log(p.x + p.y);
```

```text
3
```

Исключение — «свежий» литерал объекта: для него действует проверка избыточных свойств. Тот же объект через переменную проверку проходит:

```ts
interface Point { x: number; y: number }

const a: Point = { x: 1, y: 2, z: 3 };       // a fresh literal: excess property check
const o = { x: 1, y: 2, z: 3 };
const b: Point = o;                          // a variable: no check
console.log(b);
```

```text
snippet.ts(3,32): error TS2353: Object literal may only specify known properties, and 'z' does not exist in type 'Point'.
```

## Расширение литералов

`let` расширяет тип литерала до примитива, `const` сохраняет точный тип, а массив из разных значений получает объединение:

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
let a = "x";
const b = "x";
let c = [1, "a"];
const d = { n: 1 } as const;
type _1 = Expect<Equal<typeof a, string>>;
type _2 = Expect<Equal<typeof b, "x">>;
type _3 = Expect<Equal<typeof c, (string | number)[]>>;
type _4 = Expect<Equal<typeof d, { readonly n: 1 }>>;
console.log(a, b, c, d);
```

```text
x x [ 1, 'a' ] { n: 1 }
```

## Подтипы и особые типы

Литерал — подтип своего примитива, но не наоборот:

```ts
let a: "x" = "x";
let b: string = a;                           // a literal is a subtype of string
let c: "x" = b;                              // the other way round is not allowed
```

```text
snippet.ts(3,5): error TS2322: Type 'string' is not assignable to type '"x"'.
```

`unknown` присваивается только `unknown` и `any`; всё остальное требует сужения:

```ts
declare const u: unknown;
const s: string = u;
```

```text
snippet.ts(2,7): error TS2322: Type 'unknown' is not assignable to type 'string'.
```

`never` присваивается чему угодно, потому что значения такого типа не существует:

```ts
declare const n: never;
const s: string = n;                         // never is assignable to everything
const x: number = n;
export { s, x };
```

## satisfies

`satisfies` проверяет выражение на соответствие типу, но сохраняет его собственный тип. Аннотация, напротив, расширяет тип до объявленного (`palette.red.map` в конце недоступен):

```ts
type Colors = Record<string, string | number[]>;

const palette = { red: [255, 0, 0], green: "#00ff00" } satisfies Colors;
console.log(palette.red.map((n) => n / 255), palette.green.toUpperCase());

const widened: Colors = { red: [255, 0, 0], green: "#00ff00" };
console.log(widened.red.map);
```

```text
snippet.ts(7,25): error TS2339: Property 'map' does not exist on type 'string | number[]'.
  Property 'map' does not exist on type 'string'.
```

`satisfies` ловит и опечатки в ключах:

```ts
type Config = { host: string; port: number };
const c = { host: "x", prot: 80 } satisfies Config;
```

```text
snippet.ts(2,24): error TS2353: Object literal may only specify known properties, and 'prot' does not exist in type 'Config'.
```

## Аналогия: допуск по размеру, а не по имени

Тип — шаблон в виде паза: подходит любая деталь с нужными выступами, независимо от того, кто её сделал и как называется. Лишние выступы не мешают, если деталь уже готова; если же деталь вытачивают прямо по пазу (свежий литерал), лишний выступ считается браком. Литеральный тип — деталь с серийным номером, примитив — деталь без номера: деталь с номером подойдёт всюду, где годится «просто деталь», но не наоборот.

```mermaid
flowchart BT
    N[never] --> L["literal 'standard'"]
    L --> S[string]
    S --> U[unknown]
    N --> O["object { weightGrams, ... }"]
    O --> H["HasWeight { weightGrams }"]
    H --> U
```

## Сценарий: таблица тарифов доставки

Тарифы лежат в объекте `shipping`. Оператор `satisfies Record<string, Rate>` проверяет, что каждая запись — `Rate`, но сохраняет точные ключи; та же таблица, присвоенная переменной с аннотацией, теряет их. Ниже — расширение литералов (`let` и `const`), список допустимых способов через `as const` и совместимость класса и обычного объекта с интерфейсом `HasWeight`. Проверки `Expect<Equal<...>>` выполняются при компиляции; файл `rates.ts` проходит `tsc --strict`:

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;

interface Rate {
  days: number;
  cents: number;
}

// satisfies: checked against Rate, but the exact keys and literal types are kept
const shipping = {
  standard: { days: 5, cents: 499 },
  express: { days: 1, cents: 1299 },
} satisfies Record<string, Rate>;

// annotation: checked, but the type widens to the declared one
const widened: Record<string, Rate> = shipping;

type _1 = Expect<Equal<keyof typeof shipping, "standard" | "express">>;
type _2 = Expect<Equal<keyof typeof widened, string>>;

// widening of literals
let method = "standard";
const fixed = "standard";
type _3 = Expect<Equal<typeof method, string>>;
type _4 = Expect<Equal<typeof fixed, "standard">>;

const allowed = ["standard", "express"] as const;
type Method = (typeof allowed)[number];
type _5 = Expect<Equal<Method, "standard" | "express">>;

function cost(m: Method): number {
  return shipping[m].cents;
}

// structural compatibility: a class instance and a plain object both fit
interface HasWeight {
  weightGrams: number;
}
class Parcel {
  weightGrams: number;
  label: string;
  constructor(weightGrams: number, label: string) {
    this.weightGrams = weightGrams;
    this.label = label;
  }
}
const heavy = (x: HasWeight): boolean => x.weightGrams > 1000;

const loose = { weightGrams: 1500, source: "scale" };
console.log(heavy(new Parcel(500, "mug")), heavy(loose));

console.log(cost("express"), shipping.standard.days, widened["anything"]);
method = "pigeon";
console.log(method, fixed);
```

```text
false true
1299 5 undefined
pigeon standard
```

### Разбор

- `shipping` объявлен с `satisfies`: `keyof typeof shipping` — это `"standard" | "express"`, и функция `cost(m: Method)` может индексировать таблицу без проверок. У `widened`, объявленной с аннотацией `Record<string, Rate>`, ключ — любая строка: `widened["anything"]` компилируется и во время выполнения даёт `undefined` (третье значение во второй строке вывода). `satisfies` дал и проверку формы, и точные ключи.
- Для `let method = "standard"` выводится `string`, потому что переменную потом могут изменить (последняя строка вывода: `pigeon`). Для `const fixed = "standard"` выводится литерал `"standard"`: значение не изменится. Сообщение `Argument of type 'string' is not assignable to parameter of type 'Method'` при `f(n)` с `let n` — прямое следствие расширения. Массив `as const` фиксирует литералы, а `(typeof allowed)[number]` строит из них объединение.
- `heavy(x: HasWeight)` принимает и экземпляр `Parcel` (у него есть поле `weightGrams`, остальное не важно), и обычный объект `loose` с лишним полем `source`: первая строка вывода — `false true`. Имя класса не участвует в проверке. Если бы `loose` был литералом прямо в вызове, лишнее поле дало бы ошибку избыточных свойств (`TS2353`, [модуль 03](../03-objects-and-interfaces/basics.ru.md)).
- Иерархия: `never` подходит куда угодно (значений нет), литерал `"standard"` — подтип `string`, а `unknown` — вершина, куда подходит всё. Поэтому `const b: string = a` (где `a: "standard"`) допустимо, а обратное — ошибка `Type 'string' is not assignable to type '"x"'`; значение типа `unknown` присваивается только `unknown` и `any`.
- Одно ограничение `satisfies`: проверка относится к выражению в момент объявления. Объявление `const c = { standard: { days: "5", cents: 499 } } satisfies Record<string, Rate>` отвергается: `Type 'string' is not assignable to type 'number'`. Так опечатки в данных (а не только в типах) находятся там, где данные записаны.

## Когда что использовать

| Ситуация | Что происходит | Как получить другое |
|---|---|---|
| `let x = "a"` | тип `string` | `let x: "a" = "a"` |
| `const x = "a"` | тип `"a"` | — |
| `const o = { m: "a" }` | поле `m: string` | `as const` или аннотация |
| `const a = ["x", "y"]` | `string[]` | `as const` |
| `: Тип` у объявления | значение видно как `Тип` | `satisfies Тип` сохраняет точный тип |
| `x as Тип` | утверждение, без проверки | `satisfies` проверяет |
| лишние поля у переменной | допустимы | свежий литерал не допускает |

Сравнение: в C# и Java совместимость номинальная — класс должен явно объявить, что реализует интерфейс; в TypeScript достаточно совпадения формы (утиная типизация, проверяемая при компиляции). Ближе всего к такой модели Go: интерфейс удовлетворяется неявно ([Go](../../../golang/overview.ru.md)). Побочный эффект структурной типизации — случайная совместимость несвязанных типов; для различения значений вроде «идентификатор заказа» и «идентификатор пользователя» применяют «брендированные» типы ([расширенный уровень](advanced.ru.md)).

## Попробуйте сами

1. Прочитайте `b.express.cents` для `b: Record<string, Rate>` и `a.express` для объекта с `satisfies`. Какой код не скомпилируется?
2. Передайте в функцию с параметром `Method` значение `const m = "standard"`, `let n = "standard"` и `o.method` из `const o = { method: "standard" }`.
3. Запишите в таблицу тарифов `days: "5"` с `satisfies Record<string, Rate>`. Что скажет `tsc`?

<details>
<summary>Ответы</summary>

1. `a.express` — `error TS2339: Property 'express' does not exist on type ...`. А `b.express.cents` компилируется: у `Record<string, Rate>` ключ — любая строка (без `noUncheckedIndexedAccess`), поэтому обращение пройдёт, а во время выполнения упадёт `TypeError`.
2. Ошибки только у `n` и `o.method`: `Argument of type 'string' is not assignable to parameter of type 'Method'`. `const m` сохраняет литерал; `let n` и поле объекта расширяются до `string`. Исправление для объекта — `as const` или `satisfies`.
3. `error TS2322: Type 'string' is not assignable to type 'number'` — в строке с `days: "5"`: `satisfies` проверяет значения сразу при записи.

</details>

## Итоги

- Совместимость типов определяется формой: подходит любой объект с нужными членами, независимо от класса.
- Свежий литерал проверяется на лишние поля, переменная — нет.
- `let` и поля объектов расширяют литерал до примитива, `const` и `as const` его сохраняют.
- Иерархия: `never` → литерал → примитив → `unknown`; присваивание вниз по иерархии запрещено.
- `satisfies` проверяет значение и сохраняет его точный тип, аннотация расширяет до объявленного.

**Дальше:** правила совместимости работают на уровне значений и простых типов, а те же операции можно выполнять над самими типами: считать, сопоставлять, рекурсивно обрабатывать. Как это устроено — в модуле [«Программирование на уровне типов»](../18-type-level-programming/basics.ru.md).

## Связанные материалы

- [Обзор](overview.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [03 · Объекты и интерфейсы](../03-objects-and-interfaces/overview.ru.md)
- [05 · Объединения и сужение типов](../05-unions-and-narrowing/overview.ru.md)

## Источники

- [TypeScript Handbook: Type Compatibility](https://www.typescriptlang.org/docs/handbook/type-compatibility.html)
- [TypeScript Handbook: Everyday Types](https://www.typescriptlang.org/docs/handbook/2/everyday-types.html)
- [TypeScript 4.9: the satisfies operator](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-4-9.html)
