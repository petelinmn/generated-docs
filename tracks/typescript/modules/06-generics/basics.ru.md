---
title: "Дженерики: базовая теория"
lang: ru
track: typescript
kind: module
doc: basics
slug: 06-generics
part: 1
tags: [typescript,generics,type-parameters,constraints,keyof,inference,variance]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-24
---

# Дженерики: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены `tsc --strict` (TypeScript 7.0.2) и запущены на Node.js 24.15.

## О чём этот модуль

Хранилище товаров и хранилище заказов отличаются только типом элементов, а логика одна: добавить, найти, вернуть всё. Писать две копии или терять типы через `any` не нужно: обобщение (generic) — это тип с «пропуском» `T`, который заполняется при использовании. Модуль показывает обобщённые функции, интерфейсы и классы, ограничения `extends` и связь ключа с объектом через `keyof`. Опираемся на описание объектов ([модуль 03](../03-objects-and-interfaces/basics.ru.md)), типы функций ([модуль 04](../04-functions/basics.ru.md)) и объединения ([модуль 05](../05-unions-and-narrowing/basics.ru.md)): результат `Result` ниже — размеченное объединение.

К концу модуля читатель умеет:

- писать функции, интерфейсы и классы с параметрами типов;
- ограничивать параметр типа через `extends`;
- связывать ключ и значение: `K extends keyof T` и `T[K]`;
- задавать значения параметров типов по умолчанию;
- объяснять, чем дженерик лучше `any`.

## Зачем дженерики

```ts
function identity<T>(x: T): T {
  return x;
}
const a = identity(5);              // T inferred as number
const b = identity("s");            // T inferred as string
const c = identity<boolean>(true);  // T given explicitly
console.log(a, b, c);
```

```text
5 s true
```

Параметр `T` выводится из аргумента: для `5` это `number`, для `"s"` — `string`. Сравните с `any`:

```ts
function idAny(x: any): any { return x; }
function idGen<T>(x: T): T { return x; }

const r1 = idAny("text");
const r2 = idGen("text");
console.log(r1.nonexistent === undefined);   // any: compiles, no check
console.log(r2.toUpperCase());               // string: checked
```

```text
true
TEXT
```

```ts
function idGen<T>(x: T): T { return x; }
const r2 = idGen("text");
r2.nonexistent;
```

```text
snippet.ts(3,4): error TS2339: Property 'nonexistent' does not exist on type '"text"'.
```

Функция с `any` не защищает, дженерик сохраняет тип результата.

## Ограничения

```ts
interface HasLength { length: number }

function longest<T extends HasLength>(a: T, b: T): T {
  return a.length >= b.length ? a : b;
}
console.log(longest("abc", "de"), longest([1, 2, 3], [1]));
```

```text
abc [ 1, 2, 3 ]
```

```ts
interface HasLength { length: number }
function longest<T extends HasLength>(a: T, b: T): T { return a.length >= b.length ? a : b; }
longest(10, 20);
function bad<T>(x: T) { return x.length; }
```

```text
snippet.ts(3,9): error TS2345: Argument of type 'number' is not assignable to parameter of type 'HasLength'.
snippet.ts(4,34): error TS2339: Property 'length' does not exist on type 'T'.
```

Без ограничения `T` может быть чем угодно, поэтому обратиться к `x.length` нельзя.

## Несколько параметров типов

```ts
function pair<A, B>(a: A, b: B): [A, B] {
  return [a, b];
}
const p = pair("x", 1);                  // [string, number]
console.log(p);

function mapObj<T, U>(o: Record<string, T>, f: (v: T) => U): Record<string, U> {
  return Object.fromEntries(Object.entries(o).map(([k, v]) => [k, f(v)]));
}
console.log(mapObj({ a: 1, b: 2 }, (n) => n * 10));
```

```text
[ 'x', 1 ]
{ a: 10, b: 20 }
```

## Дженерик-интерфейсы

```ts
interface Box<T> {
  value: T;
  map<U>(f: (v: T) => U): Box<U>;
}

function box<T>(value: T): Box<T> {
  return { value, map: (f) => box(f(value)) };
}
console.log(box(2).map((n) => n + 1).map(String).value);
```

```text
3
```

## Дженерик-классы

```ts
class Stack<T> {
  private items: T[] = [];
  push(x: T): void { this.items.push(x); }
  pop(): T | undefined { return this.items.pop(); }
  get size(): number { return this.items.length; }
}

const s = new Stack<number>();
s.push(1); s.push(2);
console.log(s.pop(), s.size);
```

```text
2 1
```

```ts
class Stack<T> {
  private items: T[] = [];
  push(x: T): void { this.items.push(x); }
}
const s = new Stack<number>();
s.push("a");
```

```text
snippet.ts(6,8): error TS2345: Argument of type 'string' is not assignable to parameter of type 'number'.
```

## Значения по умолчанию

