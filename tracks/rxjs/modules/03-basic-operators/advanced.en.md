---
title: "03 · Basic operators: advanced"
lang: en
track: rxjs
kind: module
doc: advanced
slug: 03-basic-operators
part: 1
tags: [rxjs, operators, filtering, transformation]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 03 · Basic operators: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Lifetime, repeats and types.

## takeUntil

```ts
import { interval, takeUntil, timer } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
scheduler.run(() => {
  const stop$ = timer(350);
  interval(100)
    .pipe(takeUntil(stop$))
    .subscribe({
      next: (v) => console.log(scheduler.now(), v),
      complete: () => console.log(scheduler.now(), 'complete'),
    });
});
```

```text
100 0
200 1
300 2
350 complete
```

A handy way to tie several subscriptions to one closing event. Put `takeUntil` last in the pipeline, otherwise operators after it may keep subscriptions alive.

## An empty stream

```ts
import { EMPTY, first, last, take } from 'rxjs';

const watch = (name: string) => ({
  next: (v: unknown) => console.log(name, 'next', v),
  error: (e: Error) => console.log(name, 'error', e.name),
  complete: () => console.log(name, 'complete'),
});

EMPTY.pipe(take(1)).subscribe(watch('take(1)'));
EMPTY.pipe(first()).subscribe(watch('first()'));
EMPTY.pipe(first(undefined, 'default')).subscribe(watch('first with default'));
EMPTY.pipe(last()).subscribe(watch('last()'));
```

```text
take(1) complete
first() error EmptyError
first with default next default
first with default complete
last() error EmptyError
```

## distinct and distinctUntilChanged

```ts
import { distinct, distinctUntilChanged, distinctUntilKeyChanged, of } from 'rxjs';

const show = (name: string) => (v: unknown) => console.log(name, JSON.stringify(v));

of(1, 1, 2, 2, 1).pipe(distinctUntilChanged()).subscribe(show('untilChanged'));
of(1, 1, 2, 2, 1).pipe(distinct()).subscribe(show('distinct'));

const users$ = of({ id: 1, name: 'a' }, { id: 1, name: 'b' }, { id: 2, name: 'b' });
users$.pipe(distinctUntilChanged()).subscribe(show('by reference'));
users$.pipe(distinctUntilKeyChanged('id')).subscribe(show('by id'));
users$
  .pipe(distinctUntilChanged((a, b) => a.name === b.name))
  .subscribe(show('by comparator'));
```

```text
untilChanged 1
untilChanged 2
untilChanged 1
distinct 1
distinct 2
by reference {"id":1,"name":"a"}
by reference {"id":1,"name":"b"}
by reference {"id":2,"name":"b"}
by id {"id":1,"name":"a"}
by id {"id":2,"name":"b"}
by comparator {"id":1,"name":"a"}
by comparator {"id":1,"name":"b"}
```

`distinct` remembers every value it has seen, so its memory grows on a long stream.

## startWith, endWith, pairwise

```ts
import { defaultIfEmpty, EMPTY, endWith, map, of, pairwise, startWith } from 'rxjs';

const prices$ = of(100, 105, 101);

prices$.pipe(startWith(0), endWith(-1)).subscribe((v) => console.log(v));
prices$
  .pipe(
    pairwise(),
    map(([previous, current]) => current - previous),
  )
  .subscribe((v) => console.log('change', v));
EMPTY.pipe(defaultIfEmpty('empty')).subscribe((v) => console.log(v));
```

```text
0
100
105
101
-1
change 5
change -4
empty
```

## Aggregates and checks

```ts
import { count, every, find, ignoreElements, isEmpty, max, of } from 'rxjs';

const source$ = of(3, 9, 4);
const show = (name: string) => ({
  next: (v: unknown) => console.log(name, v),
  complete: () => console.log(name, '(complete)'),
});

source$.pipe(count()).subscribe(show('count'));
source$.pipe(max()).subscribe(show('max'));
source$.pipe(find((x) => x > 5)).subscribe(show('find'));
source$.pipe(every((x) => x > 0)).subscribe(show('every'));
source$.pipe(isEmpty()).subscribe(show('isEmpty'));
source$.pipe(ignoreElements()).subscribe(show('ignoreElements'));
```

```text
count 3
count (complete)
max 9
max (complete)
find 9
find (complete)
every true
every (complete)
isEmpty false
isEmpty (complete)
ignoreElements (complete)
```

## Types and filter

```ts
import { filter, map, of } from 'rxjs';

const values$ = of('a', null, 'b');

// A type predicate narrows string | null to string.
values$
  .pipe(
    filter((v): v is string => v !== null),
    map((v) => v.toUpperCase()),
  )
  .subscribe((v) => console.log(v));
```

```text
A
B
```

`filter(Boolean)` also removes `null` from the type: downstream the value is a `string`, as the error shows when something else is expected. It does, however, drop every falsy value, including `0` and the empty string:

```ts
import { filter, map, of } from 'rxjs';

of('a', null, 'b').pipe(
  filter(Boolean),
  map((v: number) => v),
);
```

```text
main.ts(4,3): error TS2345: Argument of type 'OperatorFunction<string | null, string>' is not assignable to parameter of type 'OperatorFunction<string | null, number>'.
  Call signature return types 'Observable<string>' and 'Observable<number>' are incompatible.
    The types of 'operator' are incompatible between these types.
      Type 'Operator<any, string> | undefined' is not assignable to type 'Operator<any, number> | undefined'.
        Type 'Operator<any, string>' is not assignable to type 'Operator<any, number>'.
          Type 'string' is not assignable to type 'number'.
```

## Related materials

- [Expert theory](expert.en.md)
- [01 · Observables and subscriptions](../../modules/01-observables-and-subscriptions/overview.en.md)
- [02 · Creating streams](../../modules/02-creation/overview.en.md)
- [JavaScript arrays and collections](../../../javascript/modules/07-arrays-and-collections/overview.en.md)

## Sources

- [Operators guide](https://rxjs.dev/guide/operators)
- [scan](https://rxjs.dev/api/operators/scan)
- [takeUntil](https://rxjs.dev/api/operators/takeUntil)
- [distinctUntilChanged](https://rxjs.dev/api/operators/distinctUntilChanged)
- [first](https://rxjs.dev/api/operators/first)
- [filter](https://rxjs.dev/api/operators/filter)
