---
title: "Type system internals: advanced"
lang: en
track: typescript
kind: module
doc: advanced
slug: 17-type-system-internals
part: 3
tags: [typescript,type-system,structural-typing,variance,assignability,satisfies,branded-types,soundness]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Type system internals: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md). Version: TypeScript 7.0.2, Node.js 24.15.

## Variance

For a generic type the question is: if `Dog` is a subtype of `Animal`, how do `F<Dog>` and `F<Animal>` relate? Function parameters are **contravariant**: a handler of `Animal` fits where a handler of `Dog` is needed, but not the other way round (with `strictFunctionTypes` on, part of `strict`):

```ts
class Animal { name = "a"; }
class Dog extends Animal { bark() { return "woof"; } }

type Handler<T> = (x: T) => void;
const onAnimal: Handler<Animal> = (a) => console.log(a.name);
const onDog: Handler<Dog> = onAnimal;        // OK: parameters are contravariant
const bad: Handler<Animal> = onDog;          // error under strictFunctionTypes
```

```text
snippet.ts(7,7): error TS2322: Type 'Handler<Dog>' is not assignable to type 'Handler<Animal>'.
  Property 'bark' is missing in type 'Animal' but required in type 'Dog'.
```

The `out` and `in` annotations on a type parameter state this explicitly, and the compiler checks them against the body of the interface:

```ts
class Animal { name = "a"; }
class Dog extends Animal { bark() { return "woof"; } }

interface Producer<out T> { get(): T }
interface Consumer<in T> { put(x: T): void }

declare const pd: Producer<Dog>;
const pa: Producer<Animal> = pd;             // out: covariant
declare const ca: Consumer<Animal>;
const cd: Consumer<Dog> = ca;                // in: contravariant
declare const dogConsumer: Consumer<Dog>;
const wrong: Consumer<Animal> = dogConsumer;
```

```text
snippet.ts(12,7): error TS2322: Type 'Consumer<Dog>' is not assignable to type 'Consumer<Animal>'.
  Property 'bark' is missing in type 'Animal' but required in type 'Dog'.
```

## Bivariant methods

Parameters declared as **methods** (`put(x: T): void`) are compared bivariantly: for compatibility with real APIs the compiler allows both directions. In the example this leads to a run-time error:

```ts
class Animal { name = "a"; }
class Dog extends Animal { bark() { return "woof"; } }

interface Box<T> { put(x: T): void }
const dogBox: Box<Dog> = { put(d) { console.log(d.bark()); } };
const animalBox: Box<Animal> = dogBox;       // allowed: method parameters are bivariant
animalBox.put(new Animal());
```

```text
snippet.ts:5
const dogBox: Box<Dog> = { put(d) { console.log(d.bark()); } };
                                                  ^

TypeError: d.bark is not a function

Node.js v24.15.0
```

If strict checking is needed, declare the member as a function-valued property: `put: (x: T) => void`:

```ts
class Animal { name = "a"; }
class Dog extends Animal { bark() { return "woof"; } }

interface Box<T> { put: (x: T) => void }
declare const dogBox: Box<Dog>;
const animalBox: Box<Animal> = dogBox;       // error: a function-valued property is checked strictly
```

```text
snippet.ts(6,7): error TS2322: Type 'Box<Dog>' is not assignable to type 'Box<Animal>'.
  Property 'bark' is missing in type 'Animal' but required in type 'Dog'.
```

## Where the type system is imprecise

**Arrays are covariant.** `Dog[]` is assignable to `Animal[]`, and pushing an `Animal` breaks the original array:

```ts
class Animal { name = "a"; }
class Dog extends Animal { bark() { return "woof"; } }

const dogs: Dog[] = [new Dog()];
const animals: Animal[] = dogs;              // arrays are covariant
animals.push(new Animal());
console.log(dogs[1].bark());
```

```text
snippet.ts:7
console.log(dogs[1].bark());
                    ^

TypeError: dogs[1].bark is not a function

Node.js v24.15.0
```

**`any` is compatible with everything** and switches checking off along the whole chain:

```ts
const raw: any = JSON.parse('"text"');
const n: number = raw;                       // any is assignable to everything
console.log(n.toFixed(1));
```

