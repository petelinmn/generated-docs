---
title: "Arrays and collections: basics"
lang: en
track: javascript
kind: module
doc: basics
slug: 07-arrays-and-collections
part: 1
tags: [array, array-methods, sort, reduce, flat, array-holes, iteration, array-from]
versions: "ECMAScript 2025+, Node.js 24.15 LTS"
status: draft
updated: 2026-11-23
---

# Arrays and collections: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [04 · Functions](../04-functions/overview.en.md), [05 · Objects and prototypes](../05-objects-and-prototypes/overview.en.md) · **Time:** ~3 h

All examples were run on Node.js 24.15 in an ES module file.

## What this module is about

An order consists of a list of lines, and almost all application logic comes down to iterating, filtering, grouping and summing such lists. The module explains array methods, sorting, grouping and the collections `Map` and `Set`. The array elements are objects from [module 05](../05-objects-and-prototypes/basics.en.md), and the functions `map` and `filter` receive callbacks from [module 04](../04-functions/basics.en.md).

By the end of the module the reader can:

- process lists through `map`, `filter`, `reduce`, `find`;
- sort correctly and tell mutating methods from copying ones;
- group data and compute totals by key;
- choose between an array, an object, a `Map` and a `Set`.

## Why it matters

Lists of data appear in every program: API responses, table rows, events. Arrays and their methods are the main tool for processing them.

## Creation

```js
console.log(Array.of(3), Array(3), new Array(3).fill(0), Array.from({ length: 3 }, (_, i) => i * i));
console.log(Array.from('héy'), Array.from(new Set([1, 1, 2])), Array.isArray([]), typeof []);
try { new Array(-1) } catch (e) { console.log(e.name + ': ' + e.message) }
```

```text
[ 3 ] [ <3 empty items> ] [ 0, 0, 0 ] [ 0, 1, 4 ]
[ 'h', 'é', 'y' ] [ 1, 2 ] true object
RangeError: Invalid array length
```

- The best way is the literal `[1, 2, 3]`.
- `Array(3)` is three **empty slots** ("holes"), not three `undefined`s; `Array.of(3)` is an array of one element `3`. The difference is easy to forget.
- `Array.from(source, function)` builds an array from an iterable or an "array-like" `{ length: n }` and transforms the elements at once.
- To check for an array use `Array.isArray(x)`, not `typeof` (it gives `'object'`).

## length and "holes"

```js
const a = [1, 2, 3]; a.length = 1;
console.log(a);
a[4] = 9;
console.log(a, a.length, 2 in a, a.indexOf(undefined), a.includes(undefined));
console.log(Object.keys([1, , 3]), [1, , 3].map(x => x * 2));
[, 1].forEach(x => console.log('visited', x));
```

```text
[ 1 ]
[ 1, <3 empty items>, 9 ] 5 false -1 true
[ '0', '2' ] [ 2, <1 empty item>, 6 ]
visited 1
```

- Assigning `length = 1` **truncates** the array.
- Writing `a[4] = 9` past the end increases `length` to `5` and leaves "holes": there is no index `2` in the array (`2 in a` is `false`).
- `indexOf(undefined)` does not find holes (`-1`), while `includes(undefined)` does (`true`).
- `map` and `forEach` **skip** holes (`map` keeps them in the result); `Object.keys` does not see them.

Better to avoid holes: create an array of the needed length with `Array.from({ length: n }, ...)` or `.fill()`.

## Mutating and copying methods

Some methods change the original array, others return a new one:

```js
let m = [3, 1, 2];
const sorted = m.toSorted();
console.log(sorted, m);
const same = m.sort();
console.log(same === m, m);
console.log(m.toReversed(), m);
console.log(m.with(0, 99), m, m.toSpliced(1, 1), m);
const removed = m.splice(1, 1);
console.log(removed, m);
console.log(m.slice(-2), m.concat([7], 8, [[9]]));
```

