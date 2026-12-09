---
title: "Glossary: JavaScript"
lang: en
track: javascript
kind: track
doc: glossary
slug: javascript
tags: [javascript, glossary]
versions: "ECMAScript 2025+, Node.js 24 LTS"
status: draft
updated: 2026-12-09
---

# Glossary: JavaScript

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of the concepts. On the site these words are slightly tinted in the text, and a click opens the explanation. The "Hints" switch in the site header turns the tint off.

## ECMAScript

<!-- match: ECMAScript -->

The language standard that JavaScript implements. [More](modules/01-environment/basics.en.md)

## Node.js

<!-- match: Node.js -->

A JavaScript runtime outside the browser, built on V8. [More](modules/01-environment/basics.en.md)

## V8

<!-- match: V8 -->

Google's JavaScript engine used by Chrome and Node.js. [More](modules/19-performance-and-memory/basics.en.md)

## npm

<!-- match: npm -->

The JavaScript package manager and registry. [More](modules/01-environment/basics.en.md)

## Primitive

<!-- match: primitive, primitives -->

A non-object value: number, string, boolean, `null`, `undefined`, symbol, bigint. [More](modules/02-types-and-values/basics.en.md)

## Type coercion

<!-- match: coercion, type coercion -->

Automatic conversion of a value to another type, as in `1 + "2"`. [More](modules/02-types-and-values/basics.en.md)

## Truthy and falsy

<!-- match: truthy, falsy -->

How a value behaves in a condition: `0`, `""`, `null`, `undefined`, `NaN`, `false` are falsy. [More](modules/02-types-and-values/basics.en.md)

## Hoisting

<!-- match: hoisting -->

Declarations are processed before the code runs: `var` and functions are visible above their line. [More](modules/03-scopes-and-hoisting/basics.en.md)

## TDZ

<!-- match: TDZ, temporal dead zone -->

The stretch before a `let`/`const` declaration where accessing the variable throws. [More](modules/03-scopes-and-hoisting/basics.en.md)

## Scope

<!-- match: scope, scopes -->

The part of the code where a variable name is visible. [More](modules/03-scopes-and-hoisting/basics.en.md)

## Closure

<!-- match: closure, closures -->

A function together with the variables of the environment it was created in. [More](modules/10-closures-and-functional/basics.en.md)

## this

<!-- match: `this` -->

The object a function is called on; it depends on how the call is made. Arrow functions take it from outside. [More](modules/04-functions/basics.en.md)

## Arrow function

<!-- match: arrow function, arrow functions -->

The short form `x => x + 1`, without its own `this` and `arguments`. [More](modules/04-functions/basics.en.md)

## Callback

<!-- match: callback, callbacks -->

A function passed to another so that it can call it later. [More](modules/04-functions/basics.en.md)

## Prototype

<!-- match: prototype, prototypes -->

The object searched for properties the object itself lacks. [More](modules/05-objects-and-prototypes/basics.en.md)

## Destructuring

<!-- match: destructuring -->

Unpacking parts of an object or array into variables: `const { a, b } = obj`. [More](modules/05-objects-and-prototypes/basics.en.md)

## Shallow copy

<!-- match: shallow copy, shallow copies -->

Only the top level is copied: nested objects stay shared. [More](modules/05-objects-and-prototypes/basics.en.md)

## ES modules

<!-- match: ESM, ES module, ES modules -->

The language's standard module system with `import` and `export`. [More](modules/09-modules/basics.en.md)

## CommonJS

<!-- match: CommonJS -->

The older Node.js module system with `require` and `module.exports`. [More](modules/09-modules/basics.en.md)

## Iterator

<!-- match: iterator, iterators -->

An object with a `next()` method that yields values one by one. [More](modules/11-iterators-and-generators/basics.en.md)

## Generator

<!-- match: generator, generators, `function*` -->

A `function*` that pauses at `yield`. [More](modules/11-iterators-and-generators/basics.en.md)

## Promise

<!-- match: promise, promises, `Promise` -->

