---
title: "Classes: expert"
lang: en
track: typescript
kind: module
doc: expert
slug: 07-classes
part: 1
tags: [typescript,classes,access-modifiers,abstract,implements,private-fields,mixin]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Classes: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Version: TypeScript 7.0.2, Node.js 24.15.

## Reference

| Construct | Purpose | Notes |
|---|---|---|
| `class A { x: T }` | a field | in `strict` initialization is required |
| `x!: T` | definite assignment | turns off the initialization check |
| `x?: T` | an optional field | type `T \| undefined` |
| `readonly x` | written only in the constructor | |
| `public/protected/private` | access | a compile-time check only |
| `#x` | an ECMAScript private field | runtime protection |
| `static x` / `static {}` | static members / block | |
| `constructor(public x)` | a parameter property | produces code, forbidden by `erasableSyntaxOnly` |
| `abstract class/method` | without implementation | an instance cannot be created |
| `implements I` | an interface check | adds no code |
| `extends B` | inheritance | `super()` required before `this` |
| `override` | explicit overriding | with `noImplicitOverride` |
| `get x()` / `set x(v)` | accessors | getter and setter types may differ |
| `accessor x` | an auto-accessor | for decorators |
| `this` (type) | the current subclass | for call chains |
| `declare x: T` | a field without emitted code | needed with `useDefineForClassFields` |

`tsconfig` options: `strictPropertyInitialization`, `useDefineForClassFields`, `noImplicitOverride`, `noImplicitThis`, `erasableSyntaxOnly`, `experimentalDecorators`.

## Internals

Starting with `target` ES2022 (and with `useDefineForClassFields` on by default) class fields are emitted as real JavaScript fields with `[[Define]]` semantics rather than assignments in the constructor. Because of this a subclass field without an initializer may overwrite a value set by the base constructor. The `public`/`private`/`protected` modifiers, `abstract`, `implements` and annotations are erased, `#private` stays in JS. Parameter properties are expanded into assignments at the start of the constructor.

## Gotchas

- **Calling an overridable method from a constructor** sees uninitialized subclass fields (see the advanced theory):

```ts
class Base { constructor() { this.hook(); } hook() {} }
class Child extends Base {
  value = 1;
  hook() { console.log("value in hook:", this.value); }
}
new Child();
```

```text
value in hook: undefined
```

- **TypeScript `private` is not a secret:** `(a as any).secret` and `Object.keys` see it at runtime.
- **A method property and an arrow property** differ: a method is shared on the prototype, an arrow is created per instance.
- **`this` is lost** when a method is passed as a callback:

```ts
class Btn {
  label = "ok";
  onClick = () => this.label;                 // an arrow property: this is bound per instance
  method() { return this?.label; }
}
const b = new Btn();
const { onClick, method } = b;
console.log(onClick(), method());
```

```text
ok undefined
```

- **Structural compatibility blurs "nominality":** `new Vec()` fits `Point` if the shapes match.
- **Initialization order:** a field may use another field that is not yet set:

```ts
class A {
  x = this.compute();
  y = 10;
  compute() { return this.y * 2; }
}
console.log(new A().x);               // y is not yet initialized when x is computed
```

```text
NaN
```

- **Getter and setter types** may differ (TS 5.1+), but reading and writing are then asymmetric.

## Trade-offs and alternatives

- **A class or a factory function with a closure:** a closure gives real privacy without `#`, a class gives prototypes and `instanceof`.
- **Inheritance or composition:** composition is more flexible; inheritance only for a true "is-a" relation.
- **`private` or `#private`:** `#` is more reliable but not visible in a debugger and serialization.
- **`abstract class` or `interface`:** an abstract class may contain shared implementation, an interface cannot.

## Interview questions

<details><summary>1. How does `private` differ from `#private`?</summary>

`private` is checked only by the compiler and erased; `#field` is a real JavaScript private field protected at runtime.

→ [advanced theory](advanced.en.md#private-and-private)

</details>

<details><summary>2. What does `constructor(public x: number)` do?</summary>

It declares field `x` and assigns the argument to it; a "parameter property" that produces code and is forbidden by `erasableSyntaxOnly`.

→ [basics](basics.en.md#parameter-properties)

</details>

<details><summary>3. How does an `abstract` class differ from an interface?</summary>

An abstract class may contain implementation and state but cannot be instantiated; an interface only describes a shape and is erased.

→ [basics](basics.en.md#inheritance-and-abstract)

</details>

<details><summary>4. What does `implements` check?</summary>

That the class has the interface members; it adds neither inheritance nor code.

→ [basics](basics.en.md#implements)

</details>

<details><summary>5. Why `override` and `noImplicitOverride`?</summary>

It marks overriding explicitly and catches a typo in a method name when the base class has no such member.

→ [advanced theory](advanced.en.md#override-and-noimplicitoverride)

</details>

<details><summary>6. Are two classes with the same shape compatible?</summary>

Yes if they have no `private`/`protected` members: typing is structural. Such members make the type nominal.

→ [advanced theory](advanced.en.md#structural-typing-of-classes)

</details>

<details><summary>7. Why is calling a virtual method from a base constructor bad?</summary>

Subclass fields are not initialized yet: the method sees `undefined`.

→ [advanced theory](advanced.en.md#initialization-order)

</details>

<details><summary>8. What does `value!: string` mean?</summary>

Definite assignment: the compiler does not check initialization; responsibility is on the programmer.

→ [advanced theory](advanced.en.md#definite-assignment-and-binding-this)

</details>

<details><summary>9. How to keep `this` when passing a method as a callback?</summary>

An arrow property, `bind` or an arrow wrapper; an ordinary method loses its context.

→ [expert theory](expert.en.md#gotchas)

</details>

<details><summary>10. What is the `this` type in a method?</summary>

The type of the current subclass: it allows call chains in which the result stays the subclass type.

→ [advanced theory](advanced.en.md#the-this-type-and-call-chains)

</details>

<details><summary>11. What does `useDefineForClassFields` do?</summary>

It emits class fields as real JS fields (`[[Define]]`), so a subclass field without an initializer may overwrite the base value.

→ [expert theory](expert.en.md#internals)

</details>

<details><summary>12. What is a mixin?</summary>

A function that takes a constructor and returns an extended class; a way to combine behaviour without multiple inheritance.

→ [advanced theory](advanced.en.md#mixins)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [19 · Decorators](../19-decorators/overview.en.md)
- [06 · Classes (JavaScript)](../../../javascript/modules/06-classes/overview.en.md)

## Sources

- [TypeScript Handbook: Classes](https://www.typescriptlang.org/docs/handbook/2/classes.html)
- [TypeScript: useDefineForClassFields](https://www.typescriptlang.org/tsconfig/#useDefineForClassFields)
- [TypeScript Handbook: Abstract Classes](https://www.typescriptlang.org/docs/handbook/2/classes.html#abstract-classes-and-members)