```text
[ 1, 2, 3 ] [ 3, 1, 2 ]
true [ 1, 2, 3 ]
[ 3, 2, 1 ] [ 1, 2, 3 ]
[ 99, 2, 3 ] [ 1, 2, 3 ] [ 1, 3 ] [ 1, 2, 3 ]
[ 2 ] [ 1, 3 ]
[ 1, 3 ] [ 1, 3, 7, 8, [ 9 ] ]
```

| Mutates the array | Returns a copy |
|---|---|
| `sort`, `reverse`, `splice`, `fill`, `push`, `pop`, `shift`, `unshift`, `copyWithin` | `toSorted`, `toReversed`, `toSpliced`, `with`, `slice`, `concat`, `map`, `filter`, `flat` |

- `sort()` returns the same array (`same === m`), so its result is not a copy.
- `splice(start, count, ...insert)` deletes and inserts, returning the removed elements.
- `slice(start, end)` does not change the array; negative indexes count from the end.
- `concat` "unwraps" array arguments one level (`[[9]]` gave `[ 9 ]` as a single element).

Non-mutating methods are handy when the array belongs to other code (for example, was passed into a function).

## Searching

```js
const people = [{ n: 'a', age: 20 }, { n: 'b', age: 30 }, { n: 'c', age: 30 }];
console.log(people.find(p => p.age === 30).n, people.findLast(p => p.age === 30).n, people.findIndex(p => p.age > 99), people.findLastIndex(p => p.age === 30));
console.log([1, 2, 3].includes(2), [NaN].includes(NaN), [NaN].indexOf(NaN), [1, 2, 3].at(-1), [1, 2, 3].some(x => x > 2), [].every(x => false), [].some(x => true));
```

```text
b c -1 2
true true -1 3 true true false
```

- `find`/`findLast` return an element (or `undefined`), `findIndex`/`findLastIndex` an index (or `-1`).
- `includes` finds `NaN`, while `indexOf` does not (different comparison algorithms).
- `at(-1)` is the last element.
- `some` and `every` on an empty array give `false` and `true` respectively.

## map, filter, reduce, flat

```js
console.log([1, 2, 3].map(x => x * 2), [1, 2, 3, 4].filter(x => x % 2), [1, 2, 3].reduce((s, x) => s + x));
console.log([[1, 2], [3, [4]]].flat(), [[1, 2], [3, [4]]].flat(Infinity), [1, 2].flatMap(x => [x, x * 10]));
console.log([].reduce((a, b) => a + b, 'init'), [1, 2, 3].reduceRight((a, x) => a + x, ''));
try { [].reduce((a, b) => a + b) } catch (e) { console.log(e.name + ': ' + e.message) }
console.log(Object.groupBy([1, 2, 3, 4, 5], n => (n % 2 ? 'odd' : 'even')));
```

```text
[ 2, 4, 6 ] [ 1, 3 ] 6
[ 1, 2, 3, [ 4 ] ] [ 1, 2, 3, 4 ] [ 1, 10, 2, 20 ]
init 321
TypeError: Reduce of empty array with no initial value
[Object: null prototype] { odd: [ 1, 3, 5 ], even: [ 2, 4 ] }
```

- `map` transforms each element; `filter` keeps the matching ones; `reduce(function, initial)` folds the array into one value.
- `flat(depth)` "flattens" nesting (`Infinity` — completely); `flatMap` = `map` + `flat(1)`.
- `reduce` on an empty array without an initial value is a `TypeError`: **always give an initial value**.
- `reduceRight` goes from right to left.

## Sorting

```js
console.log([10, 9, 1].sort(), [10, 9, 1].sort((a, b) => a - b));
console.log(['b', 'a', 'C'].sort(), ['b', 'a', 'C'].sort((x, y) => x.localeCompare(y)), [3, undefined, 1, , 2].sort());
const st = [{ k: 1, v: 'a' }, { k: 0, v: 'b' }, { k: 1, v: 'c' }, { k: 0, v: 'd' }];
console.log(st.sort((x, y) => x.k - y.k).map(o => o.v).join(''));
```

```text
[ 1, 10, 9 ] [ 1, 9, 10 ]
[ 'C', 'a', 'b' ] [ 'a', 'b', 'C' ] [ 1, 2, 3, undefined, <1 empty item> ]
bdac
```

