---
title: "Функции: базовая теория"
lang: ru
track: typescript
kind: module
doc: basics
slug: 04-functions
part: 1
tags: [typescript,functions,overloads,this,void,type-guard,assertion-function,contextual-typing]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-24
---

# Функции: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены `tsc --strict` (TypeScript 7.0.2) и запущены на Node.js 24.15.

## О чём этот модуль

Функция — единица логики, и её контракт — это типы параметров и результата. Модуль показывает, как TypeScript проверяет вызовы, как описываются необязательные, стандартные и остаточные параметры, как задать тип самой функции для передачи в качестве значения и что означает `void`. Сквозной пример — расчёт цены строки заказа со скидками. Типы значений известны из [модуля 02](../02-basic-types/basics.ru.md), описание объектов — из [модуля 03](../03-objects-and-interfaces/basics.ru.md); функции JavaScript (замыкания, стрелочные функции) — в [модуле «Функции»](../../../javascript/modules/04-functions/basics.ru.md).

К концу модуля читатель умеет:

- аннотировать параметры и результат и читать ошибки вызова `TS2554`/`TS2345`;
- использовать параметры по умолчанию, необязательные и остаточные;
- описывать тип функции и передавать функции как значения;
- различать `void` у функции и у типа обратного вызова;
- понимать, когда тип результата выводится и когда его нужно писать.

## Параметры и результат

```ts
function add(a: number, b: number): number {
  return a + b;
}
const mul = (a: number, b: number) => a * b;       // the return type is inferred

console.log(add(2, 3), mul(2, 3));
```

```text
5 6
```

Число и типы аргументов проверяются при вызове:

```ts
function add(a: number, b: number): number { return a + b; }
add(1);
add(1, 2, 3);
add("1", 2);
```

```text
snippet.ts(2,1): error TS2554: Expected 2 arguments, but got 1.
snippet.ts(3,11): error TS2554: Expected 2 arguments, but got 3.
snippet.ts(4,5): error TS2345: Argument of type 'string' is not assignable to parameter of type 'number'.
```

## Необязательные, по умолчанию и остаточные параметры

```ts
function greet(name: string, greeting = "Hello", punct?: string): string {
  return `${greeting}, ${name}${punct ?? "!"}`;
}
console.log(greet("Ann"), greet("Bob", "Hi"), greet("Cy", "Yo", "?"));

function sum(...nums: number[]): number {
  return nums.reduce((a, b) => a + b, 0);
}
console.log(sum(), sum(1, 2, 3));
```

```text
Hello, Ann! Hi, Bob! Yo, Cy?
0 6
```

Параметр с значением по умолчанию автоматически необязателен, а его тип выводится из значения. Необязательный параметр не может стоять перед обязательным.

## Типы функций

```ts
type BinaryOp = (a: number, b: number) => number;
const ops: Record<string, BinaryOp> = {
  add: (a, b) => a + b,          // parameter types come from the context
  sub: (a, b) => a - b,
};
console.log(ops.add(5, 3), ops.sub(5, 3));

function apply(op: BinaryOp, x: number, y: number) {
  return op(x, y);
}
console.log(apply(Math.max, 3, 9));
```

```text
8 2
9
```

Параметры `a` и `b` в литерале не аннотированы: типы приходят из `BinaryOp`. Такой вывод называется контекстной типизацией.

```ts
function bad(x) {
  return x;
}
const arr = [1, 2, 3].map((n) => n * 2);   // contextual typing: n is number
```

```text
snippet.ts(1,14): error TS7006: Parameter 'x' implicitly has an 'any' type.
```

Без контекста параметр получает неявный `any`, что запрещено режимом `noImplicitAny`.

## void

```ts
function log(msg: string): void {
  console.log(msg);
}
const r = log("hi");
console.log(r);

const callbacks: Array<() => void> = [];
callbacks.push(() => 42);          // a callback typed void may return a value
console.log(callbacks[0]());
```

```text
hi
undefined
42
```

```ts
function f(): void {
  return 42;
}
```

```text
snippet.ts(2,3): error TS2322: Type 'number' is not assignable to type 'void'.
```

Функция с аннотацией `: void` не может вернуть значение, но *тип функции* `() => void` принимает функции с любым результатом: возвращаемое значение просто игнорируется.

