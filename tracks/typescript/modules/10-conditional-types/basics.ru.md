---
title: "Условные типы и infer: базовая теория"
lang: ru
track: typescript
kind: module
doc: basics
slug: 10-conditional-types
part: 2
tags: [typescript,conditional-types,infer,distribution,never,template-literal-types]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-24
---

# Условные типы и infer: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены `tsc --strict` (TypeScript 7.0.2) и запущены на Node.js 24.15. Типы проверяются помощником `Equal`/`Expect` из первых строк каждого примера: если вычисленный тип не совпадёт с заявленным, пример не скомпилируется.

## О чём этот модуль

Условный тип выбирает результат в зависимости от другого типа: «если `T` — это строка, то один результат, иначе другой». Это `if` на уровне типов; он нужен там, где тип результата зависит от типа входа, а обычного обобщения мало. Модуль знакомит с `T extends U ? X : Y`, распределением по объединению и `infer`. Сквозной пример — события магазина: из объединения событий выбираются нужные члены и выводятся типы обработчиков. Основа — обобщения ([модуль 06](../06-generics/basics.ru.md)), объединения ([модуль 05](../05-unions-and-narrowing/basics.ru.md)) и служебные типы ([модуль 09](../09-utility-types/basics.ru.md)): `Extract` и `Exclude`, `ReturnType`, `Awaited` — готовые условные типы.

К концу модуля читатель умеет:

- читать и писать типы вида `T extends U ? X : Y`;
- объяснять распределение условного типа по объединению и отключать его;
- извлекать часть типа через `infer`;
- проверять вычисленные типы помощником `Equal`/`Expect` во время компиляции;
- понимать особый случай `never`.

## Условный тип

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type IsString<T> = T extends string ? "yes" : "no";

type A = IsString<string>;          // "yes"
type B = IsString<number>;          // "no"
type C = IsString<"literal">;       // "yes": a literal extends string
type _1 = Expect<Equal<A, "yes">>;
type _2 = Expect<Equal<B, "no">>;
type _3 = Expect<Equal<C, "yes">>;

const a: A = "yes";
console.log(a);
```

```text
yes
```

Условие `T extends U` — это проверка присваиваемости: литерал `"literal"` присваивается `string`, поэтому результат `"yes"`.

## Распределение по объединению

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type ToArray<T> = T extends unknown ? T[] : never;
type D = ToArray<string | number>;               // distributes: string[] | number[]
type _1 = Expect<Equal<D, string[] | number[]>>;

type ToArrayNo<T> = [T] extends [unknown] ? T[] : never;
type N = ToArrayNo<string | number>;             // no distribution: (string | number)[]
type _2 = Expect<Equal<N, (string | number)[]>>;

const d: D = [1];
const n: N = [1, "a"];
console.log(d, n);
```

```text
[ 1 ] [ 1, 'a' ]
```

Когда проверяемый тип — «голый» параметр (`T extends ...`), условный тип применяется к каждому члену объединения отдельно, а результаты объединяются. Обёртка `[T] extends [U]` проверяет объединение целиком.

## Вывод типов: infer

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type ElementOf<T> = T extends readonly (infer E)[] ? E : never;
type Unwrap<T> = T extends Promise<infer U> ? U : T;
type Ret<F> = F extends (...args: any[]) => infer R ? R : never;
type First<T> = T extends [infer H, ...unknown[]] ? H : never;

type _1 = Expect<Equal<ElementOf<string[]>, string>>;
type _2 = Expect<Equal<Unwrap<Promise<number>>, number>>;
type _3 = Expect<Equal<Ret<() => boolean>, boolean>>;
type _4 = Expect<Equal<First<[1, "a"]>, 1>>;
type _5 = Expect<Equal<ElementOf<number>, never>>;
console.log("all checked at compile time");
```

```text
all checked at compile time
```

`infer E` вводит переменную типа внутри условия; если шаблон не подошёл, получается `never`. Так работают `ReturnType`, `Parameters`, `Awaited`.

## Цепочки условий

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type TypeName<T> =
  T extends string ? "string" :
  T extends number ? "number" :
  T extends boolean ? "boolean" :
  T extends undefined ? "undefined" :
  T extends (...a: any[]) => any ? "function" :
  "object";

type _1 = Expect<Equal<TypeName<"a">, "string">>;
type _2 = Expect<Equal<TypeName<() => void>, "function">>;
type _3 = Expect<Equal<TypeName<string | number>, "string" | "number">>;
type _4 = Expect<Equal<TypeName<{ a: 1 }>, "object">>;
console.log("ok");
```

```text
ok
```

## Значение `never` и `boolean`

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type IsNever<T> = T extends never ? true : false;
type R = IsNever<never>;                    // never: distribution over an empty union
type _1 = Expect<Equal<R, never>>;

