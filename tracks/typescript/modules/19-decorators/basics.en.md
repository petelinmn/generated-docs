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
updated: 2026-12-24
---

# Decorators: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were checked with `tsc --strict` (TypeScript 7.0.2) and run on Node.js 24.15 (through tsx). No compiler flags are needed for standard decorators.

## What this module is about

A decorator is a function that wraps or registers a class or its member: logging calls, caching, checking permissions, registering a service. The notation `@name` before a method states that the method will pass through this function when the class is defined. The module covers standard decorators (TC39) which TypeScript supports without flags. The running example is a price calculation service with logging and a cache. It builds on classes ([module 07](../07-classes/basics.en.md)), generics ([module 06](../06-generics/basics.en.md)) and function types ([module 04](../04-functions/basics.en.md)); closures and higher-order functions are in [JavaScript: closures](../../../javascript/modules/10-closures-and-functional/basics.en.md).

By the end of the module the reader can:

- write a method decorator that keeps its signature through type parameters;
- write a decorator factory with a parameter (`@service("pricing")`);
- read the decorator context: `kind`, `name`, `static`, `private`;
- understand when a decorator runs (when the class is defined);
- know the limits: method parameters and running without a build.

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

## An analogy: gift wrapping

A method is a gift, a decorator is wrapping: the gift inside does not change but outside appears a bow (a log), a seal (a permission check) or a piggy bank (a cache). The wrapping is put on once when the gift is assembled (when the class is defined) and not at every presentation. Several wrappings are put on one another. But the wrapping does not know who is being given the gift: a cache created in the wrapping is common to all recipients.

```mermaid
sequenceDiagram
    participant C as class definition
    participant D as decorator
    participant I as instance
    C->>D: logged(target, context)
    D-->>C: new function replaces the method
    I->>C: svc.total(3, 1200)
    C->>D: wrapper runs: log, call original, log
    D-->>I: result 3600
```

## A scenario: a price service with a log and a cache

`@logged` prints the call and the result of the method `total`. `@memoized` remembers the result of `basePrice` by key. `@service("pricing")` is a factory: when the class is defined it records it in a registry. The file `service.ts` passes `tsc --strict` without extra flags and runs through `tsx` because Node.js 24 does not parse the `@` notation:

```ts
function logged<This, Args extends unknown[], R>(
  target: (this: This, ...args: Args) => R,
  context: ClassMethodDecoratorContext<This, (this: This, ...args: Args) => R>,
) {
  const name = String(context.name);
  return function (this: This, ...args: Args): R {
    console.log(`-> ${name}(${args.join(", ")})`);
    const result = target.call(this, ...args);
    console.log(`<- ${name} = ${String(result)}`);
    return result;
  };
}

function memoized<This, K extends string | number, R>(
  target: (this: This, key: K) => R,
  _context: ClassMethodDecoratorContext<This, (this: This, key: K) => R>,
) {
  const cache = new Map<K, R>();
  return function (this: This, key: K): R {
    if (cache.has(key)) return cache.get(key) as R;
    const value = target.call(this, key);
    cache.set(key, value);
    return value;
  };
}

const registry: string[] = [];

function service(name: string) {
  return function <T extends new (...args: never[]) => object>(target: T, context: ClassDecoratorContext<T>) {
    registry.push(`${name}:${String(context.name)}`);
    return target;
  };
}

@service("pricing")
class PriceService {
  calls = 0;

  @logged
  total(qty: number, priceCents: number): number {
    return qty * priceCents;
  }

  @memoized
  basePrice(sku: string): number {
    this.calls++;
    return sku.length * 100;
  }
}

const svc = new PriceService();
console.log(svc.total(3, 1200));
console.log(svc.basePrice("MUG-1"), svc.basePrice("MUG-1"), svc.basePrice("TEA"), "loads:", svc.calls);
console.log(registry);
```

```text
$ npx tsc -p .              # types: no output
$ node service.ts          # Node.js cannot parse the "@" syntax
SyntaxError: Invalid or unexpected token

$ npx tsx service.ts       # tsx 4.23 compiles the decorators
-> total(3, 1200)
<- total = 3600
3600
500 500 300 loads: 2
[ 'pricing:PriceService' ]
```

### Walkthrough