## Вывод типа результата

```ts
function parse(s: string) {
  if (s === "") return null;
  return Number(s);
}
const r = parse("5");                     // number | null
console.log(r === null ? "empty" : r + 1);
type R = ReturnType<typeof parse>;
const check: R = null;
console.log(check);
```

```text
6
null
```

## Аналогия: бланк заказа с графами

Сигнатура функции — бланк заказа: в нём указано, сколько граф и каких, какие обязательны, какие можно пропустить (необязательные), какие заполняются сами (по умолчанию) и можно ли дописать сколько угодно строк внизу (остаточные). Компилятор — приёмщик бланков: он отказывает, не дожидаясь, пока заказ дойдёт до склада. Результат — квитанция: её формат тоже оговорён. А `void` означает «квитанции не будет, интересует только само действие».

```mermaid
flowchart LR
    C["priceLine(1999, 3, tenPercent)"] --> T{tsc: arguments match?}
    T -->|no| E[TS2554 / TS2345]
    T -->|yes| F[priceLine]
    F --> D[discount: Discount]
    D --> R[string result]
```

## Сценарий: цена строки со скидкой

Скидка — это функция из центов в центы, поэтому у неё есть собственный тип `Discount`. Функция `priceLine` получает цену, количество (по умолчанию 1), скидку (по умолчанию «нет») и необязательную пометку. Файл `pricing.ts` проходит `tsc --strict`:

```ts
type Discount = (cents: number) => number;

const discounts: Record<string, Discount> = {
  none: (cents) => cents,
  tenPercent: (cents) => Math.round(cents * 0.9),
  fiveOff: (cents) => Math.max(0, cents - 500),
};

function priceLine(
  priceCents: number,
  qty = 1,
  discount: Discount = discounts.none,
  note?: string,
): string {
  const total = discount(priceCents * qty);
  return `${(total / 100).toFixed(2)}${note ? ` (${note})` : ""}`;
}

function sumCents(...parts: number[]): number {
  return parts.reduce((acc, p) => acc + p, 0);
}

function parseQty(text: string) {
  if (text.trim() === "") return null;
  const n = Number(text);
  return Number.isInteger(n) && n > 0 ? n : null;
}

function forEachLine(lines: string[], visit: (line: string, index: number) => void): void {
  lines.forEach(visit);
}

console.log(priceLine(1999));
console.log(priceLine(1999, 3, discounts.tenPercent));
console.log(priceLine(1999, 3, discounts.fiveOff, "promo"));
console.log(sumCents(), sumCents(1999, 500, 250));

const results = ["2", "", "x", "3"].map(parseQty);
console.log(results);

const seen: number[] = [];
forEachLine(["a", "b"], (line, i) => seen.push(i * line.length));
console.log(seen);
```

```text
19.99
53.97
54.97 (promo)
0 2749
[ 2, null, null, 3 ]
[ 0, 1 ]
```

### Разбор

- `type Discount = (cents: number) => number` называет тип функции. В литералах `discounts` параметр `cents` не аннотирован: тип приходит из `Record<string, Discount>` — это контекстная типизация. Без такого контекста параметр стал бы неявным `any`, и `strict` отверг бы код (`TS7006`).
- У `priceLine` три вида необязательности: `qty = 1` и `discount = discounts.none` задают значение по умолчанию (поэтому `priceLine(1999)` печатает `19.99`), а `note?` может отсутствовать совсем (тогда внутри он `string | undefined`, и проверка `note ? ... : ""` обязательна). Третий вызов передаёт все четыре аргумента и добавляет `(promo)`.
- `sumCents(...parts: number[])` принимает любое число аргументов и получает массив: `sumCents()` даёт `0`, а `sumCents(1999, 500, 250)` — `2749`. Остаточный параметр всегда последний.
- У `parseQty` результат не записан, его выводит компилятор: `number | null`. В выводе `[ 2, null, null, 3 ]` видно оба случая, а вызывающий код обязан обработать `null` — иначе `tsc` сообщит `'q' is possibly 'null'` (см. «Попробуйте сами»). Для публичных функций результат всё же лучше писать явно: тогда внутреннее изменение не поменяет контракт незаметно.
- `visit: (line: string, index: number) => void` — тип обратного вызова. Переданная стрелка возвращает число (`push` возвращает новую длину), и компилятор это принимает: возвращаемое значение у типа `() => void` игнорируется. Поэтому массив `seen` содержит `[ 0, 1 ]`, а результат `push` пропал.

