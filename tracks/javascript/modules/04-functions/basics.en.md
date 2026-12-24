---
title: "Functions: basics"
lang: en
track: javascript
kind: module
doc: basics
slug: 04-functions
part: 1
tags: [functions, arrow-functions, parameters, return, this, recursion, callbacks]
versions: "ECMAScript 2025+, Node.js 24.15 LTS"
status: draft
updated: 2026-11-23
---

# Functions: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [02 · Types and values](../02-types-and-values/overview.en.md), [03 · Variables and scopes](../03-scopes-and-hoisting/overview.en.md) · **Time:** ~2.5 h

All examples were run on Node.js 24.15 in an ES module file (strict mode).

## What this module is about

A function is the main building block of JavaScript: calculations, handlers and modules are assembled from functions. The module shows three forms of functions, parameters and defaults, returning a value, the behaviour of `this` and passing functions as values. From [module 03](../03-scopes-and-hoisting/basics.en.md) it is known that a function sees the variables of outer scopes; here this ability is used to calculate an order price.

By the end of the module the reader can:

- declare functions in three ways and choose the suitable one;
- use default values, parameter destructuring and `...rest`;
- pass and return functions;
- predict the value of `this` and fix a lost context through `bind` or an arrow function.

## Why it matters

A function is the main unit of code in JavaScript: event handlers, callbacks, modules and classes are built on it. The details of calling and `this` are the most frequent source of confusion.

## Three forms of functions

```js
function decl(a, b) { return a + b; }                       // a declaration
const expr = function (a, b) { return a + b; };             // a function expression
const named = function fact(n) { return n <= 1 ? 1 : n * fact(n - 1); };
const arrow = (a, b) => a + b;                              // an arrow function
console.log(decl.name, expr.name, named.name, arrow.name, decl.length, ((a, b = 1, ...c) => {}).length);
try { fact(3) } catch (e) { console.log(e.name + ': ' + e.message) }
```

```text
decl expr fact arrow 2 1
ReferenceError: fact is not defined
```

