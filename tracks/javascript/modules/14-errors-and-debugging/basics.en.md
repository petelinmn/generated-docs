---
title: "Errors and debugging: basics"
lang: en
track: javascript
kind: module
doc: basics
slug: 14-errors-and-debugging
part: 2
tags: [error, try-catch, finally, throw, stack-trace, error-types]
versions: "ECMAScript 2025+, Node.js 24.15 LTS"
status: draft
updated: 2026-12-24
---

# Errors and debugging: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [04 · Functions](../04-functions/overview.en.md), [12 · Promises and async/await](../12-promises-and-async-await/overview.en.md) · **Time:** ~2 h

All examples were run on Node.js 24.15; the files sit next to a `package.json` (`{"type": "module"}`).

## What this module is about

Errors are inevitable: data arrives invalid, services fall over, code contains defects. The task is for an error to be clear, to carry its cause and not to vanish. The module explains the `Error` object, built-in error types, `try/catch/finally`, the chain of causes (`cause`), reading a call stack and errors in asynchronous code. Errors in promises from [module 12](../12-promises-and-async-await/basics.en.md) become rejections and the task queue from [module 13](../13-event-loop-and-concurrency/basics.en.md) explains why `try/catch` does not catch an error in a timer callback.

By the end of the module the reader can:

- create your own error classes with a code and a cause (`cause`);
- tell `TypeError`, `ReferenceError`, `RangeError`, `SyntaxError` apart and read the messages;
- understand the order of `try/catch/finally` and the `return` in `finally` trap;
- intercept asynchronous errors and know about `uncaughtException` and `unhandledRejection`.

## Why it matters

Every program meets errors: invalid input, an unavailable file, a bug. You must be able to throw, catch and read them, and not lose context.

## The Error object

```js
const e = new Error('boom', { cause: new TypeError('root') });
console.log(e.name, e.message, e.cause.name, e.cause.message, Object.keys(e), Object.getOwnPropertyNames(e));
console.log(String(e), Object.prototype.toString.call(e), e instanceof Error, typeof e.stack, e.stack.split('\n')[0]);
```

```text
Error boom TypeError root [] [ 'stack', 'message', 'cause' ]
Error: boom [object Error] true string Error: boom
```

- `name` is the type (`'Error'`), `message` the text, `stack` a string with the call stack, `cause` the cause (the second argument `{ cause }`).
- The own properties `message`, `stack`, `cause` are **not enumerable**: `Object.keys(e)` is empty.
- `String(e)` is `Error: boom` (`name: message`), the first line of `stack` is the same.

## Built-in error types

