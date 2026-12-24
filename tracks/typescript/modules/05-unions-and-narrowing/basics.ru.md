---
title: "Объединения и сужение типов: базовая теория"
lang: ru
track: typescript
kind: module
doc: basics
slug: 05-unions-and-narrowing
part: 1
tags: [typescript,union-types,intersection-types,narrowing,discriminated-union,type-guard,never]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-24
---

# Объединения и сужение типов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены `tsc --strict` (TypeScript 7.0.2) и запущены на Node.js 24.15.

## О чём этот модуль

Результат операции в реальной программе редко один: платёж проходит, отклоняется или падает с ошибкой, а значение приходит то строкой, то числом, то `null`. Объединение типов (union) описывает такие «или», а сужение (narrowing) — проверки, после которых компилятор понимает, какой вариант перед ним. Сквозной пример — результат оплаты заказа. Литеральные типы и `unknown` рассматривались в [модуле 02](../02-basic-types/basics.ru.md), объекты — в [модуле 03](../03-objects-and-interfaces/basics.ru.md), функции — в [модуле 04](../04-functions/basics.ru.md), где результат `number | null` уже встречался.

К концу модуля читатель умеет:

- описывать значения «один из вариантов» объединением `A | B`;
- сужать тип проверками `typeof`, `instanceof`, `in`, равенством и truthiness;
- строить размеченные объединения и разбирать их через `switch`;
- находить забытые варианты с помощью `never`;
- отличать объединение `|` от пересечения `&`.

## Объединения

```ts
type Id = string | number;

function show(id: Id) {
  // only members common to both types are available without narrowing
  console.log(id.toString());
}
show(1);
show("a1");
```

```text
1
a1
```

```ts
type Id = string | number;
function f(id: Id) {
  return id.toUpperCase();
}
```

```text
snippet.ts(3,13): error TS2339: Property 'toUpperCase' does not exist on type 'Id'.
  Property 'toUpperCase' does not exist on type 'number'.
```

Пока тип не сужен, доступны только свойства, общие для всех вариантов: `toString` есть у обоих, `toUpperCase` — только у `string`.

## Сужение через typeof

```ts
function pad(x: string | number): string {
  if (typeof x === "number") {
    return x.toFixed(1).padStart(6);     // x is number here
  }
  return x.padEnd(6);                    // x is string here
}
console.log(JSON.stringify([pad(3), pad("ab")]));
```

```text
["   3.0","ab    "]
```

## Сужение по truthiness и равенству

```ts
function len(s: string | null | undefined): number {
  if (s) return s.length;                // truthiness removes null and undefined (and "")
  return 0;
}
function eq(x: string | number, y: string | boolean) {
  if (x === y) {                         // equality narrows both to string
    return x.toUpperCase();
  }
  return "different";
}
console.log(len("abc"), len(""), len(null), eq("a", "a"), eq(1, "1"));
```

```text
3 0 0 A different
```

Проверка `if (s)` отсекает `null`, `undefined` и пустую строку. Сравнение `x === y` сужает оба операнда до общего типа. Для проверки обоих «пустых» значений удобно `x == null`:

```ts
function f(x: string | null | undefined) {
  if (x == null) return "nullish";     // == null covers both null and undefined
  return x.toUpperCase();
}
console.log(f(null), f(undefined), f("a"));
```

```text
nullish nullish A
```

## Сужение через instanceof и in

```ts
function describe(e: Error | string | Date): string {
  if (e instanceof Error) return `error: ${e.message}`;
  if (e instanceof Date) return `date: ${e.getUTCFullYear()}`;
  return `text: ${e}`;
}
console.log(describe(new Error("x")), describe(new Date(0)), describe("hi"));
```

```text
error: x date: 1970 text: hi
```

```ts
type Fish = { swim(): string };
type Bird = { fly(): string };

function move(a: Fish | Bird): string {
  return "swim" in a ? a.swim() : a.fly();
}
console.log(move({ swim: () => "swims" }), move({ fly: () => "flies" }));
```

```text
swims flies
```

## Размеченные объединения

```ts
type Shape =
  | { kind: "circle"; radius: number }
  | { kind: "rect"; width: number; height: number };

function area(s: Shape): number {
  switch (s.kind) {
    case "circle": return Math.round(Math.PI * s.radius ** 2);
    case "rect": return s.width * s.height;
  }
}
console.log(area({ kind: "circle", radius: 2 }), area({ kind: "rect", width: 3, height: 4 }));
```

```text
13 12
```

