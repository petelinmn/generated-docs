---
title: "Iterators and generators: basics"
lang: en
track: javascript
kind: module
doc: basics
slug: 11-iterators-and-generators
part: 2
tags: [iterator, iterable, for-of, spread, generator, yield, lazy-evaluation]
versions: "ECMAScript 2025+, Node.js 24.15 LTS"
status: draft
updated: 2026-12-24
---

# Iterators and generators: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [07 · Arrays and collections](../07-arrays-and-collections/overview.en.md), [10 · Closures and functional style](../10-closures-and-functional/overview.en.md) · **Time:** ~2.5 h

All examples were run on Node.js 24.15; the files sit next to a `package.json` (`{"type": "module"}`).

## What this module is about

The `for...of` loop, the spread `[...x]`, array destructuring and `Map` work with one shared protocol — iteration. The module explains this protocol, generators (`function*`), lazy sequences and iterator helper methods using the example of reading orders page by page. Arrays, `Map` and `Set` from [module 07](../07-arrays-and-collections/basics.en.md) are ready iterables and the functions from [module 10](../10-closures-and-functional/basics.en.md) build chains; a generator combines both approaches and keeps its state between requests.

By the end of the module the reader can:

- explain the protocol `Symbol.iterator`, `next()` and `done`;
- write generators and delegate to others through `yield*`;
- read data lazily and stop when the result is found;
- make your own class iterable and use iterator `take`, `map`, `filter`.

## Why it matters

Walking over values is everywhere: arrays, strings, `Map`, `Set`, query results. The iteration protocol gives one way to walk over any source and lets you describe your own. Generators give lazy sequences, including infinite ones.

## The iteration protocol

An iterator is an object with a method `next()` that returns `{ value, done }`. An iterable is an object that has a method `[Symbol.iterator]()` returning an iterator:

```js
const it = [10, 20][Symbol.iterator]();
console.log(it.next(), it.next(), it.next(), typeof it[Symbol.iterator], it[Symbol.iterator]() === it);
console.log(Object.prototype.toString.call(it), Object.prototype.toString.call(function* () {}()));
```

```text
{ value: 10, done: false } { value: 20, done: false } { value: undefined, done: true } function true
[object Array Iterator] [object Generator]
```

- While values remain, `done` is `false`; after the end — `{ value: undefined, done: true }`.
- Built-in iterators have their own `[Symbol.iterator]` that returns themselves (`true`): an iterator is itself iterable.

## What accepts iterables

```js
console.log([...'a😀b'], [...new Map([[1, 'x']])], [...new Set([1, 1, 2])], Object.entries({ a: 1 }));
console.log([...[1, 2].entries()], [...[1, 2].keys()]);
```

```text
[ 'a', '😀', 'b' ] [ [ 1, 'x' ] ] [ 1, 2 ] [ [ 'a', 1 ] ]
[ [ 0, 1 ], [ 1, 2 ] ] [ 0, 1 ]
```

- A string is iterated by **Unicode code points**, not code units: `😀` is one element ([module 08](../08-strings-numbers-dates-regex/overview.en.md)).
- `Map` yields `[key, value]` pairs, `Set` yields values without repeats.
- Consumers of iterables: `for...of`, spread (`...`), destructuring, `Array.from`, `new Map(...)`, `new Set(...)`, `Promise.all`, and others.
- A plain object is not iterable: `Object.entries(obj)` turns it into an iterable array of pairs.

```js
try { for (const x of {}) ; } catch (e) { console.log(e.name + ': ' + e.message) }
try { [...123] } catch (e) { console.log(e.name + ': ' + e.message) }
```

```text
TypeError: {} is not iterable
TypeError: 123 is not iterable
```

## Your own iterable

