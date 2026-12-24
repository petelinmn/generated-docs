---
title: "Объекты и интерфейсы: базовая теория"
lang: ru
track: typescript
kind: module
doc: basics
slug: 03-objects-and-interfaces
part: 1
tags: [typescript,interface,type-alias,structural-typing,index-signature,declaration-merging,readonly]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-24
---

# Объекты и интерфейсы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены `tsc --strict` (TypeScript 7.0.2) и запущены на Node.js 24.15.

## О чём этот модуль

Почти всё в прикладном коде — объекты: товар, заказ, пользователь. Модуль учит описывать их форму интерфейсами и псевдонимами типов, расширять описания, понимать, почему компилятор принимает объект «по форме», и использовать словари. Сквозной пример — каталог магазина: товар, цена со скидкой, остатки. Примитивы, литеральные типы и `unknown` разобраны в [модуле 02](../02-basic-types/basics.ru.md); объекты JavaScript — в [модуле «Объекты и прототипы»](../../../javascript/modules/05-objects-and-prototypes/basics.ru.md).

К концу модуля читатель умеет:

- описывать объект интерфейсом с необязательными и `readonly`-полями;
- выбирать между `interface` и `type` и расширять описания;
- объяснять структурную типизацию и проверку избыточных свойств;
- описывать словари индексной сигнатурой и `Record`;
- описывать функции с полями и конструкторы в интерфейсах.

## Интерфейсы и необязательные поля

```ts
interface User {
  id: number;
  name: string;
  email?: string;            // optional
  readonly createdAt: Date;  // cannot be reassigned
}

const u: User = { id: 1, name: "Ann", createdAt: new Date(0) };
u.name = "Anna";
console.log(u.name, u.email ?? "no email", u.createdAt.getTime());
```

```text
Anna no email 0
```

Ошибки, которые ловит компилятор:

```ts
interface User { id: number; name: string; readonly createdAt: Date }
const a: User = { id: 1, createdAt: new Date() };
const b: User = { id: 1, name: "Ann", createdAt: new Date(), admin: true };
const c: User = { id: 1, name: "Ann", createdAt: new Date() };
c.createdAt = new Date();
```

```text
snippet.ts(2,7): error TS2741: Property 'name' is missing in type '{ id: number; createdAt: Date; }' but required in type 'User'.
snippet.ts(3,62): error TS2353: Object literal may only specify known properties, and 'admin' does not exist in type 'User'.
snippet.ts(5,3): error TS2540: Cannot assign to 'createdAt' because it is a read-only property.
```

## Псевдонимы типов

```ts
type Point = { x: number; y: number };
type Id = string | number;               // an alias can name any type
type Callback = (err: Error | null) => void;

const p: Point = { x: 1, y: 2 };
const id: Id = "a1";
const cb: Callback = (err) => console.log(err?.message ?? "ok");
cb(null);
console.log(p, id);
```

```text
ok
{ x: 1, y: 2 } a1
```

`type` может назвать любой тип: объединение, кортеж, функцию. `interface` описывает только объектную форму.

## Расширение: extends и пересечение

```ts
interface Named { name: string }
interface Aged { age: number }
interface Person extends Named, Aged { email?: string }

type Employee = Person & { company: string };    // an intersection of types

const e: Employee = { name: "Ann", age: 30, company: "Acme" };
console.log(e);
```

```text
{ name: 'Ann', age: 30, company: 'Acme' }
```

`extends` — для интерфейсов, `&` — для любых типов. Различия при конфликте свойств описаны в [продвинутой теории](advanced.ru.md).

## Структурная типизация

```ts
interface HasId { id: number }

function show(x: HasId) {
  console.log(x.id);
}

class Order { constructor(public id: number, public total: number) {} }
const order = new Order(7, 100);
const plain = { id: 8, label: "x" };

show(order);          // fits: structure matters, not the declared class
show(plain);          // fits: extra properties are fine for a variable
```

```text
7
8
```

Тип `HasId` не проверяет происхождение значения: подходят и экземпляр класса, и обычный объект.

## Проверка избыточных свойств

```ts
interface HasId { id: number }
const fresh: HasId = { id: 1, extra: true };       // a fresh literal is checked strictly
```

```text
snippet.ts(2,31): error TS2353: Object literal may only specify known properties, and 'extra' does not exist in type 'HasId'.
```

Правило действует только для «свежего» литерала. Переменная с дополнительными свойствами (`plain` выше) принимается.

## Словари и индексные сигнатуры

```ts
interface Dict { [key: string]: number }
const scores: Dict = { ann: 10, bob: 7 };
scores.cara = 12;
console.log(Object.entries(scores));

const r: Record<"a" | "b", number> = { a: 1, b: 2 };
console.log(r);
```

```text
[ [ 'ann', 10 ], [ 'bob', 7 ], [ 'cara', 12 ] ]
{ a: 1, b: 2 }
```

## Методы, вызовы и конструкторы

```ts
interface Counter {
  count: number;
  inc(): void;                  // method syntax
  reset: () => void;            // property with a function type
}

const c: Counter = {
  count: 0,
  inc() { this.count++; },
  reset() { this.count = 0; },
};
c.inc(); c.inc();
console.log(c.count);
c.reset();
console.log(c.count);
```

