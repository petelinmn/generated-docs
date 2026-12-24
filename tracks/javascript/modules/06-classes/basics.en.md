---
title: "Classes: basics"
lang: en
track: javascript
kind: module
doc: basics
slug: 06-classes
part: 1
tags: [classes, constructor, methods, getters-setters, private-fields, static, inheritance, super]
versions: "ECMAScript 2025+, Node.js 24.15 LTS"
status: draft
updated: 2026-11-23
---

# Classes: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [04 · Functions](../04-functions/overview.en.md), [05 · Objects and prototypes](../05-objects-and-prototypes/overview.en.md) · **Time:** ~2.5 h

All examples were run on Node.js 24.15 in an ES module file (strict mode).

## What this module is about

When data gets behaviour and rules ("money is always an integer", "a balance cannot be changed from outside"), it is convenient to pack them into a class. The module explains the `class` syntax, private fields, static members, getters and inheritance. A class is a convenient wrapper over the mechanism from [module 05](../05-objects-and-prototypes/basics.en.md): the class's methods lie in the prototype, and `this` is determined by the call, as in [module 04](../04-functions/basics.en.md).

By the end of the module the reader can:

- declare classes with a constructor, methods, getters and static members;
- hide state with private fields `#name`;
- build inheritance through `extends` and `super`;
- explain how a class relates to prototypes and avoid typical traps.

## Why it matters

When you need many objects of the same kind with their own state and behavior, it is convenient to describe them with a template. A class puts the constructor, methods and data in one place and hides the internals.

## Declaring a class

```js
class Point {
  static count = 0;
  #secret = 42;
  x = 0;
  constructor(x, y) { this.x = x; this.y = y; Point.count++; }
  get len() { return Math.hypot(this.x, this.y); }
  set len(v) { throw new Error('read-only'); }
  toString() { return `(${this.x}, ${this.y})`; }
  reveal() { return this.#secret; }
  static origin() { return new Point(0, 0); }
}
const p = new Point(3, 4);
console.log(p.len, `${p}`, p.reveal(), Point.count, Point.origin().x);
console.log(typeof Point, Object.getOwnPropertyNames(Point.prototype), Object.keys(p));
try { p.len = 1; } catch (e) { console.log(e.name + ': ' + e.message); }
```

```text
5 (3, 4) 42 1 0
function [ 'constructor', 'len', 'toString', 'reveal' ] [ 'x', 'y' ]
Error: read-only
```

The elements here:

- **`constructor`** is called on `new` and sets the initial state. If a constructor is not needed, it can be omitted.
- **A method** (`toString`, `reveal`) lives on `Point.prototype`, not in each instance.
- **A getter/setter** (`get len`, `set len`) look like a property but call a function. The setter of `len` throws an error: the property is "read-only".
- **An instance field** (`x = 0;`) is created for each object before the constructor body; `x` and `y` appear in `Object.keys(p)`.
- **A private field** `#secret` is accessible only inside the class body and is invisible in `Object.keys`.
- **A static member** (`static count`, `static origin()`) belongs to the class: `Point.count`. `Point.count` in the output is `1`: the arguments of `console.log` are evaluated left to right, and the counter was read before the call `Point.origin()` (which creates the second instance).

A class is a function: `typeof Point` is `'function'`. Class methods are non-enumerable, and they do not show up in `Object.keys(Point.prototype)` (the result is an empty list).

## A class cannot be called without `new`

```js
try { Point(); } catch (e) { console.log(e.name + ': ' + e.message); }
```

```text
TypeError: Class constructor Point cannot be invoked without 'new'
```

A constructor function without `new` silently made `this` global or failed later; a class refuses at once and explicitly.

## A class is not hoisted

```js
try { new Later(); } catch (e) { console.log(e.name + ': ' + e.message); }
class Later {}
```

```text
ReferenceError: Cannot access 'Later' before initialization
```