```js
class Range {
  constructor(a, b) { this.a = a; this.b = b }
  [Symbol.iterator]() {
    let i = this.a, b = this.b;
    return { next: () => i < b ? { value: i++, done: false } : { value: undefined, done: true } };
  }
}
console.log([...new Range(0, 3)], Array.from(new Range(1, 4)), Math.max(...new Range(0, 5)));
const [p, q] = new Range(5, 10); console.log(p, q);
for (const v of new Range(0, 2)) console.log('v', v);
```

```text
[ 0, 1, 2 ] [ 1, 2, 3 ] 4
5 6
v 0
v 1
```

The state (`i`) lives in a closure: every call of `[Symbol.iterator]()` creates an independent walk.

## Generators

A function with an asterisk, `function*`, is a generator. A call does not run the body but returns a generator object; `yield` pauses execution and hands out a value:

```js
function* gen() { console.log('start'); const x = yield 1; console.log('got', x); const y = yield x * 2; return y; }
const g = gen();
console.log(g.next('ignored')); console.log(g.next(5)); console.log(g.next('end')); console.log(g.next());
```

```text
start
{ value: 1, done: false }
got 5
{ value: 10, done: false }
{ value: 'end', done: true }
{ value: undefined, done: true }
```

- The body starts running only at the first `next()`; the argument of the first `next` is discarded.
- `next(5)` returns `5` as the result of the expression `yield 1`.
- `return` sets the last value with `done: true`; after that — `{ value: undefined, done: true }`.
- A generator can be walked **once**: a repeated `[...once]` gives an empty array.

The same `Range` is shorter with a generator:

```js
class Countdown { constructor(n) { this.n = n } *[Symbol.iterator]() { for (let i = this.n; i > 0; i--) yield i; } }
console.log([...new Countdown(3)]);
```

```text
[ 3, 2, 1 ]
```

## Laziness and infinite sequences

A generator computes the next value only on request, so it can be infinite:

```js
function* nat() { let n = 0; while (true) yield n++; }
function* take(n, it) { let i = 0; for (const v of it) { if (i++ >= n) return; yield v; } }
console.log([...take(5, nat())]);
function* r() { yield 1; return 99; } console.log([...r()]);
```

```text
[ 0, 1, 2, 3, 4 ]
[ 1 ]
```

- `take` stops the infinite walk: `for...of` does not reach the end.
- `for...of` and spread **ignore** the `return` value (`99` did not get into the result).

## An analogy: handing out cards one at a time

An ordinary array is a stack of cards on a table: all are already in view and take space. An iterator is a dealer who hands out one card on request and remembers where it stopped. A generator is a dealer "paused" by the `yield` operator: it freezes at the handout and continues from the same place when asked for the next. If the reader had enough with three cards, the rest are not taken from the box at all.

```mermaid
sequenceDiagram
    participant C as consumer (find)
    participant O as orders()
    participant P as pages()
    C->>O: next()
    O->>P: next()
    P-->>O: page 1 (yield)
    O-->>C: order 1
    Note over C,P: ... until the order is found
    C->>O: return()
    O->>P: return() runs finally
```

## A scenario: reading orders page by page

The generator `pages(size)` reads a "database" of seven orders in pages and prints a message at each page read, while `orders` unfolds pages into a stream of orders. This shows how much data is really read. Then: a chain of iterator methods, generator single-use, the manual protocol, your own iterable class and an infinite generator. The file `pages.js`:

```js
// Iterators and generators: reading a paginated source lazily.
const database = Array.from({ length: 7 }, (_, i) => ({ id: i + 1, total: (i + 1) * 100 }));
let pagesRead = 0;

function* pages(size) {
  try {
    for (let from = 0; from < database.length; from += size) {
      pagesRead++;
      console.log(`  (read page ${pagesRead})`);
      yield database.slice(from, from + size);
    }
  } finally {
    console.log('  (cleanup: connection closed)');
  }
}

function* orders(size) {
  for (const page of pages(size)) yield* page;
}

// lazy: only as many pages are read as needed
console.log('first big order:', orders(3).find((o) => o.total >= 400));
console.log('pages read:', pagesRead);

// iterator helpers chain lazily as well
pagesRead = 0;
const top = orders(3).filter((o) => o.id % 2 === 1).map((o) => o.total).take(2).toArray();
console.log('odd ids, first two totals:', top, '| pages read:', pagesRead);

// a generator is single-use
pagesRead = 0;
const gen = orders(10);
console.log([...gen].length, [...gen].length);

// manual protocol
const it = [10, 20][Symbol.iterator]();
console.log(it.next(), it.next(), it.next());

// your own iterable
class DateRange {
  constructor(from, days) { this.from = from; this.days = days; }
  *[Symbol.iterator]() {
    for (let d = 0; d < this.days; d++) yield new Date(this.from + d * 86400000).toISOString().slice(0, 10);
  }
}
console.log([...new DateRange(Date.UTC(2024, 11, 30), 4)], Math.max(...[3, 9, 4]), Array.from(new DateRange(0, 2)));

// infinite sequence + a two-way generator
function* ids(start = 1) { let n = start; while (true) { const reset = yield n++; if (reset) n = start; } }
const g = ids(100);
console.log(g.next().value, g.next().value, g.next(true).value, g.next().value);

// for...of over a Map, a string and an object (not iterable)
for (const [k, v] of new Map([['a', 1]])) console.log(k, v);
console.log([...'héé'].length);
try { for (const x of { a: 1 }) { } } catch (e) { console.log(e.name + ':', e.message); }
```

```text
  (read page 1)
  (read page 2)
  (cleanup: connection closed)
first big order: { id: 4, total: 400 }
pages read: 2
  (read page 1)
  (cleanup: connection closed)
odd ids, first two totals: [ 100, 300 ] | pages read: 1
  (read page 1)
  (cleanup: connection closed)
7 0
{ value: 10, done: false } { value: 20, done: false } { value: undefined, done: true }
[ '2024-12-30', '2024-12-31', '2025-01-01', '2025-01-02' ] 9 [ '1970-01-01', '1970-01-02' ]
100 101 100 101
a 1
3
TypeError: {(intermediate value)} is not iterable
```

### Walkthrough

- `orders(3).find(...)` found order no. 4 after reading two pages: the third was not read at all, and the `finally` in `pages` fired right after the find (`cleanup: connection closed`). When a consumer stops iteration before the end (`find`, `take`, `break`) it calls `return()` on the generator and `finally` blocks run. That is why generators suit resources that must be closed.
- The methods `filter`, `map`, `take`, `toArray` on an iterator (Node.js 22+) form a lazy chain: to get two odd orders one page was read (`pages read: 1`). The same code through arrays `.filter().map().slice(0, 2)` would read everything first.
- A generator is single-use: `[...gen].length` gives `7` and the second time `0` because the iterator is exhausted. An iterable object (an array, a `Map`, our `DateRange`) creates a new iterator on each `for...of`; an iterator (the result of calling a generator) has to be created anew.
- The manual protocol: `[10, 20][Symbol.iterator]()` returns an iterator, `next()` yields `{ value, done }` and after the end `{ value: undefined, done: true }`. Any object with a method `[Symbol.iterator]()` returning such an iterator is iterable. The class `DateRange` implements it with a generator `*[Symbol.iterator]()`, after which `...`, `Array.from` and `for...of` work.
- The generator `ids` is infinite but safe: values are computed on request. `yield` sends a value out and the argument of `next(true)` comes in as the result of the `yield` expression: the third call `next(true)` reset the counter to `100`. An infinite generator cannot be unfolded through `[...]`; it is limited by `take`, `break` or `return`.
- Strings iterate by Unicode characters (`[...'héé'].length` equals `3`) while an ordinary object is not iterable: `for (const x of { a: 1 })` gives `TypeError ... is not iterable`. For objects `Object.entries(obj)` is used.

## Iterators in everyday code

