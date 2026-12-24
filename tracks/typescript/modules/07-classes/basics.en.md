---
title: "Classes: basics"
lang: en
track: typescript
kind: module
doc: basics
slug: 07-classes
part: 1
tags: [typescript,classes,access-modifiers,abstract,implements,private-fields,mixin]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-24
---

# Classes: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were checked with `tsc --strict` (TypeScript 7.0.2) and run on Node.js 24.15. Where parameter properties, `enum` and the like are used, `erasableSyntaxOnly` is turned off in the check.

## What this module is about

A class combines data and operations on it. TypeScript adds to JavaScript classes field types, access modifiers, abstract classes and checking conformance to an interface with `implements`. The running example is payment methods of an order: a card and cash, each with its own fee and common accounting of what was spent. JavaScript classes, `extends` and private `#` fields are described in the module [Classes](../../../javascript/modules/06-classes/basics.en.md); interfaces in [module 03](../03-objects-and-interfaces/basics.en.md), generic classes in [module 06](../06-generics/basics.en.md).

By the end of the module the reader can:

- declare fields and a constructor with the `strictPropertyInitialization` check;
- choose between `public`, `protected`, `private` and `#`;
- build hierarchies with `extends`, `super` and `abstract`;
- check a class against an interface through `implements`;
- understand which class features do not work when running `node file.ts`.

## Fields and the constructor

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

The `strictPropertyInitialization` mode (part of `strict`) requires a field to be initialized at the declaration or in the constructor.

## Access modifiers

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

| Modifier | Where accessible |
|---|---|
| `public` (default) | everywhere |
| `protected` | in the class and subclasses |
| `private` | only in the class |
| `readonly` | written only in the constructor |

## Parameter properties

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

A modifier before a constructor parameter declares a field and assigns it. This is syntax that produces runtime code, so `erasableSyntaxOnly` forbids it (see [module 01](../01-environment/overview.en.md)).

## Inheritance and abstract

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

In a derived class `this` can be used only after `super(...)`.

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

## Static members and accessors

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

## An analogy: a blueprint and products

A class is a blueprint by which identical products (objects) are made. An abstract class is an unfinished blueprint: "a fee will be here but how to compute it is decided by a concrete model". Access modifiers are signs on the doors of a product: "service" (`private`), "only for own models" (`protected`). A sign is only a warning for the inspector, no lock is installed: a real lock is a `#` field which JavaScript hides itself.

```mermaid
classDiagram
    class Printable {
        <<interface>>
        describe() string
    }
    class PaymentMethod {
        <<abstract>>
        +label string
        -spentCents number
        -#secret string
        +fee(amount)* number
        +pay(amount) number
    }
    class Card
    class Cash
    Printable <|.. PaymentMethod
    PaymentMethod <|-- Card
    PaymentMethod <|-- Cash
```

## A scenario: a card and cash

The abstract `PaymentMethod` keeps what is common: a label, accounting of what was spent and a secret, and leaves the fee `fee` to subclasses. `Card` takes 2%, `Cash` zero and extends the description through `super`. The class `Wallets` shows static members. All fields are declared explicitly without parameter properties and `erasableSyntaxOnly` is on in `tsconfig`: the code runs directly with `node wallet.ts`.

```ts
interface Printable {
  describe(): string;
}

abstract class PaymentMethod implements Printable {
  readonly label: string;
  private spentCents = 0;
  #secret: string;

  constructor(label: string, secret: string) {
    this.label = label;
    this.#secret = secret;
  }

  abstract fee(amountCents: number): number;

  pay(amountCents: number): number {
    const total = amountCents + this.fee(amountCents);
    this.spentCents += total;
    return total;
  }

  get spent(): number {
    return this.spentCents;
  }

  checkSecret(guess: string): boolean {
    return guess === this.#secret;
  }

  describe(): string {
    return `${this.label}: spent ${this.spentCents}`;
  }
}

class Card extends PaymentMethod {
  fee(amountCents: number): number {
    return Math.round(amountCents * 0.02);
  }
}

class Cash extends PaymentMethod {
  fee(): number {
    return 0;
  }

  describe(): string {
    return `${super.describe()} (cash)`;
  }
}

class Wallets {
  static #created = 0;
  static create(): Card {
    Wallets.#created++;
    return new Card("visa", "1234");
  }
  static get created(): number {
    return Wallets.#created;
  }
}

const card = Wallets.create();
const cash = new Cash("till", "0000");
const methods: PaymentMethod[] = [card, cash];

console.log(card.pay(1000), cash.pay(1000), card.spent);
console.log(methods.map((m) => m.describe()));
console.log(card.checkSecret("1234"), card.checkSecret("x"), Wallets.created);

const peek = card as unknown as { spentCents: number };
peek.spentCents = 0;
console.log(card.spent, Object.keys(card));
```

```text
1020 1000 1020
[ 'visa: spent 1020', 'till: spent 1000 (cash)' ]
true false 1
0 [ 'label', 'spentCents' ]
```

