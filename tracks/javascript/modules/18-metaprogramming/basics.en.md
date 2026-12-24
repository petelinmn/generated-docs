---
title: "Metaprogramming: basics"
lang: en
track: javascript
kind: module
doc: basics
slug: 18-metaprogramming
part: 3
tags: [symbol, property-descriptor, proxy, reflect, tagged-template, string-raw]
versions: "ECMAScript 2025+, Node.js 24.15 LTS"
status: draft
updated: 2026-12-24
---

# Metaprogramming: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [05 · Objects and prototypes](../05-objects-and-prototypes/overview.en.md), [06 · Classes](../06-classes/overview.en.md) · **Time:** ~3 h

## What this module is about

Metaprogramming is code that changes or intercepts the behaviour of other code: checks property writes, hides fields, substitutes conversion to a string, parses templates. The module shows symbols, property descriptors, `Proxy`, `Reflect` and template tags using an order line with field validation as an example. The basis is objects and prototypes from [module 05](../05-objects-and-prototypes/basics.en.md) and classes from [module 06](../06-classes/basics.en.md): here the internal operations of these objects (reading, writing, `instanceof`) become customizable.

By the end of the module the reader can:

- create symbols and use well-known symbols (`Symbol.toPrimitive`, `Symbol.toStringTag`);
- define properties through descriptors: read-only, hidden, getters;
- write a `Proxy` with `get`, `set`, `has`, `ownKeys` traps and call `Reflect`;
- write a template tag that separates data from text.

All examples were run on Node.js 24.15 in an ES module file (module code runs in strict mode).

## Why it matters

These are the tools frameworks are built on: reactivity (Vue), validation, ORM entities, template engines. Understanding them helps you read their code and not "break" them with unexpected behavior.

## Symbols

`Symbol` is a primitive whose value is **unique**:

```js
const s1 = Symbol('desc'), s2 = Symbol('desc');
console.log(s1 === s2, s1.toString(), s1.description, typeof s1, Symbol.for('k') === Symbol.for('k'), Symbol.keyFor(Symbol.for('k')), Symbol.keyFor(s1));
const o = { [s1]: 1, regular: 2 };
console.log(Object.keys(o), JSON.stringify(o), Object.getOwnPropertySymbols(o).length, Reflect.ownKeys(o).length, s1 in o);
try { s1 + '' } catch (e) { console.log(e.name + ': ' + e.message) } console.log(String(s1), `${s1.description}`);
```

```text
false Symbol(desc) desc symbol true k undefined
[ 'regular' ] {"regular":2} 1 2 true
TypeError: Cannot convert a Symbol value to a string
Symbol(desc) desc
```

- Two `Symbol('desc')` are **different**: the description is only a label for debugging.
- `Symbol.for(key)` takes a symbol from the global registry (the same everywhere), `Symbol.keyFor` returns the key; for an ordinary symbol — `undefined`.
- A symbol as a property key **does not appear** in `Object.keys`, `for...in` and `JSON.stringify`, but is visible via `Object.getOwnPropertySymbols` and `Reflect.ownKeys`.
- Implicit conversion to a string is forbidden (`TypeError`): you need `String(s)` or `s.description`.
- Symbols suit "hidden" keys and extending objects without name conflicts.

## Property descriptors

Every property has a descriptor: `value`, `writable`, `enumerable`, `configurable` or a `get`/`set` pair:

```js
const d = {};
Object.defineProperty(d, 'hidden', { value: 1, enumerable: false });
console.log(Object.keys(d), d.hidden, Object.getOwnPropertyDescriptor(d, 'hidden'));
const withGetter = { get now() { return 'computed' } };
console.log(Object.getOwnPropertyDescriptor(withGetter, 'now').get.name, Object.entries(Object.getOwnPropertyDescriptors(withGetter)).length);
```

```text
[] 1 { value: 1, writable: false, enumerable: false, configurable: false }
get now 1
```