```text
2
0
```

```ts
interface Formatter {
  (value: number): string;       // a call signature
  locale: string;
}

const fmt: Formatter = Object.assign((v: number) => v.toFixed(2), { locale: "en" });
console.log(fmt(3.14159), fmt.locale);

interface Ctor { new (name: string): { name: string } }
const make = (C: Ctor) => new C("x");
console.log(make(class { constructor(public name: string) {} }));
```

```text
3.14 en
{ name: 'x' }
```

## Аналогия: розетка и вилка

Интерфейс — розетка: она требует определённые контакты (поля), а откуда пришла вилка, ей безразлично. Подойдёт любая вилка с нужными контактами: от лампы, от зарядки или самодельная. Это структурная типизация: важна форма, а не происхождение. Лишние контакты у вилки не мешают, пока вилка уже готовая (переменная); но если вилку делают прямо у розетки (свежий литерал), лишний контакт считается ошибкой — вероятно, опечатка.

```mermaid
classDiagram
    class Priced {
        priceCents: number
        discountPercent?: number
    }
    class Product {
        readonly sku: string
        title: string
    }
    class Stocked {
        stock: number
    }
    Priced <|.. Product : fits by shape
    Product <|-- Stocked : extends
    Priced <.. Gift : fits by shape
```

## Сценарий: цена со скидкой для разных источников

Функция `finalPrice` принимает всё, что имеет цену: товар из каталога, подарочную упаковку (экземпляр класса) и котировку партнёра (обычный объект с лишним полем). Затем остатки лежат в словаре, а форматирование денег описано как функция с полем. Файл `catalog.ts` проходит `tsc --strict`:

```ts
interface Product {
  readonly sku: string;
  title: string;
  priceCents: number;
  discountPercent?: number;
}

interface Stocked extends Product {
  stock: number;
}

type Priced = { priceCents: number; discountPercent?: number };

function finalPrice(item: Priced): number {
  const discount = item.discountPercent ?? 0;
  return Math.round(item.priceCents * (100 - discount) / 100);
}

class Gift {
  priceCents: number;
  wrap: boolean;
  constructor(priceCents: number, wrap: boolean) {
    this.priceCents = priceCents;
    this.wrap = wrap;
  }
}

const mug: Stocked = { sku: "M-1", title: "Mug", priceCents: 1200, discountPercent: 25, stock: 4 };
const gift = new Gift(500, true);
const quote = { priceCents: 999, source: "partner" };

console.log(finalPrice(mug), finalPrice(gift), finalPrice(quote));

const stockBySku: Record<string, number> = { "M-1": 4 };
stockBySku["T-2"] = 0;
const missing = stockBySku["X-9"];
console.log(Object.keys(stockBySku), missing);

interface PriceFormatter {
  (cents: number): string;
  currency: string;
}
const money: PriceFormatter = Object.assign(
  (cents: number) => `${(cents / 100).toFixed(2)} ${money.currency}`,
  { currency: "EUR" },
);
console.log(money(finalPrice(mug)));
```

```text
900 500 999
[ 'M-1', 'T-2' ] undefined
9.00 EUR
```

### Разбор

- `Stocked extends Product` получает все поля `Product` плюс `stock`. Функция `finalPrice` объявлена на `Priced` — псевдониме с двумя полями; `mug` подходит, хотя о `Priced` ничего не знает: у него есть `priceCents` и необязательный `discountPercent`. Результат `900` — первая строка вывода: 1200 со скидкой 25%.
- `Gift` — класс, а `quote` — обычный объект с полем `source`, и оба принимаются: `500` и `999` в выводе. Типы не проверяют происхождение значения. `quote` — переменная, а не свежий литерал, поэтому лишнее поле не ошибка. Если же передать литерал напрямую, `finalPrice({ priceCents: 1, source: "x" })`, компилятор сообщит `TS2353` — «Object literal may only specify known properties».
- Класс записан с явными полями, а не с `constructor(public ...)`: Node.js, запускающий `.ts`, стирает только типы и отвергает «параметрические свойства» с ошибкой `ERR_UNSUPPORTED_TYPESCRIPT_SYNTAX`. Подробнее — в [модуле «Классы»](../07-classes/basics.ru.md).
- `Record<string, number>` разрешает любой строковый ключ. Поэтому `stockBySku["X-9"]` имеет тип `number`, а во время выполнения равен `undefined` (вторая строка вывода). Компилятор доверяет индексной сигнатуре; опция `noUncheckedIndexedAccess` добавляет `| undefined` к результату и заставляет проверять (см. «Попробуйте сами»).
- `PriceFormatter` — интерфейс с сигнатурой вызова и полем `currency`: значение одновременно функция и объект. `Object.assign` собирает такое значение; в третьей строке вывода `9.00 EUR` валюта берётся из поля.

## Когда лучше `interface`, а когда `type`