type IsNever2<T> = [T] extends [never] ? true : false;
type _2 = Expect<Equal<IsNever2<never>, true>>;
type _3 = Expect<Equal<IsNever2<string>, false>>;
console.log("ok");
```

```text
ok
```

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Y<T> = T extends true ? "t" : "f";
type _1 = Expect<Equal<Y<boolean>, "t" | "f">>;      // boolean is true | false: distributes
console.log("ok");
```

```text
ok
```

Пустое объединение `never` при распределении даёт `never` (а не `true`/`false`), поэтому для проверки на `never` используют `[T] extends [never]`. Тип `boolean` — это `true | false`, он тоже распределяется.

## Аналогия: сортировочная машина на почте

Условный тип — сортировочная машина: на вход подаётся тип, она проверяет его по шаблону и выдаёт другой тип. Если подать объединение, машина обрабатывает каждый вариант по одному (распределение) и сваливает результаты в общий ящик. `infer` — клещи: когда посылка подошла под шаблон «Promise из чего-то», клещи достают это «что-то» и позволяют использовать его в ответе. Пустой ящик `never` машина обрабатывает без единого срабатывания — выход тоже пуст.

```mermaid
flowchart LR
    U["ShopEvent (3 members)"] --> D{distribute}
    D -->|kind = orderPlaced| A[member A kept]
    D -->|kind = orderCancelled| B[never]
    D -->|kind = stockLow| C[never]
    A --> R["EventOf&lt;'orderPlaced'&gt; = A"]
```

## Сценарий: типы обработчиков событий

Три события магазина записаны размеченным объединением. `EventOf<K>` выбирает член по метке, `ByKind` делает то же вручную через условный тип, `Payload` убирает метку, а словарь `Handlers` получает тип функции для каждого вида события. Проверки типов написаны помощником `Equal`/`Expect`: если вычисленный тип не совпадёт с заявленным, файл не скомпилируется. Файл `events.ts` проходит `tsc --strict`:

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;

type ShopEvent =
  | { kind: "orderPlaced"; orderId: number; totalCents: number }
  | { kind: "orderCancelled"; orderId: number; reason: string }
  | { kind: "stockLow"; sku: string; left: number };

// pick one member of the union by its kind
type EventOf<K extends ShopEvent["kind"]> = Extract<ShopEvent, { kind: K }>;
// the same, written as a conditional type
type ByKind<U, K> = U extends { kind: K } ? U : never;

type Placed = EventOf<"orderPlaced">;
type _1 = Expect<Equal<Placed, { kind: "orderPlaced"; orderId: number; totalCents: number }>>;
type _2 = Expect<Equal<ByKind<ShopEvent, "stockLow">, { kind: "stockLow"; sku: string; left: number }>>;

// the payload without the discriminant
type Payload<E> = E extends { kind: string } ? Omit<E, "kind"> : never;
type _3 = Expect<Equal<Payload<EventOf<"orderCancelled">>, { orderId: number; reason: string }>>;

// handlers: one function per kind, argument type derived from the union
type Handlers = { [K in ShopEvent["kind"]]: (event: EventOf<K>) => string };

const handlers: Handlers = {
  orderPlaced: (e) => `order ${e.orderId}: ${(e.totalCents / 100).toFixed(2)}`,
  orderCancelled: (e) => `order ${e.orderId} cancelled: ${e.reason}`,
  stockLow: (e) => `only ${e.left} of ${e.sku} left`,
};

function handle<E extends ShopEvent>(event: E): string {
  const h = handlers[event.kind] as (e: E) => string;
  return h(event);
}

// infer: unwrap what an async handler eventually returns
type Unwrap<T> = T extends Promise<infer U> ? U : T;
type ResultOf<F> = F extends (...args: never[]) => infer R ? Unwrap<R> : never;
async function loadOrder(id: number) {
  return { id, lines: 2 };
}
type _4 = Expect<Equal<ResultOf<typeof loadOrder>, { id: number; lines: number }>>;

type IsNever<T> = [T] extends [never] ? true : false;
type _5 = Expect<Equal<IsNever<EventOf<"nope" & ShopEvent["kind"]>>, true>>;