- By default `defineProperty` creates a property that is **immutable, non-enumerable and non-configurable** (all flags `false`): it is hidden from `Object.keys` but readable.
- A getter and a setter are kept in the descriptor (`get`, `set`); `Object.getOwnPropertyDescriptors` returns the descriptors of all properties (see [module 05](../05-objects-and-prototypes/overview.en.md)).

## Proxy: intercepting operations

`Proxy` wraps a **target** and a **handler** with traps:

```js
const target = { a: 1, b: 2 };
const log = [];
const p = new Proxy(target, {
  get(t, k, r) { log.push('get ' + String(k)); return Reflect.get(t, k, r); },
  set(t, k, v, r) { log.push('set ' + k); return Reflect.set(t, k, v, r); },
  has(t, k) { log.push('has ' + k); return k in t; },
  deleteProperty(t, k) { log.push('delete ' + k); return Reflect.deleteProperty(t, k); },
  ownKeys(t) { log.push('ownKeys'); return Reflect.ownKeys(t); },
});
p.a; p.c = 3; 'a' in p; delete p.b; Object.keys(p); JSON.stringify(p); for (const k in p) { }
console.log(log);
```

```text
[
  'get a',   'set c',
  'has a',   'delete b',
  'ownKeys', 'get toJSON',
  'ownKeys', 'get a',
  'get c',   'ownKeys'
]
```

Each operation called its own trap: `p.a` — `get`, `p.c = 3` — `set`, `'a' in p` — `has`, `delete` — `deleteProperty`, `Object.keys` — `ownKeys`. `JSON.stringify` successively asked for `toJSON`, the keys, the values of `a` and `c`, and `for...in` — `ownKeys`.

**Validating values on write:**

```js
const validated = new Proxy({}, { set(t, k, v) { if (k === 'age' && !Number.isInteger(v)) throw new TypeError('age must be an integer'); t[k] = v; return true; } });
validated.age = 5; try { validated.age = 'x' } catch (e) { console.log(e.message) } console.log(validated.age);
```

```text
age must be an integer
5
```

The `set` trap **must return `true`** if the write is allowed. If it returns `false`, in strict mode there is a `TypeError: 'set' on proxy: trap returned falsish for property 'x'` (in the experiment; ES module code is always strict); in sloppy mode the write is silently ignored (in the experiment in CommonJS `'y' in ro` is `false`).

## Reflect

`Reflect` is a set of functions with the same names as the traps; they perform the **ordinary** operation:

```js
console.log(Reflect.ownKeys({ b: 1, [Symbol('s')]: 2, 1: 0 }), Reflect.has({ a: 1 }, 'a'), Reflect.getPrototypeOf([]) === Array.prototype, Reflect.defineProperty({}, 'x', { value: 1 }), Reflect.construct(Date, [0]).getTime(), Reflect.apply(Math.max, null, [1, 3, 2]));
console.log(Reflect.set(Object.freeze({ a: 1 }), 'a', 2), Reflect.deleteProperty(Object.freeze({ a: 1 }), 'a'));
```

```text
[ '1', 'b', Symbol(s) ] true true true 0 3
false false
```

- `Reflect.ownKeys` returns **all** own keys: integer ones first (`'1'`), then strings, then symbols.
- Unlike operators, `Reflect.set` and `Reflect.deleteProperty` **return `false`** instead of throwing if the operation failed (a frozen object).
- In traps use `Reflect.*` for the default action: this keeps the right `receiver` and getter behavior.

## Tagged template strings

A function before a template string receives the **parts** and the **values** separately:

```js
function tag(strings, ...vals) { return { strings: [...strings], raw: strings.raw, vals, isArr: Array.isArray(strings), frozen: Object.isFrozen(strings) }; }
console.log(tag`a${1}b${2}c\n`);
const html = (s, ...v) => s.reduce((acc, str, i) => acc + str + (i < v.length ? String(v[i]).replace(/[&<>"]/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;' })[c]) : ''), '');
console.log(html`<p>${'<script>alert(1)</script>'}</p>`);
console.log(String.raw`C:\new\table${1}`);
```

