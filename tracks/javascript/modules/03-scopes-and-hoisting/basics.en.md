---
title: "Variables and scopes: basics"
lang: en
track: javascript
kind: module
doc: basics
slug: 03-scopes-and-hoisting
part: 1
tags: [let, const, var, hoisting, tdz, block-scope, closure, shadowing]
versions: "ECMAScript 2025+, Node.js 24.15 LTS"
status: draft
updated: 2026-11-23
---

# Variables and scopes: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [01 · Environment and tools](../01-environment/overview.en.md), [02 · Types and values](../02-types-and-values/overview.en.md) · **Time:** ~2 h

All examples were run on Node.js 24.15 in an ES module file (strict mode).

## What this module is about

A variable should live exactly where it is needed: a scope that is too wide gives accidental name clashes, one that is too narrow gives "not defined" errors. The module explains `let`, `const` and `var`, scopes, hoisting and the temporal dead zone. From [module 02](../02-types-and-values/basics.en.md) it is known that values are primitives and objects; here it turns out how to keep them in named variables and who sees them.

By the end of the module the reader can:

- choose between `const`, `let` and `var`;
- determine where a variable is visible: in a block, a function or a module;
- explain hoisting and the error `Cannot access ... before initialization`;
- predict the result of functions created in a loop.

## Why it matters

Scope defines where a variable exists and who can see it. A misunderstanding of scopes gives variable "leaks", surprising `undefined`s and the classic closure bugs in loops.

## let, const and var

- **`const`** — a variable that cannot be reassigned; it is declared with a mandatory value.
- **`let`** — a variable whose value can change.
- **`var`** — the old way; it has a different scope and hoisting, so it is not used in new code.

```js
const arr = [1]; arr.push(2);
console.log(arr);
try { const k = 1; k = 2; } catch (e) { console.log(e.name + ': ' + e.message); }
```

```text
[ 1, 2 ]
TypeError: Assignment to constant variable.
```

`const` forbids **reassignment**: the array `arr` can be changed, while `k = 2` is an error. The content of an object is not frozen:

```js
const frozen = Object.freeze({ a: 1, nested: { b: 1 } });
frozen.nested.b = 2;
try { frozen.a = 2 } catch (e) { console.log(e.name + ': ' + e.message) }
console.log(frozen);
```

```text
TypeError: Cannot assign to read only property 'a' of object '#<Object>'
{ a: 1, nested: { b: 2 } }
```

`Object.freeze` protects only the top level of properties (a shallow freeze): the nested object stayed mutable.

## Block scope

`let` and `const` are visible only inside the block `{ … }`, while `var` "leaks" from a block into the function:

```js
if (true) { var leaked = 'var leaks'; let kept = 'let stays'; }
console.log(leaked, typeof kept);
for (var i = 0; i < 3; i++) {}
console.log('i after var loop:', i);
```

```text
var leaks undefined
i after var loop: 3
```

`typeof kept` is `'undefined'` because there is no such name outside the block; `var i` stays available after the loop.

## Hoisting

Declarations are "lifted" to the start of their scope: the engine knows about them before the code runs.

```js
console.log(typeof v1, v1); var v1 = 5; console.log(v1);
console.log(hoisted()); function hoisted() { return 'function declarations are hoisted'; }
try { expr() } catch (e) { console.log(e.name + ': ' + e.message) } var expr = function () {};
```

```text
undefined undefined
5
function declarations are hoisted
TypeError: expr is not a function
```

- `var v1` was hoisted but without a value: until the line with the assignment it is `undefined`.
- A function declaration (`function hoisted() {}`) is hoisted entirely: it can be called before the declaration.
- A function **expression** (`var expr = function () {}`) is hoisted as a `var`: until the assignment it is `undefined`, and the call gives `TypeError: expr is not a function`.

## The temporal dead zone (TDZ)

`let`, `const` and `class` are "hoisted" too, but before the declaration line they sit in a dead zone:

```js
try { console.log(l1); let l1 = 1; } catch (e) { console.log(e.name + ': ' + e.message) }
try { console.log(typeof c1); const c1 = 1; } catch (e) { console.log(e.name + ': ' + e.message) }
try { new K(); class K {} } catch (e) { console.log(e.name + ': ' + e.message) }
```

```text
ReferenceError: Cannot access 'l1' before initialization
ReferenceError: Cannot access 'c1' before initialization
ReferenceError: Cannot access 'K' before initialization
```

Even `typeof` inside the TDZ raises an error. This protects against using a variable before it has a value: an explicit error is better than a silent `undefined`.

## A closure in a loop: var and let

The classic trap: functions created in a loop remember the **variable**, not its value at the moment of creation.