- A method decorator receives the original function `target` and the context `context` and returns a function that replaces the method. The type parameters `This`, `Args`, `R` in `logged` keep the signature: `svc.total(3, 1200)` is still checked as `(qty: number, priceCents: number) => number`. In the output the `->` and `<-` lines are printed by the wrapper and the number `3600` by the outer `console.log`.
- `memoized` creates a `Map` once at the time the decorator is applied and the wrapper uses it for each call. The output `500 500 300 loads: 2` shows: `"MUG-1"` was loaded once (the second call came from the cache), `"TEA"` the second time, so `calls` equals 2. But the cache is common to all instances of the class: if a second instance is created and `load("x")` is called with the same key, its field `calls` stays zero (`1 0` in the check) and the method does not run for it. For a per-instance cache the state is kept in a `WeakMap` by `this`.
- `service("pricing")` is a decorator factory: a function returning a decorator, which is why the notation has parentheses with an argument. A class decorator receives the constructor and `ClassDecoratorContext`; here it writes `pricing:PriceService` into `registry`. The decorator runs when the class is defined and not when an instance is created: the registry entry appears before the first `new PriceService()` (in the check: "decorating method" then "class defined" then "instance created").
- `tsc` needs no flags: standard decorators are supported out of the box (unlike the former "experimental" ones with `experimentalDecorators`). But Node.js 24 cannot parse `@` and running `node service.ts` ends with a `SyntaxError`; `tsx` or a build that turns decorators into ordinary code is needed.
- Typing protects the shape: `memoized` accepts a method with one parameter `string | number`; applying it to a method with two parameters (`total`) will not compile. This differs from untyped decorators where the error would appear only at run time.

## When to use what

| Need | Decorator | Note |
|---|---|---|
| a log, timing | method | wraps the call |
| a result cache | method | state is shared; per-instance — `WeakMap` |
| class registration | class | runs at definition |
| a permission check on a method | method | throw an error before the call |
| watching a field | `accessor` | intercepts reading and writing |
| parameters with an argument | factory `@dec(arg)` | a function returning a decorator |
| a method parameter | not supported | standard decorators do not know it |

Comparison: in C# and Java the analogue is attributes and annotations but they only store metadata and processing is done by a framework through reflection; a TypeScript decorator is an executable function. In Python decorators work the same way (`@functools.cache`) ([Python: decorators](../../../python/modules/10-decorators-and-closures/basics.en.md)). Frameworks like Angular and NestJS rely on decorators and metadata; application code more often uses ready ones than writes its own. The former "experimental" decorators (`experimentalDecorators`) work differently and are incompatible with standard ones.

## Try it yourself

1. Create two instances of a class with a method `@memoized load(k)` and call `load("x")` on both. What are the `calls` equal to?
2. Print `context.kind` in a decorator and execute `console.log` before and after the class definition. When does the decorator fire?
3. Run the file with a decorator with `node service.ts`. What happens?

<details>
<summary>Answers</summary>

1. `1 0`: the cache was created once for the method and not for an instance so the second instance got the result from the cache and its method did not run.
2. The line "decorating method" is printed right at the class definition — before "class defined" and before an instance is created.
3. `SyntaxError: Invalid or unexpected token` on the line with `@`: the built-in parsing in Node.js 24 does not support decorators.

</details>

## Summary

- A decorator is a function `(value, context) => replacement`; a method is replaced by a new function, a class by a new or the same constructor.
- Type parameters keep the signature of the decorated method.
- A decorator factory is a function returning a decorator; it is called in the notation `@dec(arg)`.
- A decorator runs at class definition; state inside it is common to all instances.
- Standard decorators need no `tsc` flags but do not run with the `node` command without a build.

**Next:** decorators define the behavior of classes while a noticeable contribution to compiler run time is made by the types themselves: how to measure and speed up checking large projects is in the module [Compiler performance](../20-compiler-performance/basics.en.md).

## Related materials

- [Overview](overview.en.md)
- [Advanced theory](advanced.en.md)
- [07 · Classes](../07-classes/overview.en.md)

## Sources

- [TypeScript 5.0: Decorators](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-5-0.html#decorators)
- [TypeScript Handbook: Decorators](https://www.typescriptlang.org/docs/handbook/decorators.html)
- [TC39: Decorators proposal](https://github.com/tc39/proposal-decorators)