An object for a future result: pending, fulfilled or rejected. [More](modules/12-promises-and-async-await/basics.en.md)

## async and await

<!-- match: `async`, `await`, async/await -->

They let promise-based code read sequentially. [More](modules/12-promises-and-async-await/basics.en.md)

## Event loop

<!-- match: event loop -->

The mechanism that takes jobs from queues and runs them one at a time on one thread. [More](modules/13-event-loop-and-concurrency/basics.en.md)

## Microtask

<!-- match: microtask, microtasks -->

A higher-priority job (promise continuations): the whole queue runs before the next macrotask. [More](modules/13-event-loop-and-concurrency/basics.en.md)

## Worker

<!-- match: Web Worker, worker thread, worker threads, Worker -->

A separate JavaScript thread that exchanges messages with the main one. [More](modules/13-event-loop-and-concurrency/basics.en.md)

## Stack trace

<!-- match: stack trace, stack traces, call stack -->

The chain of function calls that led to the current point or error. [More](modules/14-errors-and-debugging/basics.en.md)

## Stream

<!-- match: stream, streams -->

Processing data in chunks as it arrives, without loading it all into memory. [More](modules/16-nodejs-files-streams-processes/basics.en.md)

## Backpressure

<!-- match: backpressure, обратное давление, обратного давления -->

A "slow down" signal: the consumer lags, so the producer stops sending. [More](modules/16-nodejs-files-streams-processes/basics.en.md)

## DOM

<!-- match: DOM -->

The tree of objects of a page through which JavaScript reads and changes the document. [More](modules/17-browser-dom-and-events/basics.en.md)

## Event bubbling

<!-- match: bubbling -->
<!-- in: modules/17-browser-dom-and-events -->

An event travels from the target element up through its parents. [More](modules/17-browser-dom-and-events/basics.en.md)

## Event delegation

<!-- match: event delegation -->

One handler on a parent instead of many on its children. [More](modules/17-browser-dom-and-events/basics.en.md)

## Proxy

<!-- match: =Proxy -->

A wrapper that intercepts operations on an object: reads, writes, calls. [More](modules/18-metaprogramming/basics.en.md)

## Reflect

<!-- match: =Reflect -->

A built-in object with functions for the standard object operations. [More](modules/18-metaprogramming/basics.en.md)

## Symbol

<!-- match: =Symbol, `Symbol` -->

A unique primitive, often used as a property key that cannot clash. [More](modules/18-metaprogramming/basics.en.md)

## Garbage collection

<!-- match: garbage collection, garbage collector, GC -->

Automatic reclaiming of objects that can no longer be reached. [More](modules/19-performance-and-memory/basics.en.md)

## Memory leak

<!-- match: memory leak, memory leaks -->

Unneeded objects stay reachable and memory keeps growing. [More](modules/19-performance-and-memory/basics.en.md)

## JIT

<!-- match: JIT -->

Compiling hot code to machine code while the program runs. [More](modules/19-performance-and-memory/basics.en.md)

## Debounce and throttle

<!-- match: debounce, throttle, throttling -->

Debounce calls a function after events pause, throttle at most once per interval. [More](modules/19-performance-and-memory/basics.en.md)

## XSS

<!-- match: XSS -->

Injecting someone else's script into a page through unchecked data. [More](modules/20-security/basics.en.md)

## CSRF

<!-- match: CSRF -->

A foreign site makes the user's browser send a request with their cookies. [More](modules/20-security/basics.en.md)

## CORS

<!-- match: CORS -->

The rules by which a server permits browser requests from other origins. [More](modules/20-security/basics.en.md)

## Prototype pollution

<!-- match: prototype pollution -->

An attack that alters the prototype shared by all objects through input data. [More](modules/20-security/basics.en.md)

## Middleware

<!-- match: middleware -->

A function in the HTTP request handling chain. [More](modules/21-http-service/basics.en.md)

## Zod

<!-- match: Zod -->

A library for declaring schemas and validating data at run time. [More](libraries/zod/basics.en.md)