```js
const fv = []; for (var a = 0; a < 3; a++) fv.push(() => a);
const fl = []; for (let b = 0; b < 3; b++) fl.push(() => b);
console.log(fv.map(f => f()), fl.map(f => f()));
const timeouts = [];
for (var j = 0; j < 3; j++) setTimeout(() => timeouts.push(j), 0);
setTimeout(() => console.log('setTimeout var:', timeouts), 5);
```

```text
[ 3, 3, 3 ] [ 0, 1, 2 ]
setTimeout var: [ 3, 3, 3 ]
```

With `var` there is one variable `a` for the whole loop, and by the time the functions are called it equals `3`. With `let` each iteration creates its own copy, so the functions see `0`, `1`, `2`.

## Redeclaration and shadowing

```js
var dup = 1; var dup = 2; console.log(dup);
try { eval('let z = 1; let z = 2;') } catch (e) { console.log(e.name + ': ' + e.message) }
let sh = 'outer'; function f() { let sh = 'inner'; return sh; }
console.log(f(), sh);
```

```text
2
SyntaxError: Identifier 'z' has already been declared
inner outer
```

- `var` allows redeclaration, `let` and `const` do not (`SyntaxError`, the error is seen even before execution).
- **Shadowing:** the inner `sh` hides the outer one but does not change it.

## An analogy: rooms in a house

A scope is the rooms of a house. A variable declared in a room is visible in it and in all nested rooms, but not in neighbouring ones. The name search goes from inside out: first your own room, then the corridor, then the whole house. `var` is like a thing left in the function's corridor: block closets do not hide it. `let` and `const` stay in the closet where they were declared. Hoisting is like a list of residents compiled before moving in: the names are already on it, but for `let` and `const` the entrance is closed until moving in.

```mermaid
flowchart TB
    M["module scope: tiers, cart, tax"] --> F["function total: const tax = 0.1"]
    M --> B["block if: let scoped"]
    M --> L["for let j: a new j per iteration"]
    F -. "lookup goes outward" .-> M
```

## A scenario: discount rules created in a loop

Free-shipping rules are created in a loop over thresholds and called later, like event handlers. The same loop is written with `var` and with `let`, then `const` with an object, hoisting, the temporal dead zone and shadowing are checked. The file `scopes.js` runs as an ES module (strict mode is on by default):

```js
// Several "price rules" are created in a loop and used later (as event handlers would be).
const tiers = [100, 200, 300];

const withVar = [];
for (var i = 0; i < tiers.length; i++) {
  withVar.push(() => `rule ${i}: free shipping from ${tiers[i]}`);
}
console.log('var:', withVar.map((f) => f()));

const withLet = [];
for (let j = 0; j < tiers.length; j++) {
  withLet.push(() => `rule ${j}: free shipping from ${tiers[j]}`);
}
console.log('let:', withLet.map((f) => f()));
console.log('var leaks out of the loop:', typeof i, '| let does not:', typeof j);

// const forbids rebinding, not mutation
const cart = { items: [], total: 0 };
cart.items.push({ sku: 'A-1', price: 1999 });
cart.total += 1999;
try { cart = { items: [], total: 0 }; } catch (e) { console.log(e.name + ':', e.message); }
const frozen = Object.freeze({ currency: 'EUR' });
try { frozen.currency = 'USD'; } catch (e) { console.log(e.name + ':', e.message); } // ES modules are strict

// Hoisting and the temporal dead zone
console.log('var before declaration:', typeof later, laterVar);
var laterVar = 1;
function later() { return 'function declarations are hoisted with their body'; }
console.log(later());
try { console.log(price); } catch (e) { console.log(e.name + ':', e.message); }
let price = 10;
try { console.log(fnExpr()); } catch (e) { console.log(e.name + ':', e.message); }
var fnExpr = function () { return 1; };

// Shadowing
const tax = 0.2;
function total(net) {
  const tax = 0.1; // shadows the outer tax inside the function
  return net * (1 + tax);
}
console.log('shadowed:', total(100), '| outer tax:', tax);

if (true) {
  let scoped = 'visible only inside the block';
  var visible = 'var ignores the block';
}
console.log(typeof scoped, '|', visible);
```

```text
var: [
  'rule 3: free shipping from undefined',
  'rule 3: free shipping from undefined',
  'rule 3: free shipping from undefined'
]
let: [
  'rule 0: free shipping from 100',
  'rule 1: free shipping from 200',
  'rule 2: free shipping from 300'
]
var leaks out of the loop: number | let does not: undefined
TypeError: Assignment to constant variable.
TypeError: Cannot assign to read only property 'currency' of object '#<Object>'
var before declaration: function undefined
function declarations are hoisted with their body
ReferenceError: Cannot access 'price' before initialization
TypeError: fnExpr is not a function
shadowed: 110.00000000000001 | outer tax: 0.2
undefined | var ignores the block
```

### Walkthrough