Поле `kind` — «метка»: по нему `switch` определяет вариант, и в каждой ветке доступны поля именно этого варианта. Подробности и исчерпывающая проверка — в [продвинутой теории](advanced.ru.md#проверка-исчерпывающести).

## Пересечения

```ts
type Named = { name: string };
type Aged = { age: number };
type Person = Named & Aged;

const p: Person = { name: "Ann", age: 30 };
console.log(p);

type Impossible = string & number;
declare const x: Impossible;
const never1: never = x;
console.log(typeof never1);
```

```ts
type Named = { name: string };
type Aged = { age: number };
const p: Named & Aged = { name: "Ann" };
```

```text
snippet.ts(3,7): error TS2322: Type '{ name: string; }' is not assignable to type 'Named & Aged'.
  Property 'age' is missing in type '{ name: string; }' but required in type 'Aged'.
```

## Аналогия: вокзальное табло и билет

Объединение — ячейка, в которой лежит один из нескольких типов вещей: письмо, посылка или уведомление. Пока вы не заглянули внутрь, можно делать только то, что годится для любой вещи (взвесить). Сужение — это заглядывание: прочитав метку на конверте (поле `kind`), вы знаете, что внутри, и можете делать то, что нужно именно с этой вещью. Размеченное объединение — когда метка обязательна на каждой вещи; `never` — проверка в конце смены, что не осталось ни одной непросмотренной ячейки.

```mermaid
flowchart TD
    R[PaymentResult] --> K{result.kind}
    K -->|paid| P[receiptId, cents]
    K -->|declined| D[reason]
    K -->|failed| F[error]
    K -->|anything else| N[never: compile-time guard]
```

## Сценарий: результат оплаты и разбор значений

Платёжный шлюз возвращает один из трёх вариантов — `paid`, `declined`, `failed`, поэтому результат описан размеченным объединением по полю `kind`. Вокруг него — три мелкие задачи на сужение: разбор суммы, пришедшей числом или строкой, подпись скидки, где 0 — допустимое значение, и разбор ошибки неизвестного вида. Файл `payment.ts` проходит `tsc --strict`:

```ts
type PaymentResult =
  | { kind: "paid"; receiptId: string; cents: number }
  | { kind: "declined"; reason: string }
  | { kind: "failed"; error: Error };

function describe(result: PaymentResult): string {
  switch (result.kind) {
    case "paid":
      return `paid ${(result.cents / 100).toFixed(2)}, receipt ${result.receiptId}`;
    case "declined":
      return `declined: ${result.reason}`;
    case "failed":
      return `failed: ${result.error.message}`;
    default: {
      const unreachable: never = result;
      return unreachable;
    }
  }
}

function toCents(amount: string | number): number {
  if (typeof amount === "number") return Math.round(amount * 100);
  return Math.round(Number(amount.replace(",", ".")) * 100);
}

function discountLabel(percent: number | null | undefined): string {
  if (percent == null) return "no discount info";
  return percent === 0 ? "no discount" : `${percent}% off`;
}

function discountLabelWrong(percent: number | null | undefined): string {
  if (!percent) return "no discount info";
  return `${percent}% off`;
}

const results: PaymentResult[] = [
  { kind: "paid", receiptId: "R-17", cents: toCents("19,99") },
  { kind: "declined", reason: "insufficient funds" },
  { kind: "failed", error: new TypeError("gateway timeout") },
];
for (const r of results) console.log(describe(r));

console.log(toCents(5.5), toCents("5.5"));
console.log(discountLabel(0), "|", discountLabelWrong(0), "|", discountLabel(undefined));

function errorText(e: unknown): string {
  if (e instanceof Error) return `${e.name}: ${e.message}`;
  if (typeof e === "object" && e !== null && "code" in e) return `code ${String(e.code)}`;
  return String(e);
}
console.log(errorText(new RangeError("bad")), errorText({ code: 42 }), errorText("boom"));
```

```text
paid 19.99, receipt R-17
declined: insufficient funds
failed: gateway timeout
550 550
no discount | no discount info | no discount info
RangeError: bad code 42 boom
```

### Разбор

- В `describe` каждый `case` сужает `result` до своего варианта: в ветке `"paid"` доступны `receiptId` и `cents`, в `"declined"` — `reason`. Обращение к `reason` вне такой проверки — ошибка `TS2339: Property 'reason' does not exist on type ...`. Ветка `default` присваивает `result` типу `never`: если добавить четвёртый вариант и забыть ветку, `tsc` не даст собрать код.
- `toCents` сужает `amount` через `typeof`: после `typeof amount === "number"` в `if` это число, а ниже — уже `string`, поэтому доступен `replace`. Последняя строка вывода `550 550` показывает обе ветки: `5.5` и `"5.5"` дали одинаковый результат; запятая в `"19,99"` заменена точкой (`19.99` в первой строке).
- Строка `no discount | no discount info | no discount info` показывает ловушку truthiness. `discountLabel` проверяет `percent == null` (то есть `null` и `undefined`), а `0` остаётся допустимым числом и даёт `no discount`. `discountLabelWrong` пишет `!percent`, а это правда и для `0`, и для `""`, и для `NaN`: скидка 0% ошибочно считается отсутствием данных. Компилятор такую логическую ошибку не видит.
- `errorText` получает `unknown` (как значение в `catch`, [модуль 02](../02-basic-types/basics.ru.md)). `instanceof Error` сужает до `Error` и открывает `name` и `message`; проверка `typeof e === "object" && e !== null && "code" in e` сужает до объекта со свойством `code` (оператор `in`). Остальное превращается в строку. Так выглядит безопасная обработка непредсказуемых значений: ни одного `as`.

## Пересечение: «и», а не «или»

Оператор `&` объединяет требования: значение должно удовлетворять обоим типам сразу. `Named & Aged` — объект с `name` и `age`; пересечение несовместимых примитивов `string & number` даёт `never` — значений нет. Путаница с объединением распространена: `A | B` расширяет набор допустимых значений (больше вариантов, меньше доступных свойств), а `A & B` сужает его (меньше значений, больше свойств). Пересечение чаще всего собирает объект из частей, например `Product & { stock: number }`, а в сценарии этого модуля все «или» выражены объединением.

## Когда что использовать

| Что проверяем | Конструкция | Что даёт |
|---|---|---|
| примитив | `typeof x === "string"` | `string` в ветке |
| экземпляр класса | `x instanceof Date` | `Date` в ветке |
| наличие свойства | `"swim" in x` | вариант с этим свойством |
| `null`/`undefined` | `x == null`, `x != null` | исключает оба |
| вариант объединения | `x.kind === "paid"` | вариант целиком |
| «истинность» | `if (x)` | осторожно: `0`, `""`, `NaN` тоже ложны |
| полнота | `const _: never = x` | ошибка при забытом варианте |

Сравнение: размеченные объединения — аналог алгебраических типов данных: `enum` с данными в Rust ([Rust](../../../rust/overview.ru.md)), `sealed` иерархия в Kotlin, `record` с сопоставлением в C#. Альтернатива — исключения для ошибок: они не видны в сигнатуре функции, а результат-объединение заставляет вызывающего обработать каждый случай. Для ожидаемых неудач (отказ платежа) предпочтителен результат, для непредвиденных (сеть упала) — исключение.

## Попробуйте сами

1. Обратитесь к `result.reason` в функции, принимающей `PaymentResult`, не проверив `kind`. Что скажет `tsc`?
2. Уберите из `switch` ветку `"failed"`. Что произойдёт при компиляции?
3. Отфильтруйте `(number | null)[]` через `.filter((x) => x !== null)` и сложите результат в `number`. Выдаст ли `tsc` ошибку?

<details>
<summary>Ответы</summary>

1. `error TS2339: Property 'reason' does not exist on type 'R'` (и пояснение, что у варианта `paid` его нет): общий доступ есть только к `kind`.
2. Ветка `default` получит `{ kind: "failed"; ... }` вместо `never`, и `tsc` сообщит `TS2322: Type '{ kind: "failed"; error: Error; }' is not assignable to type 'never'`: код не соберётся, пока вариант не обработан.
3. Нет: с TypeScript 5.5 компилятор выводит предикат типа для такой стрелки, поэтому `filter` возвращает `number[]`. Для более сложных условий предикат всё равно записывают вручную: `(x): x is number => ...`.

</details>

## Итоги

- Объединение `A | B` — значение одного из типов; без сужения доступно только общее.
- Сужают `typeof`, `instanceof`, `in`, равенство, `== null` и проверка метки.
- Размеченное объединение с полем `kind` и `switch` — основной способ моделировать результаты и состояния.
- `never` в ветке `default` превращает забытый вариант в ошибку компиляции.
- Проверка `if (x)` отсекает и `0`, и `""`; для `null`/`undefined` точнее `x == null`.

**Дальше:** функция `describe` работает только с `PaymentResult`, а как написать функцию, которая работает с любым типом и сохраняет связь между входом и выходом, — в модуле [«Обобщения»](../06-generics/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Обзор](overview.ru.md)
- [02 · Базовые типы](../02-basic-types/overview.ru.md)

## Источники

- [TypeScript Handbook: Narrowing](https://www.typescriptlang.org/docs/handbook/2/narrowing.html)
- [TypeScript Handbook: Everyday Types — Union Types](https://www.typescriptlang.org/docs/handbook/2/everyday-types.html#union-types)
- [TypeScript Handbook: Object Types — Intersection Types](https://www.typescriptlang.org/docs/handbook/2/objects.html#intersection-types)
