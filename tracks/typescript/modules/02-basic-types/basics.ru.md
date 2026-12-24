---
title: "Базовые типы: базовая теория"
lang: ru
track: typescript
kind: module
doc: basics
slug: 02-basic-types
part: 1
tags: [typescript,types,primitives,tuple,any,unknown,never,enum,literal-types]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-24
---

# Базовые типы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены `tsc --strict` (TypeScript 7.0.2) и запущены на Node.js 24.15. Предполагается, что окружение настроено по [модулю 01](../01-environment/overview.ru.md).

## О чём этот модуль

Тип — это описание того, какие значения допустимы в переменной, поле или параметре. Модуль знакомит с базовым набором: примитивы, массивы, кортежи, литеральные типы, `enum`, `unknown`, `never` и утверждения типов. Всё это собирается в одну задачу сквозного примера: принять заказ в виде JSON-текста из внешнего мира и превратить его в типизированный объект. Из [модуля 01](../01-environment/basics.ru.md) известно, что типы проверяет `tsc` и стирает перед запуском; значения типов JavaScript описаны в [модуле «Типы и значения»](../../../javascript/modules/02-types-and-values/basics.ru.md).

К концу модуля читатель умеет:

- аннотировать переменные примитивами, массивами и кортежами;
- описывать допустимые значения литеральными типами и объединениями;
- выбирать между `any`, `unknown` и `never` и объяснять разницу;
- безопасно разбирать внешние данные: `unknown` → проверка → тип;
- понимать, что утверждение `as` ничего не проверяет.

## Примитивы и аннотации

```ts
const title: string = "TypeScript";
const year: number = 2012;
const big: bigint = 9007199254740993n;
const ok: boolean = true;
const id: symbol = Symbol("id");
let maybe: string | undefined;                 // before assignment it is undefined
const inferred = 42;                           // no annotation: the compiler infers the type

console.log(typeof title, typeof year, typeof big, typeof ok, typeof id, maybe, inferred);
```

```text
string number bigint boolean symbol undefined 42
```

Аннотация нужна, когда тип нельзя вывести (параметры функций, пустые переменные). Для `const inferred = 42` тип выводится сам. Типы-обёртки `String`, `Number`, `Boolean` существуют, но использовать их как типы не следует: пишите `string`, `number`, `boolean`.

Несоответствие типа компилятор показывает как ошибку:

```ts
let count: number = 1;
count = "two";
const name: string = null;
```

```text
snippet.ts(2,1): error TS2322: Type 'string' is not assignable to type 'number'.
snippet.ts(3,7): error TS2322: Type 'null' is not assignable to type 'string'.
```

В режиме `strictNullChecks` (входит в `strict`) `null` и `undefined` не входят в другие типы.

## Массивы и кортежи

```ts
const nums: number[] = [1, 2, 3];
const names: Array<string> = ["Ann", "Bob"];       // the same type, generic syntax
const ro: readonly number[] = nums;

nums.push(4);
console.log(nums, names.length, ro[0]);
```

```text
[ 1, 2, 3, 4 ] 2 1
```

`readonly number[]` запрещает мутирующие методы:

```ts
const ro: readonly number[] = [1, 2];
ro.push(3);
const mixed: number[] = [1, "2"];
```

```text
snippet.ts(2,4): error TS2339: Property 'push' does not exist on type 'readonly number[]'.
snippet.ts(3,29): error TS2322: Type 'string' is not assignable to type 'number'.
```

Кортеж фиксирует длину и тип позиций:

```ts
const point: [number, number] = [10, 20];
const entry: [string, number] = ["age", 30];
const [x, y] = point;
const [key, value] = entry;
console.log(x + y, key, value);
```

```text
30 age 30
```

```ts
const point: [number, number] = [10, 20];
const third = point[2];
const wrong: [string, number] = [30, "age"];
```

```text
snippet.ts(2,21): error TS2493: Tuple type '[number, number]' of length '2' has no element at index '2'.
snippet.ts(3,34): error TS2322: Type 'number' is not assignable to type 'string'.
snippet.ts(3,38): error TS2322: Type 'string' is not assignable to type 'number'.
```

## any, unknown и never

