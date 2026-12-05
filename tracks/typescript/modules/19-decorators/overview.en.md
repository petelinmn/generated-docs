---
title: "Decorators"
lang: en
track: typescript
kind: module
doc: overview
slug: 19-decorators
part: 3
levels: [1, 2, 3, 4]
tags: [typescript,decorators,class-decorators,method-decorators,accessor,decorator-metadata,ecmascript-decorators]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Decorators

🌐 [Русский](overview.ru.md) · **English**

> TypeScript decorators: standard ECMAScript decorators for classes, methods, fields and accessors, their typing and order of application.

## In short

A decorator is a function that receives a class element (a class, method, field, accessor) and a context and can replace it or add behaviour: logging, `this` binding, default values, route registration. Since TypeScript 5.0 **standard ECMAScript decorators** (stage 3) are supported — without flags: write `@dec` before the element. The old "experimental" decorators (`experimentalDecorators`) are a different, incompatible mechanism. Parameters are not supported by standard decorators. The previous module is [18 · Type-level programming](../18-type-level-programming/overview.en.md), the next is [20 · Compiler performance](../20-compiler-performance/overview.en.md).

## Key ideas

- `@dec` applies to a class, method, getter/setter, field and `accessor` field; parameters are not decorated.
- A decorator receives the value and a context object (`kind`, `name`, `static`, `private`, `metadata`, `addInitializer`).
- A method decorator returns a new function; a field decorator an initializer function; a class decorator a new class or nothing.
- Decorator expressions are evaluated top to bottom, while the decorators themselves are applied bottom to top.
- The `accessor` keyword creates an auto-accessor that a decorator can intercept.
- `context.addInitializer` runs code when an instance is created (for example `bind`).
- The context types are `ClassMethodDecoratorContext`, `ClassFieldDecoratorContext` and so on.

## Minimal example

```ts
function logged<This, Args extends unknown[], R>(
  target: (this: This, ...args: Args) => R,
  context: ClassMethodDecoratorContext<This, (this: This, ...args: Args) => R>,
) {
  const name = String(context.name);
  return function (this: This, ...args: Args): R {
    console.log(`call ${name}(${args.join(", ")})`);
    const result = target.call(this, ...args);
    console.log(`result ${String(result)}`);
    return result;
  };
}

class Calc {
  @logged
  add(a: number, b: number): number {
    return a + b;
  }
}
console.log(new Calc().add(1, 2));
```

```text
call add(1, 2)
result 3
3
```

## When to use and when not

| Task | Choice |
|---|---|
| Cross-cutting behaviour of methods (log, timing, cache) | a method decorator |
| Binding `this` of methods | `addInitializer` |
| Registering routes and metadata | decorators + `context.metadata` |
| Intercepting reads/writes of a field | `accessor` + a decorator |
| Simple logic of a single method | an ordinary wrapper function |

- ❌ Do not apply decorators where a function call suffices: they hide the control flow.
- ❌ Do not mix standard and experimental decorators in one project.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | class and method decorators, the context, where a decorator does not apply |
| [2. Advanced theory](advanced.en.md) | fields, `accessor`, `addInitializer`, order, metadata, experimental decorators |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn typescript 19-decorators level 5` |
| 6. Tests | not created yet — `/learn typescript 19-decorators level 6` |

## Related materials

- [07 · Classes](../07-classes/overview.en.md)
- [06 · Generics](../06-generics/overview.en.md)
- [18 · Type-level programming](../18-type-level-programming/overview.en.md)
- [20 · Compiler performance](../20-compiler-performance/overview.en.md)
- [Compiler performance](../20-compiler-performance/overview.en.md) — measurements, incremental, isolatedDeclarations