- Without a comparison function `sort` compares the **string representations**: `10` goes before `9`.
- The comparison function `(a, b) => a - b` returns a negative number, zero or a positive number.
- Strings are sorted by character codes by default (`'C'` before `'a'`); for a "human" order use `localeCompare`.
- `undefined` and holes go to the end.
- The sort is **stable**: elements with an equal key keep the original order (`'bd'` and `'ac'` — as they were).

## Iteration

```js
for (const [i, v] of ['x', 'y'].entries()) console.log(i, v);
console.log([...['a', 'b'].keys()]);
const arr = [1, 2, 3]; arr.extra = 'e';
const ks = []; for (const i in arr) ks.push(i);
console.log(ks, arr.length);
```

```text
0 x
1 y
[ 0, 1 ]
[ '0', '1', '2', 'extra' ] 3
```

- `for...of` iterates values, `entries()` gives `[index, value]` pairs, `keys()` gives indexes.
- `for...in` iterates **string keys** and includes added properties (`'extra'`): it is not used for arrays.

## Copying and comparing

```js
const o = [{ x: 1 }]; const c = [...o]; c[0].x = 2;
console.log(o[0].x, [1] === [1], JSON.stringify([1, 2]) === JSON.stringify([1, 2]));
function f() { return Array.from(arguments).map(x => x * 2); }
console.log(f(1, 2), Array.prototype.map.call('abc', c => c.toUpperCase()), Array.from({ 0: 'a', 1: 'b', length: 2 }));
```

```text
2 false true
[ 2, 4 ] [ 'A', 'B', 'C' ] [ 'a', 'b' ]
```

