---
title: "Objects and prototypes: basics"
lang: en
track: javascript
kind: module
doc: basics
slug: 05-objects-and-prototypes
part: 1
tags: [objects, literals, property-access, destructuring, spread, object-keys, prototype, object-create]
versions: "ECMAScript 2025+, Node.js 24.15 LTS"
status: draft
updated: 2026-11-23
---

# Objects and prototypes: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [02 · Types and values](../02-types-and-values/overview.en.md), [04 · Functions](../04-functions/overview.en.md) · **Time:** ~2.5 h

All examples were run on Node.js 24.15 in an ES module file (strict mode).

## What this module is about

Almost everything in JavaScript that is not a primitive is an object: a product, an order, settings, a server response. The module explains how to create objects with literals, copy them, take them apart and how the prototype chain works, from which inherited properties come. From [module 02](../02-types-and-values/basics.en.md) it is known that objects are passed by reference, and from [module 04](../04-functions/basics.en.md) that a method gets `this` from the call; here both facts are applied to describing a product.

By the end of the module the reader can:

- create objects with literals and read properties with `?.` and `??`;
- tell shallow copying (`{...obj}`) from deep copying (`structuredClone`);
- take objects and arrays apart with destructuring;
- explain the prototype chain, own and inherited properties.

## Why it matters

Almost everything in JavaScript except primitives is an object: arrays, functions, dates, settings, server responses. The ability to create, read, copy and take objects apart is needed in every program.

## Literals

```js
const key = 'dyn';
const o = {
  a: 1,
  'b-c': 2,
  [key + '1']: 3,
  f() { return 1 },
  get g() { return 'getter' },
  set s(v) { this._s = v },
};
o.s = 9;
console.log(o['b-c'], o.g, Object.keys(o));
const x = 1, y = 2;
console.log({ x, y });
```

```text
2 getter [ 'a', 'b-c', 'dyn1', 'f', 'g', 's', '_s' ]
{ x: 1, y: 2 }
```

- Keys that are not a valid name (`'b-c'`) are written in quotes and read with `o['b-c']`.
- `[key + '1']` is a **computed key**: the expression in brackets gives the property name (`dyn1`).
- `{ x, y }` is shorthand for `{ x: x, y: y }`; `f() {}` is shorthand for a method.
- `get`/`set` define accessor properties. The assignment `o.s = 9` called the setter, which created the field `_s`; `g` and `s` are printed as `[Getter]` and `[Setter]` in `console.log(o)`.

## Access, checking and deletion

```js
const o = { a: 1 };
console.log('a' in o, 'toString' in o, Object.hasOwn(o, 'toString'), o.nope, delete o.a, 'a' in o);
```

```text
true true false undefined true false
```

