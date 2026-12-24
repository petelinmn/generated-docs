---
title: "Modules: basics"
lang: en
track: javascript
kind: module
doc: basics
slug: 09-modules
part: 2
tags: [esm, import, export, live-bindings, namespace-object, dynamic-import, top-level-await, re-export]
versions: "ECMAScript 2025+, Node.js 24.15 LTS"
status: draft
updated: 2026-11-23
---

# Modules: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [01 · Environment and tools](../01-environment/overview.en.md), [03 · Variables and scopes](../03-scopes-and-hoisting/overview.en.md) · **Time:** ~2.5 h

All examples were run on Node.js 24.15; in the experiment folder `package.json` contains `{"type":"module"}`.

## What this module is about

When a program outgrows one file, the code is divided into modules: each has its own scope and an explicit list of what it gives out and what it takes from others. The module explains `export` and `import`, execution order, re-exports, dynamic `import()` and top-level `await`. Files with `"type": "module"` and extensions in paths were already used in [module 01](../01-environment/basics.en.md); here they are applied to splitting the price calculation into configuration, logic and report.

By the end of the module the reader can:

- export and import named values and a default value;
- explain that a module is evaluated once and understand the output order;
- assemble an entry point with re-exports and load code lazily through `import()`;
- tell live bindings from copies and a protected binding from a mutable object.

## Why it matters

Without modules all code lives in one shared namespace where it is easy to overwrite someone else's variable. A module gives its own scope and explicit dependencies: you can see at once what depends on what.

## export and import

The file `counter.js`:

```js
export let count = 0;
export function inc() { count++; }
export const PI = 3.14;
export default function main() { return 'default'; }
console.log('counter.js evaluated');
```

The file `a.js` uses it and changes the state:

```js
import { count, inc } from './counter.js';
console.log('A sees', count); inc(); console.log('A after inc', count);
export const fromA = 1;
```

The file `main.js`:

```js
import * as ns from './counter.js';
import main, { PI, count as c } from './counter.js';
import './a.js';
console.log(Object.keys(ns), typeof ns.default, main(), PI, c);
console.log(Object.isFrozen(ns), Object.prototype.toString.call(ns), Object.getPrototypeOf(ns));
try { ns.PI = 3 } catch (e) { console.log(e.name + ': ' + e.message) }
try { c = 5 } catch (e) { console.log(e.name + ': ' + e.message) }
```

```text
$ node main.js
counter.js evaluated
A sees 0
A after inc 1
[ 'PI', 'count', 'default', 'inc' ] function default 3.14 1
false [object Module] null
TypeError: Cannot assign to read only property 'PI' of object '[object Module]'
TypeError: Assignment to constant variable.
```

What is visible here:

- A **named export** (`export const PI`) is imported in braces by name, optionally renamed (`count as c`). A **default export** (`export default`) is one per module and is imported without braces under any name (`main`).
- **A module is executed once:** `counter.js evaluated` was printed a single time although the file is imported by both `main.js` and `a.js`.
- **Bindings are live:** `a.js` called `inc()`, and `main.js` saw `c` equal to `1` (even though the import in `a.js` was made earlier). An import is a reference to the exporter's variable.
- **You cannot assign to an import:** `c = 5` is `TypeError: Assignment to constant variable.`; `ns.PI = 3` is an error too.
- **The namespace** `ns` (`import * as ns`) is an object with the module tag `[object Module]` and no prototype (`null`); the keys are sorted by code order (`'PI'` before `'count'`), and `default` is an ordinary name `default`.
- **A side-effect import** `import './a.js'` only runs the module, importing nothing.

## Execution order

Imports are processed before the module body, wherever they are in the file:

```js
// order.js
console.log('1 main body');
import './side.js';
console.log('2 after import statement');
```

```text
$ node order.js
side evaluated first
1 main body
2 after import statement
```

The dependency `side.js` ran **first**, although the `import` is written below the first line. So a module can safely use imports anywhere.

## Re-exports

```js
// reexport.js
export * from './counter.js';
export { default as main2, PI as pi } from './counter.js';
export * as ns from './counter.js';
```

```text
$ node re.js        # import * as r from './reexport.js'; console.log(Object.keys(r))
counter.js evaluated
[ 'PI', 'count', 'inc', 'main2', 'ns', 'pi' ]
```

- `export * from` re-exports all **named** exports — but **not `default`** (it is not in the list).
- `export { default as main2 }` re-exports `default` under another name; `export * as ns` re-exports the whole namespace as one object.
- A re-export is handy for "entry files" (`index.js`) that assemble a package's API.

## Dynamic import()

`import()` is an expression returning a promise of a namespace; the address can be computed at run time:

```js
// dyn.js
const m = await import('./counter.js');
console.log(Object.keys(m), m.default.name);
const again = await import('./counter.js');
console.log(m === again);
const name = './side.js'; await import(name);
try { await import('./nope.js') } catch (e) { console.log(e.code) }
console.log(import.meta.url.startsWith('file:'), typeof import.meta.resolve, import.meta.resolve('./counter.js').endsWith('counter.js'));
```

```text
$ node dyn.js
counter.js evaluated
[ 'PI', 'count', 'default', 'inc' ] main
true
side evaluated first
ERR_MODULE_NOT_FOUND
true function true
```

- A repeated `import()` returns the **same** object (`m === again` is `true`): the module is in the cache.
- The address can be a variable; a nonexistent file is a rejected promise with the code `ERR_MODULE_NOT_FOUND`.
- Use: lazy loading of heavy libraries and conditional dependencies.
- `import.meta.url` is the address of the current file, `import.meta.resolve(...)` is the address of the given module.

## Top-level await

In ESM you can write `await` right in the module. Importing modules wait for it to finish:

```js
// slow.js
console.log('slow start'); await new Promise(r => setTimeout(r, 50)); console.log('slow done'); export const v = 1;
// tla.js
import './slow.js'; console.log('after slow');
```

```text
$ node tla.js
slow start
slow done
after slow
```

`after slow` was printed only after `slow.js` waited for the timer. Because of this, top-level `await` slows the start of all files that depend on the module: use it carefully.

## An analogy: company departments and a shop window

A module is a company department: inside it has its own papers and outward it exhibits only what is marked `export` (the shop window). Other departments take goods from the window through `import` but do not rummage in others' cabinets. A department "opens" once on first request, and then everyone gets the same department, not a copy. The window shows live goods: if the department updated the stock, buyers see the new value, but the window cannot be changed from the hall.

```mermaid
flowchart TB
    M["main.js"] --> I["lib/index.js (barrel)"]
    I --> P["lib/pricing.js"]
    I --> C["lib/config.js"]
    P --> C
    M -.->|"await import()"| R["lib/report.js (lazy)"]
```

## A scenario: a price calculation from several files

Configuration, calculation and report are split across files: `config.js` keeps settings and the order counter, `pricing.js` calculates the price and increments the counter, `index.js` re-exports what is needed, `report.js` is loaded only on demand and `main.js` puts everything together. The lines `// name` separate the files, all lie side by side and `package.json` contains `"type": "module"`:

```js
// lib/config.js
// Evaluated once; every importer shares the same exports.
console.log('config.js evaluated');
export const settings = { currency: 'EUR', taxRate: 0.2 };
export let ordersCreated = 0;
export function countOrder() { ordersCreated++; }
export default 'shop-config';

// lib/pricing.js
import { settings, countOrder } from './config.js';
console.log('pricing.js evaluated');
export function gross(netCents) {
  countOrder();
  return Math.round(netCents * (1 + settings.taxRate));
}

// lib/index.js
// A "barrel": one entry point that re-exports parts of the module
export { gross } from './pricing.js';
export { settings, ordersCreated } from './config.js';
export { default as appName } from './config.js';

// lib/report.js
console.log('report.js evaluated (loaded lazily)');
export const render = (rows) => rows.map((r) => `${r.sku}: ${r.total}`).join('; ');

// main.js
import { gross, ordersCreated, settings, appName } from './lib/index.js';
import * as config from './lib/config.js';
import './lib/pricing.js'; // already evaluated: nothing is printed

console.log('start', ordersCreated, appName);
console.log(gross(1000), gross(250));
console.log('live binding:', ordersCreated, config.ordersCreated);
try { config.ordersCreated = 0; } catch (e) { console.log(e.name + ':', e.message); }
settings.taxRate = 0.1; // the exported OBJECT is mutable, only the binding is read-only
console.log(gross(1000), Object.keys(config), typeof config.default);

if (process.argv.includes('--report')) {
  const { render } = await import('./lib/report.js'); // loaded on demand
  console.log(render([{ sku: 'A-1', total: gross(1000) }]));
}
console.log(import.meta.filename.endsWith('main.js'), typeof require, typeof module);
try { await import('./lib/missing.js'); } catch (e) { console.log(e.code); }
```

```text
$ node main.js
config.js evaluated
pricing.js evaluated
start 0 shop-config
1200 300
live binding: 2 2
TypeError: Cannot assign to read only property 'ordersCreated' of object '[object Module]'
1100 [ 'countOrder', 'default', 'ordersCreated', 'settings' ] string
true undefined undefined
ERR_MODULE_NOT_FOUND
$ node main.js --report   # lines that differ
report.js evaluated (loaded lazily)
A-1: 1100
```

### Walkthrough

