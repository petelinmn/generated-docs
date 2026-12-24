---
title: "Closures and functional style: basics"
lang: en
track: javascript
kind: module
doc: basics
slug: 10-closures-and-functional
part: 2
tags: [closure, factory, private-state, iife, lexical-scope]
versions: "ECMAScript 2025+, Node.js 24.15 LTS"
status: draft
updated: 2026-12-24
---

# Closures and functional style: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [03 · Variables and scopes](../03-scopes-and-hoisting/overview.en.md), [04 · Functions](../04-functions/overview.en.md) · **Time:** ~2 h

All examples were run on Node.js 24.15.

## What this module is about

A closure is a function together with the variables of the scope in which it was created. Counters, caches, factories and all functional composition are built on this mechanism. The module shows how closures keep state, how "capturing a variable" differs from "capturing a value" and how calculation rules are assembled from small functions. The basis is variable visibility from [module 03](../03-scopes-and-hoisting/basics.en.md) and functions as values from [module 04](../04-functions/basics.en.md); module 09 showed that state can be hidden in a module, while here it is hidden in a function.

By the end of the module the reader can:

- explain that a closure keeps the variable, not its value at the moment of creation;
- write factories with private state: a counter, `once`, a cache;
- assemble chains through `pipe` and apply currying;
- update data without changing the original (immutability).

## Why it matters

Closures let you keep state inside a function and not expose it: counters, caches, settings, event handlers. Without them you would need global variables or a class for every small thing.

## What a closure is

A function in JavaScript remembers the scope in which it was created ([module 03](../03-scopes-and-hoisting/basics.en.md)). Called later, even elsewhere, it still sees those variables:

```js
function makeCounter() { let n = 0; return { inc: () => ++n, get: () => n }; }
const c1 = makeCounter(), c2 = makeCounter();
c1.inc(); c1.inc(); c2.inc();
console.log(c1.get(), c2.get());
```

```text
2 1
```

- Every call of `makeCounter` creates a **new** variable `n`, so the counters are independent.
- `n` is not accessible from outside: it can be changed only through `inc`. That is private state.

## A closure keeps the variable, not the value

Two functions created in the same call share one variable; changes are visible at once:

```js
function pair() { let v = 0; return [() => v++, () => v]; }
const [up, read] = pair(); up(); up(); console.log(read());

let x = 1; const getX = () => x; x = 2; console.log(getX());
```

```text
2
2
```

`getX` returned `2`, not `1`: it reads the variable at call time.

## Closures in a loop

