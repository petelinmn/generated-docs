---
title: "Decorators: basics"
lang: en
track: typescript
kind: module
doc: basics
slug: 19-decorators
part: 3
tags: [typescript,decorators,class-decorators,method-decorators,accessor,decorator-metadata,ecmascript-decorators]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Decorators: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were checked with `tsc --strict` (TypeScript 7.0.2) and run on Node.js 24.15 (through tsx). No compiler flags are needed for standard decorators.

## A method decorator

A method decorator is a function with two arguments: the original method and a context. It returns a new function that replaces the method. Here the decorator logs the call and the result:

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

The type parameters `This`, `Args`, `R` preserve the method signature: the decorated `add` stays a function `(a: number, b: number) => number`.

## A class decorator

A class decorator receives the constructor and may return it or a new class. Here it seals the prototype (`Object.seal`):

```ts
function sealed<T extends new (...args: any[]) => object>(target: T, context: ClassDecoratorContext<T>) {
  console.log("decorating", String(context.name));
  Object.seal(target.prototype);
  return target;
}

@sealed
class P {
  x = 1;
}
console.log(Object.isSealed(P.prototype));
```

```text
decorating P
true
```

## What a decorator receives: the context

The second argument describes the place of application: `kind` (`class`, `method`, `getter`, `field`, `accessor`), the name, the `static` and `private` flags. The output shows what a decorator gets on different elements (a class has no `static` or `private`) and the order of application: methods, getters and accessors first, then fields (static before instance), the class last:

```ts
function show(_value: unknown, context: { kind: string; name: string | symbol | undefined; static?: boolean; private?: boolean }) {
  console.log(context.kind, String(context.name), "static:", context.static ?? "-", "private:", context.private ?? "-");
}

@show
class K {
  @show field = 1;
  @show static counter = 0;
  @show method() {}
  @show get value() { return 1; }
  @show accessor auto = 2;
  @show #secret() {}
}
```

```text
method method static: false private: false
getter value static: false private: false
accessor auto static: false private: false
method #secret static: false private: true
field counter static: true private: false
field field static: false private: false
class K static: - private: -
```

## Where a decorator does not apply

The context determines what a decorator can be attached to: a method decorator cannot be put on a field.

```ts
function onlyMethods(_t: unknown, _c: ClassMethodDecoratorContext) {}

class P {
  @onlyMethods field = 1;
}
```

```text
snippet.ts(4,4): error TS1240: Unable to resolve signature of property decorator when called as an expression.
  Argument of type 'ClassFieldDecoratorContext<P, number> & { name: "field"; private: false; static: false; }' is not assignable to parameter of type 'ClassMethodDecoratorContext<unknown, (this: unknown, ...args: any) => any>'.
    Types of property 'kind' are incompatible.
      Type '"field"' is not assignable to type '"method"'.
```

Standard decorators do not work with method parameters:

```ts
function p(_t: unknown, _c: ClassMethodDecoratorContext) {}

class P {
  m(@p x: number) {}
}
```

```text
snippet.ts(4,5): error TS1206: Decorators are not valid here.
```

## Related materials

- [Overview](overview.en.md)
- [Advanced theory](advanced.en.md)
- [07 · Classes](../07-classes/overview.en.md)

## Sources

- [TypeScript 5.0: Decorators](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-5-0.html#decorators)
- [TypeScript Handbook: Decorators](https://www.typescriptlang.org/docs/handbook/decorators.html)
- [TC39: Decorators proposal](https://github.com/tc39/proposal-decorators)
