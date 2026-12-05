---
title: "Decorators: expert"
lang: en
track: typescript
kind: module
doc: expert
slug: 19-decorators
part: 3
tags: [typescript,decorators,class-decorators,method-decorators,accessor,decorator-metadata,ecmascript-decorators]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Decorators: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Version: TypeScript 7.0.2, Node.js 24.15.

## Reference

| Element | Context type | What the decorator receives and returns |
|---|---|---|
| Class | `ClassDecoratorContext` | a constructor → a new class or nothing |
| Method | `ClassMethodDecoratorContext` | a method → a new function or nothing |
| Getter | `ClassGetterDecoratorContext` | a getter → a new getter or nothing |
| Setter | `ClassSetterDecoratorContext` | a setter → a new setter or nothing |
| Field | `ClassFieldDecoratorContext` | `undefined` → an initializer function or nothing |
| `accessor` | `ClassAccessorDecoratorContext` | `{ get, set }` → `{ get, set, init }` or nothing |
| Parameter | — | not supported (TS1206) |

Common context properties: `kind`, `name`, `static`, `private`, `access`, `addInitializer`, `metadata`.

> ⚠️ Check: the exact set of properties of each context type (`access.get/set/has`, `addInitializer` for fields) and the moment initializers run for different kinds — taken from the TypeScript documentation and the TC39 proposal; only the examples above were verified by running.

## Internals

When processing a class the compiler (or the runtime, if decorators are supported natively) first evaluates the decorator expressions in the order of writing, then applies the decorators to elements: in the example from the basic theory methods, getters and accessors are processed first (in declaration order), then fields (static before instance), the decorators of one element are applied bottom to top, and the class's own decorators last. A field decorator receives `undefined` because the field's value does not exist at that stage: it is computed when an instance is created, and the returned function is called then. An auto-accessor `accessor x = 1` expands into a private field and a `get`/`set` pair.

> ⚠️ Check: the general order in which decorators of different kinds are applied inside a class — taken from the TC39 specification; only the order in the example above and the order of two decorators of one method were verified by running.

## Gotchas

- **Standard and experimental decorators are incompatible** (see the advanced theory): code written for one does not work under the other.
- **Parameters are not decorated** — a technique familiar from some frameworks (dependency injection through constructor parameters) is impossible in the standard form.
- **`emitDecoratorMetadata`** belongs to experimental decorators; standard ones use `context.metadata` instead.
- **Order:** expressions top to bottom, application bottom to top (see the advanced theory).
- **`this` and arrow functions:** a wrapper for a decorated method must be an ordinary function, otherwise `this` is lost.
- **Runtime:** `Symbol.metadata` does not exist everywhere; decorators need a transpiler or a runtime that supports them.

## Trade-offs and alternatives

- **Decorators or higher-order functions:** a wrapper `withLogging(fn)` is simpler and needs no support; decorators are more convenient for class-based APIs (frameworks).
- **Decorators or composition:** composition is more explicit, decorators hide behaviour behind an annotation.
- **Standard or experimental:** new code picks the standard ones; experimental ones are needed for old libraries that depend on them.

## Interview questions

<details><summary>1. What is a decorator?</summary>

A function that receives a class element and a context and can replace it or add behaviour.

→ [basics](basics.en.md#a-method-decorator)

</details>

<details><summary>2. What can standard decorators be applied to?</summary>

Classes, methods, getters/setters, fields and `accessor` fields; not parameters (TS1206).

→ [basics](basics.en.md#where-a-decorator-does-not-apply)

</details>

<details><summary>3. What does a method decorator receive?</summary>

The original method and a `ClassMethodDecoratorContext` (`kind`, `name`, `static`, `private`, `addInitializer`, `metadata`); it returns a new function.

→ [basics](basics.en.md#a-method-decorator)

</details>

<details><summary>4. Why does a field decorator receive `undefined`?</summary>

At application time the field has no value: it is computed when an instance is created, and the returned initializer function is called then.

→ [advanced theory](advanced.en.md#a-field-decorator)

</details>

<details><summary>5. What is `accessor`?</summary>

An auto-accessor: a field with private storage and a `get`/`set` pair that a decorator can intercept.

→ [advanced theory](advanced.en.md#accessor-and-auto-accessors)

</details>

<details><summary>6. What is `context.addInitializer` for?</summary>

To run code when each instance is created, for example to bind a method to `this`.

→ [advanced theory](advanced.en.md#addinitializer-code-at-instance-creation)

</details>

<details><summary>7. In what order are decorators evaluated and applied?</summary>

Expressions top to bottom, application bottom to top (the one closest to the element first).

→ [advanced theory](advanced.en.md#order-of-evaluation-and-application)

</details>

<details><summary>8. What is `context.metadata`?</summary>

An object shared by the decorators of one class, available as `Class[Symbol.metadata]`; that is how routes and the like are collected.

→ [advanced theory](advanced.en.md#metadata)

</details>

<details><summary>9. How do standard decorators differ from `experimentalDecorators`?</summary>

Different signatures and model: standard ones receive a value and a context, do not support parameters and are incompatible with the old mechanism.

→ [advanced theory](advanced.en.md#experimental-decorators)

</details>

<details><summary>10. How to preserve a method's types in a decorator?</summary>

Through the type parameters `This`, `Args`, `R` and the context `ClassMethodDecoratorContext<This, (this: This, ...args: Args) => R>`.

→ [basics](basics.en.md#a-method-decorator)

</details>

<details><summary>11. Why is dependency injection by parameters impossible with standard decorators?</summary>

Parameters are not decorated (TS1206): other techniques are needed — factories, fields, registration through metadata.

→ [expert theory](expert.en.md#gotchas)

</details>

<details><summary>12. What replaces `emitDecoratorMetadata` in standard decorators?</summary>

`context.metadata` — an explicit metadata store filled by the decorators themselves.

→ [expert theory](expert.en.md#gotchas)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [07 · Classes](../07-classes/overview.en.md)
- [17 · Type system internals](../17-type-system-internals/overview.en.md)

## Sources

- [TypeScript 5.0: Decorators](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-5-0.html#decorators)
- [TC39: Decorators proposal](https://github.com/tc39/proposal-decorators)
- [TSConfig: emitDecoratorMetadata](https://www.typescriptlang.org/tsconfig/#emitDecoratorMetadata)