### Walkthrough

- `abstract fee(...)` has no body: `new PaymentMethod(...)` is impossible (`TS2511: Cannot create an instance of an abstract class`) and a subclass without `fee` does not compile (`TS2515`). `pay` calls `this.fee(...)` and gets the fee of the concrete subclass: a card on 1000 charges `1020`, cash `1000` (the first output line).
- `methods.map((m) => m.describe())` calls a method on objects of different classes through a common type; `Cash` overrides `describe` and adds `(cash)` to the result of the base version through `super.describe()`. This is polymorphism: the output `visa: spent 1020` and `till: spent 1000 (cash)`.
- `private spentCents` is protection only by the compiler. The last output lines show this: through the cast `card as unknown as { spentCents: number }` the field was reset to `0` and `Object.keys(card)` lists `spentCents` — at run time it is an ordinary property. `#secret` is protected by JavaScript itself: it is not in `Object.keys` and access from outside is impossible even through `any` (the result `undefined` in "Try it yourself").
- `implements Printable` is a check and not inheritance: if `describe` is removed, `tsc` reports `TS2420: Class 'A' incorrectly implements interface 'Printable'`. The interface disappears at compilation and adds nothing to the class.
- `static #created` and `static get created()` keep a counter at the class level: `Wallets.created` equals `1` after one call of `create()`. The notation `constructor(public x: number)` is intentionally not used in this file: Node.js running `.ts` gives `ERR_UNSUPPORTED_TYPESCRIPT_SYNTAX` so the field is declared and assigned separately.

## A class as a type and as a value

The declaration `class Card` creates two entities: a value (the constructor which exists at run time) and the type `Card` (the shape of an instance, which exists only at compilation). So `Card` can be used in the annotation `const c: Card` and in the expression `new Card(...)`. It follows from structural typing that a variable of type `Card` fits any object with the same public fields and methods; having `private` or `protected` members makes the type "nominal": only instances of this same class and its descendants remain compatible. Therefore classes with private fields cannot be replaced by literals, which is not always convenient in tests.

## When to use what

| Need | Construct | Note |
|---|---|---|
| hide from outside code (a check) | `private` | only at compilation |
| hide for real | `#field` | protected by the runtime |
| access for subclasses | `protected` | |
| an immutable field | `readonly` | written only in the constructor |
| shared code + required methods | `abstract class` | an instance cannot be created |
| obligations only, without code | `interface` + `implements` | erased at compilation |
| a class-level value | `static` | not in an instance |
| a computed property | `get` / `set` | called like a field |

Comparison: inheritance links classes tightly and for extending behavior composition is often enough — passing a function or a strategy object into a class ([Design patterns](../../../software-design/overview.en.md)). Unlike C# and Java where `private` is run-time protection, in TypeScript `private` is only a compiler check and `#` is JavaScript protection. Because of structural typing (see [module 03](../03-objects-and-interfaces/basics.en.md)) a class with a private field is compatible only with instances of the same class.

## Try it yourself

1. Try `new PaymentMethod(...)` and a subclass without the `fee` method. What errors does `tsc` give?
2. Write in plain JavaScript `const p = new P(); console.log(p.x, p.y)` for the class `P { private x = 1; #y = 2 }`. What is printed and why?
3. Remove the method `describe` from a class declared as `implements Printable`. What does `tsc` say?

<details>
<summary>Answers</summary>

1. `error TS2511: Cannot create an instance of an abstract class.` and `error TS2515: Non-abstract class 'B' does not implement inherited abstract member f from class 'A'.`
2. `1 undefined` is printed: `private` is erased and the field `x` is an ordinary property; `#y` is a real private field, inaccessible from outside, and `p.y` is a different, nonexistent property.
3. `error TS2420: Class 'A' incorrectly implements interface 'Printable'. Property 'describe' is missing in type 'A' but required in type 'Printable'.`

</details>

## Summary

- Class fields are declared with types and initialized at declaration or in the constructor.
- `private` and `protected` are compiler checks, `#` is real privacy.
- `abstract` sets required methods without implementation; `implements` checks conformance to an interface.
- `super(...)` is called in a subclass before accessing `this`.
- Parameter properties and `enum` do not work when running `.ts` in Node.js without a build; turn on `erasableSyntaxOnly` to find out in advance.

**Next:** program code lives in several files: how files are imported into one another, how paths, `.ts` extensions and the `module` option work is in the module [Modules and tsconfig](../08-modules-and-tsconfig/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [Overview](overview.en.md)
- [06 · Classes (JavaScript)](../../../javascript/modules/06-classes/overview.en.md)

## Sources

- [TypeScript Handbook: Classes](https://www.typescriptlang.org/docs/handbook/2/classes.html)
- [TypeScript: strictPropertyInitialization](https://www.typescriptlang.org/tsconfig/#strictPropertyInitialization)
- [TypeScript: erasableSyntaxOnly](https://www.typescriptlang.org/tsconfig/#erasableSyntaxOnly)