```ts
interface Response<T = unknown, E = Error> {
  data?: T;
  error?: E;
}
const a: Response = { data: 1 };                 // T = unknown
const b: Response<string> = { data: "ok" };      // E = Error
const c: Response<number, string> = { error: "bad" };
console.log(a, b, c);
```

```text
{ data: 1 } { data: 'ok' } { error: 'bad' }
```

## Связь ключа и объекта

```ts
function get<T, K extends keyof T>(obj: T, key: K): T[K] {
  return obj[key];
}
const user = { id: 1, name: "Ann" };
const name: string = get(user, "name");
const id: number = get(user, "id");
console.log(name, id);
```

```text
Ann 1
```

```ts
function get<T, K extends keyof T>(obj: T, key: K): T[K] { return obj[key]; }
get({ id: 1 }, "name");
```

```text
snippet.ts(2,16): error TS2345: Argument of type '"name"' is not assignable to parameter of type '"id"'.
```

## Аналогия: универсальный ящик с ярлыком

Дженерик — ящик с пустым ярлыком: «ящик для ___». Когда в него кладут кружки, на ярлыке пишут «кружки» — и ящик принимает только кружки и отдаёт только кружки. Ящик с надписью `any` — свалка: положить можно что угодно, а достать — неизвестно что. Ограничение `extends` — требование на ярлыке: «только для вещей с номером». Ключ `keyof` — перечень полок, которые существуют в конкретном шкафу.

```mermaid
flowchart LR
    G["Repository&lt;T extends Entity&gt;"] --> P["Repository&lt;Product&gt;"]
    G --> O["Repository&lt;Order&gt;"]
    P --> F1["find(id): Product | undefined"]
    O --> F2["find(id): Order | undefined"]
```

## Сценарий: одно хранилище для товаров и заказов

`Repository<T extends Entity>` хранит любые сущности с числовым `id`. Рядом — обобщённые вспомогательные функции: `pluck` достаёт поле из всех элементов, `groupBy` разбивает список по ключу, `lookup` возвращает результат-объединение `Result<T, E = Error>` с параметром по умолчанию. Файл `repo.ts` проходит `tsc --strict`:

```ts
interface Entity {
  id: number;
}

interface Product extends Entity {
  title: string;
  priceCents: number;
}

interface Order extends Entity {
  productId: number;
  qty: number;
}

class Repository<T extends Entity> {
  private items = new Map<number, T>();

  add(item: T): void {
    this.items.set(item.id, item);
  }

  find(id: number): T | undefined {
    return this.items.get(id);
  }

  all(): T[] {
    return [...this.items.values()];
  }
}

function pluck<T, K extends keyof T>(items: T[], key: K): T[K][] {
  return items.map((item) => item[key]);
}

function groupBy<T, K extends string>(items: T[], keyOf: (item: T) => K): Record<K, T[]> {
  const result = {} as Record<K, T[]>;
  for (const item of items) {
    (result[keyOf(item)] ??= []).push(item);
  }
  return result;
}

type Result<T, E = Error> = { ok: true; value: T } | { ok: false; error: E };

function lookup<T extends Entity>(repo: Repository<T>, id: number): Result<T, string> {
  const found = repo.find(id);
  return found ? { ok: true, value: found } : { ok: false, error: `no entity ${id}` };
}

const products = new Repository<Product>();
products.add({ id: 1, title: "Mug", priceCents: 1200 });
products.add({ id: 2, title: "Tea", priceCents: 450 });

const orders = new Repository<Order>();
orders.add({ id: 10, productId: 1, qty: 2 });
orders.add({ id: 11, productId: 2, qty: 1 });
orders.add({ id: 12, productId: 1, qty: 5 });

console.log(pluck(products.all(), "title"), pluck(products.all(), "priceCents"));
console.log(groupBy(orders.all(), (o) => (o.qty > 1 ? "bulk" : "single")));

for (const id of [2, 3]) {
  const r = lookup(products, id);
  console.log(r.ok ? r.value.title : r.error);
}
```

```text
[ 'Mug', 'Tea' ] [ 1200, 450 ]
{
  bulk: [
    { id: 10, productId: 1, qty: 2 },
    { id: 12, productId: 1, qty: 5 }
  ],
  single: [ { id: 11, productId: 2, qty: 1 } ]
}
Tea
no entity 3
```

### Разбор