- A **declaration** is hoisted entirely: it can be called before the declaration line ([module 03](../03-scopes-and-hoisting/basics.en.md#hoisting)).
- An **expression** and an **arrow** are ordinary values assigned to a variable; only the variable is hoisted (with the value `undefined`).
- The `name` property comes from the variable's name or from the expression's name (`fact`). The name of a function expression is visible only inside it, so outside `fact` is not defined.
- `length` is the number of parameters before the first default value or `...rest`.
- An arrow with a single expression returns its value without `return`: `(a, b) => a + b`.

## Parameters and arguments

```js
function decl(a, b) { return a + b; }
console.log(decl(1), decl(1, 2, 3), decl('a', 'b'));
```

```text
NaN 3 ab
```

JavaScript does not check the number of arguments: extra ones are ignored, missing ones are `undefined` (so `1 + undefined` is `NaN`).

### Default values

```js
function dflt(a, b = a * 2, c = (() => 'lazy')()) { return [a, b, c]; }
console.log(dflt(1), dflt(1, undefined), dflt(1, null), dflt(1, 5));
let n = 0; const f = (a = ++n) => a;
console.log(f(), f(), f(10), n);
```

```text
[ 1, 2, 'lazy' ] [ 1, 2, 'lazy' ] [ 1, null, 'lazy' ] [ 1, 5, 'lazy' ]
1 2 10 2
```

- A default is substituted only for `undefined`; `null` stays `null`.
- It is evaluated **anew on every call** (`f()` gave `1`, then `2`) and only if the argument is not passed (`f(10)` did not increase `n`).
- A default can use previous parameters (`b = a * 2`).

### Rest parameters and `arguments`

```js
function rest(first, ...others) { return [first, others, arguments.length]; }
function args() { return [arguments.length, Array.isArray(arguments), typeof arguments, [...arguments]]; }
console.log(rest(1, 2, 3), rest(), args('a', 'b'));
```

```text
[ 1, [ 2, 3 ], 3 ] [ undefined, [], 0 ] [ 2, false, 'object', [ 'a', 'b' ] ]
```

- `...others` collects the rest into a **real array** (`[2, 3]`); with no arguments it is an empty array.
- `arguments` is an array-like object: it has `length` but no array methods (`Array.isArray` is `false`). In new code use `...rest`. An arrow function has no `arguments` of its own: inside an ordinary function it sees the outer function's `arguments` (in the experiment `outer('outerArg')` returned `'outerArg'`), and at the top level of a module `arguments` is not defined.

## Returning a value

A function without `return` returns `undefined`. Be careful with a line break:

```js
function noret() {}
function asi() { return
  42 }
console.log(noret(), asi());
```

```text
undefined undefined
```

After `return` a `;` is inserted automatically (ASI), so `42` is unreachable code. Start the returned expression on the same line: `return 42`, `return (` for multiline ones.

## this: the basics

In an ordinary function `this` is determined by **how it is called**:

```js
const obj = {
  name: 'obj',
  m() { return this?.name; },
  arrow: () => typeof this,
  nested() { return [1].map(() => this.name); },
  nestedFn() { return [1].map(function () { return this; }); },
};
console.log(obj.m(), obj.arrow(), obj.nested(), obj.nestedFn());
const detached = obj.m;
console.log(detached());
function strictThis() { return this; }
console.log(strictThis());
```

```text
obj undefined [ 'obj' ] [ undefined ]
undefined
undefined
```

- **A method call** `obj.m()` — `this` is `obj`.
- **An arrow** takes `this` from the surrounding code: in `nested` inside `map` it sees the method's `this` (`'obj'`), while at the top level of a module `this` is `undefined` (so `obj.arrow()` returned `'undefined'`).
- **An ordinary function inside `map`** (`nestedFn`) is called without an object: `this` is `undefined`.
- **A detached method** (`const detached = obj.m; detached()`) lost its object: `this?.name` returned `undefined`. Without `?.` there would be a `Cannot read properties of undefined` error.
- A plain call `strictThis()` in strict mode — `this` is `undefined` (in sloppy mode — the global object).

`call`, `apply` and `bind` set `this` explicitly — they are covered in the [advanced theory](advanced.en.md#call-apply-and-bind).

## Functions as values

A function can be passed as an argument (a callback) and returned:

```js
console.log([1, 2, 3].map(n => n * 2), ['1', '2', '3'].map(parseInt), ['1', '2', '3'].map(Number));
const compose = (...fs) => x => fs.reduceRight((v, f) => f(v), x);
console.log(compose(x => x + 1, x => x * 2)(5));
```

```text
[ 2, 4, 6 ] [ 1, NaN, NaN ] [ 1, 2, 3 ]
11
```

- `['1','2','3'].map(parseInt)` gives `[1, NaN, NaN]`: `map` passes three arguments to the function (the value, the index, the array), and `parseInt` takes the index as the radix. Wrap it: `.map(s => parseInt(s, 10))` or use `Number`.
- `compose` returns a new function that applies the passed ones from right to left: `5 * 2 + 1 = 11`.

## Recursion and the stack

```js
const depth = (n) => depth(n + 1);
try { depth(0) } catch (e) { console.log(e.name + ': ' + e.message) }
```

```text
RangeError: Maximum call stack size exceeded
```

Each call takes space on the call stack. Infinite or too deep recursion ends with a `RangeError`. For large depths use a loop or an explicit stack.

## An analogy: a recipe and a cook

A function is a recipe: a list of ingredients (parameters), steps and the finished dish (the return value). A recipe can be handed to another cook, put in a book or returned from another recipe: functions in JavaScript are ordinary values. `this` is "whose kitchen it is now": for a method it is determined by who called the recipe (`cart.describe()` is the kitchen of `cart`), while an arrow function has no kitchen of its own and uses the kitchen of the place where it is written.

```mermaid
flowchart LR
    A["applyAll(2000, ['tenOff','fixed5'])"] --> R1["rules.tenOff: 2000 to 1800"]
    R1 --> R2["rules.fixed5: 1800 to 1300"]
    R2 --> O["1300"]
```

## A scenario: calculating a price with discount rules

The file `pricing.js` calculates a price with tax and discount, adds numbers through `...rest`, applies a chain of rule functions, creates a rule with a "factory" and shows what happens to `this` of a method detached from its object. It runs as an ES module (`"type": "module"`):

```js
// Functions: parameters, defaults, rest, callbacks, this.
function price(net, { taxRate = 0.2, discount = 0 } = {}) {
  return Math.round(net * (1 - discount) * (1 + taxRate));
}
console.log(price(1000), price(1000, { discount: 0.1 }), price(1000, { taxRate: 0 }));

// rest and spread
const sum = (...nums) => nums.reduce((a, b) => a + b, 0);
console.log(sum(), sum(1, 2, 3), sum(...[10, 20]));

// functions are values: pass a rule to another function
const rules = {
  none: (p) => p,
  tenOff: (p) => p * 0.9,
  fixed5: (p) => Math.max(0, p - 500),
};
function applyAll(p, names) {
  return names.reduce((acc, n) => rules[n](acc), p);
}
console.log(applyAll(2000, ['tenOff', 'fixed5']), applyAll(2000, []));

// a function that returns a function
const makeRule = (percent) => (p) => p * (1 - percent / 100);
console.log(makeRule(25)(2000));

// this: method vs detached function vs arrow
const cart = {
  owner: 'ann',
  items: [100, 200],
  describe() { return `${this.owner}: ${this.items.length} items`; },
  describeArrow: () => typeof this,
  delayed() { return [1].map(() => this.owner); },
};
console.log(cart.describe(), '|', cart.describeArrow(), '|', cart.delayed());
const detached = cart.describe;
try { console.log(detached()); } catch (e) { console.log(e.name + ':', e.message); }
console.log(detached.call({ owner: 'bob', items: [] }), '|', cart.describe.bind({ owner: 'eve', items: [1] })());

// a default parameter is evaluated on every call
let calls = 0;
const stamp = (id, at = ++calls) => `${id}#${at}`;
console.log(stamp('a'), stamp('b'), stamp('c', 99), calls);

// arguments count and no return value
function noReturn(x) { x * 2; }
console.log(noReturn(2), price.length, sum.length, (function (a, b = 1, c) {}).length);

// recursion depth
function depth(n) { return n === 0 ? 0 : 1 + depth(n - 1); }
console.log(depth(1000));
try { depth(1e6); } catch (e) { console.log(e.name + ':', e.message); }
```

```text
1200 1080 1000
0 6 30
1300 2000
1500
ann: 2 items | undefined | [ 'ann' ]
TypeError: Cannot read properties of undefined (reading 'owner')
bob: 0 items | eve: 1 items
a#1 b#2 c#99 2
undefined 1 0 1
1000
RangeError: Maximum call stack size exceeded
```

### Walkthrough

- The function `price` takes one object with optional fields: `{ taxRate = 0.2, discount = 0 } = {}`. Defaults are substituted when the field is absent (or equals `undefined`), and `= {}` allows calling the function without the second argument at all: `price(1000)` gives `1200`. Named parameters in an object read better than three positional numbers.
- `sum = (...nums) => ...` gathers all arguments into an array: `sum()` gives `0`, `sum(...[10, 20])` unfolds the array back into arguments. `sum.length` equals `0`: the `length` property does not count the rest parameter, and for `function (a, b = 1, c)` it equals `1` — counting stops at the first parameter with a default.
- Discount rules are stored in an object as function values, and `applyAll` folds the chain: `2000 → 1800 → 1300`. Adding a new rule is one line in `rules`, with no change to `applyAll`. `makeRule(25)` returns a new function that remembered `25` (a closure).
- `cart.describe()` returned `ann: 2 items`: with a call `object.method()` `this` equals the object to the left of the dot. The arrow function `describeArrow` has no `this` of its own and takes it from the environment (at module top level it is `undefined`), so arrows do not suit object methods. Inside `delayed` an arrow within `map` is on the contrary convenient: it keeps the method's `this` and finds `owner`.
- `const detached = cart.describe; detached()` loses the object: in strict mode (an ES module) `this` equals `undefined`, hence `Cannot read properties of undefined (reading 'owner')`. The fixes: `detached.call(obj)` and `describe.bind(obj)()` substitute the right `this` explicitly.
- A default value is evaluated on every call: `at = ++calls` increments the counter only when the argument is not passed (`calls` equals `2` after three calls, one of which passed `99`). A function without `return` returns `undefined`. `depth(1000)` works, while `depth(1e6)` exhausts the call stack and throws `RangeError: Maximum call stack size exceeded`: every call has a depth limit.

## When to use what

| Task | Solution | Why |
|---|---|---|
| a named utility | a `function` declaration | hoisted, the name appears in the stack |
| a short callback | an arrow function | has no `this` of its own |
| an object method | the shorthand `m() {}` | `this` points to the object |
| many optional parameters | one object with destructuring | a readable call |
| an unknown number of arguments | `...rest` | a real array |
| fix the context | `bind`, an arrow | do not lose `this` |
| very deep recursion | a loop | the stack is limited |

Comparison: in Python default values are evaluated once when the function is defined (a mutable default is a known trap), while in JavaScript on every call ([Python: functions](../../../python/modules/03-control-flow-and-functions/basics.en.md)). In C# methods are firmly bound to an instance, so `this` cannot be lost; in JavaScript a method is an ordinary value and binding is determined by the call. [Classes](../06-classes/basics.en.md) and TypeScript (`noImplicitThis`) reduce the risk of such a mistake.

## Try it yourself

1. What will `price(1000, { discount: 1 })` and `price(1000, undefined)` return?
2. Replace the method `describe() {...}` with an arrow function with the same body. What changes in `cart.describe()`?
3. Pass `cart.describe` to `setTimeout(cart.describe, 0)`. What will `this` be?

<details>
<summary>Answers</summary>

1. The first call gives `0`: a 100% discount zeroes the price. The second gives `1200`: `undefined` instead of the second argument triggers the default `{}`.
2. The arrow takes `this` from the module environment (`undefined`) and the call throws `TypeError: Cannot read properties of undefined (reading 'owner')`.
3. The timer calls the function without the object, so `this` is lost (in Node.js it is the timer object, which has no `owner`). `cart.describe.bind(cart)` or an arrow `() => cart.describe()` is needed.

</details>

## Beginner mistakes

- ❌ Losing `this` of a method passed as a callback → ✅ an arrow wrapper or `bind`.
- ❌ `['1','2','3'].map(parseInt)` → ✅ `.map(Number)` or `s => parseInt(s, 10)`.
- ❌ A line break after `return` → ✅ the value on the same line.
- ❌ Expecting the number of arguments to be checked → ✅ check it yourself or use defaults.
- ❌ Using `arguments` in new code → ✅ `...rest`.
- ❌ An arrow as a method that needs the object's `this` → ✅ the shorthand method `m() {}`.

## Summary

- Functions come as a declaration, an expression and an arrow; a declaration hoists entirely.
- Parameters can have defaults, be destructured and gathered through `...rest`.
- Functions are values: they are passed, stored in objects and returned from other functions (closures).
- `this` is determined by the call: `obj.method()`, `call`, `bind`; an arrow has no `this` of its own.
- A function without `return` returns `undefined`; recursion depth is limited by the call stack.

**Next:** in the scenario the object `cart` and the options object were created with literals. What objects are, how their properties and the prototype chain work is explained by [module 05](../05-objects-and-prototypes/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md) — `call`/`apply`/`bind`, constructors, `new.target`
- Next module: [05 · Objects and prototypes](../05-objects-and-prototypes/overview.en.md)
- Earlier: [03 · Variables and scopes](../03-scopes-and-hoisting/overview.en.md) (closures)

## Sources

- [MDN: Functions](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Guide/Functions)
- [MDN: Arrow function expressions](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Functions/Arrow_functions)
- [MDN: Default parameters](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Functions/Default_parameters)
- [MDN: Rest parameters](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Functions/rest_parameters)
- [MDN: this](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Operators/this)
