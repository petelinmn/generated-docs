---
title: "Программирование на уровне типов: базовая теория"
lang: ru
track: typescript
kind: module
doc: basics
slug: 18-type-level-programming
part: 3
tags: [typescript,type-level-programming,recursive-types,tuple-types,template-literal-types,builder-pattern,branded-types,union-to-intersection]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-24
---

# Программирование на уровне типов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены `tsc --strict` (TypeScript 7.0.2) и запущены на Node.js 24.15. Типы сверяются помощником `Equal`/`Expect` — при несовпадении пример не скомпилируется, а печатается лишь сообщение об успешной проверке.

## О чём этот модуль

Условные типы, `infer`, отображаемые и шаблонные типы вместе образуют небольшой язык, который выполняется компилятором: у него есть ветвление, рекурсия, списки (кортежи) и строки. Модуль показывает, как на нём решаются задачи, где типы выводятся из строк и структур: имена параметров из шаблона маршрута, переименование полей из `snake_case` в `camelCase`, рекурсивная неизменяемость. Сквозной пример — маршруты и строки таблицы заказов. Использует условные типы и `infer` ([модуль 10](../10-conditional-types/basics.ru.md)), отображаемые и шаблонные типы ([модуль 11](../11-mapped-and-template-literal-types/basics.ru.md)) и правила совместимости ([модуль 17](../17-type-system-internals/basics.ru.md)).

К концу модуля читатель умеет:

- разбирать кортежи рекурсивно: голова, хвост, последний элемент;
- вычислять строки на уровне типов через шаблонные типы и `infer`;
- выводить тип параметров функции из строки-шаблона;
- писать рекурсивные отображения, например `DeepReadonly`;
- знать пределы: глубина рекурсии, читаемость и время проверки.

## Кортежи как списки

Рекурсивный условный тип разбирает кортеж так же, как функциональный язык разбирает список: голова, хвост, последний элемент, разворот:

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Head<T extends readonly unknown[]> = T extends readonly [infer H, ...unknown[]] ? H : never;
type Tail<T extends readonly unknown[]> = T extends readonly [unknown, ...infer R] ? R : [];
type Last<T extends readonly unknown[]> = T extends readonly [...unknown[], infer L] ? L : never;
type Reverse<T extends readonly unknown[]> = T extends readonly [infer H, ...infer R] ? [...Reverse<R>, H] : [];

type _1 = Expect<Equal<Head<[1, 2, 3]>, 1>>;
type _2 = Expect<Equal<Tail<[1, 2, 3]>, [2, 3]>>;
type _3 = Expect<Equal<Last<[1, 2, 3]>, 3>>;
type _4 = Expect<Equal<Reverse<[1, 2, 3]>, [3, 2, 1]>>;
type _5 = Expect<Equal<[1, 2, 3]["length"], 3>>;
console.log("all type checks passed");
```

```text
all type checks passed
```

## Арифметика на длине кортежа

Числа на уровне типов представляют длиной кортежа: `BuildTuple<N>` строит кортеж из `N` элементов, а сложение — это склейка двух кортежей:

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type BuildTuple<N extends number, T extends unknown[] = []> =
  T["length"] extends N ? T : BuildTuple<N, [...T, unknown]>;
type Add<A extends number, B extends number> = [...BuildTuple<A>, ...BuildTuple<B>]["length"];

type _1 = Expect<Equal<Add<2, 3>, 5>>;
type _2 = Expect<Equal<Add<10, 15>, 25>>;
console.log("all type checks passed");
```

```text
all type checks passed
```

## Разбор строк

Шаблонные типы с `infer` режут строку по разделителю; рекурсия собирает результат:

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Split<S extends string, D extends string> =
  S extends `${infer H}${D}${infer R}` ? [H, ...Split<R, D>] : S extends "" ? [] : [S];
type Join<T extends readonly string[], D extends string> =
  T extends readonly [infer H extends string] ? H
  : T extends readonly [infer H extends string, ...infer R extends string[]] ? `${H}${D}${Join<R, D>}`
  : "";
type CamelCase<S extends string> =
  S extends `${infer H}_${infer R}` ? `${H}${Capitalize<CamelCase<R>>}` : S;

type _1 = Expect<Equal<Split<"a.b.c", ".">, ["a", "b", "c"]>>;
type _2 = Expect<Equal<Join<["a", "b", "c"], "-">, "a-b-c">>;
type _3 = Expect<Equal<CamelCase<"user_first_name">, "userFirstName">>;
console.log("all type checks passed");
```

```text
all type checks passed
```

## Рекурсивные отображения

Рекурсивный отображаемый тип применяет преобразование на всех уровнях объекта; функции пропускают, чтобы не превращать их в объекты:

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type DeepReadonly<T> = T extends (...args: never[]) => unknown ? T
  : T extends object ? { readonly [K in keyof T]: DeepReadonly<T[K]> }
  : T;

type Cfg = { db: { host: string; ports: number[] }; name: string };
const c: DeepReadonly<Cfg> = { db: { host: "h", ports: [1] }, name: "n" };
c.db.host = "x";
```

