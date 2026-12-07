---
title: "Classes"
lang: en
track: typescript
kind: module
doc: overview
slug: 07-classes
part: 1
levels: [1, 2, 3, 4]
tags: [typescript,classes,access-modifiers,abstract,implements,private-fields,mixin]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-07
---

# Classes

🌐 [Русский](overview.ru.md) · **English**

> Classes in TypeScript: fields and constructors, access modifiers, `abstract`, `implements`, parameter properties, static members and differences from JavaScript.

## In short

TypeScript classes are JavaScript classes plus types: typed field declarations, the `public`/`private`/`protected`/`readonly` modifiers, abstract classes, `implements` to check an interface and the shorthand "parameter properties" in a constructor. Because of structural typing a class is also a shape type, not a nominal one. Part of the features (access modifiers, `abstract`) exist only at compile time; real runtime privacy is `#field`. The previous module is [06 · Generics](../06-generics/overview.en.md); JS classes are in [06 · Classes](../../../javascript/modules/06-classes/overview.en.md).

## Key ideas

- Fields are declared with a type; in `strict` they must be initialized in the constructor or at declaration.
- `private`/`protected` are checked only by the compiler; `#field` is protected at runtime too.
- `constructor(public x: number)` declares and assigns a field (the `erasableSyntaxOnly` flag forbids it).
- `abstract` is a class or method without implementation; an instance cannot be created.
- `implements` checks conformance to an interface; it adds no code.
- `override` (with `noImplicitOverride`) protects from typos in overriding.
- Classes are typed structurally, except classes with `private`/`protected` members.
- The `this` type allows call chains keeping the subclass.

## Minimal example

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

## When to use and when not

| Task | Choice |
|---|---|
| State with behaviour, several instances | a class |
| A hierarchy with shared logic | a base class (`abstract`) |
| A contract without implementation | `interface` and `implements` |
| Data without behaviour | an interface or `type` |
| A single function with a closure | a function, not a class |

- ❌ Do not rely on `private` as protection of secrets: it does not exist at runtime.
- ❌ Do not build hierarchies for code reuse: prefer composition.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | fields, constructor, access modifiers, `abstract`, `implements`, static members |
| [2. Advanced theory](advanced.en.md) | `#private`, `override`, the `this` type, structural typing, mixins, initialization order |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn typescript 07-classes level 5` |
| 6. Tests | not created yet — `/learn typescript 07-classes level 6` |

## Related materials

- [03 · Objects and interfaces](../03-objects-and-interfaces/overview.en.md)
- [06 · Generics](../06-generics/overview.en.md)
- [19 · Decorators](../19-decorators/overview.en.md)
- [06 · Classes (JavaScript)](../../../javascript/modules/06-classes/overview.en.md)
- Analogue: [C#: OOP basics](../../../csharp/modules/04-oop-basics/overview.en.md)
- [08 · Modules and configuration](../08-modules-and-tsconfig/overview.en.md)
- [19 · Decorators](../19-decorators/overview.en.md)
- [Angular basics and the CLI](../../../angular/modules/01-basics-and-cli/overview.en.md)