```text
{
  strings: [ 'a', 'b', 'c\n' ],
  raw: [ 'a', 'b', 'c\\n' ],
  vals: [ 1, 2 ],
  isArr: true,
  frozen: true
}
<p>&lt;script&gt;alert(1)&lt;/script&gt;</p>
C:\new\table1
```

- `strings` is an array of immutable string parts, `strings.raw` the same parts **without processing escape sequences** (`'c\\n'`), `vals` the substituted values.
- A tag function can return **anything**, not only a string: template engines, parameterized database queries and localization are done this way.
- `html` above escapes the substituted values: `<script>` became text. This is how tagged templates protect against injection.
- `String.raw` is a built-in tag: `\n` stays two characters (handy for paths and regular expressions).

## An analogy: a guard at the entrance

An ordinary object is a room without a door: walk in and take what you want. A `Proxy` is a guard at the door: every read, write and question "do you have…" passes through them and they decide whether to let it through, refuse or answer differently. `Reflect` is the guard's "standard procedure": when there is nothing to change it lets through as the room itself would. A symbol is a unique key-card that cannot be reproduced by accident. A descriptor is a plate on furniture: "do not move", "do not show".

```mermaid
flowchart LR
    C["line.qty = '3'"] --> P["Proxy: set trap"]
    P -->|"typeof is not number"| E["TypeError"]
    C2["line.qty = 2"] --> P
    P -->|"ok"| R["Reflect.set(target, key, value)"]
    R --> T["target object"]
```

## A scenario: an order line with field validation

In `meta.js` an order-line object is wrapped in a `Proxy` that checks types on write, refuses unknown fields and hides fields with an underscore. Then an observable object, symbols and `Symbol.toPrimitive`, descriptors, the template tag `sql` and `Reflect` are shown:

```js
// Metaprogramming: Proxy validation, symbols, descriptors and tagged templates.

// 1. Proxy: validate writes, give defaults, hide private keys
const schema = { qty: 'number', sku: 'string' };
function validated(target) {
  return new Proxy(target, {
    set(obj, key, value, receiver) {
      if (!(key in schema)) throw new TypeError(`unknown field: ${String(key)}`);
      if (typeof value !== schema[key]) throw new TypeError(`${key} must be ${schema[key]}, got ${typeof value}`);
      return Reflect.set(obj, key, value, receiver);
    },
    get(obj, key, receiver) {
      return key in obj ? Reflect.get(obj, key, receiver) : undefined;
    },
    has(obj, key) { return !String(key).startsWith('_') && key in obj; },
    ownKeys(obj) { return Reflect.ownKeys(obj).filter((k) => !String(k).startsWith('_')); },
  });
}
const line = validated({ _internalId: 7 });
line.qty = 2; line.sku = 'A-1';
console.log(line.qty, line.sku, line.missing, '_internalId' in line, Object.keys(line));
for (const bad of [() => { line.qty = '3'; }, () => { line.color = 'red'; }]) {
  try { bad(); } catch (e) { console.log(e.message); }
}

// 2. an observable object: log every change
const log = [];
const watched = new Proxy({ total: 0 }, { set(o, k, v) { log.push(`${k}: ${o[k]} -> ${v}`); o[k] = v; return true; } });
watched.total += 100; watched.total += 50;
console.log(log);

// 3. symbols: unique keys and well-known hooks
const id = Symbol('id');
console.log(Symbol('id') === Symbol('id'), typeof id, id.description, Symbol.for('app') === Symbol.for('app'));
class Money {
  constructor(c) { this.c = c; this[id] = 'secret'; }
  [Symbol.toPrimitive](hint) { return hint === 'string' ? `${this.c / 100} EUR` : this.c; }
  get [Symbol.toStringTag]() { return 'Money'; }
  static [Symbol.hasInstance](x) { return typeof x?.c === 'number'; }
}
const m = new Money(1250);
console.log(`${m}`, m + 1, m * 2, String(Object.prototype.toString.call(m)), Object.keys(m), JSON.stringify(m), ({ c: 1 }) instanceof Money);

// 4. descriptors
const product = {};
Object.defineProperty(product, 'sku', { value: 'A-1', enumerable: true });          // read-only
Object.defineProperty(product, 'price', { get() { return 1200; }, enumerable: true });
try { product.sku = 'B-2'; } catch (e) { console.log(e.name + ':', e.message); }
console.log(Object.getOwnPropertyDescriptor(product, 'sku'), Object.getOwnPropertyDescriptor(product, 'price').set);
const sealed = Object.seal({ a: 1 }); sealed.a = 2;
try { sealed.b = 3; } catch (e) { console.log(e.message); }
console.log(Object.isSealed(sealed), Object.isFrozen(sealed));

// 5. tagged templates: safe SQL-like queries
function sql(strings, ...values) {
  return { text: strings.reduce((acc, s, i) => acc + '$' + i + s), values };
}
const userInput = "x'; DROP TABLE orders; --";
console.log(sql`SELECT * FROM orders WHERE sku = ${userInput} AND qty > ${5}`);

// 6. Reflect
console.log(Reflect.has({ a: 1 }, 'a'), Reflect.ownKeys({ b: 1, [id]: 2 }), Reflect.getPrototypeOf([]) === Array.prototype, Reflect.defineProperty(Object.freeze({}), 'x', { value: 1 }));
```

