---
title: "Exercises: decorators"
lang: en
track: typescript
kind: module
doc: exercises
slug: 19-decorators
part: 3
tags: [typescript,decorators,class-decorators,method-decorators,accessor,decorator-metadata,ecmascript-decorators]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Exercises: decorators

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were checked with TypeScript 7.0.2 on Node.js 24.

## 1. 🟢 A call log

**Task:** write a method decorator that prints `call name(arguments)` and apply it to `add`.

**Expected result:** `call add(1, 2)` and `3`.

<details><summary>Hint</summary>

return a new function with `this`.

</details>

<details><summary>Solution</summary>

```ts
function logged<This, Args extends unknown[], R>(
  target: (this: This, ...args: Args) => R,
  context: ClassMethodDecoratorContext<This, (this: This, ...args: Args) => R>,
) {
  return function (this: This, ...args: Args): R {
    console.log(`call ${String(context.name)}(${args.join(", ")})`);
    return target.call(this, ...args);
  };
}

class Calc {
  @logged add(a: number, b: number): number {
    return a + b;
  }
}
console.log(new Calc().add(1, 2));
```

```text
call add(1, 2)
3
```

</details>

## 2. 🟡 Binding this

**Task:** make a `bound` decorator so that a method can be passed as a callback.

**Expected result:** `42`.

<details><summary>Hint</summary>

`context.addInitializer` and `bind`.

</details>

<details><summary>Solution</summary>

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
const read = new Counter().read;
console.log(read());
```

```text
42
```

</details>

## 3. 🔴 Intercepting writes

**Task:** using `accessor` and a decorator print `set count = …` on writes.

**Expected result:** `set count = 5` and `5`.

<details><summary>Hint</summary>

return `{ get, set }` from the decorator.

</details>

<details><summary>Solution</summary>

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

</details>
