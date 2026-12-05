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
updated: 2026-12-04
---

# Объекты и интерфейсы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены `tsc --strict` (TypeScript 7.0.2) и запущены на Node.js 24.15.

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

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Обзор](overview.ru.md)
- [02 · Базовые типы](../02-basic-types/overview.ru.md)
- [05 · Объекты и прототипы (JavaScript)](../../../javascript/modules/05-objects-and-prototypes/overview.ru.md)

## Источники

- [TypeScript Handbook: Object Types](https://www.typescriptlang.org/docs/handbook/2/objects.html)
- [TypeScript Handbook: Everyday Types — Type Aliases and Interfaces](https://www.typescriptlang.org/docs/handbook/2/everyday-types.html#differences-between-type-aliases-and-interfaces)
- [TypeScript Handbook: Type Compatibility](https://www.typescriptlang.org/docs/handbook/type-compatibility.html)