- `Repository<T extends Entity>` — класс с параметром `T`, ограниченным интерфейсом `Entity`: внутри класса безопасно использовать `item.id`. `new Repository<Product>()` подставляет `Product` везде вместо `T`: `find` возвращает `Product | undefined`, а `add` принимает только товары. Попытка `new Repository<string>()` отвергается ошибкой `TS2344: Type 'string' does not satisfy the constraint`.
- `pluck<T, K extends keyof T>(items: T[], key: K): T[K][]` связывает ключ с объектом: `K` — один из ключей `T`, а результат — массив типа поля. Для `"title"` это `string[]`, для `"priceCents"` — `number[]`; первая строка вывода показывает оба результата. Несуществующий ключ (`"b"` при объектах `{ a: 1 }`) компилятор отвергает до запуска.
- В `groupBy<T, K extends string>` ключ группы `K` выводится из функции `keyOf`: стрелка `(o) => (o.qty > 1 ? "bulk" : "single")` возвращает `"bulk" | "single"`, поэтому результат — `Record<"bulk" | "single", Order[]>`, и обращение `.bulk` проверено. Конструкция `{} as Record<K, T[]>` — осознанное утверждение: пустой объект заполняется ниже, а `??=` создаёт массив при первом обращении. Это пример места, где утверждение допустимо и локализовано внутри функции.
- `Result<T, E = Error>` — размеченное объединение с параметром по умолчанию: `lookup` указывает `string` как `E`, а запись `Result<Product>` подставила бы `Error`. В цикле `r.ok ? r.value.title : r.error` суживает результат по полю `ok`: поэтому вывод — `Tea` для найденного и `no entity 3` для отсутствующего, без `as`.
- Типы выводятся из аргументов: ни в одном вызове `pluck`, `groupBy` и `lookup` параметры типов не записаны явно. Явно их пишут, когда вывод невозможен (`new Repository<Product>()`, пустой массив).

## Вывод параметра типа

Компилятор подставляет параметр типа по аргументам вызова, поэтому записывать `<Product>` явно приходится редко. Правила простые: если `T` встречается в нескольких параметрах, он берёт общий тип (`longest("abc", "de")` даёт `string`); если `T` нигде не встречается в аргументах (пустой массив, конструктор без аргументов), вывод невозможен и тип записывают явно; если вывод даёт слишком широкий или слишком узкий результат, помогают явные параметры или ограничения. Чем меньше параметров типов у функции, тем проще её сигнатура: параметр, который встречается в сигнатуре только один раз, обычно лишний.

## Когда что использовать

| Задача | Решение | Почему не `any` |
|---|---|---|
| один код для разных типов | `<T>` | результат сохраняет тип |
| нужны свойства `T` | `<T extends X>` | доступ к полям `X` |
| ключ из объекта | `<K extends keyof T>` | опечатка в ключе — ошибка |
| результат зависит от входа | `T[K]`, `Box<U>` | связь вход–выход |
| частые параметры | `<T = unknown>` | короче записи |
| коллекция | `Array<T>`, `Map<K, V>` | типизированное содержимое |
| значение любого вида на входе | `unknown` | если связи входа и выхода нет |

Сравнение: в C# и Java обобщения хранятся в программе и во время выполнения (в Java — частично стираются), в TypeScript стираются полностью, поэтому по `T` нельзя создать экземпляр или проверить `instanceof T` ([C#: обобщения](../../../csharp/overview.ru.md)). В Python аналог — `TypeVar` и `Generic` ([Python: типы](../../../python/modules/01-environment/basics.ru.md)). Если связи между входом и выходом нет, достаточно `unknown`: дженерик ради дженерика только усложняет сигнатуру.

## Попробуйте сами

1. Выполните `new Repo<string>()` для класса с ограничением `T extends { id: number }`. Что скажет `tsc`?
2. Присвойте результат `pluck([{ a: 1, b: "s" }], "b")` переменной типа `number[]`. Что произойдёт?
3. Для `function first<T>(xs: T[]): T | undefined` вызовите `first([])`. Каков тип результата?

<details>
<summary>Ответы</summary>

1. `error TS2344: Type 'string' does not satisfy the constraint '{ id: number; }'.` Ограничение проверяется в месте подстановки.
2. `error TS2322: Type 'string[]' is not assignable to type 'number[]'`: тип результата `T[K][]` вычислен как `string[]`.
3. `undefined`: из пустого массива `T` выводится как `never`, поэтому `never | undefined` — это `undefined`. Явная запись `first<number>([])` даёт `number | undefined`.

</details>

## Итоги

- Параметр типа `<T>` — «пропуск», который заполняется при вызове или создании; тип чаще выводится сам.
- Дженерик сохраняет связь входа и выхода, а `any` её разрывает.
- `T extends X` ограничивает подставляемые типы и открывает их свойства.
- `K extends keyof T` и `T[K]` связывают ключ с типом значения.
- Параметры типов можно задавать по умолчанию; обобщения стираются при компиляции.

**Дальше:** в сценарии `T extends Entity` только требует поле, но о классах как таковых модуль почти не говорил: модификаторы доступа, наследование и абстрактные классы — в модуле [«Классы»](../07-classes/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Обзор](overview.ru.md)
- [04 · Функции](../04-functions/overview.ru.md)

## Источники

- [TypeScript Handbook: Generics](https://www.typescriptlang.org/docs/handbook/2/generics.html)
- [TypeScript Handbook: Keyof Type Operator](https://www.typescriptlang.org/docs/handbook/2/keyof-types.html)