- The lines `config.js evaluated` and `pricing.js evaluated` are printed once each although `config.js` is imported by three files (`pricing.js`, `index.js`, `main.js`) and `pricing.js` by two. A module is evaluated once, on first access, and then everyone gets the same object. So the repeated `import './lib/pricing.js'` in `main.js` prints nothing. The order of evaluation goes from dependencies to dependents: `config.js` before `pricing.js`.
- Bindings are live: `ordersCreated` in `main.js` first equals `0`, after two calls to `gross` it is `2`, both through the named import and through the namespace `config.ordersCreated`. An import is a "window" onto a module variable, not a copy of the value. The binding cannot be changed from the importing file: `config.ordersCreated = 0` gives `TypeError ... read only property`.
- The binding is protected, not the object: `settings.taxRate = 0.1` is allowed, so the next `gross(1000)` gives `1100` instead of `1200`. A shared mutable object in a module is global state: any importer can spoil it, so settings are better given through functions or frozen (`Object.freeze`).
- `index.js` is a "barrel": a single entry point for `main.js` that re-exports `gross` from `pricing.js` and values from `config.js`; `export { default as appName }` renames the default export. `Object.keys(config)` shows named exports in alphabetical order plus `default`, and `typeof config.default` is `string`.
- The dynamic `import()` returns a promise and loads a file conditionally: the line `report.js evaluated (loaded lazily)` appears only when run with `--report`. `await` at the module top level works without an `async` wrapper. This is convenient for optional heavy parts, but all modules that import a file with such an `await` wait for it to finish.
- An ES module has no `require` and `module` (`undefined undefined`) but has `import.meta.filename`. An attempt to load a missing file gives an error with the code `ERR_MODULE_NOT_FOUND`, which can be caught with an ordinary `try/catch`.

## When to use what

| Task | Solution | Why |
|---|---|---|
| extract shared logic | named `export` | an explicit interface |
| one main export | `export default` | convenient for classes and components |
| a single entry point to a package | a barrel file with re-exports | short paths for consumers |
| a heavy optional part | `await import()` | loading on demand |
| shared state | functions and frozen objects | do not give away a mutable object |
| a mixed project | `.cjs` and `.mjs` | the extension sets the format |
| old CommonJS code | `require` in `.cjs` or `import` of CJS | ([advanced theory](advanced.en.md)) |

Comparison: in CommonJS `require` is an ordinary function call, it runs synchronously at the moment of the call and returns a copy of `module.exports`; in ES modules imports are static, their graph is known before execution (this lets bundlers drop unused code) and bindings are live. In Python a module is also evaluated once on the first `import` ([Python: modules](../../../python/modules/04-modules-and-packages/basics.en.md)), but there are no "window" bindings: `from x import y` copies a reference. In C# the analogue is assemblies and `using`.

## Try it yourself

1. What happens if the extension is removed in `import './lib/pricing'`?
2. Add the line `export const startedAt = Date.now()` to `config.js` and import it from two files. Is the value the same?
3. Replace `import * as config` in `main.js` with `const config = await import('./lib/config.js')`. What changes in the output?

<details>
<summary>Answers</summary>

1. Node.js does not add the extension for ES modules and will throw `ERR_MODULE_NOT_FOUND` (with the hint "Did you mean to import ...pricing.js?").
2. Yes: the module is evaluated once, `Date.now()` is called once, both files get the same value.
3. The output does not change: `config.js` has already been loaded by the static imports (`index.js`, `pricing.js`), and `import()` returns the same module instance instead of evaluating the file again.

</details>

## Beginner mistakes

- ❌ Importing without an extension (`'./counter'`) → ✅ `'./counter.js'`.
- ❌ Assigning to an imported name → ✅ call the exporter's function that changes the value.
- ❌ Expecting `export *` to carry `default` → ✅ `export { default } from …`.
- ❌ Expecting a copy of the value instead of a live reference → ✅ remember that `count` is updated.
- ❌ Putting `import` inside an `if` or a function → ✅ a dynamic `import()`.
- ❌ Many top-level `await`s → ✅ move lazy loading into functions.

## Summary

- A module is a file with its own scope; only what is marked `export` goes out.
- A module is evaluated once; imports are live bindings that cannot be changed from the importer, though a mutable object can.
- A "barrel" file assembles the public interface through re-exports.
- `import()` loads code on demand, top-level `await` is allowed in modules.
- ESM has no `require` and paths are written with the extension.

**Next:** in the scenario `gross` and `render` are functions that access module state. How functions "remember" their environment and how a functional style is built from this is explained by [module 10](../10-closures-and-functional/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md) — cycles, CommonJS, `exports`
- Earlier: [01 · Environment and tools](../01-environment/advanced.en.md#esm-and-commonjs-differences)

## Sources

- [MDN: JavaScript modules](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Guide/Modules)
- [MDN: import](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Statements/import)
- [MDN: export](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Statements/export)
- [MDN: Dynamic import()](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Operators/import)
- [Node.js: ECMAScript modules](https://nodejs.org/docs/latest-v24.x/api/esm.html)