Like `let`/`const`, a class is in the TDZ before its declaration ([module 03](../03-scopes-and-hoisting/basics.en.md#the-temporal-dead-zone-tdz)).

## Private members

A name with `#` is visible only inside the class body:

```js
const p = new Point(3, 4);
console.log(p['#secret'], Object.getOwnPropertyNames(p), JSON.stringify(p));
```

```text
undefined [ 'x', 'y' ] {"x":3,"y":4}
```

- Accessing `p.#secret` outside the class is a **syntax error** (`SyntaxError: Private field '#secret' must be declared in an enclosing class`): the program will not start at all.
- `p['#secret']` is an ordinary string name that the object does not have.
- Private fields appear neither in `getOwnPropertyNames` nor in `JSON.stringify`.

## Inheritance: extends and super

```js
class Animal {
  constructor(name) { this.name = name; }
  speak() { return `${this.name} makes a sound`; }
  static create(n) { return new this(n); }
  get kind() { return 'animal'; }
}
class Dog extends Animal {
  constructor(name) { super(name); this.tricks = []; }
  speak() { return super.speak() + ' (woof)'; }
  get kind() { return 'dog/' + super.kind; }
}
const d = new Dog('Rex');
console.log(d.speak(), d.kind, d instanceof Animal, Object.getPrototypeOf(Dog) === Animal, Dog.create('Fido') instanceof Dog);
```

```text
Rex makes a sound (woof) dog/animal true true true
```

- `class Dog extends Animal` links the prototypes: `Dog.prototype` inherits `Animal.prototype`, and `Dog` itself inherits `Animal` (static members are inherited: `Dog.create` works, and `new this(n)` creates exactly a `Dog`).
- `super(name)` calls the parent constructor; `super.speak()` and `super.kind` reach the parent's method and getter.
- In a derived constructor `this` is unavailable until `super(...)` is called:

```js
class Bad extends Animal { constructor() { this.x = 1; } }
try { new Bad(); } catch (e) { console.log(e.name + ': ' + e.message); }
```

```text
ReferenceError: Must call super constructor in derived class before accessing 'this' or returning from derived constructor
```

The same error occurs if the derived constructor is empty and does not call `super`.

## An analogy: a blueprint and cast parts

A class is a blueprint of a casting mould and instances are the cast parts. All parts of one blueprint have the same operations (methods lie in one place, the prototype) and each has its own dimensions (fields). A private field is a part inside the casing: from outside only what is brought out by methods and getters is visible. Inheritance is a blueprint "based on another blueprint": all operations of the base are taken and its own are added.

```mermaid
classDiagram
    class Money {
      -cents
      +static ZERO
      +static fromEuros(eur)
      +cents
      +plus(other)
      +toString()
    }
    class Discounted {
      +percent
      +toString()
    }
    Money <|-- Discounted
```

## A scenario: a money class with validation and a discounted subclass

The class `Money` keeps an amount in whole cents, does not allow creating a non-integer value and does not let the amount be changed from outside. The subclass `Discounted` adds a discount percent. The file `money.js` shows the work of the class and four typical mistakes:

```js
// Classes: private state, static members, getters, inheritance.
class Money {
  #cents; // private field: invisible outside the class body
  static #count = 0;
  static ZERO = new Money(0);

  constructor(cents) {
    if (!Number.isInteger(cents)) throw new TypeError('cents must be an integer');
    this.#cents = cents;
    Money.#count++;
  }
  static fromEuros(eur) { return new Money(Math.round(eur * 100)); }
  static get created() { return Money.#count; }

  get cents() { return this.#cents; }
  plus(other) { return new this.constructor(this.#cents + other.#cents); }
  toString() { return `${(this.#cents / 100).toFixed(2)} EUR`; }
}

const a = Money.fromEuros(19.99);
const b = new Money(500);
console.log(String(a.plus(b)), a.cents, Money.created);
try { new Money(1.5); } catch (e) { console.log(e.name + ':', e.message); }
try { Money(100); } catch (e) { console.log(e.name + ':', e.message); }
try { a.cents = 1; } catch (e) { console.log(e.name + ':', e.message); }
console.log(Object.keys(a), JSON.stringify(a), Object.hasOwn(a, 'cents'));

// inheritance
class Discounted extends Money {
  constructor(cents, percent) {
    super(cents); // must come before using this
    this.percent = percent;
  }
  toString() { return `${super.toString()} (-${this.percent}%)`; }
}
const d = new Discounted(1000, 10);
console.log(String(d), d instanceof Money, d instanceof Discounted, Object.getPrototypeOf(Discounted) === Money);
console.log(String(d.plus(b)), d.plus(b) instanceof Discounted);

// a class is not hoisted
try { new Later(); } catch (e) { console.log(e.name + ':', e.message); }
class Later {}
console.log(typeof Money, Money.name, Money.length, Object.getOwnPropertyNames(Money.prototype));
```

```text
24.99 EUR 1999 4
TypeError: cents must be an integer
TypeError: Class constructor Money cannot be invoked without 'new'
TypeError: Cannot set property cents of [object Object] which has only a getter
[] {} false
10.00 EUR (-10%) true true true
15.00 EUR (-undefined%) true
ReferenceError: Cannot access 'Later' before initialization
function Money 1 [ 'constructor', 'cents', 'plus', 'toString' ]
```

### Walkthrough

- The constructor checks the argument: `new Money(1.5)` throws `TypeError` and an invalid object is not created. The field `#cents` is private: `Object.keys(a)` is empty, `JSON.stringify(a)` gives `{}`, and `Object.hasOwn(a, 'cents')` is false — the getter `cents` lies in the prototype, not in the instance. Reading `a.#cents` outside the class is impossible even syntactically (an error at parse time, so there is no such line in the scenario).
- Static members belong to the class, not the instances: `Money.fromEuros(19.99)` is a factory (the result is `1999` cents, not `19.99 * 100` with a rounding error), `Money.ZERO` is a shared constant, `Money.created` is a getter over a private static counter; after `ZERO`, `a`, `b` and `a.plus(b)` there are `4` instances.
- Two errors on calling: `Money(100)` without `new` gives `Class constructor Money cannot be invoked without 'new'`, and assigning `a.cents = 1` to a getter without a setter in strict mode throws `TypeError` (in non-strict mode it is silently ignored). Both variants protect the object from accidental damage.
- In `Discounted` the constructor must call `super(cents)` before touching `this`. `instanceof` is true for both classes and `Object.getPrototypeOf(Discounted) === Money` shows that static members are inherited too. `super.toString()` calls the parent's method.
- The trap: `plus` creates the result through `new this.constructor(...)`, that is for `Discounted` it calls `new Discounted(1500)` without the second argument and the result is `(-undefined%)`. A base-class method does not know about the subclass's extended signature. Solutions: override `plus` in the subclass, always return `Money`, or avoid inheritance for values (composition).
- A class is not hoisted: accessing `Later` before its declaration gives `ReferenceError: Cannot access 'Later' before initialization` (the temporal dead zone, like `let`, [module 03](../03-scopes-and-hoisting/basics.en.md)). The final line shows that a class is a function (`typeof` equals `function`) and its methods lie in the prototype (`Object.getOwnPropertyNames(Money.prototype)`).

## Methods as values and a lost `this`

A class method lies in the prototype and, like any function ([module 04](../04-functions/basics.en.md)), gets `this` from the call. If `obj.method` is passed as a callback the context is lost and in the class body (always strict mode) `this` becomes `undefined`. The fixes are the same: `bind` in the constructor, an arrow function in a class field (`handle = () => {...}`, each instance gets its own copy) or a wrapper at the place of passing. A field with an arrow is convenient for handlers but spends memory on every instance, while a method in the prototype exists in one copy.

## When to use what

| Task | Solution | Why |
|---|---|---|
| data with invariants (money, e-mail) | a class with a check in the constructor | an invalid object is not created |
| hide state | `#private` | unavailable outside, even for subclasses |
| a factory or a constant | `static` | belongs to the class |
| a computed value | `get` | looks like a property |
| shared logic for similar types | `extends` | reuse |
| just a set of data | an object literal | a class is not needed |
| "inheritance for the sake of code" | composition | fewer fragile links |

Comparison: in C# and Java privacy is checked by the compiler, while in JavaScript `#cents` is protected by the runtime itself and cannot be bypassed; the `_name` convention only asks not to touch. Python has no private fields at all (`__name` merely mangles the name) ([Python: classes](../../../python/modules/05-oop/basics.en.md)). TypeScript has the `private` modifier but it is erased on compilation, while `#` stays real ([TypeScript](../../../typescript/overview.en.md)).

## Try it yourself

1. Add `static compare(a, b)` and sort an array of `Money` through `arr.sort(Money.compare)`. What must the method return?
2. Remove `super(cents)` from the constructor of `Discounted`. Which error?
3. Replace `#cents` with an ordinary field `_cents`. What changes in `Object.keys(a)` and `JSON.stringify(a)`?

<details>
<summary>Answers</summary>

1. A negative number, zero or a positive one: `a.cents - b.cents`. `sort` calls the function as an ordinary one (`this` is not needed), so the static method works.
2. `ReferenceError: Must call super constructor in derived class before accessing 'this' or returning from derived constructor` — without `super` the object is not created.
3. `Object.keys(a)` becomes `[ '_cents' ]` and `JSON.stringify(a)` becomes `{"_cents":1999}`; the field becomes part of the public view and serialization, and anyone can change it from outside.

</details>

## Beginner mistakes

- ❌ Calling a class without `new` → ✅ `new Point()`.
- ❌ Using `this` in a derived constructor before `super()` → ✅ `super(...)` on the first line.
- ❌ Accessing `obj.#x` from outside → ✅ a getter or a method.
- ❌ Expecting methods to appear in `Object.keys` → ✅ they are non-enumerable, while fields are enumerable.
- ❌ Putting mutable state in `static` when it belongs in an instance → ✅ an instance field.
- ❌ Building deep `extends` chains → ✅ composition.

## Summary

- A class is syntax over prototypes: methods lie in the prototype, fields in the instance.
- Private fields `#x` are hidden by the runtime; the public view is set by getters and methods.
- `static` belongs to the class: factories, constants, counters.
- In a subclass `super(...)` is called before `this`; base methods may not know about the subclass's extended signature.
- Classes are not hoisted and calling without `new` is forbidden.

**Next:** the class `Money` holds one element, while an order needs lists of lines and their processing. Array methods, `Map` and `Set` are covered in [module 07](../07-arrays-and-collections/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md) — private methods, field order, built-in classes, mixins
- Earlier: [05 · Objects and prototypes](../05-objects-and-prototypes/overview.en.md), [04 · Functions](../04-functions/advanced.en.md#constructor-functions-and-new)

## Sources

- [MDN: Classes](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Classes)
- [MDN: Private elements](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Classes/Private_elements)
- [MDN: extends](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Classes/extends)
- [MDN: static](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Classes/static)
- [ECMAScript: Class Definitions](https://tc39.es/ecma262/#sec-class-definitions)