```text
2 A-1 undefined false [ 'qty', 'sku' ]
qty must be number, got string
unknown field: color
[ 'total: 0 -> 100', 'total: 100 -> 150' ]
false symbol id true
12.5 EUR 1251 2500 [object Money] [ 'c' ] {"c":1250} true
TypeError: Cannot assign to read only property 'sku' of object '#<Object>'
{
  value: 'A-1',
  writable: false,
  enumerable: true,
  configurable: false
} undefined
Cannot add property b, object is not extensible
true false
{
  text: 'SELECT * FROM orders WHERE sku = $1 AND qty > $2',
  values: [ "x'; DROP TABLE orders; --", 5 ]
}
true [ 'b', Symbol(id) ] true false
```

### Walkthrough

- The `set` trap is called on every write: for `line.qty = '3'` the type did not match the schema and the write was refused with a clear message; an unknown field `color` is an error too. A valid value is passed on through `Reflect.set(obj, key, value, receiver)`: this keeps the standard behaviour (getters, prototypes). The trap must return true on success; in strict mode `false` turns into a `TypeError`.
- The `has` and `ownKeys` traps hide the field `_internalId`: the `in` operator and `Object.keys` do not see it (`false`, `[ 'qty', 'sku' ]`). `get` returns `undefined` for a missing field. This is a wrapper for validation, defaults, logging and lazy loading; reactivity in frameworks and protective shells are built on Proxy. The price is overhead on every operation, so Proxy is used carefully in hot code.
- The observable object records every change (`total: 0 -> 100`, `total: 100 -> 150`): the `set` trap sees the old and the new value. This is how "reactive" state stores work.
- Two symbols `Symbol('id')` are not equal because each is unique (`description` is only a label) while `Symbol.for('app')` returns the same symbol from the global registry. A property with a symbol key does not appear in `Object.keys` and `JSON.stringify`, so it serves service data. Well-known symbols customize built-in operations: `Symbol.toPrimitive` sets conversion (`${m}` gives `12.5 EUR` while `m + 1` gives `1251`), `Symbol.toStringTag` the result of `Object.prototype.toString` (`[object Money]`), `Symbol.hasInstance` the behaviour of `instanceof` (even a plain `{ c: 1 }` passes as `Money`, which shows how easy this is to abuse).
- The descriptor `Object.defineProperty(product, 'sku', { value: 'A-1', enumerable: true })` creates a read-only property (by default `writable: false`, `configurable: false`): assignment in strict mode throws `TypeError`. A getter without a setter (`price`) cannot be assigned either. `Object.seal` forbids adding and removing properties but allows changing values, and `Object.freeze` forbids that too (`isSealed` is true, `isFrozen` false).
- The template tag `sql` receives pieces of text and values separately: from `` sql`... ${userInput} ...` `` a query with placeholders `$1`, `$2` and an array of values is produced, and the malicious string stays data and does not become part of the SQL. This technique underlies parameterized queries and safe templates ([module 20](../20-security/basics.en.md)). `Reflect` gives functional versions of operations: `Reflect.has`, `Reflect.ownKeys` (sees symbols too) and `Reflect.defineProperty` returns `false` instead of an exception.

