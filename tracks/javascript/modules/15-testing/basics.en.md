---
title: "Testing: basics"
lang: en
track: javascript
kind: module
doc: basics
slug: 15-testing
part: 2
tags: [node-test, assert, describe, hooks, async-test, subtests, skip, todo]
versions: "Node.js 24.15 LTS (node:test, node:assert)"
status: draft
updated: 2026-12-24
---

# Testing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [09 · Modules](../09-modules/overview.en.md), [12 · Promises and async/await](../12-promises-and-async-await/overview.en.md), [14 · Errors and debugging](../14-errors-and-debugging/overview.en.md) · **Time:** ~2.5 h

## What this module is about

A test is a program that checks a program: it calls the code with known input and compares the result with the expected one. Automated tests let code be changed without fear because a breakage is seen at once. The module shows the built-in runner `node:test`: tests and suites, assertions, hooks, asynchronous tests, mocks and coverage. The code under test is a cart class in the spirit of [module 06](../06-classes/basics.en.md) whose errors differ by type ([module 14](../14-errors-and-debugging/basics.en.md)), and the payment service is substituted with a stub so that the check does not go to the network ([module 12](../12-promises-and-async-await/basics.en.md)).

By the end of the module the reader can:

- write tests with `describe`, `it`, `assert` and run them through `node --test`;
- check exceptions and asynchronous code (`assert.throws`, `assert.rejects`);
- replace dependencies with mocks and control timers;
- read the report, the exit code and coverage.

All examples were run on Node.js 24.15 in a folder with a `package.json` (`{"type": "module"}`). The code under test is in `lib/math.js`:

```js
export const add = (a, b) => a + b;
export function divide(a, b) { if (b === 0) throw new RangeError('division by zero'); return a / b; }
export async function fetchUser(id, client) { const r = await client.get(`/users/${id}`); if (!r.ok) throw new Error('not ok'); return r.json(); }
export function untested(x) { return x > 0 ? 'pos' : 'neg'; }
```

## Why it matters

Tests fix the expected behavior and catch regressions when things change. The built-in Node.js runner lets you start without installing packages.

## The first test

The file `test/basic.test.js`:

```js
import { test, describe, it } from 'node:test';
import assert from 'node:assert/strict';
import { add, divide } from '../lib/math.js';

test('add works', () => { assert.equal(add(1, 2), 3); });

describe('divide', () => {
  it('divides', () => { assert.equal(divide(6, 3), 2); });
  it('throws on zero', () => { assert.throws(() => divide(1, 0), { name: 'RangeError', message: 'division by zero' }); });
  it('deep equality', () => { assert.deepEqual({ a: [1, 2] }, { a: [1, 2] }); });
  it.skip('skipped one', () => { assert.fail('never runs'); });
  it.todo('todo one');
});
```

Run: `node --test`.

```text
✔ add works (0.616ms)
▶ divide
  ✔ divides (0.1988ms)
  ✔ throws on zero (0.6042ms)
  ✔ deep equality (0.4495ms)
  ﹣ skipped one (0.0885ms) # SKIP
  ✔ todo one (0.0621ms) # TODO
✔ divide (1.7438ms)
```

- `test(name, fn)` declares a test. A test **passes** if the function finished without an exception and **fails** if it threw an error.
- `describe(name, fn)` groups tests into a suite, `it` is a synonym of `test` inside a suite.
- `it.skip(…)` skips a test (`# SKIP`), `it.todo(…)` marks a planned one (`# TODO`, not counted as a failure).
- The execution times will differ.

## Assertions (assert)

The `node:assert` module throws an `AssertionError` if a condition is not met. Import the **strict** mode — `node:assert/strict`:

| Assertion | Checks |
|---|---|
| `assert.ok(x)` | the value is truthy |
| `assert.equal(a, b)` | strict equality by `Object.is` (in the experiment `assert.strictEqual(NaN, NaN)` passes) |
| `assert.notEqual(a, b)` | strict inequality |
| `assert.deepEqual(a, b)` | deep strict equality of objects, arrays, `Map`, `Set` |
| `assert.throws(fn, expected)` | `fn` throws an error matching `expected` (a class, an object, a regular expression) |
| `assert.rejects(promise, expected)` | the promise is rejected |
| `assert.match(str, re)` | the string matches the regular expression |
| `assert.fail(msg)` | an unconditional failure |