const events: ShopEvent[] = [
  { kind: "orderPlaced", orderId: 1, totalCents: 2850 },
  { kind: "orderCancelled", orderId: 1, reason: "changed mind" },
  { kind: "stockLow", sku: "M-1", left: 3 },
];
for (const e of events) console.log(handle(e));
console.log(await loadOrder(7));
```

```text
order 1: 28.50
order 1 cancelled: changed mind
only 3 of M-1 left
{ id: 7, lines: 2 }
```

### Разбор

- `ByKind<U, K> = U extends { kind: K } ? U : never` применяется к объединению поштучно, потому что `U` — «голый» параметр: для `orderPlaced` условие верно, для остальных даёт `never`, а объединение `A | never | never` схлопывается в `A`. Так устроен и встроенный `Extract`. Утверждения `Expect<Equal<...>>` ничего не печатают: это проверки при компиляции.
- Отображаемый тип `{ [K in ShopEvent["kind"]]: (event: EventOf<K>) => string }` задаёт для каждой метки функцию с правильным аргументом. Параметр `e` в `orderPlaced: (e) => ...` не аннотирован, но имеет тип `Placed`, поэтому `e.totalCents` проверено. Если добавить четвёртое событие, словарь не скомпилируется, пока для него нет обработчика. Подробнее об отображаемых типах — в [модуле 11](../11-mapped-and-template-literal-types/basics.ru.md).
- В `handle` утверждение `as (e: E) => string` неизбежно: компилятор не может доказать, что `handlers[event.kind]` подходит именно к `E`. Эта граница между типами и значениями — типичное место, где условные типы заканчиваются. Строки вывода показывают, что во время выполнения работает обычный код: `order 1: 28.50`, `only 3 of M-1 left`.
- `ResultOf<F> = F extends (...args: never[]) => infer R ? Unwrap<R> : never` извлекает результат функции и разворачивает `Promise`: для `loadOrder` получается `{ id: number; lines: number }`, как показывает последняя строка вывода. `infer R` объявляет переменную прямо внутри условия; без него вытащить результат нельзя.
- `IsNever<T> = [T] extends [never]` написан с обёрткой в кортеж: без неё `T extends never ? ...` для `never` распределился бы по пустому объединению и вернул бы `never`, а не `true`.

## Когда что использовать

| Задача | Конструкция |
|---|---|
| выбрать результат по типу | `T extends U ? X : Y` |
| извлечь часть типа | `infer` внутри условия |
| отфильтровать объединение | `T extends U ? T : never` |
| не распределять по объединению | `[T] extends [U]` |
| проверить на `never` | `[T] extends [never]` |
| проверить тип при компиляции | `Expect<Equal<A, B>>` |
| типы по меткам | `Extract<Union, { kind: K }>` |
| развернуть `Promise` | `Awaited<T>` |

Сравнение: условные типы — самая «программная» часть системы типов: по сути, функциональный язык над типами с ветвлением, рекурсией и сопоставлением с образцом. В C# и Java аналога нет, там для таких задач пишут перегрузки или шаблоны кода. Прикладной код редко требует сложных условных типов: если вычисление типа не умещается в несколько строк, обычно лучше упростить саму модель (размеченное объединение вместо хитрой алгебры) или написать перегрузки.

## Попробуйте сами

1. Объявите `type IsString<T> = T extends string ? "yes" : "no"` и присвойте `"yes"` значению типа `IsString<string | number>`, а затем значению типа `[string | number] extends [string] ? "yes" : "no"`. Что произойдёт?
2. Чему равен `IsString<never>`?
3. Для `type Elem<T> = T extends (infer E)[] ? E : never` присвойте `1` значению `Elem<string[]>` и значению `Elem<number>`.

<details>
<summary>Ответы</summary>

1. Первое присваивание проходит: результат распределяется и равен `"yes" | "no"`. Второе — `error TS2322: Type '"yes"' is not assignable to type '"no"'`: без распределения `string | number` целиком не подходит под `string`, и результат `"no"`.
2. `never`: распределение по пустому объединению даёт пустой результат (`Type '"yes"' is not assignable to type 'never'`).
3. Для `Elem<string[]>` (`string`) — `error TS2322: Type 'number' is not assignable to type 'string'`; для `Elem<number>` шаблон не подошёл, результат `never`: `Type '1' is not assignable to type 'never'`.

</details>

## Итоги

- `T extends U ? X : Y` — условие над типами; проверяется присваиваемость `T` к `U`.
- Для «голого» параметра условный тип распределяется по членам объединения; `[T] extends [U]` отключает распределение.
- `infer` объявляет переменную типа внутри условия; при несовпадении шаблона результат — `never`.
- `never` распределяется в `never`, поэтому его проверяют через `[T] extends [never]`.
- Вычисленные типы проверяют `Expect<Equal<...>>` при компиляции.

**Дальше:** условные типы выбирают один результат, а перебрать все ключи объекта и преобразовать каждое поле позволяют отображаемые типы и шаблонные литералы — в модуле [«Отображаемые типы и шаблонные литералы»](../11-mapped-and-template-literal-types/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Обзор](overview.ru.md)
- [09 · Служебные типы](../09-utility-types/overview.ru.md)

## Источники

- [TypeScript Handbook: Conditional Types](https://www.typescriptlang.org/docs/handbook/2/conditional-types.html)
- [TypeScript Handbook: Inferring Within Conditional Types](https://www.typescriptlang.org/docs/handbook/2/conditional-types.html#inferring-within-conditional-types)