The iteration protocol stands behind most familiar constructs: `for...of` over an array, `new Set(iterable)`, `Promise.all(iterable)`, `Object.fromEntries(iterable)`, `Array.from`. So any generator can be passed to these functions without conversion. The `entries()` method of an array and a `Map` returns an iterator of pairs and `keys()` and `values()` return iterators of keys and values: there is no point in making an array of them if only iteration is needed. In practice generators are most often needed in three places: reading large or paginated sources, infinite counters and identifiers, and walking trees through `yield*` (a recursive generator gives nodes one at a time rather than collecting the whole list).

## When to use what

| Task | Solution | Why |
|---|---|---|
| the data is small and the whole list is needed | an array | simple |
| the source is large or paginated | a generator | reads as needed |
| stop at the first suitable | `find`, `take`, `break` over an iterator | the rest is not read |
| your class works in `for...of` | `*[Symbol.iterator]()` | the protocol |
| an infinite sequence | a generator with `take` | values on request |
| asynchronous pages | `async function*` and `for await` | ([module 12](../12-promises-and-async-await/basics.en.md)) |
| a `map`/`filter` chain over an iterator | iterator methods (Node.js 22+) | no intermediate arrays |

Comparison: JavaScript generators resemble Python generators (`yield`, `yield from` ↔ `yield*`) ([Python: iterators and generators](../../../python/modules/07-iterators-and-generators/basics.en.md)) and `IEnumerable` with `yield return` in C#. JavaScript's distinction is the two-way `next(value)` and the `return()` call on early exit. For asynchronous data streams there is `async function*`, and for streams in Node.js ([module 16](../16-nodejs-files-streams-processes/overview.en.md)) `Readable` with the same `for await` protocol.

## Try it yourself

1. What will `const it = orders(3); it.next(); it.return(); console.log(it.next())` print? Will `cleanup` be printed?
2. What happens if `while (true)` is removed in `ids` and `return n` is written?
3. How to make the object `{ a: 1, b: 2 }` iterable in `for...of`?

<details>
<summary>Answers</summary>

1. `{ value: undefined, done: true }`; yes, `cleanup` is printed on `return()` because the generator was paused inside `try`.
2. The generator gives one value through `return` (it lands in `{ value, done: true }`, but `for...of` and `[...]` do not show the `return` value), so the sequence becomes empty when iterated.
3. Iterate `Object.entries(obj)` or add to the object a method `*[Symbol.iterator]() { yield* Object.entries(this); }`.

</details>

## Beginner mistakes

- ❌ Walking a plain object with `for...of` → ✅ `Object.entries(obj)`.
- ❌ Expecting `[...nat()]` of an infinite generator to finish → ✅ limit with `take` or `break`.
- ❌ Reusing a generator → ✅ create a new one by calling the function.
- ❌ Expecting `return` to produce a value in `for...of` → ✅ use `yield`.
- ❌ Calling `new` on a generator → ✅ an ordinary call (`new gen()` is a `TypeError`).

## Summary

- An iterable has `[Symbol.iterator]()`, an iterator has `next()` with `{ value, done }`.
- `for...of`, `...`, `Array.from`, destructuring and `Map`/`Set` use one protocol.
- A generator pauses at `yield`, keeps state and computes values lazily; `yield*` delegates.
- An early exit calls `return()` and `finally` blocks; a generator is single-use.
- Iterator methods (`map`, `filter`, `take`, `toArray`) give lazy chains.

**Next:** in the scenario pages were read synchronously while a real database or network answers with a delay. How to wait for a result without blocking the program is explained by [module 12](../12-promises-and-async-await/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md) — a two-way `yield`, `yield*`, helpers, async iterators
- Earlier: [07 · Arrays and collections](../07-arrays-and-collections/basics.en.md#iteration)

## Sources

- [MDN: Iteration protocols](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Iteration_protocols)
- [MDN: function*](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Statements/function*)
- [MDN: yield](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Operators/yield)
- [MDN: for...of](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Statements/for...of)
