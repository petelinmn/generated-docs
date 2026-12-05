---
title: "Decorators: advanced"
lang: en
track: typescript
kind: module
doc: advanced
slug: 19-decorators
part: 3
tags: [typescript,decorators,class-decorators,method-decorators,accessor,decorator-metadata,ecmascript-decorators]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Decorators: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md). Version: TypeScript 7.0.2, Node.js 24.15.

## A field decorator

A field decorator receives `undefined` instead of a value and may return an initializer function: it takes the initial value and returns the final one:

```ts
function defaultValue<T>(value: T) {
  return function (_: undefined, context: ClassFieldDecoratorContext) {
    return function (this: unknown, initial: T | undefined): T {
      return initial ?? value;
    };
  };
}

class Cfg {
  @defaultValue(8080) port!: number;
  @defaultValue("localhost") host!: string;
}
const c = new Cfg();
console.log(c.host, c.port);
```

```text
localhost 8080
```

## accessor and auto-accessors

The `accessor` keyword creates a getter/setter pair with private storage for a field. The decorator receives `get` and `set` and may return its own, intercepting reads and writes:

```ts
function tracked<This, V>(
  target: ClassAccessorDecoratorTarget<This, V>,
  context: ClassAccessorDecoratorContext<This, V>,
): ClassAccessorDecoratorResult<This, V> {
  return {
    get(this: This) {
      return target.get.call(this);
    },
    set(this: This, value: V) {
      console.log(`set ${String(context.name)} =`, value);
      target.set.call(this, value);
    },
  };
}

class Store {
  @tracked accessor count = 0;
}
const s = new Store();
s.count = 5;
console.log(s.count);
```

```text
set count = 5
5
```

## addInitializer: code at instance creation

`context.addInitializer` registers a function that runs when each instance is created. A classic example is binding a method to `this` so it can be passed as a callback:

```ts
function bound<This extends object>(_: unknown, context: ClassMethodDecoratorContext<This>) {
  context.addInitializer(function (this: This) {
    (this as any)[context.name] = (this as any)[context.name].bind(this);
  });
}

class Counter {
  value = 42;
  @bound read() {
    return this.value;
  }
}
const read = new Counter().read;           // detached from the instance
console.log(read());
```

```text
42
```

## Order of evaluation and application

Decorator expressions are evaluated top to bottom (like ordinary calls), but applied bottom to top — the decorator closest to the element runs first:

```ts
const make = (n: string) => (_t: unknown, ctx: { name: string | symbol }) => {
  console.log("apply", n, String(ctx.name));
};
function factory(n: string) {
  console.log("factory", n);
  return make(n);
}

class X {
  @factory("A") @factory("B") m() {}
}
```

```text
factory A
factory B
apply B m
apply A m
```

## Metadata

`context.metadata` is an object shared by all decorators of one class. It can be read as `Class[Symbol.metadata]`: that is how frameworks collect, for example, routes. In Node.js 24 the symbol `Symbol.metadata` may be missing, so a simple polyfill is added in the example; for the types `lib: esnext.decorators` is needed:

```ts
(Symbol as any).metadata ??= Symbol("Symbol.metadata");   // a polyfill for runtimes without Symbol.metadata

function route(method: string) {
  return (_: unknown, context: ClassMethodDecoratorContext) => {
    context.metadata[String(context.name)] = method;
  };
}

class Api {
  @route("GET") list() {}
  @route("POST") create() {}
}
console.log((Api as any)[Symbol.metadata]);
```

```text
[Object: null prototype] { list: 'GET', create: 'POST' }
```

## Experimental decorators

The `experimentalDecorators` option turns on the old mechanism — different signatures (`target`, `key`, `descriptor`) and support for parameters. It is incompatible with the standard one: a decorator is written for one of them.

```ts
function legacy(target: any, key: string, desc: PropertyDescriptor) {
  console.log("legacy", key);
}

class L {
  @legacy m() {}
}
```

```text
legacy m
```

## Common mistakes

- **A decorator of the "wrong kind"** — a method decorator on a field (a compiler error).
- **Method parameters** — standard decorators do not support them.
- **Mixing up the order** — evaluated top to bottom, applied bottom to top.
- **`this` in a decorated method** — wrap with a function with an explicit `this` and keep types through the `This`/`Args` parameters.
- **Mixing standard and experimental decorators** in one project.

## Related materials

- [Basic theory](basics.en.md)
- [Expert theory](expert.en.md)
- [07 · Classes](../07-classes/overview.en.md)

## Sources

- [TypeScript 5.0: Decorators](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-5-0.html#decorators)
- [TypeScript 5.2: Decorator Metadata](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-5-2.html#decorator-metadata)
- [TSConfig: experimentalDecorators](https://www.typescriptlang.org/tsconfig/#experimentalDecorators)