- `any` — выключатель проверки: с ним доступно что угодно, и ошибки уходят в выполнение.
- `unknown` — «значение есть, но его тип неизвестен»: чтобы им пользоваться, его нужно сузить.
- `never` — тип без значений: возврат функции, которая не возвращается, и «невозможная» ветка.

```ts
function unsafe(x: any) {
  return x.toUpperCase();          // compiles: any switches checking off
}
function safe(x: unknown) {
  if (typeof x === "string") return x.toUpperCase();   // narrowed to string
  return "not a string";
}
console.log(safe("abc"), safe(1));
try {
  unsafe(1);
} catch (e) {
  console.log((e as Error).constructor.name);
}
```

```text
ABC not a string
TypeError
```

```ts
function f(x: unknown) {
  return x.length;
}
const n: number = (JSON.parse("1") as unknown);
```

```text
snippet.ts(2,10): error TS18046: 'x' is of type 'unknown'.
snippet.ts(4,7): error TS2322: Type 'unknown' is not assignable to type 'number'.
```

```ts
function fail(message: string): never {
  throw new Error(message);          // never returns normally
}

function check(x: string | number) {
  if (typeof x === "string") return "s";
  if (typeof x === "number") return "n";
  const rest: never = x;             // x has no values left here
  return rest;
}

try {
  fail("stop");
} catch (e) {
  console.log((e as Error).message, check(1));
}
```

```text
stop n
```

## Литеральные типы

```ts
type Direction = "up" | "down" | "left" | "right";
const dir: Direction = "up";

type Dice = 1 | 2 | 3 | 4 | 5 | 6;
const roll: Dice = 4;

console.log(dir, roll);
```

```text
up 4
```

```ts
type Direction = "up" | "down";
const d: Direction = "sideways";
const roll: 1 | 2 = 3;
```

```text
snippet.ts(2,7): error TS2322: Type '"sideways"' is not assignable to type 'Direction'.
snippet.ts(3,7): error TS2322: Type '3' is not assignable to type '1 | 2'.
```

## Перечисления enum

```ts
enum Color {
  Red,
  Green = 5,
  Blue,
}
console.log(Color.Red, Color.Green, Color.Blue, Color[6]);

enum Level {
  Low = "low",
  High = "high",
}
console.log(Level.High, Object.keys(Level));
```

```text
0 5 6 Blue
high [ 'Low', 'High' ]
```