- A loop with `var i` creates one variable for the whole function (in a module, for the whole file). By the time the closure is called the loop has finished, `i` equals `3`, so all three rules print `rule 3` and `undefined`: `tiers[3]` does not exist. With `let j` each iteration gets its own copy, and the rules show `100`, `200`, `300`.
- `typeof i` gives `number`: `var` is visible after the loop, while `typeof j` is `undefined` because `j` exists only inside the loop. `typeof` does not throw for an undeclared name, so it is convenient for presence checks.
- `const` forbids reassignment (`Assignment to constant variable`), but `cart.items.push(...)` and `cart.total += ...` work: the object changes, not the binding. `Object.freeze` can forbid changing the object itself: assignment to a frozen object in strict mode throws `TypeError`, while in ordinary (non-strict) mode it is silently ignored.
- Hoisting: the name `laterVar` is known before the line with the declaration but equals `undefined`; the function declaration `later` is available entirely (`typeof later` is `function`). The function expression `var fnExpr = function...` hoists like `var`, so a call before the assignment gives `fnExpr is not a function`. The variable `price` is declared with `let`: access before the declaration line gives `ReferenceError: Cannot access 'price' before initialization`, which is the temporal dead zone.
- Shadowing: `const tax = 0.1` inside the function hides the outer `tax = 0.2`, so `total(100)` equals `110.00000000000001` (the floating-point error from [module 02](../02-types-and-values/basics.en.md)), and the outer `tax` does not change. The `if` block hides `let scoped` (`typeof scoped` is `undefined`) but not `var visible`.

## When to use what

| Task | Solution | Why |
|---|---|---|
| the value is not reassigned | `const` | by default |
| the value changes (a counter, an accumulator) | `let` | an explicit signal of change |
| `var` | do not use in new code | function scope and hoisting |
| a closure in a loop | `let` in the `for` header | its own copy per iteration |
| forbid changing an object | `Object.freeze` | `const` does not do that |
| global state | a module with `export` | instead of global variables |

Comparison: in C# and Go scope is always block-level, while in Python it is function-level: a `for` loop does not create a new scope and "leaking" of the loop variable is normal there ([Python: functions](../../../python/modules/03-control-flow-and-functions/basics.en.md)). Modern JavaScript with `let` and `const` behaves like C#. Linters (ESLint: `no-var`, `prefer-const`, `no-shadow`) catch almost all the described problems automatically.

## Try it yourself

1. Replace `var i` with `let i` in the loop. What will the first line print?
2. Keep `var i` but create the rule through a function `(k) => () => ...` called with `i`. What is printed?
3. What will `console.log(typeof undeclared, undeclared)` print?

<details>
<summary>Answers</summary>

1. The rules will show `100`, `200`, `300`, as in the `let` version, but the line `typeof i` below becomes `undefined`: the variable stopped being visible after the loop.
2. Each rule gets its own parameter `k` with the value of `i` at the moment the wrapper is called, and the result is as with `let`: this is how it was written before `let` appeared.
3. First `typeof undeclared` returns `"undefined"` without an error, but the second argument `undeclared` throws `ReferenceError: undeclared is not defined`: `typeof` is safe, an ordinary read is not.

</details>

## Beginner mistakes

- ❌ `var` in new code → ✅ `const`, and `let` when needed.
- ❌ Reading a variable before its declaration (`let x`) → ✅ declare at the top of the block.
- ❌ Treating `const` as immutable → ✅ `const` fixes the binding, not the content.
- ❌ Closures in a loop with `var` → ✅ `let` in the loop header.
- ❌ Calling a function expression before the assignment → ✅ a function declaration or code order.
- ❌ Declaring the same variable twice → ✅ unique names; `let` and `const` protect you with an error.

## Summary

- `const` by default, `let` for changing values, `var` is not needed in new code.
- `let` and `const` are visible only in their block; `var` in the whole function.
- Hoisting gives access to `var` (value `undefined`) and to function declarations before the declaration line; `let` and `const` are unavailable before it (TDZ).
- `let` in a loop header creates a new variable for each iteration: closures see "their own" copy.
- `const` protects the binding, not the object; an object needs `Object.freeze`.

**Next:** in the scenario the rules are functions that "remember" the environment where they were created. How functions, parameters and `this` work is explained by [module 04](../04-functions/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md) — the scope chain, module scope, functions in blocks
- Earlier: [02 · Types and values](../02-types-and-values/overview.en.md) (`typeof` of an undeclared variable)
- Closures in depth: module 10 of the [track](../../overview.en.md) roadmap

## Sources

- [MDN: let](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Statements/let)
- [MDN: const](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Statements/const)
- [MDN: Hoisting](https://developer.mozilla.org/en-US/docs/Glossary/Hoisting)
- [MDN: Closures](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Guide/Closures)
- [ECMAScript: Declarations and the Variable Statement](https://tc39.es/ecma262/#sec-declarations-and-the-variable-statement)