Для описания формы объекта оба варианта почти равны, и выбор — вопрос договорённости в команде. Практические различия такие: `interface` можно объявить несколько раз — декларации сливаются (так расширяют типы библиотек), а ошибки при расширении сообщаются сразу в месте конфликта; `type` не сливается, зато выражает объединения, кортежи, условные и вычисляемые типы. Частое правило: для публичных объектных контрактов брать `interface`, для всего остального — `type`; главное — единообразие в проекте. Подробности и подвохи слияния — в [продвинутой теории](advanced.ru.md).

## Необязательное поле: «нет» и «undefined»

Поле `discountPercent?: number` допускает два состояния: свойства нет в объекте или оно есть и равно `undefined`. Для чтения они неразличимы, а для `in` и `Object.keys` различаются:

```ts
interface P { discountPercent?: number }
const a: P = { discountPercent: undefined };
const b: P = {};
console.log("discountPercent" in a, "discountPercent" in b);
```

```text
true false
```

В обычном режиме `strict` оба объекта допустимы. Опция `exactOptionalPropertyTypes` (она входит в рекомендованный `tsconfig`, созданный `tsc --init`, см. [модуль 01](../01-environment/basics.ru.md)) запрещает присваивать `undefined` явно: `error TS2375: Type '{ discountPercent: undefined; }' is not assignable to type 'P' with 'exactOptionalPropertyTypes: true'`. Это полезно, когда объект сериализуют в JSON: поле с `undefined` и отсутствующее поле ведут себя по-разному в API.

## Когда что использовать

| Задача | Выбор | Почему |
|---|---|---|
| форма объекта, которую расширяют | `interface` | `extends`, слияние деклараций, понятные ошибки |
| объединение, кортеж, функция, вычисляемый тип | `type` | `interface` так не умеет |
| комбинация нескольких форм | `A & B` | пересечение любых типов |
| словарь с неизвестными ключами | `Record<string, T>` | индексная сигнатура |
| ограниченный набор ключей | `Record<"a" \| "b", T>` | проверка полноты |
| неизменяемое поле | `readonly` | запрещает присваивание |
| функция с полями | сигнатура вызова | значение — функция и объект |

Сравнение: в C# и Java типы номинальные — совместимость задаёт объявленное имя класса или интерфейса, а в TypeScript — форма, поэтому один интерфейс удовлетворяют несвязанные классы и литералы ([C#: интерфейсы](../../../csharp/overview.ru.md)). В Python близкий аналог — `Protocol` и `TypedDict` ([Python: ООП](../../../python/modules/05-oop/basics.ru.md)). `readonly` в TypeScript — проверка при компиляции: во время выполнения поле меняется, а присвоение через другой тип без `readonly` компилятор пропустит.

## Попробуйте сами

1. Передайте в `finalPrice` литерал напрямую: `finalPrice({ priceCents: 1, source: "x" })`. Что сообщит `tsc`?
2. Добавьте в `tsc` опцию `--noUncheckedIndexedAccess` и напишите `const v: number = stockBySku["X-9"];`. Что изменится?
3. Присвойте `Product` с `readonly sku` переменной типа `{ sku: string; title: string }` и измените `sku` через неё. Остановит ли это компилятор?

<details>
<summary>Ответы</summary>

1. `error TS2353: Object literal may only specify known properties, and 'source' does not exist in type 'Priced'.` — проверка избыточных свойств срабатывает на свежем литерале.
2. Без опции ошибки нет. С опцией: `error TS2322: Type 'number | undefined' is not assignable to type 'number'`: результат обращения по индексу теперь может быть `undefined`, и его нужно проверить.
3. Нет: компилятор молчит, и исходный объект меняется (`B`). `readonly` не входит в совместимость типов, поэтому его легко обойти через промежуточный тип.

</details>

## Итоги

- Интерфейс или `type` описывают форму объекта; поля бывают необязательными (`?`) и неизменяемыми (`readonly`).
- Типизация структурная: подходит любой объект с нужными полями, независимо от класса.
- Свежий литерал проверяется на лишние поля, переменная — нет.
- Словарь — `Record<string, T>` или индексная сигнатура; чтение по несуществующему ключу даёт `undefined`, а тип этого не показывает без `noUncheckedIndexedAccess`.
- Интерфейс может описывать функции со свойствами и конструкторы.

**Дальше:** в сценарии функции принимали и возвращали числа, а вот как описывать параметры по умолчанию, необязательные и остаточные параметры, перегрузки и `this` — в модуле [«Функции»](../04-functions/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Обзор](overview.ru.md)
- [02 · Базовые типы](../02-basic-types/overview.ru.md)
- [05 · Объекты и прототипы (JavaScript)](../../../javascript/modules/05-objects-and-prototypes/overview.ru.md)

## Источники

- [TypeScript Handbook: Object Types](https://www.typescriptlang.org/docs/handbook/2/objects.html)
- [TypeScript Handbook: Everyday Types — Type Aliases and Interfaces](https://www.typescriptlang.org/docs/handbook/2/everyday-types.html#differences-between-type-aliases-and-interfaces)
- [TypeScript Handbook: Type Compatibility](https://www.typescriptlang.org/docs/handbook/type-compatibility.html)