## Аргументы по умолчанию и `undefined`

Параметр со значением по умолчанию подставляет его, когда аргумент не передан или равен `undefined`, но не `null`. Поэтому `priceLine(5, undefined)` использует значение по умолчанию, а `null` останется `null` (в строгом режиме его и не удастся передать, если тип параметра `number`). Это удобно, когда аргументы передаются дальше по цепочке: вызывающий код может передать `undefined` для «не задано», не повторяя значение по умолчанию.

```ts
function priceLine(p: number, qty = 1) { return p * qty; }
console.log(priceLine(5, undefined), priceLine(5, null as any));
```

```text
5 0
```

Второй вызов обходит проверку типов утверждением `as any`: `null` не заменяется значением по умолчанию, и `5 * null` равно `0`. Так обход проверки приводит к неверному результату без ошибок.

## Когда что использовать

| Нужно | Конструкция | Пример |
|---|---|---|
| значение по умолчанию | `p = значение` | `qty = 1` |
| параметр можно опустить | `p?: T` | `note?: string` |
| любое число аргументов | `...p: T[]` | `...parts: number[]` |
| тип функции | `(a: A) => R` | `type Discount = ...` |
| результат не нужен | `: void` | обратные вызовы |
| «никогда не вернётся» | `: never` | функции-исключения |
| результат выводится | без аннотации | локальные функции |
| публичный контракт | явный результат | экспортируемые функции |

Сравнение: в JavaScript число аргументов не проверяется вовсе, лишние отбрасываются, недостающие становятся `undefined`, поэтому ошибка вызова проявляется при выполнении. В Python похожая гибкость (`*args`, значения по умолчанию) проверяется только внешними инструментами ([Python: функции](../../../python/modules/03-control-flow-and-functions/basics.ru.md)), в C# — компилятором, как и в TypeScript. Отличие TypeScript: функциональные типы структурные, и любая функция с подходящими параметрами подходит под тип `Discount`, без объявления делегата.

## Попробуйте сами

1. Напишите `function f(a?: number, b: number)`. Что скажет `tsc`?
2. Возьмите `parseQty("2")` и выполните `q + 1`, где `q` — результат. Что скажет `tsc`?
3. Передайте в функцию с параметром `cb: () => void` стрелку `() => 42` и напечатайте результат вызова. Что выведется и пропустит ли это компилятор?

<details>
<summary>Ответы</summary>

1. `error TS1016: A required parameter cannot follow an optional parameter.` Необязательные параметры идут после обязательных.
2. `error TS18047: 'q' is possibly 'null'.` Результат — `number | null`, и `null` нужно исключить проверкой.
3. Компилятор пропустит, и во время выполнения напечатается `42`: тип `void` у параметра означает «результат вызывающего не интересует», а не «результата нет». Но для функции, объявленной с `: void`, `return 42` — ошибка `TS2322`.

</details>

## Итоги

- Компилятор проверяет число и типы аргументов при вызове.
- Параметры бывают обязательные, необязательные (`?`), по умолчанию и остаточные (`...`); необязательные идут после обязательных.
- Тип функции записывается как `(a: A) => R`; контекст позволяет не аннотировать параметры литералов.
- `void` у обратного вызова означает «результат игнорируется».
- Результат функции выводится, но у публичных функций его лучше писать явно.

**Дальше:** результат `number | null` — пример объединения типов. Как работать с такими значениями безопасно, проверяя их виды (сужение), — в модуле [«Объединения и сужение типов»](../05-unions-and-narrowing/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Обзор](overview.ru.md)
- [04 · Функции (JavaScript)](../../../javascript/modules/04-functions/overview.ru.md)

## Источники

- [TypeScript Handbook: More on Functions](https://www.typescriptlang.org/docs/handbook/2/functions.html)
- [TypeScript Handbook: Everyday Types — Functions](https://www.typescriptlang.org/docs/handbook/2/everyday-types.html#functions)
