---
title: "11 · Custom operators and internals: basics"
lang: en
track: rxjs
kind: module
doc: basics
slug: 11-custom-operators
part: 3
tags: [rxjs, operators, internals, backpressure]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 11 · Custom operators and internals: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Operators from existing parts.

## An operator is a function

```ts
import { map, Observable, of } from 'rxjs';

// An operator is a function from Observable to Observable.
const double = (source$: Observable<number>) => source$.pipe(map((x) => x * 2));

of(1, 2).pipe(double, double).subscribe((v) => console.log(v));
```

```text
4
8
```

## Composing with pipe

```ts
import { filter, from, map, type OperatorFunction, pipe, toArray } from 'rxjs';

// A custom operator is usually just a named pipe().
const lengthsAbove = (min: number): OperatorFunction<string, number> =>
  pipe(
    map((s: string) => s.length),
    filter((n) => n > min),
  );

from(['a', 'abc', 'abcde'])
  .pipe(lengthsAbove(2), toArray())
  .subscribe((v) => console.log(v.join(' ')));
```

```text
3 5
```

## Types

```ts
import { filter, from, type MonoTypeOperatorFunction, type OperatorFunction, tap, toArray } from 'rxjs';

const debug = <T>(label: string): MonoTypeOperatorFunction<T> => tap((v) => console.log(label, v));

const compact = <T>(): OperatorFunction<T | null | undefined, T> =>
  filter((v): v is T => v !== null && v !== undefined);

from([1, null, 0, undefined])
  .pipe(compact(), debug('seen'), toArray())
  .subscribe((v: number[]) => console.log(v.join(' ')));
```

```text
seen 1
seen 0
1 0
```

`MonoTypeOperatorFunction<T>` keeps the type, `OperatorFunction<T, R>` changes it.

## pipe creates a new stream

```ts
import { map, Observable, of } from 'rxjs';

const source$ = of(1);
const mapped$ = source$.pipe(map((x) => x));

console.log(mapped$ === source$, mapped$ instanceof Observable);
console.log(source$.pipe() === source$);
```

```text
false true
true
```

## Related materials

- [Advanced theory](advanced.en.md)
- [01 · Observables and subscriptions](../../modules/01-observables-and-subscriptions/overview.en.md)
- [10 · Schedulers](../../modules/10-schedulers/overview.en.md)
- [Iterators and generators](../../../javascript/modules/11-iterators-and-generators/overview.en.md)

## Sources

- [Операторы](https://rxjs.dev/guide/operators)
- [Observable](https://rxjs.dev/guide/observable)
- [config](https://rxjs.dev/api/index/const/config)