In the plain `node:assert` without `/strict`, `equal` and `deepEqual` compare loosely (`'1'` equals `1`): bugs slip through, so use the strict mode ([expert theory](expert.en.md#reference)).

On failure the runner shows the difference:

```text
✖ fails with diff
  AssertionError [ERR_ASSERTION]: Expected values to be strictly deep-equal:
  + actual - expected

    {
      a: 1,
      b: [
        1,
  +     2
  -     3
      ]
    }
```

## Hooks

Hooks prepare the environment and clean up after:

```js
import { describe, it, before, after, beforeEach, afterEach } from 'node:test';
describe('hooks', () => {
  const order = [];
  before(() => order.push('before'));
  after(() => { order.push('after'); console.log('# hooks order:', order.join(',')); });
  beforeEach(() => order.push('beforeEach'));
  afterEach(() => order.push('afterEach'));
  it('first', () => order.push('first'));
  it('second', () => order.push('second'));
});
```

```text
# hooks order: before,beforeEach,first,afterEach,beforeEach,second,afterEach,after
```

`before` and `after` run once per suite, `beforeEach` and `afterEach` around every test.

## Async tests and subtests

```js
import { test } from 'node:test';
import assert from 'node:assert/strict';
test('async and rejects', async () => {
  await assert.rejects(Promise.reject(new TypeError('bad')), TypeError);
  assert.equal(await Promise.resolve(5), 5);
});
test('subtests', async (t) => {
  await t.test('child 1', () => assert.ok(true));
  await t.test('child 2', () => assert.ok(true));
});
```

```text
✔ async and rejects (0.2662ms)
▶ subtests
  ✔ child 1 (0.1486ms)
  ✔ child 2 (0.0661ms)
✔ subtests (0.5283ms)
```

- An async test is an `async` function; the runner waits for the promise. **Do not forget `await`** before `assert.rejects`: otherwise the test ends before the check.
- Subtests are created with `t.test(...)` and `await`.

## The exit code

`node --test` exits with code `0` if all tests passed and `1` if at least one failed (in the experiment). That is why the command goes into CI and `npm test`:

```json
{ "scripts": { "test": "node --test" } }
```

## An analogy: a pre-flight checklist

Tests are a pilot's checklist: before every flight (a code change) the same items are walked through and if one fails the plane does not take off (exit code 1, the build fails). A mock is a simulator instead of a real plane: it behaves like the needed part of the system and records what was done to it. Coverage shows which items of the list have never been checked at all.

```mermaid
flowchart LR
    T["test('sums the lines')"] --> A["arrange: new Cart(prices)"]
    A --> B["act: add('mug').add('tea', 2)"]
    B --> C["assert: total equals 2100"]
    C -->|"passes"| P["exit 0"]
    C -->|"AssertionError"| F["exit 1"]
```

## A scenario: tests of a cart and checkout

The class `Cart` calculates an order total and the function `checkout` charges it through a payment service. The tests check the total, errors on invalid input, checkout with a substituted service, an empty cart, a payment failure and timers. The files `cart.js` and `test/cart.test.js` (the runner finds `*.test.js` in `test/` itself), `package.json` with `"type": "module"` and the script `"test": "node --test"`. Then a defect is introduced on purpose and a coverage check is run:

```js
// cart.js
export class Cart {
  #lines = [];
  constructor(prices) { this.prices = prices; } // prices: { sku: cents }
  add(sku, qty = 1) {
    if (!(sku in this.prices)) throw new RangeError(`unknown sku: ${sku}`);
    if (!Number.isInteger(qty) || qty < 1) throw new TypeError('qty must be a positive integer');
    this.#lines.push({ sku, qty });
    return this;
  }
  get total() { return this.#lines.reduce((sum, l) => sum + this.prices[l.sku] * l.qty, 0); }
  get size() { return this.#lines.length; }
}

export async function checkout(cart, payments) {
  if (cart.size === 0) throw new Error('empty cart');
  const receipt = await payments.charge(cart.total);
  return { ok: true, receipt, total: cart.total };
}

// test/cart.test.js
import { describe, it, beforeEach, mock } from 'node:test';
import assert from 'node:assert/strict';
import { Cart, checkout } from '../cart.js';

const prices = { mug: 1200, tea: 450 };

describe('Cart', () => {
  let cart;
  beforeEach(() => { cart = new Cart(prices); }); // a fresh cart for every test

  it('sums the lines', () => {
    cart.add('mug').add('tea', 2);
    assert.equal(cart.total, 2100);
  });

  it('rejects an unknown sku', () => {
    assert.throws(() => cart.add('car'), { name: 'RangeError', message: 'unknown sku: car' });
  });

  for (const qty of [0, -1, 1.5, '2']) {
    it(`rejects qty ${JSON.stringify(qty)}`, () => {
      assert.throws(() => cart.add('mug', qty), TypeError);
    });
  }
});

describe('checkout', () => {
  it('charges the total with a mocked payment service', async () => {
    const charge = mock.fn(async (cents) => `receipt-${cents}`);
    const cart = new Cart(prices).add('mug');
    const result = await checkout(cart, { charge });
    assert.deepEqual(result, { ok: true, receipt: 'receipt-1200', total: 1200 });
    assert.equal(charge.mock.callCount(), 1);
    assert.deepEqual(charge.mock.calls[0].arguments, [1200]);
  });

  it('does not call the service for an empty cart', async () => {
    const charge = mock.fn();
    await assert.rejects(checkout(new Cart(prices), { charge }), /empty cart/);
    assert.equal(charge.mock.callCount(), 0);
  });

  it('propagates a payment failure', async () => {
    const charge = async () => { throw new Error('card declined'); };
    await assert.rejects(checkout(new Cart(prices).add('tea'), { charge }), { message: 'card declined' });
  });

  it('uses fake timers', async (t) => {
    t.mock.timers.enable({ apis: ['setTimeout'] });
    let fired = false;
    setTimeout(() => { fired = true; }, 60_000);
    t.mock.timers.tick(60_000);
    assert.equal(fired, true);
  });
});
```

```text
$ npm test    # node --test
▶ Cart
  ✔ sums the lines (5.5063ms)
  ✔ rejects an unknown sku (5.0902ms)
  ✔ rejects qty 0 (1.0222ms)
  ✔ rejects qty -1 (1.1986ms)
  ✔ rejects qty 1.5 (1.0619ms)
  ✔ rejects qty "2" (0.8945ms)
✔ Cart (18.6177ms)
▶ checkout
  ✔ charges the total with a mocked payment service (5.8948ms)
  ✔ does not call the service for an empty cart (0.891ms)
  ✔ propagates a payment failure (0.6599ms)
  ✔ uses fake timers (3.3045ms)
✔ checkout (12.1243ms)
ℹ tests 10
ℹ suites 2
ℹ pass 10
ℹ fail 0

# a defect is introduced: the quantity is ignored in total
$ npm test
  ✖ sums the lines (3.6837ms)
    actual: 1650,
    expected: 2100,
ℹ pass 9
ℹ fail 1
(exit code 1)

$ node --test --experimental-test-coverage
ℹ file      | line % | branch % | funcs % | uncovered lines
ℹ cart.js   | 100.00 |   100.00 |  100.00 |
ℹ all files | 100.00 |   100.00 |  100.00 |
```

### Walkthrough

- Each test follows the scheme "prepare — act — check" (arrange, act, assert). `beforeEach` creates a new cart before every test so the tests do not influence each other: shared mutable state between tests is the main source of "flaky" failures.
- `assert.throws(fn, { name, message })` checks that the function threw an error of the needed type and message, and `assert.rejects(promise, …)` that the promise was rejected. Without `await` before `assert.rejects` the test finishes earlier and passes "green" even with an error. The `for` loop over four invalid values creates four separate tests with clear names (including `"2"`, a string rather than a number).
- The mock `mock.fn(...)` replaces the payment service: it returns `receipt-1200` and records calls. The test checks not only the result but also the interaction: the service was called once with the argument `[1200]` and for an empty cart not at all. A real payment is not made in tests, so they are fast and repeatable.
- `t.mock.timers` replaces timers: `tick(60_000)` "fast-forwards" a minute instantly and the test does not wait for real 60 seconds. Time and randomness are typical sources of unstable tests, and they are replaced.
- After the defect (the quantity is not counted in `total`) the test `sums the lines` failed: the runner showed `actual: 1650` and `expected: 2100` and the process ended with code `1`. By this code CI (a continuous integration system) tells a failure from a success. The failing test found the defect at once while the other nine passed.
- The flag `--experimental-test-coverage` prints coverage: here 100% of lines and branches. Coverage shows which code ran during the tests but does not prove that the checks are meaningful: a test without `assert` also gives coverage. The metric is useful for finding untested branches, not as a goal.

## What and how much to test

A good test checks behaviour, not structure: "the cart total equals 2100", not "a private method was called". Then internal refactoring does not break the tests. Start with the most important paths and edge cases (empty input, zero, negative numbers) and for every bug found write a test that reproduces it first and only then fix it. There should be many fast unit tests and fewer slow integration ones.

## When to use what

| Task | Solution | Why |
|---|---|---|
| run all tests | `node --test` | finds `*.test.js` |
| one test | `--test-name-pattern="sums"` | quick debugging |
| check an exception | `assert.throws` | type and message |
| check a promise rejection | `await assert.rejects` | do not forget `await` |
| replace a dependency | `mock.fn`, `mock.method` | isolation |
| control time | `t.mock.timers` | no real waiting |
| preparation and cleanup | `beforeEach`, `afterEach` | independent tests |
| many similar checks | a loop over data | separate test names |
| coverage | `--experimental-test-coverage` | unchecked branches |

Comparison: `node:test` is built in and needs no packages; popular alternatives are Jest (all in one, a lot of magic with global functions) and Vitest (compatible with Jest, fast with TypeScript). In Python `pytest` serves the same purpose ([Python: pytest](../../../python/modules/12-testing-pytest/basics.en.md)), in C# xUnit. Unit tests (as here) are fast but do not check integration; for an HTTP service integration tests are added ([module 21](../21-http-service/overview.en.md)).

## Try it yourself

1. What changes if `await` is removed before `assert.rejects(...)` in the empty-cart test?
2. How to run only the tests with `qty` in the name?
3. Add a test for `cart.add('mug', 3).total` and check that it fails on the defective version of `total`. What value is expected?

<details>
<summary>Answers</summary>

1. The test finishes before the promise is rejected and passes "green" regardless of the result; later the runner may report an error outside the test. `await` is mandatory.
2. `node --test --test-name-pattern="qty"`: the filter matches the test name against a regular expression.
3. `3600` is expected (3 × 1200); the defective version ignoring quantity returns `1200` and the test fails.

</details>

## Beginner mistakes

- ❌ Forgetting `await` before an async assertion → ✅ `await assert.rejects(…)`.
- ❌ Using the loose `node:assert` → ✅ `node:assert/strict`.
- ❌ Tests that depend on each other and on order → ✅ independent tests and `beforeEach`.
- ❌ Checking the implementation instead of behavior → ✅ input and result.
- ❌ Comparing objects with `equal` → ✅ `deepEqual`.
- ❌ Hitting the network and files in unit tests → ✅ mocks ([advanced theory](advanced.en.md)).

## Summary

- A test passes if it did not throw; `node --test` finds `*.test.js` files and exit code `1` means a failure.
- Tests follow the "prepare — act — check" scheme and are made independent through `beforeEach`.
- `assert.throws` and `await assert.rejects` serve exceptions and promises.
- Mocks replace dependencies, timers and time; they check the result and the interaction.
- Coverage finds unchecked code but does not guarantee the quality of checks.

**Next:** so far the code worked inside one process and did not go beyond it. How to read and write files, process streams and start other processes in Node.js is explained by [module 16](../16-nodejs-files-streams-processes/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md) — mocks, fake timers, coverage, snapshots
- Earlier: [14 · Errors and debugging](../14-errors-and-debugging/basics.en.md)

## Sources

- [Node.js: Test runner](https://nodejs.org/docs/latest-v24.x/api/test.html)
- [Node.js: Assert](https://nodejs.org/docs/latest-v24.x/api/assert.html)
- [Node.js: Running tests from the command line](https://nodejs.org/docs/latest-v24.x/api/test.html#running-tests-from-the-command-line)