```text
snippet.ts(9,6): error TS2540: Cannot assign to 'host' because it is a read-only property.
```

## Аналогия: конвейер сборки из деталей на лету

Обычная функция превращает значения в значения. Тип-функция превращает типы в типы: на вход подаётся строка маршрута `"/orders/:orderId"`, на выходе — тип объекта `{ orderId: ... }`. Рекурсия — конвейер, на каждом шаге откусывающий кусочек строки (до первого `/`), пока не останется пусто. Результат не исполняется: он существует только в голове компилятора и показывается в виде ошибок или подсказок. Поэтому «ошибка выполнения» тут — это ошибка компиляции.

```mermaid
flowchart TD
    P["'/orders/:orderId/lines/:lineId'"] --> A[ParamNames]
    A -->|orderId| B[Params: orderId, lineId]
    A -->|lineId| B
    B --> F["buildPath(path, params)"]
    F -->|missing or extra key| E[compile error]
    F -->|exact keys| R["'/orders/42/lines/a7'"]
```

## Сценарий: типизированные маршруты и строки таблицы

`ParamNames<Path>` рекурсивно извлекает имена параметров вида `:name` из строки маршрута, `Params<Path>` строит из них объект, а `buildPath` требует именно такой объект. `Camelize<T>` переименовывает ключи `snake_case` в `camelCase`, а `DeepReadonly<T>` делает неизменяемым объект целиком. Проверки `Expect<Equal<...>>` выполняет компилятор; файл `routes.ts` проходит `tsc --strict`:

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;

// "/orders/:orderId/lines/:lineId" -> "orderId" | "lineId"
type ParamNames<Path extends string> =
  Path extends `${string}:${infer Name}/${infer Rest}`
    ? Name | ParamNames<`/${Rest}`>
    : Path extends `${string}:${infer Name}`
      ? Name
      : never;

type Params<Path extends string> = { [K in ParamNames<Path>]: string | number };

function buildPath<const Path extends string>(path: Path, params: Params<Path>): string {
  return path.replace(/:(\w+)/g, (_, name: string) => String((params as Record<string, string | number>)[name]));
}

type _1 = Expect<Equal<ParamNames<"/orders/:orderId/lines/:lineId">, "orderId" | "lineId">>;
type _2 = Expect<Equal<ParamNames<"/health">, never>>;

// snake_case column names -> camelCase fields
type CamelCase<S extends string> = S extends `${infer Head}_${infer Tail}` ? `${Head}${Capitalize<CamelCase<Tail>>}` : S;
type Camelize<T> = { [K in keyof T as K extends string ? CamelCase<K> : K]: T[K] };

interface OrderRow {
  order_id: number;
  created_at: string;
  total_cents: number;
}
type Order = Camelize<OrderRow>;
type _3 = Expect<Equal<keyof Order, "orderId" | "createdAt" | "totalCents">>;

function camelize<T extends Record<string, unknown>>(row: T): Camelize<T> {
  const out: Record<string, unknown> = {};
  for (const [key, value] of Object.entries(row)) {
    out[key.replace(/_([a-z])/g, (_, c: string) => c.toUpperCase())] = value;
  }
  return out as Camelize<T>;
}

// a type that works on every level of an object
type DeepReadonly<T> = T extends (...args: never[]) => unknown
  ? T
  : T extends object
    ? { readonly [K in keyof T]: DeepReadonly<T[K]> }
    : T;

const config: DeepReadonly<{ db: { host: string; ports: number[] } }> = { db: { host: "localhost", ports: [5432] } };

