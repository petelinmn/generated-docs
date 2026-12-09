---
title: "Glossary: RxJS"
lang: en
track: rxjs
kind: track
doc: glossary
slug: rxjs
tags: [rxjs, glossary]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-09
---

# Glossary: RxJS

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of the concepts. On the site these words are slightly tinted in the text, and a click opens the explanation. The "Hints" switch in the site header turns the tint off.

## Observable

<!-- match: observable, observables -->

A lazy stream of values over time: nothing happens until someone subscribes. [More](modules/01-observables-and-subscriptions/basics.en.md)

## Subscription

<!-- match: subscription, subscriptions, subscribe, subscriber -->

A running Observable; the subscription object lets you unsubscribe and release resources. [More](modules/01-observables-and-subscriptions/basics.en.md)

## Observer

<!-- match: observer, observers -->

An object with `next`, `error` and `complete` that receives a stream's values. [More](modules/01-observables-and-subscriptions/basics.en.md)

## Cold and hot

<!-- match: cold observable, hot observable -->

A cold one creates the source per subscription; a hot one shares a single source among subscribers. [More](modules/07-subjects-and-sharing/basics.en.md)

## Operator

<!-- match: operator, operators -->

A function that takes an Observable and returns a new one; chains are built with `pipe`. [More](modules/03-basic-operators/basics.en.md)

## pipe

<!-- match: `pipe` -->

The method that applies operators to a stream one after another. [More](modules/03-basic-operators/basics.en.md)

## Marble diagram

<!-- match: marble diagram, marble diagrams, marble testing -->

A text notation for a stream over time: `-a-b|`; used in `TestScheduler` tests. [More](modules/09-testing/basics.en.md)

## Subject

<!-- match: =Subject, `subject`, subjects, `behaviorsubject`, `replaysubject`, `asyncsubject` -->

Both an Observable and an Observer: lets you push values by hand to several subscribers. [More](modules/07-subjects-and-sharing/basics.en.md)

## Multicasting

<!-- match: multicast, multicasting, `share`, `sharereplay` -->

One source is shared among several subscribers instead of being restarted for each. [More](modules/07-subjects-and-sharing/basics.en.md)

## Higher-order Observable

<!-- match: higher-order observable, higher-order, `switchmap`, `mergemap`, `concatmap`, `exhaustmap` -->

An Observable that emits other Observables; the `*Map` operators choose how to combine them. [More](modules/06-higher-order-mapping/basics.en.md)

## Backpressure

<!-- match: backpressure, back pressure -->

A situation where a source emits faster than the consumer can process. [More](modules/12-patterns-and-pitfalls/basics.en.md)

## Debounce and throttle

<!-- match: debounce, `debouncetime`, throttle, `throttletime` -->

`debounce` waits for a pause in events, `throttle` lets them through no more often than a set rate. [More](modules/04-time-operators/basics.en.md)

## Scheduler

<!-- match: scheduler, schedulers -->

Decides when and in which context (microtask, timer, frame) values are delivered. [More](modules/10-schedulers/basics.en.md)

## Subscription leak

<!-- match: subscription leak, memory leak, `takeuntil`, `takeuntildestroyed` -->

A subscription outlives its need and holds memory and work; close it by unsubscribing or with `takeUntil`. [More](modules/12-patterns-and-pitfalls/basics.en.md)

## Error handling

<!-- match: `catcherror`, `retry`, `retrywhen`, `onerrorresumenext` -->

An error terminates the stream; `catchError` replaces it and `retry` resubscribes. [More](modules/08-error-handling/basics.en.md)

## Combination

<!-- match: `combinelatest`, `forkjoin`, `withlatestfrom`, `zip`, `merge`, `concat` -->

Operators that combine several streams; they differ in when and which values they emit. [More](modules/05-combination/basics.en.md)

## Unsubscribe

<!-- match: unsubscribe, `unsubscribe` -->

Unsubscribing stops the stream and calls the teardown function the source returned. [More](modules/01-observables-and-subscriptions/basics.en.md)

## Custom operator

<!-- match: custom operator, custom operators -->

A function of the form `source => new Observable(...)` or a composition of existing operators. [More](modules/11-custom-operators/basics.en.md)

## Promise

<!-- match: =Promise, `firstvaluefrom`, `lastvaluefrom` -->

Unlike an Observable, a Promise runs immediately and yields one value; `firstValueFrom` turns a stream into a Promise. [More](modules/02-creation/basics.en.md)