Числовые перечисления нумеруются с нуля или с заданного значения и позволяют обратный поиск `Color[6]`. Строковые такого поиска не имеют. Подробности и альтернатива — в [продвинутой теории](advanced.ru.md#enum-или-объединение-литералов).

## Объекты и утверждения типов

```ts
const user: { name: string; age?: number; readonly id: number } = { name: "Ann", id: 1 };
user.name = "Anna";
console.log(user);
```

```text
{ name: 'Anna', id: 1 }
```

```ts
const user: { name: string; readonly id: number } = { name: "Ann", id: 1 };
user.id = 2;
const p: { name: string } = { name: "Ann", age: 3 };
```

```text
snippet.ts(2,6): error TS2540: Cannot assign to 'id' because it is a read-only property.
snippet.ts(3,44): error TS2353: Object literal may only specify known properties, and 'age' does not exist in type '{ name: string; }'.
```

Утверждение `as` лишь сообщает компилятору тип; во время выполнения оно ничего не проверяет:

```ts
const raw: unknown = JSON.parse('{"a": 1}');
const a = raw as { a: number };                 // an assertion: you promise, the compiler believes
const wrong = raw as { b: string };             // also accepted: nothing is checked at runtime
console.log(a.a, wrong.b);
```

```text
1 undefined
```

```ts
const n = 5 as string;
```

```text
snippet.ts(1,11): error TS2352: Conversion of type 'number' to type 'string' may be a mistake because neither type sufficiently overlaps with the other. If this was intentional, convert the expression to 'unknown' first.
```

## Аналогия: анкета с готовыми вариантами

Тип — графа анкеты. В графе «возраст» пишут число, в графе «статус» отмечают один из готовых вариантов, а в графе «размер» — ровно два числа: ширину и высоту. `unknown` — запечатанный конверт: пока его не вскрыли и не проверили содержимое, класть его в графу нельзя. `any` — штамп «принимается без проверки»: удобно, но анкета теряет смысл. `as` — подпись «подтверждаю»: подпись есть, а проверки нет.

```mermaid
flowchart LR
    J[JSON text] --> P[JSON.parse]
    P --> U[unknown]
    U -->|typeof, isStatus| N[checked values]
    N --> O[Order]
    U -.->|as Order: no check| O
    S[status: new / paid / shipped] --> L[label: switch + never]
```

## Сценарий: приём заказа из JSON

Функция `parseOrder` получает текст, разбирает его в `unknown`, проверяет поля и возвращает `Order`. Статус описан литеральным объединением, размер — кортежем с именами позиций, `label` обрабатывает все статусы и страхуется типом `never`. Файл `shop.ts` проходит `tsc --strict` без ошибок:

```ts
type Status = "new" | "paid" | "shipped";

interface Order {
  id: number;
  status: Status;
  tags: string[];
  size: [width: number, height: number];
  note?: string;
}

const STATUSES: readonly Status[] = ["new", "paid", "shipped"];

function isStatus(value: unknown): value is Status {
  return typeof value === "string" && (STATUSES as readonly string[]).includes(value);
}

function parseOrder(json: string): Order {
  const raw: unknown = JSON.parse(json);
  if (typeof raw !== "object" || raw === null) throw new Error("order must be an object");
  const o = raw as Record<string, unknown>;
  if (typeof o.id !== "number") throw new Error("id must be a number");
  if (!isStatus(o.status)) throw new Error(`bad status: ${String(o.status)}`);
  const tags = Array.isArray(o.tags) ? o.tags.map(String) : [];
  return { id: o.id, status: o.status, tags, size: [10, 20] };
}

function label(status: Status): string {
  switch (status) {
    case "new": return "waiting for payment";
    case "paid": return "packing";
    case "shipped": return "on the way";
    default: {
      const unreachable: never = status;
      return unreachable;
    }
  }
}

const inputs = [
  '{"id":1,"status":"paid","tags":["gift",7]}',
  '{"id":"2","status":"paid"}',
  '{"id":3,"status":"lost"}',
];
for (const text of inputs) {
  try {
    const order = parseOrder(text);
    console.log(order.id, label(order.status), order.tags, order.size);
  } catch (e) {
    console.log("rejected:", (e as Error).message);
  }
}
```

```text
1 packing [ 'gift', '7' ] [ 10, 20 ]
rejected: id must be a number
rejected: bad status: lost
```

### Разбор

- `JSON.parse` возвращает `any`, поэтому результат сразу кладётся в `unknown`: дальше использовать его можно только после проверки. `typeof raw !== "object" || raw === null` отсекает числа и `null` (в JavaScript `typeof null` — `"object"`). Только после этого значение приводится к `Record<string, unknown>`: это допустимое утверждение, потому что форма уже проверена.
- `isStatus` — функция-предикат с типом результата `value is Status`: если она вернула `true`, компилятор считает `o.status` значением `Status`. Благодаря этому в `return` поле `status` принято без `as`. Вторая строка вывода `rejected: id must be a number` — заказ с `"id":"2"` отклонён, третья — статус `lost` не входит в объединение.
- Первая строка вывода показывает пределы проверки: элемент `7` из `tags` превратился в строку `'7'` благодаря `map(String)`, а `size` всегда `[10, 20]` — кортеж `[width: number, height: number]` задаёт форму, но не источник значений.
- В `label` ветка `default` присваивает `status` переменной типа `never`: к этому моменту все три литерала уже обработаны, и компилятор видит, что значений не осталось. Если в `Status` добавить четвёртый вариант, а ветку не написать, `tsc` сообщит `Type '"shipped"' is not assignable to type 'never'` (так выглядит ошибка при удалении ветки) — забытый случай находится при компиляции, а не в продакшене.

## Вывод типов и когда писать аннотации

Компилятор выводит тип из значения: `const inferred = 42` получает тип `42`-литерала для `const` и `number` для `let`. Явная аннотация нужна там, где вывод невозможен или неточен: параметры функций, пустые массивы (`const xs: string[] = []`), результаты, которые должны быть уже, чем значение. Типичное правило: аннотировать границы (параметры и возвращаемые значения публичных функций), а локальные переменные оставлять выводу. Так код остаётся читаемым, а изменение реализации не требует правки десятка аннотаций.

## Один источник для списка значений и типа

В сценарии список статусов записан дважды: в типе `Status` и в массиве `STATUSES`. Дублирование можно убрать утверждением `as const`: оно фиксирует литералы и делает массив только для чтения.

```ts
const DIRS = ["up", "down"] as const;
type Dir = (typeof DIRS)[number];   // "up" | "down"
const d: Dir = "left";
```

```text
t4.ts(3,7): error TS2322: Type '"left"' is not assignable to type '"down" | "up"'.
```

`typeof DIRS` берёт тип значения, `[number]` — тип элемента. Теперь добавление значения в массив автоматически расширяет тип, и проверка в `isStatus` не может разойтись с типом. Здесь `as const` — не ложное утверждение, как `as { id: number }`: оно сужает тип до того, что компилятор и так знает о литерале.

## Когда что использовать

| Тип | Что означает | Когда брать |
|---|---|---|
| `string`, `number`, `boolean`, `bigint` | примитивы | обычные значения |
| `T[]`, `readonly T[]` | список одинаковых элементов | коллекции |
| `[A, B]` | кортеж: длина и типы позиций | пара «ключ–значение», координаты |
| `"a" \| "b"` | литеральное объединение | ограниченный набор значений |
| `enum` | именованные константы, остаются в коде | нужен обратный поиск или совместимость |
| `unknown` | значение неизвестного типа | внешние данные до проверки |
| `any` | отключение проверки | почти никогда; миграция старого кода |
| `never` | значений нет | исчерпывающая проверка, функции-ошибки |

Сравнение: литеральное объединение стирается полностью и не создаёт кода, а `enum` превращается в объект времени выполнения, поэтому в новом коде чаще берут объединение. Аналог `unknown` в C# — `object` с проверкой `is`, в Python — `object` и `isinstance` ([Python: типы](../../../python/modules/01-environment/basics.ru.md)). Для разбора внешних данных целыми схемами позже пригодятся библиотеки валидации (модуль [«Ошибки и валидация»](../13-errors-and-validation/basics.ru.md)).

## Попробуйте сами

1. Удалите из `label` строку `case "shipped": ...`. Какую ошибку выдаст `tsc`?
2. Замените проверку id на `const o = JSON.parse('{"id":"2"}') as { id: number }; console.log(o.id + 1);`. Что скажет `tsc` и что напечатает программа?
3. Объявите `const size: [number, number] = [10, 20]; size.push(30);`. Остановит ли это компилятор?

<details>
<summary>Ответы</summary>

1. `error TS2322: Type '"shipped"' is not assignable to type 'never'` в строке с `const unreachable: never = status`: статус `shipped` остался необработанным.
2. `tsc` молчит (код выхода 0), а программа печатает `21`: `"2" + 1` — конкатенация строк. Утверждение `as` солгало компилятору, и тип `number` не соответствует значению.
3. Нет: `tsc` молчит, а в консоли будет `[ 10, 20, 30 ] 3`. Кортеж защищает присваивание и индексы, но `push` разрешён; чтобы запретить, нужен `readonly [number, number]`.

</details>

## Итоги

- Примитивы, массивы и кортежи аннотируют переменные; тип часто выводится сам.
- Литеральные объединения ограничивают набор значений и дают проверку на полноту через `never`.
- `unknown` обязывает проверить значение перед использованием; `any` отключает проверку.
- Функция-предикат `value is T` связывает проверку во время выполнения с типом.
- `as` — обещание, а не проверка: ошибка проявится при выполнении.

**Дальше:** в сценарии объект `Order` описан интерфейсом, но подробностей — необязательные поля, `readonly`, расширение, отличие `interface` от `type` — модуль не касался. Они в модуле [«Объекты и интерфейсы»](../03-objects-and-interfaces/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Обзор](overview.ru.md)
- [02 · Типы и значения (JavaScript)](../../../javascript/modules/02-types-and-values/overview.ru.md)
- [03 · Объекты и интерфейсы](../03-objects-and-interfaces/overview.ru.md)

## Источники

- [TypeScript Handbook: Everyday Types](https://www.typescriptlang.org/docs/handbook/2/everyday-types.html)
- [TypeScript Handbook: Enums](https://www.typescriptlang.org/docs/handbook/enums.html)
- [TypeScript Handbook: Object Types](https://www.typescriptlang.org/docs/handbook/2/objects.html)