- Reading a nonexistent property returns `undefined` (not an error).
- `'toString' in o` is `true`: the `in` operator looks at the prototype chain too; `Object.hasOwn(o, k)` checks only own properties.
- `delete o.a` removes the property and returns `true`.
- Reading a property of `undefined` or `null` is an error; the safe way is `o?.a?.b` ([module 02](../02-types-and-values/basics.en.md#--and-)).

## Keys and their order

```js
console.log(Object.keys({ b: 1, 2: 1, a: 1, 1: 1, [Symbol('s')]: 1 }));
const o = {}; o[1] = 'a'; o['1'] = 'b'; o[{}] = 'c'; o[[1, 2]] = 'd';
console.log(Object.keys(o), o[1]);
```

```text
[ '1', '2', 'b', 'a' ]
[ '1', '[object Object]', '1,2' ] b
```

- Keys are always strings (or symbols): `o[1]` and `o['1']` are one property; an object used as a key becomes `'[object Object]'`, an array becomes `'1,2'`.
- The enumeration order: first "index" keys (`'1'`, `'2'`) ascending, then the other strings in insertion order; symbols do not appear in `Object.keys`.

## Enumeration and conversions

```js
console.log(Object.entries({ a: 1, b: 2 }), Object.fromEntries([['a', 1], ['b', 2]]));
console.log(Object.values({ a: 1, b: 2 }), Object.keys('ab'), Object.entries([7, 8]));
console.log(Object.groupBy([1, 2, 3, 4], n => (n % 2 ? 'odd' : 'even')));
```

```text
[ [ 'a', 1 ], [ 'b', 2 ] ] { a: 1, b: 2 }
[ 1, 2 ] [ '0', '1' ] [ [ '0', 7 ], [ '1', 8 ] ]
[Object: null prototype] { odd: [ 1, 3 ], even: [ 2, 4 ] }
```

- `Object.keys`, `Object.values`, `Object.entries` return arrays of own enumerable properties; `Object.fromEntries` builds an object from pairs (the inverse of `entries`).
- For strings and arrays the keys are indexes (`'0'`, `'1'`).
- `Object.groupBy` groups elements by a key; the result is a prototype-less object (`[Object: null prototype]`).

## Copying: shallow

```js
const orig = { n: { v: 1 }, k: 1 };
const sp = { ...orig, k: 2 };
sp.n.v = 99;
console.log(orig.n.v, orig.k, sp.k);
console.log(Object.assign({}, { a: 1 }, { a: 2, b: 3 }), { ...null, ...undefined, ...'ab', ...[9] });
```

```text
99 1 2
{ a: 2, b: 3 } { '0': 9, '1': 'b' }
```

- `{ ...orig }` and `Object.assign({}, orig)` copy own enumerable properties **one level deep**: the nested object `n` stayed shared (`orig.n.v` became `99`).
- Later sources overwrite earlier ones (`a: 2`).
- `...null` and `...undefined` are ignored; a string and an array expand into indexes.

Deep copies are in the [advanced theory](advanced.en.md#deep-copying).

## Destructuring

```js
const { a: aa, b: { c: cc = 5 } = {}, ...restObj } = { a: 1, d: 4, e: 5 };
console.log(aa, cc, restObj);
const [p0, , p2 = 'dflt', ...pr] = [1, 2, undefined, 4, 5];
console.log(p0, p2, pr);
function fn({ x = 1, y } = {}) { return [x, y]; }
console.log(fn(), fn({ y: 2 }));
let sa = 1, sb = 2; [sa, sb] = [sb, sa];
console.log(sa, sb);
try { const { z } = null; } catch (e) { console.log(e.name + ': ' + e.message); }
```

```text
1 5 { d: 4, e: 5 }
1 dflt [ 4, 5 ]
[ 1, undefined ] [ 1, 2 ]
2 1
TypeError: Cannot destructure property 'z' of 'null' as it is null.
```

- `{ a: aa }` reads the field `a` into the variable `aa`; the nested pattern `b: { c: cc = 5 } = {}` takes `c` and substitutes defaults when there is no value.
- `...restObj` collects the remaining fields into a new object; `...pr` — the rest of the array.
- To skip an element use a comma (`[p0, , p2]`); a default value triggers on `undefined`.
- A parameter can be destructured right in the signature; `= {}` makes the argument optional.
- Swapping variables: `[sa, sb] = [sb, sa]`.
- Destructuring `null`/`undefined` is a `TypeError`.

## Prototypes: the basics

Every object has an internal reference to a prototype. A property is looked up on the object, then on the prototype, then on the prototype's prototype — up to `null`:

```js
const proto = { hello() { return 'hi ' + this.name } };
const child = Object.create(proto);
child.name = 'c';
console.log(child.hello(), Object.getPrototypeOf(child) === proto, proto.isPrototypeOf(child));
console.log(Object.keys(child), child.hasOwnProperty('hello'));
const fi = Object.create({ inherited: 1 }); fi.own = 2;
const keys = []; for (const k in fi) keys.push(k);
console.log(keys, Object.keys(fi));
```

```text
hi c true true
[ 'name' ] false
[ 'own', 'inherited' ] [ 'own' ]
```

- `Object.create(proto)` creates an object with a given prototype; `hello` is found on the prototype but is not an own property of `child`.
- `for...in` lists inherited enumerable properties too, `Object.keys` only own ones. You usually need `Object.keys`/`entries`.
- Writing always creates an own property without changing the prototype:

```js
const base = { v: 1 }; const der = Object.create(base);
der.v = 2; console.log(base.v, der.v);
delete der.v; console.log(der.v);
```

```text
1 2
1
```

After `delete der.v` the own property is gone, and the prototype's `v` is visible again. Details and pitfalls are in the [advanced theory](advanced.en.md#prototype-traps).

## An analogy: a product card and a reference book

An object is a product card: a set of "name — value" fields. If the needed field is not on the card, the search does not end but moves to the card "by reference" indicated at the top (the prototype), and further along the chain until the field is found or the chain ends. A copy of a card made on a photocopier (`{...obj}`) copies only the top layer: the nested folders remain the very same ones to which both cards refer.

```mermaid
flowchart LR
    M["mug: name, price"] -->|"[[Prototype]]"| P["proto: vat, describe"]
    P -->|"[[Prototype]]"| O["Object.prototype"]
    O -->|"[[Prototype]]"| N["null"]
```

## A scenario: a product card: copying, taking apart and inheritance

The file `product.js` works with a product description: copies it in two ways, checks the key order, takes it apart with destructuring, creates an object with a prototype and compares own and inherited properties, then shows descriptors and what `JSON.stringify` loses:

```js
// Objects: literals, copying, destructuring, prototypes.
const base = { sku: 'A-1', name: 'Mug', price: 1200, tags: ['kitchen'], stock: { eu: 5 } };

// spread makes a SHALLOW copy: nested objects are shared
const copy = { ...base, price: 1000 };
copy.tags.push('sale');
copy.stock.eu = 0;
console.log(base.price, copy.price, base.tags, base.stock);

// structuredClone copies deeply
const deep = structuredClone(base);
deep.tags.push('deep');
console.log(base.tags, deep.tags);

// key order: integer-like keys first (ascending), then strings in insertion order
const byId = { b: 1, 10: 'x', a: 2, 2: 'y' };
console.log(Object.keys(byId));

// destructuring: rename, defaults, rest
const { sku: id, discount = 0, ...rest } = base;
console.log(id, discount, Object.keys(rest));
const [first, , third = 'none'] = ['x', 'y'];
console.log(first, third);

// own vs inherited properties
const proto = { vat: 0.2, describe() { return `${this.name} (${this.price})`; } };
const mug = Object.create(proto, {});
mug.name = 'Mug'; mug.price = 1200;
console.log(mug.describe(), mug.vat, Object.hasOwn(mug, 'vat'), 'vat' in mug, Object.keys(mug));
for (const k in mug) console.log('for...in sees:', k);
console.log(Object.getPrototypeOf(mug) === proto, Object.getPrototypeOf(proto) === Object.prototype);

// property descriptors and freezing
const locked = Object.defineProperty({ price: 1 }, 'id', { value: 7, enumerable: false });
console.log(Object.keys(locked), locked.id, JSON.stringify(locked), Object.getOwnPropertyDescriptor(locked, 'id').writable);

// JSON drops undefined, functions and Dates become strings
console.log(JSON.stringify({ a: undefined, f() {}, d: new Date(0), n: null, nan: NaN }));

// optional chaining on missing nested data
const order = { customer: { address: null } };
console.log(order.customer.address?.city ?? 'unknown city', order.shipping?.method ?? 'pickup');
```

```text
1200 1000 [ 'kitchen', 'sale' ] { eu: 0 }
[ 'kitchen', 'sale' ] [ 'kitchen', 'sale', 'deep' ]
[ '2', '10', 'b', 'a' ]
A-1 0 [ 'name', 'price', 'tags', 'stock' ]
x none
Mug (1200) 0.2 false true [ 'name', 'price' ]
for...in sees: name
for...in sees: price
for...in sees: vat
for...in sees: describe
true true
[ 'price' ] 7 {"price":1} false
{"d":"1970-01-01T00:00:00.000Z","n":null,"nan":null}
unknown city pickup
```

### Walkthrough

- `{ ...base, price: 1000 }` creates a new object with a new price, and `base.price` stays `1200`. But `tags` and `stock` in the copy point to the same array and object: after `copy.tags.push('sale')` and `copy.stock.eu = 0` the original changed (`[ 'kitchen', 'sale' ]`, `{ eu: 0 }`). Spread copies only the top level.
- `structuredClone` copies deeply: after `deep.tags.push('deep')` the original did not change. It cannot copy functions (it throws) and loses prototypes: it suits data, not objects with methods.
- Key order: integer keys come first in ascending order (`'2'`, `'10'`), then string keys in insertion order (`'b'`, `'a'`). The order can be relied on for non-numeric keys but not for numeric ones.
- Destructuring `{ sku: id, discount = 0, ...rest }` renames `sku` to `id`, sets a default for the absent `discount` and gathers the remaining fields into `rest` (without `sku`). For the array `[first, , third = 'none']` an empty slot skips an element, and `third` gets the default because there is no third element.
- `mug` contains neither `vat` nor `describe`, but `mug.vat` equals `0.2` and `mug.describe()` works: the search follows the prototype chain. `Object.hasOwn(mug, 'vat')` is false (the property is not own), the `in` operator is true (it also looks in the chain), `Object.keys` shows only own enumerable properties, while `for...in` also walks inherited ones, so it prints `vat` and `describe`. For own properties `Object.keys`/`Object.entries` are used.
- The property `id` with `enumerable: false` appears neither in `Object.keys` nor in `JSON.stringify`, though it can be read (`7`). The descriptor shows `writable: false` (the flags are false by default for `defineProperty`). `JSON.stringify` drops `undefined` and functions, turns `Date` into an ISO string and `NaN` into `null`: there is no lossless reverse conversion.
- `order.customer.address?.city` does not fail on `null` and `??` substitutes a default; `order.shipping?.method` is safe even when `shipping` does not exist.

## When to use what

| Task | Solution | Why |
|---|---|---|
| a shallow copy | `{ ...obj }`, `Object.assign` | fast, one level |
| a deep copy of data | `structuredClone` | nested arrays and objects |
| check an own property | `Object.hasOwn(o, k)` | `in` also looks at prototypes |
| walk properties | `Object.entries(o)` | own only |
| a "dictionary" with arbitrary keys | `Map` ([module 07](../07-arrays-and-collections/basics.en.md)) | order and any keys |
| shared methods for many objects | a class or a prototype | one copy of a method |
| serialization | `JSON.stringify` | knowing what is lost |

Comparison: in Python an object is a dictionary of attributes and copying is done by `copy.copy` and `copy.deepcopy` ([Python: data structures](../../../python/modules/02-types-and-data-structures/basics.en.md)); in C# there are records (`record`) for immutable "cards" with the `with` operator, which makes the same shallow copy. JavaScript's prototypal inheritance differs from the class-based kind: an object inherits from another object, not from a class, though the `class` syntax ([module 06](../06-classes/basics.en.md)) hides this.

## Try it yourself

1. What will `Object.entries({ b: 1, 1: 2 })` print?
2. Replace the value of `stock` in `copy` with `{ ...base.stock }`. Will `base.stock.eu` change?
3. What will `mug.hasOwnProperty('describe')` return and what `JSON.stringify(mug)`?

<details>
<summary>Answers</summary>

1. `[ [ '1', 2 ], [ 'b', 1 ] ]`: the integer key comes first, values are kept.
2. No: now `stock` in the copy is a separate object. But `tags` is still shared until it is copied too (`[...base.tags]`).
3. `false`: `describe` lies in the prototype. `JSON.stringify(mug)` returns `{"name":"Mug","price":1200}` — only own enumerable properties.

</details>

## Beginner mistakes

- ❌ `{ ...o }` as a deep copy → ✅ `structuredClone(o)`.
- ❌ `'x' in o` as a check for an own field → ✅ `Object.hasOwn(o, 'x')`.
- ❌ Reading a nested field of `undefined` → ✅ `o?.a?.b`.
- ❌ Using an object as an object key → ✅ `Map`.
- ❌ Destructuring a value that may be `null` without a default → ✅ `= {}`.
- ❌ Expecting insertion order for numeric keys → ✅ numeric keys go in ascending order.

## Summary

- An object is a set of properties; name lookup goes through own properties and up the prototype chain.
- Spread and `Object.assign` copy one level; nested data needs `structuredClone` or explicit copying.
- Destructuring renames, sets defaults and gathers the rest through `...rest`.
- Own properties are checked with `Object.hasOwn` and iterated with `Object.entries`; `for...in` also catches inherited ones.
- `JSON.stringify` loses `undefined`, functions and prototypes.

**Next:** in the scenario the method `describe` lay in the prototype and `Object.create` had to be called by hand. How the same mechanism is dressed up by the `class` syntax with constructors, private fields and inheritance is explained by [module 06](../06-classes/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md) — descriptors, `freeze`, deep copying, prototype traps
- Earlier: [04 · Functions](../04-functions/overview.en.md) (constructors and `new`)
- Classes on top of prototypes: module 06 of the [track](../../overview.en.md) roadmap

## Sources

- [MDN: Working with objects](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Guide/Working_with_objects)
- [MDN: Inheritance and the prototype chain](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Guide/Inheritance_and_the_prototype_chain)
- [MDN: Destructuring](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Operators/Destructuring)
- [MDN: Spread syntax](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Operators/Spread_syntax)
- [MDN: Object](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Object)
