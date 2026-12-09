---
title: "Glossary: TypeScript"
lang: en
track: typescript
kind: track
doc: glossary
slug: typescript
tags: [typescript, glossary]
versions: "TypeScript 7.0, Node.js 24 LTS"
status: draft
updated: 2026-12-09
---

# Glossary: TypeScript

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of the concepts. On the site these words are slightly tinted in the text, and a click opens the explanation. The "Hints" switch in the site header turns the tint off.

## tsc

<!-- match: `tsc`, tsc -->

The TypeScript compiler: it checks types and emits JavaScript. [More](modules/01-environment/basics.en.md)

## tsconfig.json

<!-- match: tsconfig, tsconfig.json -->

The file with compiler options and project contents. [More](modules/08-modules-and-tsconfig/basics.en.md)

## strict

<!-- match: `strict` -->

Turns on a family of strict checks, including `strictNullChecks` and `noImplicitAny`. [More](modules/08-modules-and-tsconfig/basics.en.md)

## Type erasure

<!-- match: type erasure, erased -->

Types exist only during checking: the emitted JavaScript has none. [More](modules/17-type-system-internals/basics.en.md)

## Structural typing

<!-- match: structural typing -->

Compatibility is decided by shape (the members), not by the type's name. [More](modules/17-type-system-internals/basics.en.md)

## Type inference

<!-- match: type inference, inference -->

The compiler works out a type from the value and context. [More](modules/02-basic-types/basics.en.md)

## any

<!-- match: `any` -->

Switches type checking off for a value. [More](modules/02-basic-types/basics.en.md)

## unknown

<!-- match: `unknown` -->

"Type not known": the value must be checked before use. [More](modules/02-basic-types/basics.en.md)

## never

<!-- match: `never` -->

The type with no values: a function that never returns, or an impossible branch. [More](modules/05-unions-and-narrowing/basics.en.md)

## Interface

<!-- match: interface, interfaces -->

A named description of an object's shape; repeated declarations merge. [More](modules/03-objects-and-interfaces/basics.en.md)

## Type alias

<!-- match: type alias, type aliases -->

A name for any type: `type Id = string | number`. [More](modules/03-objects-and-interfaces/basics.en.md)

## Overload

<!-- match: overload, overloads -->

Several declared signatures of one function with a shared implementation. [More](modules/04-functions/basics.en.md)

## Union type

<!-- match: union, unions, union type -->

A value of one of several types: `A | B`. [More](modules/05-unions-and-narrowing/basics.en.md)

## Intersection type

<!-- match: intersection, intersection type -->

A value satisfying all of the types at once: `A & B`. [More](modules/05-unions-and-narrowing/basics.en.md)

## Narrowing

<!-- match: narrowing -->

After a check (`typeof`, `in`, a comparison) the compiler knows a more precise type. [More](modules/05-unions-and-narrowing/basics.en.md)

## Discriminated union

<!-- match: discriminated union, discriminated unions -->

A union of objects with a common tag field that tells them apart. [More](modules/05-unions-and-narrowing/basics.en.md)

## Type guard

<!-- match: type guard, type guards -->

A function returning `x is T` that narrows a type by its result. [More](modules/05-unions-and-narrowing/basics.en.md)

## Exhaustiveness

<!-- match: exhaustiveness, exhaustive -->

The compiler makes sure every member of a union is handled. [More](modules/05-unions-and-narrowing/basics.en.md)

## Generics

<!-- match: generics, generic -->

Types and functions with type parameters: `Array<T>`. [More](modules/06-generics/basics.en.md)

## keyof

<!-- match: keyof -->

The union of a type's key names. [More](modules/06-generics/basics.en.md)

## Utility types

<!-- match: utility type, utility types, служебные типы, `=Partial`, `=Pick`, `=Omit`, `=Record`, `=ReturnType` -->

Built-in type transformations: `Partial`, `Pick`, `Omit`, `Record` and others. [More](modules/09-utility-types/basics.en.md)

## Conditional type

<!-- match: conditional type, conditional types -->

`T extends U ? X : Y`: choosing a type by a condition. [More](modules/10-conditional-types/basics.en.md)

## infer

<!-- match: `infer` -->

Introduces a type variable inside a conditional type that the compiler infers from the pattern. [More](modules/10-conditional-types/basics.en.md)

## Mapped type

<!-- match: mapped type, mapped types -->

A new type built by iterating over another's keys: `{ [K in keyof T]: … }`. [More](modules/11-mapped-and-template-literal-types/basics.en.md)

## Template literal type

<!-- match: template literal type, template literal types -->

A string type assembled from other types by a template. [More](modules/11-mapped-and-template-literal-types/basics.en.md)

## Literal type

<!-- match: literal type, literal types -->

A type of one specific value, such as `"get"`. [More](modules/02-basic-types/basics.en.md)

## as const

<!-- match: as const -->

Keeps literal types and makes properties `readonly`. [More](modules/02-basic-types/basics.en.md)

## satisfies

<!-- match: `satisfies` -->

Checks a value against a type without widening the inferred one. [More](modules/09-utility-types/basics.en.md)

## Variance

<!-- match: variance, covariance, contravariance -->

How compatibility of a parameter affects compatibility of a generic type or function. [More](modules/17-type-system-internals/basics.en.md)

## Branded type

<!-- match: branded type, branded types -->

A trick: adding a phantom tag so that a `UserId` cannot be confused with a `string`. [More](modules/18-type-level-programming/basics.en.md)

## Declaration file

<!-- match: declaration file, declaration files, `.d.ts`, .d.ts -->

Type descriptions without implementation for JavaScript code. [More](modules/15-declaration-files/basics.en.md)

## DefinitelyTyped

<!-- match: DefinitelyTyped, `@types` -->

The community repository of library types published as `@types/…`. [More](modules/15-declaration-files/basics.en.md)

## ESM

<!-- match: ESM, ES module, ES modules -->

Standard JavaScript modules with `import` and `export`. [More](modules/08-modules-and-tsconfig/basics.en.md)

## Monorepo

<!-- match: monorepo, monorepos -->

Several packages in one repository. [More](modules/16-build-and-monorepos/basics.en.md)

## Project references

<!-- match: project references -->

Splitting a project into parts that `tsc --build` builds in dependency order and caches. [More](modules/16-build-and-monorepos/basics.en.md)

## Decorator

<!-- match: decorator, decorators -->

A function applied to a class or its member with `@`. [More](modules/19-decorators/basics.en.md)

## Vitest

<!-- match: Vitest, vitest -->

A fast test framework for TypeScript and JavaScript. [More](modules/14-testing-vitest/basics.en.md)

## Zod

<!-- match: Zod -->

A schema library: it validates data at run time and derives a type from the schema. [More](modules/13-errors-and-validation/basics.en.md)

## Promise

<!-- match: promise, promises, `Promise` -->

An object for the future result of an asynchronous operation. [More](modules/12-async-types/basics.en.md)

## Closure

<!-- match: closure, closures -->

A function together with the variables of the environment it was created in.