With `var` there is one variable for the whole loop, with `let` a new one per iteration (details — [module 03](../03-scopes-and-hoisting/basics.en.md#a-closure-in-a-loop-var-and-let)):

```js
const fs = [];
for (var i = 0; i < 3; i++) fs.push(() => i);
console.log(fs.map(f => f()));
const gs = [];
for (let j = 0; j < 3; j++) gs.push(() => j);
console.log(gs.map(f => f()));
```

```text
[ 3, 3, 3 ]
[ 0, 1, 2 ]
```

## Factories and private state

A factory function returns an object or a function and hides the data:

```js
const bank = (() => { let balance = 100; return { deposit(x) { balance += x; return balance; } }; })();
console.log(bank.deposit(50), bank.balance);
```

```text
150 undefined
```

- Parentheses around a function and an immediate call `()` make an **IIFE** (immediately invoked function expression): it creates a scope and runs at once.
- `bank.balance` is `undefined`: the variable is not accessible from outside.
- For state with several methods a [class](../06-classes/overview.en.md) with `#` fields is often more convenient; a closure is simpler when there are one or two methods.

## Functions as values

A function can be passed and returned — the basis of the functional style:

```js
const not = f => (...a) => !f(...a);
console.log([1, 2, 3, 4].filter(not(n => n % 2)));
```

```text
[ 2, 4 ]
```

`not` takes a function and returns a new one — a **higher-order function**. More on the [next level](advanced.en.md).

## An analogy: a backpack on the function's back

Each function carries a "backpack" with references to the variables of the place where it was born. Wherever it is carried, it opens the backpack and takes what it needs. The backpack holds not photographs of values but references to the "boxes" with the variables themselves, so if someone changed a box's contents the function will see the new ones. Each call of a factory has its own set of boxes, so counters are independent.

```mermaid
flowchart LR
    F["pipe(percentOff(20), minusFixed(500), round)"] --> A["3000"]
    A -->|"percentOff 20"| B["2400"]
    B -->|"minusFixed 500"| C["1900"]
    C -->|"round"| D["1900"]
```

## A scenario: price rules from small functions and a tax cache

A price rule is a composition of the functions `percentOff(20)`, `minusFixed(500)` and `round` glued by the function `pipe`. Then the same techniques are applied to a tax cache by country (`memoize`), a call "only once" (`once`), counters, currying and updating an order without changing the original. The file `rules.js`:

```js
// Closures and functional style: price rules built from small functions.
const pipe = (...fns) => (x) => fns.reduce((acc, f) => f(acc), x);
const percentOff = (p) => (price) => price * (1 - p / 100);
const minusFixed = (c) => (price) => Math.max(0, price - c);
const round = (price) => Math.round(price);

const blackFriday = pipe(percentOff(20), minusFixed(500), round);
console.log(blackFriday(3000), blackFriday(400), pipe()(7));

// memoize: the cache lives in the closure, invisible from outside
function memoize(fn) {
  const cache = new Map();
  return (key) => {
    if (cache.has(key)) return { value: cache.get(key), hit: true };
    const value = fn(key);
    cache.set(key, value);
    return { value, hit: false };
  };
}
let calls = 0;
const taxFor = memoize((country) => { calls++; return { DE: 0.19, FR: 0.2 }[country] ?? 0; });
console.log(taxFor('DE'), taxFor('DE'), taxFor('FR'), 'real calls:', calls);

// once: private state hides whether the function has already run
const once = (fn) => { let done = false, result; return (...a) => (done ? result : ((done = true), (result = fn(...a)))); };
const init = once(() => { console.log('init runs'); return 42; });
console.log(init(), init());

// the closure keeps the VARIABLE: a stale value vs a fresh one
let discount = 10;
const frozenAtCreation = ((d) => (p) => p - d)(discount);
const readsVariable = (p) => p - discount;
discount = 50;
console.log(frozenAtCreation(100), readsVariable(100));

// private counter with two independent instances
function makeCounter(step = 1) { let n = 0; return { next: () => (n += step), reset: () => { n = 0; } }; }
const a = makeCounter(), b = makeCounter(10);
a.next(); a.next(); b.next();
console.log(a.next(), b.next(), a.n);

// currying and partial application
const curry = (fn) => function c(...args) { return args.length >= fn.length ? fn(...args) : (...more) => c(...args, ...more); };
const addTax = curry((rate, price) => Math.round(price * (1 + rate)));
console.log(addTax(0.2)(1000), addTax(0.2, 1000), [100, 200].map(addTax(0.1)));

// immutability: update without changing the original
const order = Object.freeze({ id: 1, lines: Object.freeze([{ sku: 'A', qty: 1 }]) });
const updated = { ...order, lines: [...order.lines, { sku: 'B', qty: 2 }] };
console.log(order.lines.length, updated.lines.length, order === updated);
```

```text
1900 0 7
{ value: 0.19, hit: false } { value: 0.19, hit: true } { value: 0.2, hit: false } real calls: 2
init runs
42 42
90 50
3 20 undefined
1200 1200 [ 110, 220 ]
1 2 false
```

### Walkthrough

- `percentOff(20)` returns a new function that remembers `20` — this is a closure. `pipe` keeps a list of functions and passes a value through them: `3000 → 2400 → 1900`, while for `400` the result runs into `Math.max(0, …)` and equals `0`. `pipe()` with no functions returns the original value (`7`). Each rule is checked separately and the combination is assembled in one line.
- In `memoize` the dictionary `cache` is created once per `memoize` call and is not accessible from outside. The second call `taxFor('DE')` returned `hit: true` and the real function was called only twice (`DE` and `FR`). The cache key is a single argument; several arguments need a composite key (for example `JSON.stringify`). Pure functions are worth caching: the result depends only on the argument.
- `once` keeps the flag `done` and the result in a closure: `init()` ran the body once (`init runs` printed a single time) and the second call returned the saved `42`.
- The key difference: `frozenAtCreation` was created through a function to which the value of `discount` was passed (the parameter `d` became a copy of `10`), so after `discount = 50` it computes `100 - 10 = 90`. `readsVariable` reads the outer variable on every call and computes `100 - 50 = 50`. A closure keeps the variable; to fix a value, copy it into a parameter or a constant.
- The counters `a` and `b` are independent: each has its own `n` and `a.n` is `undefined` because the variable is inaccessible from outside. The curried `addTax` takes arguments in parts: `addTax(0.2)(1000)` and `addTax(0.2, 1000)` give `1200`, and `addTax(0.1)` is passed to `map` as a ready function of one argument (partial application).
- Immutability: `Object.freeze` protects an object (shallowly) and the new state is assembled by copying: `updated` has two lines while `order` stays with one (`order === updated` is false). This style makes debugging easier because the value a function received cannot be changed behind its back.

## Closures and memory

A closure holds in memory the whole environment it refers to: while the function lives, its variables live too. For small counters this does not matter, but a cache in a closure grows as long as the program runs, and a handler that keeps a reference to a large object prevents the garbage collector from freeing it. So long-lived caches get a size limit and unneeded handlers are removed. More about leaks is in [module 19](../19-performance-and-memory/overview.en.md).

## When the functional style gets in the way

Chains of small functions read well while each one is simple. If a `pipe` contains ten steps with side effects and a mistake in the middle gives `NaN` at the output, it is hard to find the step: then named intermediate variables and an ordinary loop help. Currying is justified for settings (`addTax(0.2)`), not for every function in a row, and side effects (writing a file, a network request) are better kept at the edges of the program while calculations stay pure.

## When to use what

| Task | Solution | Why |
|---|---|---|
| private state with one or two methods | a closure (a factory) | simpler than a class |
| state with many methods | a class with `#` | more readable ([module 06](../06-classes/basics.en.md)) |
| save a computation result | `memoize` for pure functions | once per argument |
| run once | `once` | a flag in a closure |
| a chain of transformations | `pipe` | left-to-right order |
| a ready function from a general one | currying, `bind` | partial application |
| data that must not be spoiled | copying and `Object.freeze` | predictability |

Comparison: in C# the analogue is lambdas capturing local variables and `Func` delegates; in Python closures work the same way but assigning to an outer variable needs `nonlocal` ([Python: functions](../../../python/modules/03-control-flow-and-functions/basics.en.md)). A cache in a closure is never cleaned by itself: long-lived services need a size limit or a `WeakMap` ([module 19](../19-performance-and-memory/overview.en.md)).

## Try it yourself

1. What will `pipe(round, percentOff(10))(1005.4)` print?
2. How to change `memoize` so that the cache does not grow indefinitely?
3. Why does `once` check the flag `done` rather than the value `result` itself?

<details>
<summary>Answers</summary>

1. First `round` gives `1005`, then `percentOff(10)` gives `904.5`: the order of functions in `pipe` matters.
2. Limit the size (delete the oldest entry, `cache.keys().next().value`) or keep values in a `WeakMap` if the keys are objects.
3. In the given `once` the second call correctly returns `0` because the flag `done` is checked, not the result; a version `result ?? fn()` or `result || fn()` would be wrong and repeat the computation for `0`.

</details>

## Beginner mistakes

- ❌ Expecting a copy of a value instead of a reference to a variable → ✅ remember that a closure sees changes.
- ❌ Creating functions in a loop with `var` → ✅ `let`.
- ❌ Assuming two calls of a factory share state → ✅ each has its own.
- ❌ Creating a class for one hidden value → ✅ a closure.
- ❌ Trying to read a "private" variable from outside → ✅ provide a getter function.

## Summary

- A closure is a function plus references to the variables of its creation scope; each factory creates a new set of variables.
- A closure keeps the variable, not its value; to fix a value it is copied into a parameter.
- Private state in a closure is an alternative to a class for small cases.
- `pipe`, currying and partial application assemble complex rules from simple functions.
- Immutable updates (copying, `Object.freeze`) make code predictable.

**Next:** in the scenario `pipe` iterates an array of functions and `memoize` iterates dictionary keys. How the iteration protocol itself works and how to write your own sequences is explained by [module 11](../11-iterators-and-generators/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md) — currying, composition, memoization, immutability
- Earlier: [04 · Functions](../04-functions/advanced.en.md#closures-independent-state)

## Sources

- [MDN: Closures](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Guide/Closures)
- [MDN: IIFE](https://developer.mozilla.org/en-US/docs/Glossary/IIFE)
- [MDN: Functions — scope and the function stack](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Guide/Functions#function_scope)