| Type | When | Example message (in the experiment) |
|---|---|---|
| `TypeError` | a wrong value type | `Cannot read properties of null (reading 'x')` |
| `ReferenceError` | an undeclared variable | `undefinedVar is not defined` |
| `RangeError` | a value outside the allowed range | `Invalid array length`, `Maximum call stack size exceeded` |
| `SyntaxError` | invalid syntax, `JSON.parse` | `Expected property name or '}' in JSON at position 1 (line 1 column 2)` |
| `URIError` | `decodeURIComponent` etc. | `URI malformed` |
| `EvalError` | legacy, not thrown in modern code | — |
| `AggregateError` | several errors at once | see the [advanced level](advanced.en.md#aggregateerror) |

All of them inherit from `Error`. Other examples from the experiment: `1n + 1` is `TypeError: Cannot mix BigInt and other types, use explicit conversions`, `'x'.repeat(-1)` is `RangeError: Invalid count value: -1`. Message wording depends on the engine, so in code compare the type and your own codes, not the text.

## throw and try/catch/finally

```js
function f1() { try { return 'try' } finally { console.log('finally runs') } }
function f2() { try { throw new Error('lost') } finally { return 'finally wins' } }
console.log(f1(), f2());
try { try { throw new RangeError('r') } catch (x) { if (!(x instanceof TypeError)) throw x } } catch { console.log('rethrown and caught') }
for (const v of [1, 'str', null, { a: 1 }]) { try { throw v } catch (x) { console.log(typeof x, x instanceof Error) } }
```

```text
finally runs
try finally wins
rethrown and caught
number false
string false
object false
object false
```

- `finally` runs **always**: after `return` and after `throw`.
- A `return` inside `finally` overrides the result of `try` and **swallows** a thrown error (`f2` returned `'finally wins'`, the `lost` error is lost).
- `catch { … }` without a parameter is allowed when the error itself is not needed.
- A foreign error must be **rethrown**: `if (!(x instanceof TypeError)) throw x`.
- You can throw any value (`throw 1`, `throw 'str'`), but it will have no stack — throw an `Error`.

## Reading a call stack

```js
function a() { b() } function b() { c() } function c() { console.log(new Error('here').stack) } a();
```

```text
Error: here
    at c (…/a.js:38:70)
    at b (…/a.js:38:37)
    at a (…/a.js:38:16)
    …
```

- The first line is `name: message`; below are **frames** from the place where the error was created to the entry point: `at function (file:line:column)`.
- Read the stack from top to bottom: the top frame is where the error was created, the lower ones are who called.
- Line numbers and paths in your run will differ.

## Asynchronous errors

An error in a promise or an `async` function is caught with `catch` or a `try/catch` around `await` ([module 12](../12-promises-and-async-await/basics.en.md#async-and-await)). But `try/catch` will not catch an error in a callback that runs later (in a timer, an event handler): it runs on a different stack ([module 13](../13-event-loop-and-concurrency/expert.en.md#gotchas)).

## An analogy: a fault report

An error is not just "it broke" but a ticket to the support service: what happened (`message`), which class of faults it belongs to (`name`, the type), where it happened (`stack`) and why (`cause`). If the root cause is lost when the ticket is passed up, the dispatcher sees "could not process the order" and cannot tell whether JSON, the network or the database is to blame. The `finally` block is the mandatory cleaning of the workplace after a shift, whatever happened.

```mermaid
flowchart TB
    J["JSON.parse: SyntaxError"] -->|"caught, wrapped"| O["OrderError BAD_JSON, cause = SyntaxError"]
    O -->|"thrown further"| C["caller: catch (e)"]
    C --> L["log e.message and e.cause"]
```

## A scenario: parsing an order with a clear error

The function `parseOrder` parses JSON and on failure throws its own error `OrderError`, keeping the original as `cause`. Further in `errors.js` built-in error types, `finally`, throwing a non-error, an error in a timer callback, asynchronous errors, `AggregateError` and an unhandled rejection are checked:

```js
// Errors: custom types, cause, finally, async errors.
class OrderError extends Error {
  constructor(message, { code, cause } = {}) {
    super(message, { cause });
    this.name = 'OrderError';
    this.code = code;
  }
}

function parseOrder(json) {
  try {
    return JSON.parse(json);
  } catch (e) {
    throw new OrderError('cannot parse order', { code: 'BAD_JSON', cause: e });
  }
}

try {
  parseOrder('{"id": 1,');
} catch (e) {
  console.log(e instanceof OrderError, e instanceof Error, e.name, e.code);
  console.log('message:', e.message, '| cause:', e.cause.name, '-', e.cause.message);
  console.log(String(e), '|', Object.keys(e), '|', JSON.stringify(e));
  console.log(e.stack.split('\n')[0], '|', e.stack.split('\n')[1].trim().startsWith('at parseOrder'));
}

// built-in types
for (const f of [() => null.x, () => undefinedName, () => (1).toFixed(101), () => new Array(-1), () => decodeURIComponent('%'), () => JSON.parse('{bad')]) {
  try { f(); } catch (e) { console.log(`${e.constructor.name}: ${e.message}`); }
}

// finally always runs, and a return in finally wins
function f() { try { return 'try'; } finally { console.log('finally runs'); } }
function g() { try { throw new Error('lost'); } finally { return 'finally wins'; } }
console.log(f(), '|', g());

// throwing non-errors loses the stack
try { throw 'just a string'; } catch (e) { console.log(typeof e, e.stack); }

// errors in callbacks are NOT caught by the surrounding try/catch
try { setTimeout(() => { throw new Error('late'); }, 0); } catch { console.log('never printed'); }
process.once('uncaughtException', (e) => console.log('uncaughtException:', e.message));
await new Promise((r) => setTimeout(r, 20));

// async: await makes the promise rejection catchable
async function load() { throw new OrderError('db down', { code: 'DB' }); }
try { await load(); } catch (e) { console.log('caught async:', e.code); }

// AggregateError from Promise.any and manual
const agg = new AggregateError([new Error('a'), new TypeError('b')], 'several failures');
console.log(agg.name, agg.message, agg.errors.map((x) => x.name));

// unhandled rejection handler
process.once('unhandledRejection', (reason) => console.log('unhandledRejection:', reason.message));
Promise.reject(new Error('nobody awaits me'));
await new Promise((r) => setTimeout(r, 20));
console.log('process still alive');
```

```text
true true OrderError BAD_JSON
message: cannot parse order | cause: SyntaxError - Expected double-quoted property name in JSON at position 9 (line 1 column 10)
OrderError: cannot parse order | [ 'name', 'code' ] | {"name":"OrderError","code":"BAD_JSON"}
OrderError: cannot parse order | true
TypeError: Cannot read properties of null (reading 'x')
ReferenceError: undefinedName is not defined
RangeError: toFixed() digits argument must be between 0 and 100
RangeError: Invalid array length
URIError: URI malformed
SyntaxError: Expected property name or '}' in JSON at position 1 (line 1 column 2)
finally runs
try | finally wins
string undefined
uncaughtException: late
caught async: DB
AggregateError several failures [ 'Error', 'TypeError' ]
unhandledRejection: nobody awaits me
process still alive
```

### Walkthrough

- `OrderError` extends `Error` so `instanceof Error` is true and by `e.code` the calling code tells cases apart without parsing text. `super(message, { cause })` keeps the root cause: `e.cause` holds the original `SyntaxError` with the position of the error in the JSON. When wrapping an error `cause` is always passed, otherwise the root cause is lost.
- `Object.keys(e)` shows only the properties assigned by hand (`name`, `code`) while `JSON.stringify(e)` does not include `message` and `stack`: they are not enumerable. For logging `console.error(e)` is used or the fields are collected explicitly, otherwise `{}` ends up in the log. The first line of `stack` contains the name and message and then come the call frames (`at parseOrder ...`): they show where the error arose.
- Common built-in types: `TypeError` (an operation on an unsuitable value, for example reading a property of `null`), `ReferenceError` (a name is not declared), `RangeError` (a value outside the allowed range), `URIError`, `SyntaxError` (invalid JSON or code). The type shows the class of the problem and the message text the details.
- `finally` always runs (`finally runs` printed with `return 'try'`), but a `return` inside `finally` overrides the exception: `g()` returned `finally wins` and the error `lost` vanished silently. So `return` and `throw` are not written in `finally`: only cleanup is there (close a file, release a lock).
- Anything can be thrown, but `throw 'just a string'` leaves `e.stack` equal to `undefined`: there is no stack. Objects of `Error` or its subclasses are always thrown. An error inside a `setTimeout` callback is not caught by the surrounding `try/catch`: by the time the callback is called the stack in which the `try` stood has already finished and the error goes to `uncaughtException` (in the scenario it is intercepted by `process.once`; without a handler the process terminates).
- With `await` a rejection turns into an ordinary exception: `try { await load() } catch` catches `OrderError` with the code `DB`. `AggregateError` joins several errors (`errors`) — this is how `Promise.any` reports that no action succeeded. A rejection that nobody handled reaches `unhandledRejection`; in Node.js 15+ without a handler the process terminates with code 1. The `process.on('unhandledRejection')` handler is fit for a log but does not replace `catch` in place.

## When to use what

| Task | Solution | Why |
|---|---|---|
| tell problem types apart | error classes and a `code` field | no text parsing |
| keep the root cause | `new Error(msg, { cause })` | a chain in the log |
| guaranteed cleanup | `finally` (without `return`) | always runs |
| an asynchronous error | `try { await ... } catch` | like a synchronous one |
| an error in a callback | promisification or `.catch` | a `try` around the call does not catch |
| several errors at once | `AggregateError`, `Promise.allSettled` | all causes |
| logging | `console.error(e)` or fields by hand | `JSON.stringify(e)` loses `message` |
| find a defect | a debugger (`node --inspect`, `debugger`) | step-by-step execution |

Comparison: in C# and Java errors are a hierarchy of exceptions and the compiler (Java) or conventions (C#) determine which need to be caught; in JavaScript any value can be thrown and there are no types in the signature, so discipline rests on conventions. Python uses the same `try/except/finally` and a chain of causes (`raise ... from`) ([Python: exceptions](../../../python/modules/06-exceptions-and-context-managers/basics.en.md)). For expected "errors" (a user typed an invalid e-mail) it is often better to return a result like `{ ok: false, error }` than to throw an exception: exceptions are kept for the unexpected.

## Try it yourself

1. Remove `{ cause }` from the `super(...)` call. What will `e.cause` show?
2. Remove `return 'finally wins'` from the `finally` block in `g()`. What will the call `g()` do?
3. What will `try { null.x } catch ({ name, message }) { console.log(name) }` print?

<details>
<summary>Answers</summary>

1. `undefined`: without passing the cause the original `SyntaxError` is lost and only the generalised message remains in the log.
2. The `lost` error will fly out of `g()` as an exception: without `return` in `finally` nothing overrides it.
3. `TypeError`: destructuring takes `name` from the error object.

</details>

## Beginner mistakes

- ❌ Throwing strings (`throw 'oops'`) → ✅ `throw new Error('oops')`.
- ❌ An empty `catch {}` → ✅ handle, log or rethrow.
- ❌ Comparing the message text → ✅ the type or your own code.
- ❌ `return` in `finally` → ✅ cleanup only.
- ❌ Expecting `try/catch` to catch an error from `setTimeout` → ✅ `try/catch` inside the callback.
- ❌ Losing the original error when wrapping → ✅ `{ cause }`.

## Summary

- Errors are thrown as `Error` objects (or subclasses): they have `message`, `name`, `stack` and `cause`.
- When wrapping an error the root cause is passed in `cause`; a `code` field is added to tell cases apart.
- `finally` always runs; `return` and `throw` in it override the result, so only cleanup goes there.
- Asynchronous errors are caught through `await` and `try/catch`; an error in a callback goes to `uncaughtException`.
- Expected failures are better returned as a result, unexpected ones thrown.

**Next:** the scenario was checked by running it by hand. For checks to run automatically at every code change, tests are needed: the built-in `node:test`, assertions and mocks are shown by [module 15](../15-testing/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md) — custom classes, `cause`, top-level handlers, debugging
- Earlier: [12 · Promises and async/await](../12-promises-and-async-await/advanced.en.md#unhandled-rejections)

## Sources

- [MDN: Error](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Error)
- [MDN: try...catch](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Statements/try...catch)
- [MDN: throw](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Statements/throw)
- [Node.js: Errors](https://nodejs.org/docs/latest-v24.x/api/errors.html)
