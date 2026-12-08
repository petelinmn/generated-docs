---
title: "02 · Creating streams: advanced"
lang: en
track: rxjs
kind: module
doc: advanced
slug: 02-creation
part: 1
tags: [rxjs, observables, creation-functions, events]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 02 · Creating streams: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Deferred creation, callbacks and HTTP.

## defer

```ts
import { defer, of } from 'rxjs';

let config = 'old';

const eager$ = of(config); // the argument is read right now
const lazy$ = defer(() => of(config)); // read on every subscribe

config = 'new';
eager$.subscribe((v) => console.log('of', v));
lazy$.subscribe((v) => console.log('defer', v));
```

```text
of old
defer new
```

This matters most with promises: a promise starts working when it is created.

```ts
import { defer, from } from 'rxjs';

const request = (name: string) => {
  console.log('request sent:', name);
  return Promise.resolve(name);
};

const eager$ = from(request('eager')); // already sent
const lazy$ = defer(() => request('lazy'));
console.log('no subscribers yet');
lazy$.subscribe((v) => console.log('got', v));
lazy$.subscribe((v) => console.log('got again', v));
eager$.subscribe();
```

```text
request sent: eager
no subscribers yet
request sent: lazy
request sent: lazy
got lazy
got again lazy
```

## iif and generate

```ts
import { generate, iif, of } from 'rxjs';

let loggedIn = false;
const view$ = iif(() => loggedIn, of('dashboard'), of('login'));

view$.subscribe((v) => console.log(v));
loggedIn = true;
view$.subscribe((v) => console.log(v)); // the condition is checked on subscribe

generate({
  initialState: 1,
  condition: (x) => x <= 100,
  iterate: (x) => x * 3,
}).subscribe((v) => console.log('generate', v));
```

```text
login
dashboard
generate 1
generate 3
generate 9
generate 27
generate 81
```

## Callbacks

```ts
import { bindCallback, bindNodeCallback } from 'rxjs';

const double = (x: number, done: (result: number) => void) => done(x * 2);
const parse = (text: string, done: (error: Error | null, value?: number) => void) => {
  const value = Number(text);
  if (Number.isNaN(value)) done(new Error(`not a number: ${text}`));
  else done(null, value);
};

bindCallback(double)(21).subscribe((v) => console.log(v));

const parse$ = bindNodeCallback(parse);
parse$('7').subscribe((v) => console.log(v));
parse$('x').subscribe({ error: (e: Error) => console.log(e.message) });
```

```text
42
7
not a number: x
```

`bindNodeCallback` understands the Node.js error-first convention.

## fromEventPattern

```ts
import { fromEventPattern } from 'rxjs';

type Handler = (price: number) => void;
const feed = {
  handlers: new Set<Handler>(),
  on(h: Handler) {
    this.handlers.add(h);
    console.log('on, handlers:', this.handlers.size);
  },
  off(h: Handler) {
    this.handlers.delete(h);
    console.log('off, handlers:', this.handlers.size);
  },
};

const price$ = fromEventPattern<number>(
  (h) => feed.on(h),
  (h) => feed.off(h),
);
const s = price$.subscribe((p) => console.log('price', p));
feed.handlers.forEach((h) => h(101));
s.unsubscribe();
```

```text
on, handlers: 1
price 101
off, handlers: 0
```

## fromFetch

```ts
import { switchMap } from 'rxjs';
import { fromFetch } from 'rxjs/fetch';

// A data: URL keeps the example offline.
const url = 'data:application/json,{"id":7}';

fromFetch(url)
  .pipe(switchMap((response) => response.json() as Promise<{ id: number }>))
  .subscribe({
    next: (body) => console.log(body.id),
    complete: () => console.log('done'),
  });

// Unsubscribing aborts the underlying request.
const cancelled = fromFetch(url).subscribe(() => console.log('never printed'));
cancelled.unsubscribe();
```

```text
7
done
```

`fromFetch` is lazy and cancellable. A 4xx or 5xx response is not a stream error: check `response.ok`. For the older `XMLHttpRequest` there is `ajax` from `rxjs/ajax`.

> ⚠️ Check: `ajax` was not run here: it needs the browser's `XMLHttpRequest`.

## Related materials

- [Expert theory](expert.en.md)
- [01 · Observables and subscriptions](../../modules/01-observables-and-subscriptions/overview.en.md)
- [Browser DOM and events](../../../javascript/modules/17-browser-dom-and-events/overview.en.md)
- [JavaScript iterators and generators](../../../javascript/modules/11-iterators-and-generators/overview.en.md)

## Sources

- [from](https://rxjs.dev/api/index/function/from)
- [fromEvent](https://rxjs.dev/api/index/function/fromEvent)
- [defer](https://rxjs.dev/api/index/function/defer)
- [timer](https://rxjs.dev/api/index/function/timer)
- [fromFetch](https://rxjs.dev/api/fetch/fromFetch)
- [bindNodeCallback](https://rxjs.dev/api/index/function/bindNodeCallback)
