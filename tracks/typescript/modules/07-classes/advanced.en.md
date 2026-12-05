---
title: "Classes: advanced"
lang: en
track: typescript
kind: module
doc: advanced
slug: 07-classes
part: 1
tags: [typescript,classes,access-modifiers,abstract,implements,private-fields,mixin]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Classes: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md). The examples were checked with `tsc --strict` and run on Node.js 24.15.

## private and #private

```ts
class Counter {
  #count = 0;                    // a real private field: enforced at runtime
  inc() { return ++this.#count; }
  static isCounter(x: unknown): x is Counter {
    return typeof x === "object" && x !== null && #count in x;
  }
}
const c = new Counter();
c.inc();
console.log(c.inc(), Counter.isCounter(c), Counter.isCounter({}), Object.keys(c));
```

```text
2 true false []
```

The field `#count` is unreachable even through `Object.keys`, and the check `#count in x` works as a reliable type guard. The TypeScript `private` modifier disappears at compilation:

```ts
class A {
  private secret = "s3";
}
const a = new A();
console.log((a as any).secret, Object.keys(a));      // TypeScript private is erased: reachable at runtime
```

```text
s3 [ 'secret' ]
```

If privacy is needed at runtime, use `#field`.

## override and noImplicitOverride

```ts
class Base { greet() { return "base"; } }
class Child extends Base {
  override greet() { return "child"; }
  override missing() { return 1; }
}
```

```text
snippet.ts(4,12): error TS4113: This member cannot have an 'override' modifier because it is not declared in the base class 'Base'.
```

With the `noImplicitOverride` option every override must be marked `override`, and `override` over a non-existent base class member is an error.

## The this type and call chains

```ts
class Builder {
  private parts: string[] = [];
  add(p: string): this {            // returns the type of the actual subclass
    this.parts.push(p);
    return this;
  }
  build() { return this.parts.join(" "); }
}
class HtmlBuilder extends Builder {
  tag(t: string): this { return this.add(`<${t}>`); }
}
console.log(new HtmlBuilder().tag("b").add("hi").build());
```

```text
<b> hi
```

## Structural typing of classes

```ts
class Point { constructor(public x: number, public y: number) {} }
class Vec { constructor(public x: number, public y: number) {} }
const p: Point = new Vec(1, 2);        // structural typing: different classes, same shape
console.log(p);

class A { private v = 1; }
class B { private v = 1; }
const a: A = new B();
```

```text
snippet.ts(8,7): error TS2322: Type 'B' is not assignable to type 'A'.
  Types have separate declarations of a private property 'v'.
```

Classes with the same public shape are interchangeable, but a `private`/`protected` member makes the type nominal: only the class that declared the member is compatible.

## Mixins

```ts
type Ctor<T = {}> = new (...args: any[]) => T;

function Timestamped<TBase extends Ctor>(Base: TBase) {
  return class extends Base {
    createdAt = new Date(0);
  };
}
class User { constructor(public name: string) {} }
const TimestampedUser = Timestamped(User);
const u = new TimestampedUser("Ann");
console.log(u.name, u.createdAt.getTime());
```

```text
Ann 0
```

A mixin is a function that takes a constructor and returns an extended class; the constructor type is described by `new (...args: any[]) => T`.

## Initialization order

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

Fields are initialized in declaration order, and a subclass after the base constructor finishes: a method called in the base constructor sees not-yet-set subclass fields.

## Definite assignment and binding this

```ts
class Lazy {
  value!: string;                     // definite assignment: "trust me", set later
  init() { this.value = "ready"; }
}
const l = new Lazy();
console.log(l.value);                 // undefined before init
l.init();
console.log(l.value);
```

```text
undefined
ready
```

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

The `!` operator ("definite assignment") tells the compiler the field will be set; it performs no check. An arrow property binds `this` to the instance, a method does not.

## Related materials

- [Basics](basics.en.md) · [Expert theory](expert.en.md)
- [19 · Decorators](../19-decorators/overview.en.md)
- [17 · Type system internals](../17-type-system-internals/overview.en.md)

## Sources

- [TypeScript Handbook: Classes — Member Visibility](https://www.typescriptlang.org/docs/handbook/2/classes.html#member-visibility)
- [TypeScript: noImplicitOverride](https://www.typescriptlang.org/tsconfig/#noImplicitOverride)
- [TypeScript Handbook: Mixins](https://www.typescriptlang.org/docs/handbook/mixins.html)
