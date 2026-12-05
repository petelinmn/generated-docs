---
title: "Классы: базовая теория"
lang: ru
track: typescript
kind: module
doc: basics
slug: 07-classes
part: 1
tags: [typescript,classes,access-modifiers,abstract,implements,private-fields,mixin]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Классы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены `tsc --strict` (TypeScript 7.0.2) и запущены на Node.js 24.15. Там, где используются свойства-параметры, `enum` и подобное, в проверке отключён `erasableSyntaxOnly`.

## Поля и конструктор

```ts
class Account {
  owner: string;
  balance = 0;                         // initializer: the type is inferred as number

  constructor(owner: string) {
    this.owner = owner;
  }
  deposit(amount: number): void {
    this.balance += amount;
  }
}
const a = new Account("Ann");
a.deposit(50);
console.log(a);
```

```text
Account { owner: 'Ann', balance: 50 }
```

```ts
class User {
  name: string;
  age: number;
  constructor() {}
}
```

```text
snippet.ts(2,3): error TS2564: Property 'name' has no initializer and is not definitely assigned in the constructor.
snippet.ts(3,3): error TS2564: Property 'age' has no initializer and is not definitely assigned in the constructor.
```

Режим `strictPropertyInitialization` (часть `strict`) требует, чтобы поле было инициализировано при объявлении или в конструкторе.

## Модификаторы доступа

```ts
class Account {
  public owner: string;
  private balance = 0;
  protected id = 1;

  constructor(owner: string) { this.owner = owner; }
  deposit(n: number) { this.balance += n; return this.balance; }
}
const a = new Account("Ann");
console.log(a.deposit(10));
a.balance;
a.id;
```

```text
snippet.ts(11,3): error TS2341: Property 'balance' is private and only accessible within class 'Account'.
snippet.ts(12,3): error TS2445: Property 'id' is protected and only accessible within class 'Account' and its subclasses.
```

| Модификатор | Где доступно |
|---|---|
| `public` (по умолчанию) | везде |
| `protected` | в классе и подклассах |
| `private` | только в классе |
| `readonly` | запись только в конструкторе |

## Свойства-параметры

```ts
class Point {
  constructor(public readonly x: number, public readonly y: number) {}   // declares and assigns the fields
  toString() { return `(${this.x}, ${this.y})`; }
}
const p = new Point(1, 2);
console.log(String(p), p);
```

```text
(1, 2) Point { x: 1, y: 2 }
```

Модификатор перед параметром конструктора объявляет поле и присваивает его. Это синтаксис, порождающий код времени выполнения, поэтому его запрещает `erasableSyntaxOnly` (см. [модуль 01](../01-environment/overview.ru.md)).

## Наследование и abstract

```ts
class Animal {
  constructor(protected name: string) {}
  speak(): string { return `${this.name} makes a sound`; }
}
class Dog extends Animal {
  speak(): string { return `${this.name} barks`; }
  fetch() { return `${this.name} fetches`; }
}
const pets: Animal[] = [new Animal("Generic"), new Dog("Rex")];
console.log(pets.map((p) => p.speak()));
console.log(new Dog("Rex").fetch());
```

```text
[ 'Generic makes a sound', 'Rex barks' ]
Rex fetches
```

```ts
class A { constructor(public x: number) {} }
class B extends A {
  constructor(public y: number) {
    this.y = y;
  }
}
```

```text
snippet.ts(3,3): error TS2377: Constructors for derived classes must contain a 'super' call.
snippet.ts(4,5): error TS17009: 'super' must be called before accessing 'this' in the constructor of a derived class.
```

В классе-наследнике обращаться к `this` можно только после `super(...)`.

```ts
abstract class Shape {
  abstract area(): number;
  describe() { return `area=${this.area().toFixed(2)}`; }
}
class Circle extends Shape {
  constructor(private r: number) { super(); }
  area() { return Math.PI * this.r ** 2; }
}
console.log(new Circle(1).describe());
```

```text
area=3.14
```

```ts
abstract class Shape { abstract area(): number }
const s = new Shape();
class Bad extends Shape {}
```

```text
snippet.ts(2,11): error TS2511: Cannot create an instance of an abstract class.
snippet.ts(3,7): error TS2515: Non-abstract class 'Bad' does not implement inherited abstract member area from class 'Shape'.
```

## implements

```ts
interface Logger { log(msg: string): void }
interface Closable { close(): void }

class FileLogger implements Logger, Closable {
  log(msg: string) { console.log("file:", msg); }
  close() { console.log("closed"); }
}
const l: Logger = new FileLogger();
l.log("hi");
```

```text
file: hi
```

## Статические члены и accessor-ы

```ts
class Config {
  static readonly defaults = { retries: 3 };
  static #instances = 0;
  static create() { Config.#instances++; return new Config(); }
  static get count() { return Config.#instances; }
}
Config.create(); Config.create();
console.log(Config.defaults, Config.count);
```

```text
{ retries: 3 } 2
```

```ts
class Temp {
  #c = 0;
  get fahrenheit() { return this.#c * 9 / 5 + 32; }
  set fahrenheit(f: number) { this.#c = (f - 32) * 5 / 9; }
}
const t = new Temp();
t.fahrenheit = 212;
console.log(t.fahrenheit);
```

```text
212
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Обзор](overview.ru.md)
- [06 · Классы (JavaScript)](../../../javascript/modules/06-classes/overview.ru.md)

## Источники

- [TypeScript Handbook: Classes](https://www.typescriptlang.org/docs/handbook/2/classes.html)
- [TypeScript: strictPropertyInitialization](https://www.typescriptlang.org/tsconfig/#strictPropertyInitialization)
- [TypeScript: erasableSyntaxOnly](https://www.typescriptlang.org/tsconfig/#erasableSyntaxOnly)
