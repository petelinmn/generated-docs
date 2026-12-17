---
title: "RxJS"
lang: en
track: rxjs
kind: track
doc: overview
slug: rxjs
tags: [rxjs, reactive-programming, observables, typescript]
versions: "RxJS 7.8; TypeScript 6.0"
default_level: 4
status: draft
updated: 2026-12-07
---

# RxJS

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

RxJS is a library for working with streams of values over time. An `Observable` describes a source, operators transform and combine streams, and a subscription starts the work and lets you cancel it. It pays off where there are many interdependent events: user input, web sockets, chains of requests, retries and timeouts. For a single asynchronous result a `Promise` with `async`/`await` is usually enough.

**Prerequisites:** [JavaScript](../javascript/overview.en.md) (closures, promises) and the basics of [TypeScript](../typescript/overview.en.md). RxJS is used heavily in [Angular](../angular/overview.en.md) but does not depend on it.

Unfamiliar concepts are explained in the [glossary](glossary.en.md): on the site they are tinted in the text, and a click opens a hint.

## Environment

| What | Tool |
|---|---|
| Runtime | Node.js 24; the materials were checked on RxJS 7.8.2 |
| Types | TypeScript 6.0, `tsc --strict` |
| Install | `npm install rxjs` |
| Run an example | save the code as `main.ts` in a project with `"type": "module"` and run `node main.ts` |
| Time operators | `TestScheduler` from `rxjs/testing`: virtual time, so the result is instant and repeatable |
| Level 6 tests | vitest, `npm test` in `code/` |

> Every example was checked with `tsc --strict` and run. A new major version of RxJS is in beta (the `next` tag on npm); the materials cover the stable 7 line.

## Roadmap

Learning progress is tracked in [PROGRESS.md](../../PROGRESS.md). Modules are generated at detail level **4** by default (theory and self-check), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · Observables and subscriptions](modules/01-observables-and-subscriptions/overview.en.md) — `Observable`, `Observer`, `subscribe`, teardown, how it differs from a `Promise`
- [02 · Creating streams](modules/02-creation/overview.en.md) — `of`, `from`, `fromEvent`, `interval`, `timer`, `defer`, `EMPTY`
- [03 · Basic operators](modules/03-basic-operators/overview.en.md) — `pipe`, `map`, `filter`, `tap`, `scan`, `take`, `takeUntil`, `distinctUntilChanged`
- [04 · Time operators](modules/04-time-operators/overview.en.md) — `debounceTime`, `throttleTime`, `auditTime`, `delay`, `timeout`, buffering

### Part 2. Advanced topics

- [05 · Combining streams](modules/05-combination/overview.en.md) — `combineLatest`, `forkJoin`, `merge`, `concat`, `zip`, `withLatestFrom`, `race`
- [06 · Higher-order mapping](modules/06-higher-order-mapping/overview.en.md) — `switchMap`, `mergeMap`, `concatMap`, `exhaustMap`, `groupBy`, `expand`
- [07 · Subjects and sharing](modules/07-subjects-and-sharing/overview.en.md) — kinds of `Subject`, hot and cold streams, `share`, `shareReplay`
- [08 · Error handling](modules/08-error-handling/overview.en.md) — `catchError`, `retry`, `repeat`, `finalize`, notifications
- [09 · Testing streams](modules/09-testing/overview.en.md) — `TestScheduler`, marble diagrams, virtual time

### Part 3. Expert topics

- [10 · Schedulers](modules/10-schedulers/overview.en.md) — `queue`, `asap`, `async`, `animationFrame`, `observeOn`, `subscribeOn`
- [11 · Custom operators and internals](modules/11-custom-operators/overview.en.md) — composition, `new Observable`, teardown, backpressure
- [12 · Patterns and pitfalls](modules/12-patterns-and-pitfalls/overview.en.md) — state with `scan`, caching, polling, typeahead, leaks, upgrading

## Code review

[Code review tasks](code-review/overview.en.md): changes from PRs with planted problems, topics mixed.

## Related tracks

- [Angular](../angular/overview.en.md) — the main consumer of RxJS on the front end
- [JavaScript](../javascript/overview.en.md) — the promises and event loop underneath
- [TypeScript](../typescript/overview.en.md) — operator types
- [gRPC and Protocol Buffers](../grpc-and-protobuf/overview.en.md)

## Sources

- [RxJS documentation](https://rxjs.dev/guide/overview)
- [RxJS API](https://rxjs.dev/api)
- [RxJS repository](https://github.com/ReactiveX/rxjs)