console.log(buildPath("/orders/:orderId/lines/:lineId", { orderId: 42, lineId: "a7" }));
console.log(buildPath("/health", {}));
const order: Order = camelize({ order_id: 1, created_at: "2026-01-05", total_cents: 2850 });
console.log(order.orderId, order.createdAt, order.totalCents);
console.log(config.db.host, config.db.ports);
```

```text
/orders/42/lines/a7
/health
1 2026-01-05 2850
localhost [ 5432 ]
```

### Разбор

- `ParamNames` читается как обычная рекурсивная функция: если строка содержит `:имя/остаток`, вернуть `имя` и рекурсивно обработать `/остаток`; иначе, если есть `:имя` в конце, вернуть его; иначе `never`. Для `"/health"` результат — `never`, то есть параметров нет, и `buildPath("/health", {})` принимает пустой объект (вторая строка вывода).
- `buildPath<const Path extends string>` с модификатором `const` сохраняет точный литерал аргумента `path`, иначе `Path` расширился бы до `string`, и вывод имён не сработал бы. Поэтому компилятор проверяет вызов: пропуск `orderId` даёт `Property 'orderId' is missing in type '{}' but required in type 'Params<"/orders/:orderId">'`, лишний ключ — `Object literal may only specify known properties`. Первая строка вывода `/orders/42/lines/a7` — обычное выполнение: тип на неё не влияет.
- `CamelCase<S>` отрезает часть до первого `_` и рекурсивно обрабатывает хвост, делая первую букву заглавной через `Capitalize`. `Camelize<T>` применяет это ко всем ключам через `as` в отображаемом типе ([модуль 11](../11-mapped-and-template-literal-types/basics.ru.md)): `order_id` → `orderId`. Функция `camelize` на самом деле работает регулярным выражением, и утверждение `as Camelize<T>` связывает код с типом: компилятор не докажет их соответствие, поэтому такие функции нужно покрывать тестами ([модуль 14](../14-testing-vitest/basics.ru.md)); вывод третьей строки `1 2026-01-05 2850` показывает работу на примере.
- `DeepReadonly<T>` рекурсивно применяет `readonly` ко всем уровням, пропуская функции (иначе они превратились бы в объекты). Запись `config.db.host = "x"` не пройдёт, а чтение (`localhost [ 5432 ]` в последней строке) работает как обычно. Для массива `ports` тип становится `readonly number[]`.
- Рекурсия на уровне типов ограничена: `BuildTuple<2000>` в проверке даёт `TS2589: Type instantiation is excessively deep and possibly infinite`. Сложные типы замедляют проверку и плохо читаются, поэтому их держат в одном модуле с тестами типов (`Expect<Equal<...>>`) и применяют там, где они спасают от ошибок в публичном API.

## Когда что использовать

| Операция над типами | Приём |
|---|---|
| первый / остаток списка | `T extends [infer H, ...infer R]` |
| последний элемент | `T extends [...unknown[], infer L]` |
| длина | `T["length"]` |
| число как кортеж | `BuildTuple<N>` + `["length"]` |
| разрезать строку | ``S extends `${infer A}${D}${infer B}` `` |
| сменить регистр | `Capitalize`, `Uppercase` |
| переименовать ключи | `[K in keyof T as Rename<K>]` |
| рекурсия по объекту | `{ [K in keyof T]: F<T[K]> }` |
| проверить результат | `Expect<Equal<A, B>>` |

Сравнение: в большинстве языков аналогичное делают генерацией кода или аннотациями-макросами (Rust-макросы, C# source generators); в TypeScript это выражается самим языком типов, но без отладчика и с ограничением глубины. Готовые решения (маршрутизаторы вроде tRPC и Hono, ORM) используют такие типы внутри, поэтому знание нужно, чтобы читать сообщения об ошибках, а писать подобное в прикладном коде приходится редко.

## Попробуйте сами

1. Вызовите `buildPath("/orders/:orderId", {})` и с лишним ключом `{ orderId: 1, extra: 2 }`. Какие ошибки?
2. Проверьте `Add<2, 3>` на `const x: Add<2, 3> = 6`. Что скажет `tsc`?
3. Объявите `type Big = BuildTuple<2000>`. Что произойдёт?

<details>
<summary>Ответы</summary>

1. Для `{}` — `error TS2741: Property 'orderId' is missing in type '{}' but required in type 'Params<"/orders/:orderId">'`; для лишнего ключа — `error TS2353: Object literal may only specify known properties, and 'extra' does not exist in type 'Params<"/orders/:orderId">'`.
2. `error TS2322: Type '6' is not assignable to type '5'`: тип `Add<2, 3>` вычислен как литерал `5`.
3. `error TS2589: Type instantiation is excessively deep and possibly infinite.` — компилятор ограничивает глубину рекурсии.

</details>

## Итоги

- Условные типы с `infer` и рекурсией позволяют разбирать кортежи и строки на уровне типов.
- Тип параметров функции можно вывести из строки-шаблона; `const`-параметр типа сохраняет литерал аргумента.
- Отображаемые типы с `as` переименовывают ключи, рекурсивные отображения обходят все уровни объекта.
- Глубина рекурсии ограничена (`TS2589`), а сложные типы замедляют проверку и усложняют чтение.
- Соответствие кода и типа компилятор не доказывает: нужны тесты.

**Дальше:** типы помогают описывать данные, а метаданные и поведение классов в экосистеме часто задают декораторами — аннотациями, которые выполняются вместе с кодом. Как они устроены и чем отличаются в TypeScript 7 — в модуле [«Декораторы»](../19-decorators/basics.ru.md).

## Связанные материалы

- [Обзор](overview.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [10 · Условные типы и `infer`](../10-conditional-types/overview.ru.md)
- [11 · Отображаемые и шаблонные литеральные типы](../11-mapped-and-template-literal-types/overview.ru.md)

## Источники

- [TypeScript Handbook: Conditional Types](https://www.typescriptlang.org/docs/handbook/2/conditional-types.html)
- [TypeScript Handbook: Template Literal Types](https://www.typescriptlang.org/docs/handbook/2/template-literal-types.html)
- [TypeScript Handbook: Variadic Tuple Types (4.0)](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-4-0.html)