## When to use what

| Task | Solution | Why |
|---|---|---|
| a unique service key | `Symbol()` | no conflicts and hidden |
| customize `+`, a template string, `instanceof` | well-known symbols | built-in hooks |
| a read-only or hidden property | `defineProperty` | descriptor flags |
| validation, defaults, a log | `Proxy` | a single place |
| standard behaviour inside a trap | `Reflect.*` | fewer mistakes |
| separate data from text | a template tag | protects from injection |
| forbid changes completely | `Object.freeze` | immutability |
| ordinary field validation in one place | a function or a class | simpler than Proxy |

Comparison: in Python the similar hooks are the methods `__getattr__`, `__setattr__`, `__str__` and descriptors ([Python: data model](../../../python/modules/17-data-model-internals/basics.en.md)); in C# interception needs dynamic proxies and reflection, often through libraries. `Proxy` in JavaScript is built into the language and works at the level of any object but makes code non-obvious: before writing a Proxy, check whether an ordinary function or class is enough. [TypeScript](../../../typescript/overview.en.md) does not describe Proxy behaviour in types, so checks inside traps remain the programmer's job.

## Try it yourself

1. What happens if the `set` trap returns `undefined` instead of `Reflect.set(...)`?
2. How to make `Object.keys(m)` show a field with a symbol key? Will `Object.getOwnPropertySymbols` do?
3. Why does `Object.freeze(arr)` not prevent changing objects inside the array?

<details>
<summary>Answers</summary>

1. In strict mode the write throws `TypeError: 'set' on proxy: trap returned falsish for property 'qty'` and the value is not saved: a trap must return true on success.
2. `Object.keys` returns only string keys and never shows symbols. Symbols are returned by `Object.getOwnPropertySymbols(m)` or `Reflect.ownKeys(m)`.
3. `freeze` is shallow: it forbids changing the array itself (adding, replacing elements) but the objects inside stay mutable; nesting needs a recursive freeze.

</details>

## Beginner mistakes

- ❌ Treating two `Symbol('x')` as one value → ✅ `Symbol.for` for a shared symbol.
- ❌ Concatenating a symbol with a string → ✅ `String(s)` or `s.description`.
- ❌ A `set` trap without `return true` → ✅ return `true` (otherwise a `TypeError` in strict mode).
- ❌ The default action via direct access `t[k]` → ✅ `Reflect.get/set` with `receiver`.
- ❌ Expecting `Object.keys` to show symbol keys → ✅ `Object.getOwnPropertySymbols` or `Reflect.ownKeys`.
- ❌ Substituting user data into a template without a tag → ✅ a tag with escaping.

## Summary

- A symbol is a unique key value; well-known symbols customize built-in operations.
- Descriptors set `writable`, `enumerable`, `configurable`, getters and setters; `seal` and `freeze` restrict the whole object.
- `Proxy` intercepts operations on an object; `Reflect` performs them in the standard way.
- A `set` trap must return true; Proxy adds overhead and non-obviousness.
- Template tags receive text and values separately — the basis of safe queries.

**Next:** Proxy interception and extra copies noticeably affect speed and memory. How to measure performance, find leaks and speed up code is explained by [module 19](../19-performance-and-memory/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md) — well-known symbols, invariants, reactivity, weak references
- Earlier: [05 · Objects and prototypes](../05-objects-and-prototypes/advanced.en.md)

## Sources

- [MDN: Symbol](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Symbol)
- [MDN: Object.defineProperty](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Object/defineProperty)
- [MDN: Proxy](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Proxy)
- [MDN: Reflect](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Reflect)
- [MDN: Template literals](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Template_literals#tagged_templates)