```text
snippet.ts:3
console.log(n.toFixed(1));
              ^

TypeError: n.toFixed is not a function

Node.js v24.15.0
```

**The `!` assertion** removes `undefined` from the type but does not check the value:

```ts
const m = new Map<string, number>();
const v = m.get("a")!;                       // an assertion: no run-time check
console.log(v.toFixed(1));
```

```text
snippet.ts:3
console.log(v.toFixed(1));
              ^

TypeError: Cannot read properties of undefined (reading 'toFixed')

Node.js v24.15.0
```

**Extra properties** pass outside fresh literals — and stay in the object:

```ts
interface A { a: number }
function keys(o: A) { return Object.keys(o); }

const withExtra = { a: 1, hidden: true };
console.log(keys(withExtra));                // the extra property is passed through
```

```text
[ 'a', 'hidden' ]
```

**Index signatures** promise a value for any key (the `noUncheckedIndexedAccess` option from [module 08](../08-modules-and-tsconfig/overview.en.md) adds `undefined`):

```ts
const dict: Record<string, number> = { a: 1 };
const n: number = dict["missing"];           // the type is number, the value is undefined
console.log(n + 1);
```

```text
NaN
```

**`readonly` is not part of compatibility:** a read-only property can be assigned to a mutable type:

```ts
interface Mutable { n: number }
interface Frozen { readonly n: number }

const f: Frozen = { n: 1 };
const m: Mutable = f;                        // readonly is not part of assignability
m.n = 2;
console.log(f.n);
```

```text
2
```

**Numeric enums.** In TypeScript 7.0.2 the literal `42` is not assignable to an enum type with members `0` and `1`:

```ts
enum Color { Red, Green }
const c: Color = 42;
```

```text
snippet.ts(2,7): error TS2322: Type '42' is not assignable to type 'Color'.
```

## Branded types

Structural typing does not tell `UserId` from a plain string. A "brand" — an intersection with a marker type — creates something close to nominal types:

```ts
type UserId = string & { readonly __brand: "UserId" };
const mk = (s: string) => s as UserId;
function load(id: UserId) { return id; }

load(mk("u1"));
load("u1");
```

```text
snippet.ts(6,6): error TS2345: Argument of type 'string' is not assignable to parameter of type 'UserId'.
  Type 'string' is not assignable to type '{ readonly __brand: "UserId"; }'.
```

## const type parameters and unique symbol

The `const` modifier on a type parameter infers literals and `readonly` tuples, like `as const`:

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
function tuple<const T extends readonly unknown[]>(...xs: T): T {
  return xs;
}
const t = tuple(1, "a");
type _1 = Expect<Equal<typeof t, readonly [1, "a"]>>;
console.log(t);
```

```text
[ 1, 'a' ]
```

A `unique symbol` is a subtype of `symbol` that is compatible only with itself:

```ts
declare const sym: unique symbol;
const a: typeof sym = sym;
const b: symbol = a;                         // a unique symbol is a subtype of symbol
const c: typeof sym = Symbol();
```

```text
snippet.ts(4,7): error TS2322: Type 'typeof c' is not assignable to type 'typeof sym'.
```

## Common mistakes

- **Expecting nominal typing:** two interfaces with the same fields are interchangeable.
- **`as` instead of a check** (see [module 13](../13-errors-and-validation/overview.en.md)).
- **A method instead of a function-valued property** when strict parameter checking is needed.
- **Mutation through a covariant array** — use `readonly Animal[]`.

## Related materials

- [Basic theory](basics.en.md)
- [Expert theory](expert.en.md)
- [06 · Generics](../06-generics/overview.en.md)
- [13 · Errors and data validation](../13-errors-and-validation/overview.en.md)

## Sources

- [TypeScript Handbook: Type Compatibility](https://www.typescriptlang.org/docs/handbook/type-compatibility.html)
- [TypeScript 4.7: variance annotations](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-4-7.html)
- [TypeScript 5.0: const type parameters](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-5-0.html)
- [TSConfig: strictFunctionTypes](https://www.typescriptlang.org/tsconfig/#strictFunctionTypes)