- `[...o]` and `slice()` are **shallow** copies: the nested object is shared (`o[0].x` became `2`); for a deep copy use `structuredClone`.
- Arrays are compared by reference; comparing content is element by element (`JSON.stringify` does not work for all values, [module 05](../05-objects-and-prototypes/advanced.en.md#deep-copying)).
- Array methods work with "array-like" objects (`arguments`, a string, `{ length: 2, 0: ..., 1: ... }`) through `Array.from` or `call`.

## An analogy: a warehouse conveyor

An array is a conveyor belt with numbered cells. `map` passes each item through a machine and puts the result on a new belt, `filter` removes the unneeded, `reduce` dumps everything into one box. The machines do not damage the original belt (unless `sort`, `push`, `splice` are used: they rearrange items on the belt itself). A `Map` is a "key — value" card index with any keys and preserved order, a `Set` is a box of unique items.

```mermaid
flowchart LR
    L["lines (4)"] -->|"map qty*price"| T["totals: 900 1200 900 2400"]
    T -->|"reduce +"| S["5400"]
    L -->|"Object.groupBy cat"| G["tea: 2, mug: 2"]
    L -->|"Map sku to qty"| M["B-2:2  A-1:3  C-3:10"]
```

## A scenario: totals over order lines

Four order lines are processed in `lines.js`: sums, a filter, sorting (with a typical trap), grouping by category, a tally by SKU in a `Map`, unique values in a `Set`, and then several non-obvious places — `NaN`, holes in an array and shared references in a copy:

```js
// Arrays and collections: processing order lines.
const lines = [
  { sku: 'B-2', cat: 'tea', qty: 2, price: 450 },
  { sku: 'A-1', cat: 'mug', qty: 1, price: 1200 },
  { sku: 'C-3', cat: 'tea', qty: 10, price: 90 },
  { sku: 'A-1', cat: 'mug', qty: 2, price: 1200 },
];

// map / filter / reduce
const totals = lines.map((l) => l.qty * l.price);
const big = lines.filter((l) => l.qty * l.price >= 900);
const sum = totals.reduce((acc, t) => acc + t, 0);
console.log(totals, big.map((l) => l.sku), sum);

// the default sort converts to strings
console.log([10, 9, 1, 100].sort(), [10, 9, 1, 100].sort((a, b) => a - b));

// sort mutates; toSorted copies
const bySku = lines.toSorted((a, b) => a.sku.localeCompare(b.sku));
console.log(lines[0].sku, bySku[0].sku);

// grouping
const byCat = Object.groupBy(lines, (l) => l.cat);
console.log(Object.keys(byCat), byCat.tea.length);

// Map: totals per sku; Set: unique categories
const perSku = new Map();
for (const l of lines) perSku.set(l.sku, (perSku.get(l.sku) ?? 0) + l.qty);
console.log(perSku, [...perSku.entries()].sort((a, b) => b[1] - a[1])[0]);
console.log(new Set(lines.map((l) => l.cat)), new Set(lines.map((l) => l.sku)).size);

// object keys are strings; Map keys can be anything
const o = {}; o[1] = 'a'; o['1'] = 'b';
const m = new Map(); m.set(1, 'a'); m.set('1', 'b');
console.log(Object.keys(o).length, m.size);

// find vs filter, at, includes with NaN, holes
console.log(lines.find((l) => l.cat === 'tea').sku, lines.at(-1).sku, [NaN].includes(NaN), [NaN].indexOf(NaN));
const holes = [1, , 3];
console.log(holes.length, holes.map((x) => x * 2), 1 in holes);

// mutation during iteration and shallow copies
const copy = [...lines];
copy[0].qty = 99;
console.log(lines[0].qty, copy === lines, [1, 2, 3].at(5), Array.from({ length: 3 }, (_, i) => i * i));
console.log([[1, [2]], [3]].flat(), [[1, [2]], [3]].flat(Infinity), ['a', 'b'].entries().toArray());
```

```text
[ 900, 1200, 900, 2400 ] [ 'B-2', 'A-1', 'C-3', 'A-1' ] 5400
[ 1, 10, 100, 9 ] [ 1, 9, 10, 100 ]
B-2 A-1
[ 'tea', 'mug' ] 2
Map(3) { 'B-2' => 2, 'A-1' => 3, 'C-3' => 10 } [ 'C-3', 10 ]
Set(2) { 'tea', 'mug' } 3
1 2
B-2 A-1 true -1
3 [ 2, <1 empty item>, 6 ] false
99 false undefined [ 0, 1, 4 ]
[ 1, [ 2 ], 3 ] [ 1, 2, 3 ] [ [ 0, 'a' ], [ 1, 'b' ] ]
```

### Walkthrough

- `map` returned an array of sums `[900, 1200, 900, 2400]`, `filter` kept lines from 900 and `reduce` with the initial value `0` gave `5400`. The initial value is required: `reduce` without it throws an error on an empty array. All three methods return new values and do not change `lines`.
- `[10, 9, 1, 100].sort()` gave `[1, 10, 100, 9]`: without a comparison function `sort` converts elements to strings and compares character by character. Numbers need `(a, b) => a - b`. `sort` changes the array in place while `toSorted` returns a copy: `lines[0].sku` stayed `B-2`, `bySku[0].sku` is `A-1`. For strings with a locale `localeCompare` is used.
- `Object.groupBy` splits an array into an object "category → list" (`tea` and `mug` have two lines each). The method is available in Node.js 21+ and modern browsers; there is `Map.groupBy` for a `Map` result.
- The `Map` accumulated quantity by SKU: `A-1` occurred twice, total `3`; `get(...) ?? 0` sets the initial value (here exactly `??` is needed, not `||`, see [module 02](../02-types-and-values/basics.en.md)). Sorting `[...perSku.entries()]` picked the most frequent SKU. The `Set` kept two unique categories and three SKUs.
- Object keys are always strings: `o[1]` and `o["1"]` are one property (`Object.keys(o).length` equals `1`), while in a `Map` a numeric and a string key differ (`size` equals `2`). So `Map` is used for dictionaries with arbitrary keys.
- `[NaN].includes(NaN)` is true while `indexOf(NaN)` gives `-1`: `includes` uses the "same value" comparison, `indexOf` strict equality. An array with a hole `[1, , 3]` has `length` `3`, `map` visits only existing elements and keeps the hole. `at(-1)` takes the last element, while `[1, 2, 3].at(5)` gives `undefined`.
- `[...lines]` copies the array but not the objects in it: `copy[0].qty = 99` also changed `lines[0]` (`99`) although `copy === lines` is false. It is the same shallow copying as in [module 05](../05-objects-and-prototypes/basics.en.md).

## When to use what

| Task | Solution | Why |
|---|---|---|
| transform each element | `map` | a new array |
| keep the suitable ones | `filter` | a new array |
| fold into one value | `reduce` (with an initial value) | a sum, a dictionary |
| find the first | `find`, `findIndex` | stops at the first |
| check a condition | `some`, `every` | no extra pass |
| sort without changing the original | `toSorted` | a copy |
| group | `Object.groupBy`, `Map.groupBy` | a ready result |
| a dictionary with any keys | `Map` | keys are not only strings |
| unique values | `Set` | constant-time lookup |
| a queue, a stack | `push`/`pop`, `shift` | `shift` is slower on large arrays |

Comparison: chains of `map`/`filter`/`reduce` resemble LINQ in C# and Python generator expressions ([Python: data structures](../../../python/modules/02-types-and-data-structures/basics.en.md)) but run eagerly rather than lazily: each step creates a new array (lazy evaluation is iterators, [module 11](../11-iterators-and-generators/basics.en.md)). For very large data or frequent operations by key `Map` is better, for typed numeric data `Float64Array` and other typed arrays.

## Try it yourself

1. What will `[3, 20, 100].sort()` print? How to get numeric order?
2. What will `[].reduce((a, b) => a + b)` and `[].reduce((a, b) => a + b, 0)` return?
3. How to get the total quantity by category (`tea` → 12, `mug` → 3) through `reduce`?

<details>
<summary>Answers</summary>

1. `[100, 20, 3]`: string comparison puts `"100"` before `"20"`. Numeric order is `sort((a, b) => a - b)`.
2. The first call throws `TypeError: Reduce of empty array with no initial value`, the second returns `0`.
3. `lines.reduce((acc, l) => { acc[l.cat] = (acc[l.cat] ?? 0) + l.qty; return acc; }, {})` gives `{ tea: 12, mug: 3 }`.

</details>

## Beginner mistakes

- ❌ `Array(3)` instead of `[3]` or `Array.of(3)` → ✅ remember the holes.
- ❌ `[10, 9, 1].sort()` for numbers → ✅ `sort((a, b) => a - b)`.
- ❌ `sort()` on an array that must not be changed → ✅ `toSorted()`.
- ❌ `reduce` without an initial value → ✅ give one.
- ❌ `for...in` over an array → ✅ `for...of`.
- ❌ Treating `[...arr]` as a deep copy → ✅ `structuredClone`.
- ❌ Looking for `NaN` through `indexOf` → ✅ `includes`.

## Summary

- `map`, `filter`, `reduce`, `find`, `some`, `every` do not change the source array; `push`, `splice`, `sort`, `reverse` do.
- `sort` without a comparison function sorts as strings; for a copy there is `toSorted`.
- `Object.groupBy` and `Map` solve grouping and tallying by key.
- Object keys are strings, `Map` keys are any values; a `Set` stores unique values.
- An array copy is shallow: objects inside stay shared.

**Next:** in the scenario the SKU, category and sum are simple values, while prices and dates have to be formatted and parsed. Strings, numbers, dates and regular expressions are covered in [module 08](../08-strings-numbers-dates-regex/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md) — `Set`, `Map`, weak collections, typed arrays
- Earlier: [05 · Objects and prototypes](../05-objects-and-prototypes/overview.en.md) (`Object.groupBy`, `structuredClone`)

## Sources

- [MDN: Array](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Array)
- [MDN: Indexed collections](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Guide/Indexed_collections)
- [MDN: Array.prototype.sort()](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Array/sort)
- [MDN: Sparse arrays](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Array#sparse_arrays)
- [ECMAScript: Array Objects](https://tc39.es/ecma262/#sec-array-objects)
